using System.Collections.Generic;

namespace SnakeGame.Domain
{
    /// <summary>
    /// Yılanın gövdesi: LinkedList ile segment yönetimi.
    /// Baş = First, Kuyruk = Last.
    /// </summary>
    internal sealed class Snake
    {
        private readonly LinkedList<Point> _body    = new LinkedList<Point>();
        private readonly HashSet<Point>    _bodySet = new HashSet<Point>(); // O(1) self-collision
        private bool _pendingGrow;

        public Direction CurrentDirection { get; private set; }
        public Point     Head             => _body.First!.Value;
        public IEnumerable<Point> Body    => _body;
        public int Length                 => _body.Count;

        public Snake(Point startPosition, Direction startDirection)
        {
            _body.AddFirst(startPosition);
            _bodySet.Add(startPosition);
            CurrentDirection = startDirection;
        }

        /// <summary>
        /// Yönü değiştirir (ters yöne izin verilmez).
        /// </summary>
        public void TryChangeDirection(Direction newDir)
        {
            if (!CurrentDirection.IsOpposite(newDir))
                CurrentDirection = newDir;
        }

        /// <summary>
        /// Yılanı bir adım ilerletir.
        /// Dönüş: yeni baş pozisyonu.
        /// </summary>
        public Point Move()
        {
            Point newHead = Head + CurrentDirection.ToVector();

            _body.AddFirst(newHead);
            _bodySet.Add(newHead);

            if (_pendingGrow)
            {
                _pendingGrow = false;
            }
            else
            {
                Point tail = _body.Last!.Value;
                _body.RemoveLast();
                _bodySet.Remove(tail);
            }

            return newHead;
        }

        /// <summary>Bir sonraki Move'da kuyruk kesilmez (yemek yendi).</summary>
        public void Grow() => _pendingGrow = true;

        /// <summary>Başın gövdeye çarptığını kontrol eder (baş hariç).</summary>
        public bool HeadCollidesWithBody()
        {
            // Baş zaten _bodySet içinde; baş dışında çarpışma var mı?
            int count = 0;
            foreach (Point p in _body)
            {
                if (p == Head && ++count > 1) return true;
            }
            return false;
        }
    }
}
