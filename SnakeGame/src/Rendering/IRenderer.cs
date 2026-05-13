namespace SnakeGame.Rendering
{
    /// <summary>
    /// Tüm çizim işlemleri bu arayüz üzerinden yapılır.
    /// Implementasyon SDL'ye bağlıdır; domain katmanı bu arayüzü bilmez.
    /// </summary>
    internal interface IRenderer
    {
        int Width  { get; }
        int Height { get; }

        void BeginFrame();
        void Clear(uint argb);
        void FillRect(int x, int y, int w, int h, uint argb);
        void DrawRect(int x, int y, int w, int h, uint argb);
        void DrawText(string text, int x, int y, uint argb, int scale = 1);
        void EndFrame();
    }
}
