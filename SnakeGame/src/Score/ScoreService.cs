namespace SnakeGame.Score
{
    /// <summary>
    /// Anlık skor yönetimi ve highscore koordinasyonu.
    /// </summary>
    internal sealed class ScoreService
    {
        private readonly IHighscoreRepository _repo;

        public int CurrentScore { get; private set; }
        public int Highscore    { get; private set; }
        public bool IsNewHighscore => CurrentScore > 0 && CurrentScore >= Highscore;

        public ScoreService(IHighscoreRepository repo)
        {
            _repo     = repo;
            Highscore = repo.Load();
        }

        public void Reset()
        {
            CurrentScore = 0;
        }

        public void Add(int points)
        {
            CurrentScore += points;
        }

        /// <summary>
        /// Oyun bitiminde çağrılır. Highscore güncellenir ve dosyaya yazılır.
        /// </summary>
        public void Commit()
        {
            if (CurrentScore > Highscore)
            {
                Highscore = CurrentScore;
                _repo.Save(Highscore);
            }
        }
    }
}
