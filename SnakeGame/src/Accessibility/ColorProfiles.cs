using System;

namespace SnakeGame.Accessibility
{
    /// <summary>
    /// Her renk körlüğü tipi için ColorProfile üretir.
    ///
    /// Bilimsel temel:
    ///   sRGB → linearize → Bradford/Hunt-Pointer-Estevez LMS dönüşümü →
    ///   renk körlüğü simülasyon matrisi → LMS → sRGB geri dönüşüm →
    ///   gamma sıkıştırma.
    ///
    /// Matris değerleri: Machado et al. (2009) "A Physiologically-based Model
    /// for Simulation of Color Vision Deficiency" (IEEE TVCG) çalışmasından.
    /// </summary>
    internal static class ColorProfiles
    {
        // ── Temel oyun renkleri (normal görüş için referans) ──────────────────
        private static readonly uint[] _baseColors = BuildBase();

        private static uint[] BuildBase() => new uint[]
        {
            0xFF0A0A0A, // 0  Background
            0xFF333333, // 1  BoardBorder
            0xFF2ECC40, // 2  SnakeHead  (parlak yeşil)
            0xFF1A7A28, // 3  SnakeBody  (koyu yeşil)
            0xFFFF4136, // 4  Food       (kırmızı)
            0xFFFFFFFF, // 5  TextPrimary
            0xFFAAAAAA, // 6  TextSecondary
            0xFFFFDC00, // 7  TextHighlight (sarı)
            0xFF555555, // 8  TextDim
            0xFF2ECC40, // 9  AccentGood
            0xFFFF4136, // 10 AccentDanger
        };

        // ── Tam matris dönüşümü yapıp ColorProfile döndür ────────────────────
        public static ColorProfile Get(ColorBlindnessType type)
        {
            uint[] transformed = new uint[_baseColors.Length];
            for (int i = 0; i < _baseColors.Length; i++)
                transformed[i] = SimulateColorBlindness(_baseColors[i], type);

            return new ColorProfile(
                background:    transformed[0],
                boardBorder:   transformed[1],
                snakeHead:     transformed[2],
                snakeBody:     transformed[3],
                food:          transformed[4],
                textPrimary:   transformed[5],
                textSecondary: transformed[6],
                textHighlight: transformed[7],
                textDim:       transformed[8],
                accentGood:    transformed[9],
                accentDanger:  transformed[10]);
        }

        // ── Ana simülasyon fonksiyonu ─────────────────────────────────────────
        private static uint SimulateColorBlindness(uint argb, ColorBlindnessType type)
        {
            if (type == ColorBlindnessType.Normal) return argb;

            byte a = (byte)((argb >> 24) & 0xFF);
            double r = ((argb >> 16) & 0xFF) / 255.0;
            double g = ((argb >>  8) & 0xFF) / 255.0;
            double b = ( argb        & 0xFF) / 255.0;

            // sRGB → linear
            r = SrgbToLinear(r);
            g = SrgbToLinear(g);
            b = SrgbToLinear(b);

            // linear RGB → LMS (Hunt-Pointer-Estevez D65)
            double l = 0.4002 * r + 0.7076 * g - 0.0808 * b;
            double m = -0.2263 * r + 1.1653 * g + 0.0457 * b;
            double s = 0.0000 * r + 0.0000 * g + 0.9182 * b;

            // Renk körlüğü simülasyon matrisi (LMS uzayında)
            ApplyDeficiencyMatrix(ref l, ref m, ref s, type);

            // LMS → linear RGB (ters dönüşüm)
            r =  0.3091 * l - 0.1890 * m + 0.0000 * s;
            g =  0.0613 * l + 0.9489 * m + 0.0000 * s;
            b =  0.0000 * l + 0.0000 * m + 1.0890 * s;

            // Achromatopsia: tam gri — luminans ağırlıklı ortalama
            if (type == ColorBlindnessType.Achromatopsia)
            {
                double gray = 0.2126 * r + 0.7152 * g + 0.0722 * b;
                r = g = b = gray;
            }
            else if (type == ColorBlindnessType.Achromatomaly)
            {
                double gray = 0.2126 * r + 0.7152 * g + 0.0722 * b;
                // %80 gri + %20 renk
                r = gray * 0.8 + r * 0.2;
                g = gray * 0.8 + g * 0.2;
                b = gray * 0.8 + b * 0.2;
            }

            // linear → sRGB gamma
            r = LinearToSrgb(Clamp01(r));
            g = LinearToSrgb(Clamp01(g));
            b = LinearToSrgb(Clamp01(b));

            return (uint)(
                ((uint)a              << 24) |
                ((uint)(r * 255 + 0.5) << 16) |
                ((uint)(g * 255 + 0.5) <<  8) |
                 (uint)(b * 255 + 0.5));
        }

