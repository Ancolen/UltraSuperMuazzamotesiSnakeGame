using System;
using SnakeGame.Platform;

namespace SnakeGame.Platform
{
    /// <summary>
    /// SDL2 streaming texture üzerine doğrudan ARGB piksel yazan tampon.
    /// Her frame: Lock → unsafe uint* yazımı → Unlock → RenderCopy.
    /// </summary>
    internal sealed unsafe class PixelBuffer : IDisposable
    {
        private readonly IntPtr _renderer;
        private readonly IntPtr _texture;
        private readonly int    _width;
        private readonly int    _height;

        private uint* _pixels; // Lock sonrası geçerli
        private int   _pitch;  // bayt cinsinden satır genişliği
        private bool  _locked;
        private bool  _disposed;

        public int Width  => _width;
        public int Height => _height;

        public PixelBuffer(IntPtr sdlRenderer, int width, int height)
        {
            _renderer = sdlRenderer;
            _width    = width;
            _height   = height;

            _texture = Sdl2Native.SDL_CreateTexture(
                sdlRenderer,
                SDL_PixelFormatEnum.SDL_PIXELFORMAT_ARGB8888,
                SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING,
                width,
                height);

            if (_texture == IntPtr.Zero)
                throw new InvalidOperationException(
                    $"SDL_CreateTexture başarısız: {Sdl2Native.SDL_GetError()}");
        }

        /// <summary>Frame başında çağrılır; pointer'ı açar.</summary>
        public void Lock()
        {
            if (_locked) return;

            void* ptr;
            int   pitch;
            if (Sdl2Native.SDL_LockTexture(_texture, IntPtr.Zero, out ptr, out pitch) != 0)
                throw new InvalidOperationException(
                    $"SDL_LockTexture başarısız: {Sdl2Native.SDL_GetError()}");

            _pixels = (uint*)ptr;
            _pitch  = pitch;
            _locked = true;
        }

        /// <summary>Tüm tamponu tek renk ile doldurur. Lock'lu olmalı.</summary>
        public void Clear(uint argb)
        {
            AssertLocked();
            int total = _width * _height;
            for (int i = 0; i < total; i++)
                _pixels[i] = argb;
        }

        /// <summary>Tek piksel yazar (sınır dışını sessizce atar).</summary>
        public void SetPixel(int x, int y, uint argb)
        {
            if ((uint)x >= (uint)_width || (uint)y >= (uint)_height) return;
            int pitchInPixels = _pitch / 4;
            _pixels[y * pitchInPixels + x] = argb;
        }

        /// <summary>
        /// Dolu dikdörtgen. Clip uygular.
        /// </summary>
        public void FillRect(int x, int y, int w, int h, uint argb)
        {
            AssertLocked();
            int pitchInPixels = _pitch / 4;

            int x0 = Math.Max(x, 0);
            int y0 = Math.Max(y, 0);
            int x1 = Math.Min(x + w, _width);
            int y1 = Math.Min(y + h, _height);

            for (int row = y0; row < y1; row++)
            {
                uint* line = _pixels + row * pitchInPixels + x0;
                int   len  = x1 - x0;
                for (int col = 0; col < len; col++)
                    line[col] = argb;
            }
        }

        /// <summary>
        /// Sadece kenar çizgilerini çizer (1 piksel kalınlık).
        /// </summary>
        public void DrawRect(int x, int y, int w, int h, uint argb)
        {
            AssertLocked();
            // Üst ve alt kenar
            FillRect(x, y,         w, 1, argb);
            FillRect(x, y + h - 1, w, 1, argb);
            // Sol ve sağ kenar
            FillRect(x,         y, 1, h, argb);
            FillRect(x + w - 1, y, 1, h, argb);
        }

        /// <summary>Frame sonunda çağrılır; texture'ı serbest bırakır ve renderer'a kopyalar.</summary>
        public void UnlockAndPresent()
        {
            if (!_locked) return;
            Sdl2Native.SDL_UnlockTexture(_texture);
            _locked = false;
            _pixels = null;
            Sdl2Native.SDL_RenderCopy(_renderer, _texture, IntPtr.Zero, IntPtr.Zero);
        }

        private void AssertLocked()
        {
            if (!_locked)
                throw new InvalidOperationException("PixelBuffer kilitli değil. Önce Lock() çağırın.");
        }

        public void Dispose()
        {
            if (_disposed) return;
            if (_locked)
            {
                Sdl2Native.SDL_UnlockTexture(_texture);
                _locked = false;
            }
            Sdl2Native.SDL_DestroyTexture(_texture);
            _disposed = true;
        }
    }
}
