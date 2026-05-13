namespace SnakeGame.Domain
{
    /// <summary>
    /// Oyun tahtasındaki bir hücre konumu.
    /// readonly record struct olduğu için value-semantics ve HashSet uyumlu.
    /// </summary>
    internal readonly record struct Point(int X, int Y)
    {
        public static Point operator +(Point a, Point b) => new Point(a.X + b.X, a.Y + b.Y);
        public static Point operator -(Point a, Point b) => new Point(a.X - b.X, a.Y - b.Y);
    }
}
