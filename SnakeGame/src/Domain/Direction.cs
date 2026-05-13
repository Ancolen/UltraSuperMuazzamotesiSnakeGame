namespace SnakeGame.Domain
{
    internal enum Direction { Up, Down, Left, Right }

    internal static class DirectionExtensions
    {
        public static Point ToVector(this Direction d) => d switch
        {
            Direction.Up    => new Point( 0, -1),
            Direction.Down  => new Point( 0,  1),
            Direction.Left  => new Point(-1,  0),
            Direction.Right => new Point( 1,  0),
            _               => new Point( 0,  0),
        };

        /// <summary>Ters yöne dönmeyi engeller.</summary>
        public static bool IsOpposite(this Direction a, Direction b) => (a, b) switch
        {
            (Direction.Up,    Direction.Down)  => true,
            (Direction.Down,  Direction.Up)    => true,
            (Direction.Left,  Direction.Right) => true,
            (Direction.Right, Direction.Left)  => true,
            _                                  => false,
        };
    }
}
