namespace SnakeGame.Accessibility
{
    /// <summary>
    /// Desteklenen renk körlüğü tipleri.
    /// Kırmızı-yeşil (Protan/Deutan), mavi-sarı (Tritan) ve tam renksiz (Achromat).
    /// </summary>
    internal enum ColorBlindnessType
    {
        /// <summary>Normal renk görüşü.</summary>
        Normal           = 0,

        // ── Kırmızı eksikliği (L-koni) ───────────────────────────────────────
        /// <summary>Protanopia: kırmızı koniler yok. Kırmızı → siyaha yakın.</summary>
        Protanopia       = 1,
        /// <summary>Protanomaly: kırmızı koniler zayıf. Hafif kırmızı-yeşil karışıklığı.</summary>
        Protanomaly      = 2,

        // ── Yeşil eksikliği (M-koni) ─────────────────────────────────────────
        /// <summary>Deuteranopia: yeşil koniler yok. En yaygın tip.</summary>
        Deuteranopia     = 3,
        /// <summary>Deuteranomaly: yeşil koniler zayıf. En yaygın hafif tip.</summary>
        Deuteranomaly    = 4,

        // ── Mavi eksikliği (S-koni) ──────────────────────────────────────────
        /// <summary>Tritanopia: mavi koniler yok. Mavi-sarı karışıklığı.</summary>
        Tritanopia       = 5,
        /// <summary>Tritanomaly: mavi koniler zayıf. Nadir.</summary>
        Tritanomaly      = 6,

        // ── Tam renksizlik ───────────────────────────────────────────────────
        /// <summary>Achromatopsia: hiç renk görüşü yok, yalnızca gri tonları.</summary>
        Achromatopsia    = 7,

        /// <summary>Achromatomaly: çok az renk görüşü, çoğunlukla gri.</summary>
        Achromatomaly    = 8,
    }

    internal static class ColorBlindnessTypeExtensions
    {
        private static readonly string[] _names =
        {
            "Normal",
            "Protanopia      (no red)",
            "Protanomaly     (weak red)",
            "Deuteranopia    (no green)",
            "Deuteranomaly   (weak green)",
            "Tritanopia      (no blue)",
            "Tritanomaly     (weak blue)",
            "Achromatopsia   (no color)",
            "Achromatomaly   (very weak color)",
        };

        public static string DisplayName(this ColorBlindnessType t) =>
            (int)t < _names.Length ? _names[(int)t] : t.ToString();

        public static int Count => _names.Length;
    }
}
