using System;
using SnakeGame.Platform;

namespace SnakeGame.Rendering
{
    /// <summary>
    /// IRenderer'ın SDL2 PixelBuffer tabanlı implementasyonu.
    /// Tüm çizimler PixelBuffer üzerindeki uint* tamponuna yapılır;
    /// SDL'nin yüksek seviye çizim API'si hiç kullanılmaz.
    /// </summary>
    internal sealed class Renderer2D : IRenderer, IDisposable
    {
        private readonly PixelBuffer  _buffer;
        private readonly FontRenderer _font;
        private readonly IntPtr       _sdlRenderer;

        public int Width  => _buffer.Width;
        public int Height => _buffer.Height;

        public Renderer2D(PixelBuffer buffer, FontRenderer font, IntPtr sdlRenderer)
        {
            _buffer      = buffer;
            _font        = font;
            _sdlRenderer = sdlRenderer;
        }

        // ── Frame lifecycle ───────────────────────────────────────────────────

        public void BeginFrame()
        {
            _buffer.Lock();
        }

        public void EndFrame()
        {
            _buffer.UnlockAndPresent();
            Sdl2Native.SDL_RenderPresent(_sdlRenderer);
        }

        // ── Primitifler ───────────────────────────────────────────────────────

        public void Clear(uint argb)
        {
            _buffer.Clear(argb);
        }

        public void FillRect(int x, int y, int w, int h, uint argb)
        {
            _buffer.FillRect(x, y, w, h, argb);
        }

        public void DrawRect(int x, int y, int w, int h, uint argb)
        {
            _buffer.DrawRect(x, y, w, h, argb);
        }

        /// <summary>
        /// Bresenham çizgi algoritması — PixelBuffer.SetPixel kullanır.
        /// </summary>
        public void DrawLine(int x0, int y0, int x1, int y1, uint argb)
        {
            _buffer.Lock(); // zaten lock'lu olabilir; PixelBuffer bunu kontrol eder
            int dx =  Math.Abs(x1 - x0);
            int dy = -Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                _buffer.SetPixel(x0, y0, argb);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        /// <summary>
        /// Metni piksel piksel çizer. scale ile büyütme yapılabilir.
        /// Her karakter (GlyphWidth * scale) + 1 piksel boşluk kaplar.
        /// </summary>
        public void DrawText(string text, int x, int y, uint argb, int scale = 1)
        {
            if (string.IsNullOrEmpty(text)) return;
            int cursor = x;
            foreach (char c in text)
            {
                _font.DrawGlyph(_buffer, c, cursor, y, argb, scale);
                cursor += FontRenderer.GlyphWidth * scale + scale; // karakter arası boşluk
            }
        }

        /// <summary>Metnin piksel genişliğini hesaplar (konum hesaplamak için).</summary>
        public int MeasureText(string text, int scale = 1)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            return text.Length * (FontRenderer.GlyphWidth * scale + scale) - scale;
        }

        public void Dispose()
        {
            _buffer.Dispose();
        }
    }
}
