namespace SnakeGame.Accessibility
{
    /// <summary>
    /// Aktif renk profilini sağlar.
    /// Tüm ekranlar bu servise bağımlıdır; renk sabitlerini doğrudan kullanmaz.
    /// </summary>
    internal interface IColorProfileProvider
    {
        ColorProfile Current { get; }
        ColorBlindnessType ActiveType { get; }
    }
}
