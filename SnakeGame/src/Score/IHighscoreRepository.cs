namespace SnakeGame.Score
{
    internal interface IHighscoreRepository
    {
        int  Load();
        void Save(int score);
    }
}
