using System.Collections.Generic;
using SnakeGame.Platform;

namespace SnakeGame.Input
{
    /// <summary>
    /// SDL event kuyruğunu tüketir ve tuş durumlarını takip eder.
    ///
    /// Tasarım prensibi:
    ///   - Poll()          → SDL event'lerini okur, _justPressed'e EKLER (temizlemez)
    ///   - ConsumePressed()→ tick bittikten sonra GameLoop tarafından çağrılır,
    ///                       _justPressed'i temizler.
    ///
    /// Bu sayede render frame hızından bağımsız olarak, iki tick arasında basılan
    /// her tuş bir sonraki tick'e güvenle iletilir.
    /// </summary>
    internal sealed class InputState : IInputReader
    {
        // Şu an fiziksel olarak basılı olan tuşlar
        private readonly HashSet<int> _held        = new HashSet<int>();
        // Son ConsumePressed() çağrısından bu yana ilk kez basılan tuşlar
        private readonly HashSet<int> _justPressed = new HashSet<int>();
        private bool _quit;

        public bool QuitRequested => _quit;

        /// <summary>
        /// SDL event kuyruğunu boşaltır.
        /// Her render frame başında çağrılır.
        /// _justPressed TEMIZLENMEZ — ConsumePressed() bunu yapar.
        /// </summary>
        public void Poll()
        {
            while (Sdl2Native.SDL_PollEvent(out SDL_Event e) != 0)
            {
                switch (e.type)
                {
                    case SDL_EventType.SDL_QUIT:
                        _quit = true;
                        break;

                    case SDL_EventType.SDL_KEYDOWN:
                        // Repeat event'leri filtrele: tuş zaten held ise "yeni basış" sayılmaz
                        if (!_held.Contains(e.key.keysym.sym))
                            _justPressed.Add(e.key.keysym.sym);
                        _held.Add(e.key.keysym.sym);
                        break;

                    case SDL_EventType.SDL_KEYUP:
                        _held.Remove(e.key.keysym.sym);
                        // Keyup anında justPressed'den de çıkar — çok kısa basışlarda
                        // keyup, tick'ten önce gelebilir; basışın kaydedilmesi yeterli
                        break;
                }
            }
        }

        /// <summary>
        /// Her fixed-tick sonrasında GameLoop tarafından çağrılır.
        /// "Bu tick'te işlendi" işaretini sıfırlar.
        /// </summary>
        public void ConsumePressed()
        {
            _justPressed.Clear();
        }

        /// <inheritdoc/>
        public bool IsKeyDown(int sdlKeycode) => _held.Contains(sdlKeycode);

        /// <inheritdoc/>
        /// Poll() ile ConsumePressed() arasında her tick'te true döner.
        /// Birden fazla Poll çağrısı olsa bile tuş kaçırılmaz.
        public bool IsKeyPressed(int sdlKeycode) => _justPressed.Contains(sdlKeycode);
    }
}
