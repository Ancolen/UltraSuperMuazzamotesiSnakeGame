using SnakeGame.Accessibility;
using SnakeGame.Input;
using SnakeGame.Platform;
using SnakeGame.Rendering;
using SnakeGame.Screens;

namespace SnakeGame.Loop
{
    /// <summary>
    /// Fixed-timestep oyun döngüsü.
    /// SDL_GetTicks64 ile zaman ölçülür; her tick ScreenManager'a iletilir.
    /// Render ise her frame yapılır (vsync ile sınırlı).
    /// </summary>
    internal sealed class GameLoop
    {
        private readonly ScreenManager         _screens;
        private readonly Renderer2D            _renderer;
        private readonly InputState            _input;
        private readonly IColorProfileProvider _colors;

        /// <summary>Snake'in hareket edeceği sabit tick süresi (ms).</summary>
        public double TickMs { get; set; } = 120.0;

        public GameLoop(
            ScreenManager screens,
            Renderer2D renderer,
            InputState input,
            IColorProfileProvider colors)
        {
            _screens  = screens;
            _renderer = renderer;
            _input    = input;
            _colors   = colors;
        }

        public void Run()
        {
            ulong  prev        = Sdl2Native.SDL_GetTicks64();
            double accumulated = 0.0;

            while (!_input.QuitRequested && !_screens.IsEmpty)
            {
                // ── Input: SDL event kuyruğunu her frame başında tüket ────────
                _input.Poll();

                // ── Zaman hesabı ──────────────────────────────────────────────
                ulong  now     = Sdl2Native.SDL_GetTicks64();
                double elapsed = (double)(now - prev);
                prev           = now;

                if (elapsed > 250.0) elapsed = 250.0;
                accumulated += elapsed;

                // ── Fixed-step update ─────────────────────────────────────────
                bool ticked = false;
                while (accumulated >= TickMs)
                {
                    _screens.Current?.Update(TickMs, _input);
                    accumulated -= TickMs;
                    ticked = true;
                }
                if (ticked) _input.ConsumePressed();

                // ── Render ────────────────────────────────────────────────────
                _renderer.BeginFrame();
                _renderer.Clear(_colors.Current.Background);
                _screens.Current?.Render(_renderer);
                _renderer.EndFrame();
            }
        }
    }
}
