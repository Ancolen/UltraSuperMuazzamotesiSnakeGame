namespace SnakeGame.Accessibility
{
    /// <summary>
    /// Oyunun tüm görsel renklerini tek yapıda tutar.
    /// Her renk körlüğü tipi için ayrı bir ColorProfile örneği oluşturulur.
    /// </summary>
    internal readonly struct ColorProfile
    {
        // ── Arka plan / zemin ────────────────────────────────────────────────
        public readonly uint Background;
        public readonly uint BoardBorder;

        // ── Yılan ────────────────────────────────────────────────────────────
        public readonly uint SnakeHead;
        public readonly uint SnakeBody;

        // ── Yemek ────────────────────────────────────────────────────────────
        public readonly uint Food;

        // ── HUD / metin ──────────────────────────────────────────────────────
        public readonly uint TextPrimary;    // başlık, skor değerleri
        public readonly uint TextSecondary;  // açıklama metinleri
        public readonly uint TextHighlight;  // seçili menü öğesi, yeni rekor
        public readonly uint TextDim;        // soluk / yardımcı metin

        // ── UI vurgu ─────────────────────────────────────────────────────────
        public readonly uint AccentGood;     // olumlu (kazanma, yemek)
        public readonly uint AccentDanger;   // olumsuz (game over, duvar)

        public ColorProfile(
            uint background,
            uint boardBorder,
            uint snakeHead,
            uint snakeBody,
            uint food,
            uint textPrimary,
            uint textSecondary,
            uint textHighlight,
            uint textDim,
            uint accentGood,
            uint accentDanger)
        {
            Background    = background;
            BoardBorder   = boardBorder;
            SnakeHead     = snakeHead;
            SnakeBody     = snakeBody;
            Food          = food;
            TextPrimary   = textPrimary;
            TextSecondary = textSecondary;
            TextHighlight = textHighlight;
            TextDim       = textDim;
            AccentGood    = accentGood;
            AccentDanger  = accentDanger;
        }
    }
}
