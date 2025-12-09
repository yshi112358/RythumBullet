namespace Project.Note.Interface
{
    public interface INoteInteractive : INoteBase
    {
        int scoreUpAmount { get; }
        float gapTimeJust { get; }
        float gapTimeGood { get; }
        float gapTimeMiss { get; }
        void JudgeNote();
        void IncreaseScore(int score);
    }
}