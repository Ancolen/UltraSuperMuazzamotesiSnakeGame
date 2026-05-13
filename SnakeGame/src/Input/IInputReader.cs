namespace SnakeGame.Input
{
    /// <summary>
    /// Tuş durumlarını sorgulama arayüzü.
    /// Domain ve Screen katmanları bu arayüze bağlıdır; SDL'ye değil.
    /// </summary>
    internal interface IInputReader
    {
        /// <summary>Tuş şu an basılı mı?</summary>
        bool IsKeyDown(int sdlKeycode);

        /// <summary>
        /// Tuş bu Poll-penceresi içinde ilk kez basıldı mı?
        /// ConsumePressed() çağrılana kadar true kalmaya devam eder.
        /// </summary>
        bool IsKeyPressed(int sdlKeycode);

        /// <summary>SDL_QUIT event'i alındı mı?</summary>
        bool QuitRequested { get; }
    }
}
