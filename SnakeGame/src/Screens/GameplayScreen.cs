using SnakeGame.Accessibility;
using SnakeGame.Domain;
using SnakeGame.Input;
using SnakeGame.Platform;
using SnakeGame.Rendering;
using SnakeGame.Score;

namespace SnakeGame.Screens
{
    internal sealed class GameplayScreen : IScreen
    {
        private const int CellSize    = 16;
        private const int BoardOffset = 32;

        private readonly ScreenManager         _screens;
        private readonly ScoreService          _score;
        private readonly Board                 _board;
        private readonly Renderer2D            _renderer;
        private readonly IColorProfileProvider _colors;

        private Snake _snake = null!;
        private Food  _food  = null!;
        private bool  _gameOver;

        public GameplayScreen(
            ScreenManager screens,
            ScoreService score,
            Board board,
            Renderer2D renderer,
            IColorProfileProvider colors)
        {
            _screens  = screens;
            _score    = score;
            _board    = board;
            _renderer = renderer;
            _colors   = colors;
        }

        public void OnEnter()
        {
            _score.Reset();
            _gameOver = false;
            var start = new Point(_board.Columns / 2, _board.Rows / 2);
            _snake = new Snake(start, Direction.Right);
            _food  = new Food(scoreValue: 10);
            _food.Spawn(_board, _snake.Body);
        }

        public void OnExit() { }

        public void Update(double deltaMs, IInputReader input)
        {
            if (_gameOver) return;

            if      (input.IsKeyDown(SDL_Keycode.SDLK_UP)    || input.IsKeyDown(SDL_Keycode.SDLK_w))
                _snake.TryChangeDirection(Direction.Up);
            else if (input.IsKeyDown(SDL_Keycode.SDLK_DOWN)  || input.IsKeyDown(SDL_Keycode.SDLK_s))
                _snake.TryChangeDirection(Direction.Down);
            else if (input.IsKeyDown(SDL_Keycode.SDLK_LEFT)  || input.IsKeyDown(SDL_Keycode.SDLK_a))
                _snake.TryChangeDirection(Direction.Left);
            else if (input.IsKeyDown(SDL_Keycode.SDLK_RIGHT) || input.IsKeyDown(SDL_Keycode.SDLK_d))
                _snake.TryChangeDirection(Direction.Right);

            if (input.IsKeyPressed(SDL_Keycode.SDLK_ESCAPE))
            {
                _screens.Pop();
                return;
            }

            _snake.Move();

            if (CollisionDetector.HitsWall(_snake, _board) ||
                CollisionDetector.HitsSelf(_snake))
            {
                TriggerGameOver();
                return;
            }

            if (CollisionDetector.HitsFood(_snake, _food))
            {
                _snake.Grow();
                _score.Add(_food.ScoreValue);
                _food.Spawn(_board, _snake.Body);
            }
        }

        public void Render(IRenderer r)
        {
            var p = _colors.Current;

            // HUD
            r.DrawText("SCORE:", 4, 8, p.TextSecondary, 1);
            r.DrawText(_score.CurrentScore.ToString(), 60, 8, p.TextHighlight, 1);
            r.DrawText("HI:", r.Width - 80, 8, p.TextSecondary, 1);
            r.DrawText(_score.Highscore.ToString(), r.Width - 48, 8, p.TextHighlight, 1);

            // Tahta kenarlığı
            r.DrawRect(BoardOffset - 1, BoardOffset - 1,
                       _board.Columns * CellSize + 2,
                       _board.Rows    * CellSize + 2,
                       p.BoardBorder);

            // Yemek
            DrawCell(r, _food.Position, p.Food);

            // Yılan
            bool isHead = true;
            foreach (Point seg in _snake.Body)
            {
                DrawCell(r, seg, isHead ? p.SnakeHead : p.SnakeBody);
                isHead = false;
            }
        }

        private void DrawCell(IRenderer r, Point cell, uint color)
        {
            int px = BoardOffset + cell.X * CellSize;
            int py = BoardOffset + cell.Y * CellSize;
            r.FillRect(px + 1, py + 1, CellSize - 2, CellSize - 2, color);
        }

        private void TriggerGameOver()
        {
            _gameOver = true;
            _score.Commit();
            _screens.Replace(new GameOverScreen(
                _screens, _score, _board, _renderer, _colors));
        }
    }
}
