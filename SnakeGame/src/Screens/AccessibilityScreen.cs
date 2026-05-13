using SnakeGame.Accessibility;
using SnakeGame.Input;
using SnakeGame.Loop;
using SnakeGame.Platform;
using SnakeGame.Rendering;

namespace SnakeGame.Screens
{
    /// <summary>
    /// Erişilebilirlik ayar ekranı.
    /// Tab ile bölümler (renk körlüğü / panel boyutu) arasında geçiş yapılır.
    /// Her bölüm ↑↓ ile değiştirilir, Enter ile onaylanır, ESC ile iptal.
    /// </summary>
    internal sealed class AccessibilityScreen : IScreen
    {
        private enum Section { ColorBlindness, DisplayScale }

        private readonly ScreenManager          _screens;
        private readonly ColorProfileService    _profileService;
        private readonly DisplayScaleService    _scaleService;
        private readonly Renderer2D             _renderer;

        private Section            _section     = Section.ColorBlindness;
        private int                _previewType;
        private int                _previewScale;
        private ColorBlindnessType _savedType;
        private int                _savedScale;

        public AccessibilityScreen(
            ScreenManager       screens,
            ColorProfileService profileService,
            DisplayScaleService scaleService,
            Renderer2D          renderer)
        {
            _screens        = screens;
            _profileService = profileService;
            _scaleService   = scaleService;
            _renderer       = renderer;
        }

        public void OnEnter()
        {
            _savedType   = _profileService.ActiveType;
            _savedScale  = _scaleService.CurrentScale;
            _previewType = (int)_savedType;
            _previewScale = _savedScale;
            _section     = Section.ColorBlindness;
        }

        public void OnExit() { }

        public void Update(double deltaMs, IInputReader input)
        {
            // ── Bölüm geçişi ──────────────────────────────────────────────────
            if (input.IsKeyPressed(SDL_Keycode.SDLK_TAB))
            {
                _section = _section == Section.ColorBlindness
                    ? Section.DisplayScale
                    : Section.ColorBlindness;
            }

            // ── Renk körlüğü bölümü ───────────────────────────────────────────
            if (_section == Section.ColorBlindness)
            {
                int count = ColorBlindnessTypeExtensions.Count;
                if (input.IsKeyPressed(SDL_Keycode.SDLK_UP) || input.IsKeyPressed(SDL_Keycode.SDLK_w))
                {
                    _previewType = (_previewType - 1 + count) % count;
                    _profileService.SetType((ColorBlindnessType)_previewType);
                }
                else if (input.IsKeyPressed(SDL_Keycode.SDLK_DOWN) || input.IsKeyPressed(SDL_Keycode.SDLK_s))
                {
                    _previewType = (_previewType + 1) % count;
                    _profileService.SetType((ColorBlindnessType)_previewType);
                }
            }
            // ── Panel boyutu bölümü ───────────────────────────────────────────
            else
            {
                if (input.IsKeyPressed(SDL_Keycode.SDLK_UP) || input.IsKeyPressed(SDL_Keycode.SDLK_w))
                {
                    _scaleService.ScaleUp();
                    _previewScale = _scaleService.CurrentScale;
                }
                else if (input.IsKeyPressed(SDL_Keycode.SDLK_DOWN) || input.IsKeyPressed(SDL_Keycode.SDLK_s))
                {
                    _scaleService.ScaleDown();
                    _previewScale = _scaleService.CurrentScale;
                }
            }

            // ── Onayla ────────────────────────────────────────────────────────
            if (input.IsKeyPressed(SDL_Keycode.SDLK_RETURN)   ||
                input.IsKeyPressed(SDL_Keycode.SDLK_KP_ENTER) ||
                input.IsKeyPressed(SDL_Keycode.SDLK_SPACE))
            {
                _savedType  = (ColorBlindnessType)_previewType;
                _savedScale = _previewScale;
                _screens.Pop();
                return;
            }

            // ── İptal ─────────────────────────────────────────────────────────
            if (input.IsKeyPressed(SDL_Keycode.SDLK_ESCAPE))
            {
                _profileService.SetType(_savedType);
                _scaleService.SetScale(_savedScale);
                _screens.Pop();
            }
        }

