using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    private const string Tag = "StageManager";
    private const int RebirthStartStage = 1;

    [SerializeField] private BlockField _blockField;
    [SerializeField] private InfiniteBackground _background;

    public static StageManager Instance { get; private set; }

    public int GridSize => _blockField.GridSize;

    public event Action BlocksChanged;

    private bool _isRebirthing;
    private int _rebirthVersion;

    private readonly struct StageTransition
    {
        public ScreenFader Fader { get; }
        public UniTask<bool> BgmPrepareTask { get; }

        public StageTransition(ScreenFader fader, UniTask<bool> bgmPrepareTask)
        {
            Fader = fader;
            BgmPrepareTask = bgmPrepareTask;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            DebugUtility.LogError($"[{Tag}] 씬에 StageManager가 두 개 이상 있습니다.", this);
            Destroy(this);
            return;
        }

        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_blockField, nameof(_blockField), this);
        hasAllReferences &= UnityUtility.CheckReference(_background, nameof(_background), this);

        if (!hasAllReferences)
        {
            enabled = false;
            return;
        }

        Instance = this;
        _blockField.AllBlocksBroken += OnAllBlocksBroken;
        _blockField.BlocksChanged += OnBlocksChanged;
        OnBlocksChanged();
    }

    private void Start()
    {
        StartStageAsync(this.GetCancellationTokenOnDestroy()).Forget();
    }

    private void OnDestroy()
    {
        if (Instance != this) { return; }

        _blockField.AllBlocksBroken -= OnAllBlocksBroken;
        _blockField.BlocksChanged -= OnBlocksChanged;
        Instance = null;
    }

    public Block FindNearest(Vector2 position, float maxDistance = float.PositiveInfinity)
    {
        return _blockField.FindNearest(position, maxDistance);
    }

    public void Damage(Block target, double damage)
    {
        _blockField.Damage(target, damage);
    }

    public void FindInRadius(Vector2 center, float radius, List<Block> results)
    {
        _blockField.FindInRadius(center, radius, results);
    }

    public bool TryGetCellColor(int column, int row, out Color color)
    {
        return _blockField.TryGetCellColor(column, row, out color);
    }

    public Vector2 GetNormalizedPosition(Vector2 worldPosition)
    {
        return _blockField.GetNormalizedPosition(worldPosition);
    }

    public async UniTask<bool> RebirthAsync(bool unlockAbility)
    {
        if (_isRebirthing || !RebirthService.CanRebirth) { return false; }

        _isRebirthing = true;

        CancellationToken token = this.GetCancellationTokenOnDestroy();

        StageTransition transition = await BeginTransitionAsync(RebirthStartStage, token);

        bool isRebirthed = RebirthService.TryRebirth(unlockAbility);

        if (isRebirthed)
        {
            _rebirthVersion++;
            await _background.ApplyStageAsync(ModelManager.Instance.StageModel.Stage, token);
        }
        else
        {
            await transition.BgmPrepareTask;
            transition = new StageTransition(transition.Fader, PrepareStageBgmAsync(ModelManager.Instance.StageModel.Stage, 0f));
        }

        await EndTransitionAsync(transition, token);

        _isRebirthing = false;
        return isRebirthed;
    }

    private void OnBlocksChanged()
    {
        ModelManager.Instance.StageModel.AliveBlockCount = _blockField.AliveCount;
        BlocksChanged?.Invoke();
    }

    private void OnAllBlocksBroken()
    {
        GoToNextStageAsync(this.GetCancellationTokenOnDestroy()).Forget();
    }

    private async UniTaskVoid StartStageAsync(CancellationToken token)
    {
        int stage = ModelManager.Instance.StageModel.Stage;

        StageTransition transition = await BeginTransitionFromBlackAsync(stage);

        await _background.ApplyStageAsync(stage, token);
        await EndTransitionAsync(transition, token);
    }

    private async UniTaskVoid GoToNextStageAsync(CancellationToken token)
    {
        int rebirthVersion = _rebirthVersion;

        await UniTask.Delay(TimeSpan.FromSeconds(DataManager.Instance.Config.Stage.NextStageDelay), cancellationToken: token);

        GameManager gameManager = GameManager.Instance;

        if (gameManager == null) { return; }

        if (_isRebirthing || rebirthVersion != _rebirthVersion) { return; }

        StageModel stageModel = ModelManager.Instance.StageModel;
        (int chapter, int stage) = GetNextStage(stageModel.Chapter, stageModel.Stage);

        if (chapter != stageModel.Chapter)
        {
            await ShowChapterClearPopupAsync(token);

            if (_isRebirthing || rebirthVersion != _rebirthVersion) { return; }
        }

        StageTransition transition = await BeginTransitionAsync(stage, token);

        gameManager.ChangeStage(chapter, stage);
        await _background.ApplyStageAsync(stage, token);
        await EndTransitionAsync(transition, token);
    }

    private static async UniTask ShowChapterClearPopupAsync(CancellationToken token)
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return; }

        ChapterClearPopupView popup = await uiManager.ShowAsync<ChapterClearPopupView>();

        if (popup == null) { return; }

        await popup.WaitForCloseAsync(token);
    }

    private static async UniTask<StageTransition> BeginTransitionAsync(int bgmStage, CancellationToken token)
    {
        ScreenFader fader = await ShowFaderAsync();
        UniTask<bool> bgmPrepareTask = PrepareStageBgmAsync(bgmStage, GetDarkenSeconds(fader));

        if (fader != null)
        {
            await fader.FadeInAsync(token);
        }

        return new StageTransition(fader, bgmPrepareTask);
    }

    private static async UniTask<StageTransition> BeginTransitionFromBlackAsync(int bgmStage)
    {
        ScreenFader fader = await ShowFaderAsync();

        if (fader != null)
        {
            fader.SetBlack();
        }

        return new StageTransition(fader, PrepareStageBgmAsync(bgmStage, 0f));
    }

    private static async UniTask EndTransitionAsync(StageTransition transition, CancellationToken token)
    {
        bool isBgmPrepared = await transition.BgmPrepareTask;

        FadeInStageBgm(isBgmPrepared, transition.Fader);

        if (transition.Fader != null)
        {
            await transition.Fader.FadeOutAsync(token);
        }
    }

    private static async UniTask<ScreenFader> ShowFaderAsync()
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return null; }

        return await uiManager.ShowAsync<ScreenFader>();
    }

    private static UniTask<bool> PrepareStageBgmAsync(int stage, float fadeOutSeconds)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null)
        {
            return UniTask.FromResult(false);
        }

        return audioManager.PrepareBgmAsync(DataManager.Instance.Stages.FindBgm(stage), fadeOutSeconds);
    }

    private static void FadeInStageBgm(bool isBgmPrepared, ScreenFader fader)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null || !isBgmPrepared) { return; }

        audioManager.FadeInBgmAsync(GetBrightenSeconds(fader)).Forget();
    }

    private static float GetDarkenSeconds(ScreenFader fader)
    {
        if (fader != null)
        {
            return fader.FadeInSeconds;
        }

        return GetDefaultBgmFadeSeconds();
    }

    private static float GetBrightenSeconds(ScreenFader fader)
    {
        if (fader != null)
        {
            return fader.FadeOutSeconds;
        }

        return GetDefaultBgmFadeSeconds();
    }

    private static float GetDefaultBgmFadeSeconds()
    {
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null) { return 0f; }

        return audioManager.BgmFadeSeconds;
    }

    private static (int Chapter, int Stage) GetNextStage(int chapter, int stage)
    {
        DataManager data = DataManager.Instance;

        if (data.Stages.TryGet(stage + 1, out _)) { return (chapter, stage + 1); }

        return (chapter + 1, 1);
    }
}
