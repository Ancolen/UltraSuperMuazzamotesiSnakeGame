namespace SnakeGame.Domain
{
    /// <summary>
    /// Oyun tahtası: grid boyutları ve sınır kontrolü.
    /// </summary>
    internal sealed class Board
    {
        public int Columns { get; }
        public int Rows    { get; }

        public Board(int columns, int rows)
        {
            Columns = columns;
            Rows    = rows;
        }

        public bool IsOutOfBounds(Point p) =>
            p.X < 0 || p.Y < 0 || p.X >= Columns || p.Y >= Rows;
    }
}