        public void Render(IRenderer r)
        {
            var p  = _profileService.Current;
            int w  = r.Width;
            int cx = w / 2;

            // ── Başlık ────────────────────────────────────────────────────────
            DrawCentered(r, "ACCESSIBILITY", cx, 8, p.TextPrimary, 1);
            DrawCentered(r, "TAB: switch section   ENTER: save   ESC: cancel",
                         cx, 20, p.TextDim, 1);

            // ── Bölüm başlıkları ──────────────────────────────────────────────
            uint colColor  = _section == Section.ColorBlindness ? p.TextHighlight : p.TextSecondary;
            uint scaleColor = _section == Section.DisplayScale   ? p.TextHighlight : p.TextSecondary;
            r.DrawText("[COLOR MODE]",  8,        36, colColor,   1);
            r.DrawText("[PANEL SIZE]",  w / 2 + 8, 36, scaleColor, 1);

            // ── Renk körlüğü listesi ──────────────────────────────────────────
            int listY0 = 50;
            int lineH  = 13;
            int count  = ColorBlindnessTypeExtensions.Count;
            for (int i = 0; i < count; i++)
            {
                bool   sel   = i == _previewType;
                uint   color = sel ? p.TextHighlight : p.TextSecondary;
                string label = (sel && _section == Section.ColorBlindness ? "> " : "  ")
                             + ((ColorBlindnessType)i).DisplayName();
                r.DrawText(label, 8, listY0 + i * lineH, color, 1);
            }

            // ── Panel boyutu bölümü ───────────────────────────────────────────
            int scX = w / 2 + 8;
            int scY = 50;
            r.DrawText("Window scale:", scX, scY, p.TextSecondary, 1);

            for (int i = 0; i < DisplayScaleService.Scales.Length; i++)
            {
                int  sv  = DisplayScaleService.Scales[i];
                bool sel = sv == _previewScale;
                uint c   = sel ? p.TextHighlight : p.TextSecondary;
                string lbl = (sel && _section == Section.DisplayScale ? "> " : "  ")
                           + "x" + sv
                           + "  (" + (512 * sv) + "x" + (480 * sv) + ")";
                r.DrawText(lbl, scX, scY + 14 + i * 13, c, 1);
            }

            // ── Canlı renk önizlemesi ─────────────────────────────────────────
            int pvY = listY0 + count * lineH + 8;
            DrawSwatch(r, 8,   pvY,      "Head  ", p.SnakeHead,    p.TextPrimary);
            DrawSwatch(r, 8,   pvY + 12, "Body  ", p.SnakeBody,    p.TextPrimary);
            DrawSwatch(r, 120, pvY,      "Food  ", p.Food,         p.TextPrimary);
            DrawSwatch(r, 120, pvY + 12, "Hi    ", p.TextHighlight,p.TextPrimary);

            // Mini sahne
            DrawMiniScene(r, 8, pvY + 26, p);

            // Alt bilgi: aktif ölçek
            string info = "Active: x" + _scaleService.CurrentScale
                        + "  (" + _scaleService.WindowWidth + "x" + _scaleService.WindowHeight + ")";
            DrawCentered(r, info, cx, r.Height - 12, p.TextDim, 1);
        }

        // ── Yardımcılar ───────────────────────────────────────────────────────

        private void DrawSwatch(IRenderer r, int x, int y, string label, uint swatch, uint text)
        {
            r.FillRect(x, y, 10, 8, swatch);
            r.DrawRect(x, y, 10, 8, 0xFF444444);
            r.DrawText(label, x + 14, y, text, 1);
        }

        private void DrawMiniScene(IRenderer r, int x, int y, Accessibility.ColorProfile p)
        {
            const int cell = 5;
            const int cols = 20;
            const int rows = 8;
            r.DrawRect(x - 1, y - 1, cols * cell + 2, rows * cell + 2, p.BoardBorder);
            r.FillRect(x, y, cols * cell, rows * cell, p.Background);

            int[][] snake = {
                new[]{10,4}, new[]{9,4}, new[]{8,4}, new[]{7,4},
                new[]{7,5}, new[]{7,6}, new[]{8,6}, new[]{9,6},
            };
            for (int i = 0; i < snake.Length; i++)
            {
                uint c = i == 0 ? p.SnakeHead : p.SnakeBody;
                r.FillRect(x + snake[i][0]*cell+1, y + snake[i][1]*cell+1, cell-2, cell-2, c);
            }
            r.FillRect(x + 15*cell+1, y + 2*cell+1, cell-2, cell-2, p.Food);
        }

        private void DrawCentered(IRenderer r, string text, int cx, int y, uint color, int scale)
        {
            int w = _renderer.MeasureText(text, scale);
            r.DrawText(text, cx - w / 2, y, color, scale);
        }
    }
}
