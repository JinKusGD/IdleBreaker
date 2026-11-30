using System;
using System.Collections.Generic;
using UnityEngine;

public enum SkillTargetMode
{
    PlayerTarget,
    Nearest
}

public abstract class Skill : MonoBehaviour
{
    private const string Tag = "Skill";

    private static readonly List<Block> BlockBuffer = new List<Block>();

    private float _cooldownRemaining;

    protected SkillViewModel ViewModel { get; private set; }

    protected abstract string SkillId { get; }

    protected string DisplayName
    {
        get { return ViewModel != null ? ViewModel.DisplayName : SkillId; }
    }

    protected SkillTargetMode TargetMode
    {
        get { return ViewModel != null ? ViewModel.TargetMode : SkillTargetMode.PlayerTarget; }
    }

    protected float Cooldown
    {
        get { return ViewModel != null ? ViewModel.Cooldown : 0f; }
    }

    protected float Range
    {
        get { return ViewModel != null ? ViewModel.Range : 0f; }
    }

    protected double Damage
    {
        get { return ViewModel != null ? ViewModel.Damage : 0; }
    }

    public float CooldownRemaining
    {
        get { return Mathf.Max(0f, _cooldownRemaining); }
    }

    public float CooldownRatio
    {
        get { return Cooldown > 0f ? Mathf.Clamp01(_cooldownRemaining / Cooldown) : 0f; }
    }

    public bool IsReady
    {
        get { return _cooldownRemaining <= 0f; }
    }

    public virtual double DamagePerSecond
    {
        get { return Cooldown > 0f ? Damage / Cooldown : 0; }
    }

    public event Action<Skill, Block> Used;

    protected PlayerView Player { get; private set; }

    protected virtual void Awake()
    {
        ViewModel = new SkillViewModel(SkillId);

        if (!ViewModel.IsValid)
        {
            DebugUtility.LogError($"[{Tag}] '{SkillId}': 스킬 데이터나 수치 모델이 없습니다.", this);
        }

        Player = GetComponentInParent<PlayerView>();

        if (Player == null)
        {
            DebugUtility.LogError($"[{Tag}] {DisplayName}: 부모에서 PlayerView를 찾지 못했습니다.", this);
        }
    }

    protected virtual void OnEnable()
    {
        if (Player != null)
        {
            Player.RegisterSkill(this);
        }
    }

    protected virtual void OnDisable()
    {
        if (Player != null)
        {
            Player.UnregisterSkill(this);
        }
    }

    protected virtual void OnDestroy()
    {
        if (ViewModel == null) { return; }

        ViewModel.Dispose();
        ViewModel = null;
    }

    public void Tick(float deltaTime)
    {
        if (_cooldownRemaining > 0f)
        {
            _cooldownRemaining -= deltaTime;

            if (_cooldownRemaining > 0f) { return; }
        }

        if (ViewModel == null || !ViewModel.IsValid)
        {
            _cooldownRemaining = 0f;
            return;
        }

        Block target = FindTarget();

        if (target == null)
        {
            _cooldownRemaining = 0f;
            return;
        }

        Execute(target);
        _cooldownRemaining += Cooldown;
        Used?.Invoke(this, target);
    }

    protected abstract void Execute(Block target);

    protected static void PlaySfx(string sfxId)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null) { return; }

        audioManager.PlaySfx(sfxId);
    }

    protected static void DamageBlock(Block target, double damage)
    {
        if (target == null || !target.IsAlive || damage <= 0) { return; }

        StageManager stageManager = StageManager.Instance;

        if (stageManager == null) { return; }

        stageManager.Damage(target, damage);
    }

    protected static List<Block> FindAliveInRadius(Vector2 center, float radius)
    {
        BlockBuffer.Clear();

        StageManager stageManager = StageManager.Instance;

        if (stageManager == null) { return BlockBuffer; }

        stageManager.FindInRadius(center, radius, BlockBuffer);

        for (int i = BlockBuffer.Count - 1; i >= 0; i--)
        {
            if (BlockBuffer[i] == null || !BlockBuffer[i].IsAlive)
            {
                BlockBuffer.RemoveAt(i);
            }
        }

        return BlockBuffer;
    }

    private Block FindTarget()
    {
        switch (TargetMode)
        {
            case SkillTargetMode.PlayerTarget:
                return FindPlayerTarget();

            default:
                return FindNearestTarget();
        }
    }

    private Block FindNearestTarget()
    {
        StageManager stageManager = StageManager.Instance;

        if (stageManager == null) { return null; }

        return stageManager.FindNearest(transform.position, Range);
    }

    private Block FindPlayerTarget()
    {
        if (Player == null) { return null; }

        Block target = Player.Target;

        if (target == null || !target.IsAlive) { return null; }

        return IsInRange(target) ? target : null;
    }

    private bool IsInRange(Block target)
    {
        Vector2 offset = target.transform.position - transform.position;
        return offset.sqrMagnitude <= Range * Range;
    }
}
