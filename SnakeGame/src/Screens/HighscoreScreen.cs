using SnakeGame.Accessibility;
using SnakeGame.Input;
using SnakeGame.Platform;
using SnakeGame.Rendering;
using SnakeGame.Score;

namespace SnakeGame.Screens
{
    internal sealed class HighscoreScreen : IScreen
    {
        private readonly ScreenManager         _screens;
        private readonly ScoreService          _score;
        private readonly Renderer2D            _renderer;
        private readonly IColorProfileProvider _colors;

        public HighscoreScreen(
            ScreenManager screens,
            ScoreService score,
            Renderer2D renderer,
            IColorProfileProvider colors)
        {
            _screens  = screens;
            _score    = score;
            _renderer = renderer;
            _colors   = colors;
        }

        public void OnEnter() { }
        public void OnExit()  { }

        public void Update(double deltaMs, IInputReader input)
        {
            if (input.IsKeyPressed(SDL_Keycode.SDLK_RETURN)   ||
                input.IsKeyPressed(SDL_Keycode.SDLK_KP_ENTER) ||
                input.IsKeyPressed(SDL_Keycode.SDLK_ESCAPE)   ||
                input.IsKeyPressed(SDL_Keycode.SDLK_SPACE))
                _screens.Pop();
        }

        public void Render(IRenderer r)
        {
            var p  = _colors.Current;
            int cx = r.Width  / 2;
            int cy = r.Height / 2;

            DrawCentered(r, "HIGHSCORE", cx, cy - 40, p.TextHighlight, 2);
            DrawCentered(r, _score.Highscore.ToString(), cx, cy, p.TextPrimary, 3);
            DrawCentered(r, "PRESS ENTER TO BACK", cx, cy + 60, p.TextDim, 1);
        }

        private void DrawCentered(IRenderer r, string text, int cx, int y, uint color, int scale)
        {
            int w = _renderer.MeasureText(text, scale);
            r.DrawText(text, cx - w / 2, y, color, scale);
        }
    }
}
