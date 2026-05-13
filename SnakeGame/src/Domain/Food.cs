using System;
using System.Collections.Generic; // List<Point> için

namespace SnakeGame.Domain
{
    /// <summary>
    /// Yemek: pozisyon ve skor değeri.
    /// Spawn rastgele ama yılanın üzerinde olmayacak şekilde yapılır.
    /// </summary>
    internal sealed class Food
    {
        private static readonly Random _rng = new Random();

        public Point Position  { get; private set; }
        public int   ScoreValue { get; }

        public Food(int scoreValue = 10)
        {
            ScoreValue = scoreValue;
        }

        /// <summary>
        /// Yılanın kaplamadığı rastgele bir hücreye spawn eder.
        /// </summary>
        public void Spawn(Board board, IEnumerable<Point> forbidden)
        {
            var available = new System.Collections.Generic.List<Point>(
                board.Columns * board.Rows);

            for (int y = 0; y < board.Rows; y++)
                for (int x = 0; x < board.Columns; x++)
                    available.Add(new Point(x, y));

            foreach (Point p in forbidden)
                available.Remove(p);

            if (available.Count == 0) return; // tahta doldu (kazandı)

            Position = available[_rng.Next(available.Count)];
        }
    }
}
