namespace SnakeGame.Domain
{
    /// <summary>
    /// Tüm çarpışma kontrollerini merkezileştirir.
    /// Pure static metotlar — hiçbir state tutmaz.
    /// </summary>
    internal static class CollisionDetector
    {
        /// <summary>Yılanın başı tahta dışına çıktı mı?</summary>
        public static bool HitsWall(Snake snake, Board board) =>
            board.IsOutOfBounds(snake.Head);

        /// <summary>Yılanın başı kendi gövdesine çarptı mı?</summary>
        public static bool HitsSelf(Snake snake) =>
            snake.HeadCollidesWithBody();

        /// <summary>Yılanın başı yemeğin üzerinde mi?</summary>
        public static bool HitsFood(Snake snake, Food food) =>
            snake.Head == food.Position;
    }
}
