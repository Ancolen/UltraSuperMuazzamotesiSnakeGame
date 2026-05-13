using System;
using SnakeGame.Accessibility;
// DisplayScaleService zaten SnakeGame.Accessibility namespace'inde
using SnakeGame.Domain;
using SnakeGame.Input;
using SnakeGame.Loop;
using SnakeGame.Platform;
using SnakeGame.Rendering;
using SnakeGame.Score;
using SnakeGame.Screens;

namespace SnakeGame
{
    internal static class Program
    {
        private const int WindowWidth  = 512;
        private const int WindowHeight = 480;
        private const int BoardColumns = 28;
        private const int BoardRows    = 25;

        private static int Main()
        {
            // ── SDL2 başlat ───────────────────────────────────────────────────
            if (Sdl2Native.SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO) != 0)
            {
                Console.Error.WriteLine($"SDL_Init hatası: {Sdl2Native.SDL_GetError()}");
                return 1;
            }

            IntPtr window = Sdl2Native.SDL_CreateWindow(
                "Snake",
                Sdl2Native.SDL_WINDOWPOS_CENTERED,
                Sdl2Native.SDL_WINDOWPOS_CENTERED,
                WindowWidth, WindowHeight,
                SDL_WindowFlags.SDL_WINDOW_SHOWN);

            if (window == IntPtr.Zero)
            {
                Console.Error.WriteLine($"SDL_CreateWindow hatası: {Sdl2Native.SDL_GetError()}");
                Sdl2Native.SDL_Quit();
                return 1;
            }

            IntPtr sdlRenderer = Sdl2Native.SDL_CreateRenderer(
                window, -1,
                SDL_RendererFlags.SDL_RENDERER_ACCELERATED |
                SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

            if (sdlRenderer == IntPtr.Zero)
            {
                Console.Error.WriteLine($"SDL_CreateRenderer hatası: {Sdl2Native.SDL_GetError()}");
                Sdl2Native.SDL_DestroyWindow(window);
                Sdl2Native.SDL_Quit();
                return 1;
            }

            // ── Composition Root ──────────────────────────────────────────────
            var pixelBuffer     = new PixelBuffer(sdlRenderer, WindowWidth, WindowHeight);
            var font            = new FontRenderer();
            var renderer        = new Renderer2D(pixelBuffer, font, sdlRenderer);
            var input           = new InputState();
            var board           = new Board(BoardColumns, BoardRows);
            var repo            = new FileHighscoreRepository("highscore.txt");
            var score           = new ScoreService(repo);
            var profileService  = new ColorProfileService(ColorBlindnessType.Normal);
            var scaleService    = new DisplayScaleService(window, sdlRenderer, WindowWidth, WindowHeight, initialScale: 2);
            var screens         = new ScreenManager();

            // ── İlk ekran ─────────────────────────────────────────────────────
            screens.Push(new MenuScreen(
                screens, score, board, renderer, profileService, profileService, scaleService));

            // ── Oyun döngüsü ──────────────────────────────────────────────────
            var loop = new GameLoop(screens, renderer, input, profileService);
            loop.Run();

            // ── Temizlik ──────────────────────────────────────────────────────
            renderer.Dispose();
            Sdl2Native.SDL_DestroyRenderer(sdlRenderer);
            Sdl2Native.SDL_DestroyWindow(window);
            Sdl2Native.SDL_Quit();

            return 0;
        }
    }
}
