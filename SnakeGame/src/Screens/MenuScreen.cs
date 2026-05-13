using SnakeGame.Accessibility;
using SnakeGame.Domain;
using SnakeGame.Input;
using SnakeGame.Platform;
using SnakeGame.Rendering;
using SnakeGame.Score;

namespace SnakeGame.Screens
{
    internal sealed class MenuScreen : IScreen
    {
        private readonly ScreenManager          _screens;
        private readonly ScoreService           _score;
        private readonly Board                  _board;
        private readonly Renderer2D             _renderer;
        private readonly IColorProfileProvider  _colors;
        private readonly ColorProfileService    _profileService;
        private readonly DisplayScaleService    _scaleService;

        private static readonly string[] _items =
            { "START GAME", "ACCESSIBILITY", "HIGHSCORE", "QUIT" };
        private int _selected;

        public MenuScreen(
            ScreenManager screens,
            ScoreService score,
            Board board,
            Renderer2D renderer,
            IColorProfileProvider colors,
            ColorProfileService profileService,
            DisplayScaleService scaleService)
        {
            _screens        = screens;
            _score          = score;
            _board          = board;
            _renderer       = renderer;
            _colors         = colors;
            _profileService = profileService;
            _scaleService   = scaleService;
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
                input.IsKeyPressed(SDL_Keycode.SDLK_SPACE))
            {
                switch (_selected)
                {
                    case 0:
                        _screens.Push(new GameplayScreen(
                            _screens, _score, _board, _renderer, _colors));
                        break;
                    case 1:
                        _screens.Push(new AccessibilityScreen(
                            _screens, _profileService, _scaleService, _renderer));
                        break;
                    case 2:
                        _screens.Push(new HighscoreScreen(
                            _screens, _score, _renderer, _colors));
                        break;
                    case 3:
                        _screens.Clear();
                        break;
                }
            }

            if (input.IsKeyPressed(SDL_Keycode.SDLK_ESCAPE))
                _screens.Clear();
        }

        public void Render(IRenderer r)
        {
            var p  = _colors.Current;
            int cx = r.Width  / 2;
            int cy = r.Height / 2;

            DrawCentered(r, "SNAKE", cx, cy - 80, p.AccentGood, 3);

            int startY = cy - 20;
            for (int i = 0; i < _items.Length; i++)
            {
                uint   color = i == _selected ? p.TextHighlight : p.TextSecondary;
                string text  = i == _selected ? "> " + _items[i] + " <" : _items[i];
                DrawCentered(r, text, cx, startY + i * 22, color, 1);
            }

            // Alt bilgi: aktif profil adı
            string profileInfo = "COLOR MODE: " + _profileService.ActiveType.DisplayName();
            DrawCentered(r, profileInfo, cx, r.Height - 24, p.TextDim, 1);
        }

        private void DrawCentered(IRenderer r, string text, int cx, int y, uint color, int scale)
        {
            int w = _renderer.MeasureText(text, scale);
            r.DrawText(text, cx - w / 2, y, color, scale);
        }
    }
}
