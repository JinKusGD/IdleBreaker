public class ChapterClearPopupViewModel
{
    private const string ChapterTitleFormat = "CHAPTER {0} CLEAR!";
    private const string ChapterMessageFormat = "마왕을 쓰러뜨렸다!\n하지만 마왕이 부활했다...\n더욱 강해진 마왕이 기다린다.\n\n챕터 {0} 시작";
    private const string AllClearTitle = "ALL CLEAR!";
    private const string AllClearMessage = "모든 챕터를 정복했다!\n그러나 마왕은 끝없이 되살아난다...\n\n무한 모드 시작";
    private const string InfiniteTitleFormat = "INFINITE {0} CLEAR!";
    private const string InfiniteMessageFormat = "마왕이 또다시 부활했다!\n점점 더 강해지고 있다...\n\n무한 모드 {0}회차";
    private const string ConfirmFormat = "확인 ({0})";

    public string TitleText { get; }
    public string MessageText { get; }

    public ChapterClearPopupViewModel()
    {
        int clearedChapter = ModelManager.Instance.StageModel.Chapter;
        int nextChapter = clearedChapter + 1;
        int lastChapter = DataManager.Instance.Chapters.LastChapter;

        if (nextChapter <= lastChapter)
        {
            TitleText = string.Format(ChapterTitleFormat, clearedChapter);
            MessageText = string.Format(ChapterMessageFormat, nextChapter);
            return;
        }

        int infiniteRound = nextChapter - lastChapter;

        if (infiniteRound == 1)
        {
            TitleText = AllClearTitle;
            MessageText = AllClearMessage;
            return;
        }

        TitleText = string.Format(InfiniteTitleFormat, infiniteRound - 1);
        MessageText = string.Format(InfiniteMessageFormat, infiniteRound);
    }

    public string GetConfirmText(int remainingSeconds)
    {
        return string.Format(ConfirmFormat, remainingSeconds);
    }
}
