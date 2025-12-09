namespace Project.Note.Interface
{
    public interface INoteBase
    {
        int scoreDownAmount { get; }
        /// <summary>
        /// ノーツが音楽的に存在するべき時間（秒）
        /// </summary>
        float timeOnMusic { get; }
        /// <summary>
        /// ノーツが生成されてからオブジェクトが存在する時間（秒）
        /// </summary>
        float timeToJudge { get; }

        void DecreaseScore(int score);

        void CompleteNote();
    }
}