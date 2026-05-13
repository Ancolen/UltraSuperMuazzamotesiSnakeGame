using System;
using SnakeGame.Platform;

namespace SnakeGame.Accessibility
{
    /// <summary>
    /// Pencere ölçeğini yönetir.
    /// İç (mantıksal) çözünürlük her zaman sabit (512×480).
    /// Pencere boyutu = mantıksal × scale faktörü.
    /// SDL_RenderSetLogicalSize sayesinde tüm çizim kodu değişmez.
    /// </summary>
    internal sealed class DisplayScaleService
    {
        // Desteklenen ölçek adımları (×1 … ×4)
        public static readonly int[] Scales = { 1, 2, 3, 4 };

        private readonly IntPtr _window;
        private readonly IntPtr _sdlRenderer;
        private readonly int    _logicalW;
        private readonly int    _logicalH;

        private int _scaleIndex;

        public int CurrentScale  => Scales[_scaleIndex];
        public int WindowWidth   => _logicalW * CurrentScale;
        public int WindowHeight  => _logicalH * CurrentScale;

        public DisplayScaleService(
            IntPtr window,
            IntPtr sdlRenderer,
            int logicalW,
            int logicalH,
            int initialScale = 2)
        {
            _window      = window;
            _sdlRenderer = sdlRenderer;
            _logicalW    = logicalW;
            _logicalH    = logicalH;

            // İndex bul
            _scaleIndex = Array.IndexOf(Scales, initialScale);
            if (_scaleIndex < 0) _scaleIndex = 0;

            Apply();
        }

        public void SetScale(int scale)
        {
            int idx = Array.IndexOf(Scales, scale);
            if (idx < 0) return;
            _scaleIndex = idx;
            Apply();
        }

        public void ScaleUp()
        {
            if (_scaleIndex < Scales.Length - 1)
            { _scaleIndex++; Apply(); }
        }

        public void ScaleDown()
        {
            if (_scaleIndex > 0)
            { _scaleIndex--; Apply(); }
        }

        private void Apply()
        {
            // Mantıksal çözünürlüğü ayarla (iç çizim kodu değişmez)
            Sdl2Native.SDL_RenderSetLogicalSize(_sdlRenderer, _logicalW, _logicalH);

            // Pencereyi yeniden boyutlandır
            Sdl2Native.SDL_SetWindowSize(_window, WindowWidth, WindowHeight);

            // Pencereyi ekranın ortasına taşı
            Sdl2Native.SDL_SetWindowPosition(
                _window,
                Sdl2Native.SDL_WINDOWPOS_CENTERED,
                Sdl2Native.SDL_WINDOWPOS_CENTERED);
        }
    }
}