        // ── Machado et al. (2009) LMS simülasyon matrisleri ──────────────────
        // Her satır [l_out, m_out, s_out] = M * [l_in, m_in, s_in]
        private static void ApplyDeficiencyMatrix(
            ref double l, ref double m, ref double s, ColorBlindnessType type)
        {
            double lOut, mOut, sOut;

            switch (type)
            {
                // Protanopia (şiddetli, L-koni yok)
                case ColorBlindnessType.Protanopia:
                    lOut = 0.0 * l + 2.02344 * m - 2.52581 * s;
                    mOut = 0.0 * l + 1.0     * m + 0.0     * s;
                    sOut = 0.0 * l + 0.0     * m + 1.0     * s;
                    l = lOut; m = mOut; s = sOut;
                    break;

                // Protanomaly (hafif, L-koni zayıf) — %70 normal + %30 protanopia
                case ColorBlindnessType.Protanomaly:
                    lOut = 0.817 * l + 0.183 * (0.0 * l + 2.02344 * m - 2.52581 * s);
                    mOut = 0.0   * l + 1.0   * m;
                    sOut = 0.0   * l + 0.0   * m + 1.0 * s;
                    // sadece karıştır
                    lOut = 0.817 * l + 0.183 * (2.02344 * m - 2.52581 * s);
                    l = lOut; m = mOut; s = sOut;
                    break;

                // Deuteranopia (şiddetli, M-koni yok)
                case ColorBlindnessType.Deuteranopia:
                    lOut = 1.0     * l + 0.0 * m + 0.0     * s;
                    mOut = 0.49421 * l + 0.0 * m + 1.24827 * s;
                    sOut = 0.0     * l + 0.0 * m + 1.0     * s;
                    l = lOut; m = mOut; s = sOut;
                    break;

                // Deuteranomaly (hafif) — %70 normal + %30 deuteranopia
                case ColorBlindnessType.Deuteranomaly:
                    mOut = 0.7 * m + 0.3 * (0.49421 * l + 1.24827 * s);
                    m = mOut;
                    break;

                // Tritanopia (şiddetli, S-koni yok)
                case ColorBlindnessType.Tritanopia:
                    lOut = 1.0     * l + 0.0     * m + 0.0 * s;
                    mOut = 0.0     * l + 1.0     * m + 0.0 * s;
                    sOut = -0.86244 * l + 0.86244 * m + 0.0 * s;
                    l = lOut; m = mOut; s = sOut;
                    break;

                // Tritanomaly (hafif) — %70 normal + %30 tritanopia
                case ColorBlindnessType.Tritanomaly:
                    sOut = 0.7 * s + 0.3 * (-0.86244 * l + 0.86244 * m);
                    s = sOut;
                    break;

                // Achromatopsia ve Achromatomaly: üst katmanda işleniyor
                default:
                    break;
            }
        }

        // ── Yardımcı fonksiyonlar ─────────────────────────────────────────────
        private static double SrgbToLinear(double c) =>
            c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);

        private static double LinearToSrgb(double c) =>
            c <= 0.0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1.0 / 2.4) - 0.055;

        private static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
    }
}
