using System;
using System.Runtime.InteropServices;

namespace SnakeGame.Platform
{
    // ── Ek SDL2 fonksiyon bildirimleri (pencere yönetimi) ─────────────────────
    // ── SDL_Event union tag sabitleri ─────────────────────────────────────────
    internal static class SDL_EventType
    {
        public const uint SDL_QUIT           = 0x100;
        public const uint SDL_KEYDOWN        = 0x300;
        public const uint SDL_KEYUP          = 0x301;
    }

    // ── Sık kullanılan keycode sabitleri ──────────────────────────────────────
    internal static class SDL_Keycode
    {
        public const int SDLK_UNKNOWN  = 0;
        public const int SDLK_UP       = 1073741906;
        public const int SDLK_DOWN     = 1073741905;
        public const int SDLK_LEFT     = 1073741904;
        public const int SDLK_RIGHT    = 1073741903;
        public const int SDLK_RETURN    = 13;
        public const int SDLK_ESCAPE    = 27;
        public const int SDLK_SPACE     = 32;
        public const int SDLK_KP_ENTER  = 1073741912; // numpad Enter
        public const int SDLK_w        = 119;
        public const int SDLK_a        = 97;
        public const int SDLK_s        = 115;
        public const int SDLK_d        = 100;
        public const int SDLK_r        = 114;
        public const int SDLK_TAB      = 9;
    }

    internal static class SDL_InitFlags
    {
        public const uint SDL_INIT_VIDEO = 0x00000020;
    }

    internal static class SDL_WindowFlags
    {
        public const uint SDL_WINDOW_SHOWN = 0x00000004;
    }

    internal static class SDL_PixelFormatEnum
    {
        // ARGB8888
        public const uint SDL_PIXELFORMAT_ARGB8888 = 372645892;
    }

    internal static class SDL_TextureAccess
    {
        public const int SDL_TEXTUREACCESS_STREAMING = 1;
    }

    internal static class SDL_RendererFlags
    {
        public const uint SDL_RENDERER_ACCELERATED  = 0x00000002;
        public const uint SDL_RENDERER_PRESENTVSYNC = 0x00000004;
    }

    // ── SDL struct tanımları ──────────────────────────────────────────────────

    [StructLayout(LayoutKind.Sequential)]
    internal struct SDL_Keysym
    {
        public int   scancode;
        public int   sym;       // SDL_Keycode
        public ushort mod;
        public uint  unused;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct SDL_KeyboardEvent
    {
        public uint      type;
        public uint      timestamp;
        public uint      windowID;
        public byte      state;
        public byte      repeat;
        public byte      padding2;
        public byte      padding3;
        public SDL_Keysym keysym;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct SDL_QuitEvent
    {
        public uint type;
        public uint timestamp;
    }

    // SDL_Event: 56 baytlık union
    [StructLayout(LayoutKind.Explicit, Size = 56)]
    internal struct SDL_Event
    {
        [FieldOffset(0)] public uint              type;
        [FieldOffset(0)] public SDL_KeyboardEvent key;
        [FieldOffset(0)] public SDL_QuitEvent     quit;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct SDL_Rect
    {
        public int x, y, w, h;
    }

    // ── P/Invoke binding ──────────────────────────────────────────────────────
    internal static unsafe class Sdl2Native
    {
        private const string Lib = "SDL2";

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SDL_Init(uint flags);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_Quit();

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr SDL_CreateWindow(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string title,
            int x, int y, int w, int h, uint flags);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_DestroyWindow(IntPtr window);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr SDL_CreateRenderer(IntPtr window, int index, uint flags);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_DestroyRenderer(IntPtr renderer);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr SDL_CreateTexture(
            IntPtr renderer, uint format, int access, int w, int h);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_DestroyTexture(IntPtr texture);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SDL_LockTexture(
            IntPtr texture, IntPtr rect, out void* pixels, out int pitch);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_UnlockTexture(IntPtr texture);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SDL_RenderCopy(
            IntPtr renderer, IntPtr texture, IntPtr srcrect, IntPtr dstrect);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_RenderPresent(IntPtr renderer);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SDL_RenderClear(IntPtr renderer);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SDL_PollEvent(out SDL_Event sdlEvent);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern ulong SDL_GetTicks64();

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_Delay(uint ms);

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.LPUTF8Str)]
        public static extern string SDL_GetError();

        public static int SDL_WINDOWPOS_CENTERED => 0x2FFF0000;

        /// <summary>Pencere fiziksel boyutunu değiştirir.</summary>
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_SetWindowSize(IntPtr window, int w, int h);

        /// <summary>Mantıksal (iç) çözünürlüğü ayarlar; SDL otomatik ölçekler.</summary>
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SDL_RenderSetLogicalSize(IntPtr renderer, int w, int h);

        /// <summary>Pencereyi ekranın ortasına taşır.</summary>
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SDL_SetWindowPosition(IntPtr window, int x, int y);
    }
}
