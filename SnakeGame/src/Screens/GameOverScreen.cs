using SnakeGame.Accessibility;
using SnakeGame.Domain;
using SnakeGame.Input;
using SnakeGame.Platform;
using SnakeGame.Rendering;
using SnakeGame.Score;

namespace SnakeGame.Screens
{
    internal sealed class GameOverScreen : IScreen
    {
        private readonly ScreenManager         _screens;
        private readonly ScoreService          _score;
        private readonly Board                 _board;
        private readonly Renderer2D            _renderer;
        private readonly IColorProfileProvider _colors;

        private static readonly string[] _items = { "PLAY AGAIN", "MAIN MENU" };
        private int _selected;

        public GameOverScreen(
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

        public void OnEnter()  { _selected = 0; }
        public void OnExit()   { }

        public void Update(double deltaMs, IInputReader input)
        {
            if (input.IsKeyPressed(SDL_Keycode.SDLK_UP)   || input.IsKeyPressed(SDL_Keycode.SDLK_w))
                _selected = (_selected - 1 + _items.Length) % _items.Length;
            else if (input.IsKeyPressed(SDL_Keycode.SDLK_DOWN) || input.IsKeyPressed(SDL_Keycode.SDLK_s))
                _selected = (_selected + 1) % _items.Length;

            if (input.IsKeyPressed(SDL_Keycode.SDLK_RETURN)   ||
                input.IsKeyPressed(SDL_Keycode.SDLK_KP_ENTER) ||
                input.IsKeyPressed(SDL_Keycode.SDLK_SPACE)    ||
                input.IsKeyPressed(SDL_Keycode.SDLK_r))
            {
                switch (_selected)
                {
                    case 0:
                        _screens.Replace(new GameplayScreen(
                            _screens, _score, _board, _renderer, _colors));
                        break;
                    case 1:
                        _screens.Pop();
                        break;
                }
            }
        }

        public void Render(IRenderer r)
        {
            var p  = _colors.Current;
            int cx = r.Width  / 2;
            int cy = r.Height / 2;

            DrawCentered(r, "GAME OVER", cx, cy - 70, p.AccentDanger, 2);

            DrawCentered(r, "SCORE", cx, cy - 30, p.TextSecondary, 1);
            DrawCentered(r, _score.CurrentScore.ToString(), cx, cy - 16, p.TextPrimary, 2);

            if (_score.IsNewHighscore)
                DrawCentered(r, "NEW HIGHSCORE!", cx, cy + 10, p.TextHighlight, 1);
            else
                DrawCentered(r, "BEST: " + _score.Highscore, cx, cy + 10, p.TextDim, 1);

            int startY = cy + 36;
            for (int i = 0; i < _items.Length; i++)
            {
                uint   color = i == _selected ? p.TextHighlight : p.TextSecondary;
                string text  = i == _selected ? "> " + _items[i] + " <" : _items[i];
                DrawCentered(r, text, cx, startY + i * 20, color, 1);
            }
        }

        private void DrawCentered(IRenderer r, string text, int cx, int y, uint color, int scale)
        {
            int w = _renderer.MeasureText(text, scale);
            r.DrawText(text, cx - w / 2, y, color, scale);
        }
    }
}
