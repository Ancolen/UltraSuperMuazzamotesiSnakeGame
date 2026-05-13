namespace SnakeGame.Accessibility
{
    /// <summary>
    /// Aktif renk körlüğü profilini yönetir.
    /// Tip değiştirildiğinde profil yeniden hesaplanır ve önbelleğe alınır.
    /// </summary>
    internal sealed class ColorProfileService : IColorProfileProvider
    {
        // Tüm tipler için önceden hesaplanmış profil önbelleği
        private readonly ColorProfile[] _cache;

        private ColorBlindnessType _activeType;

        public ColorBlindnessType ActiveType => _activeType;
        public ColorProfile       Current    => _cache[(int)_activeType];

        public ColorProfileService(ColorBlindnessType initialType = ColorBlindnessType.Normal)
        {
            int count = ColorBlindnessTypeExtensions.Count;
            _cache = new ColorProfile[count];

            // Tüm profilleri başlangıçta hesapla (9 tip × hızlı matris işlemi)
            for (int i = 0; i < count; i++)
                _cache[i] = ColorProfiles.Get((ColorBlindnessType)i);

            _activeType = initialType;
        }

        /// <summary>Aktif profili değiştirir.</summary>
        public void SetType(ColorBlindnessType type) => _activeType = type;

        /// <summary>Sonraki tipe geçer (dairesel).</summary>
        public void CycleNext()
        {
            int next = ((int)_activeType + 1) % ColorBlindnessTypeExtensions.Count;
            _activeType = (ColorBlindnessType)next;
        }

        /// <summary>Önceki tipe geçer (dairesel).</summary>
        public void CyclePrev()
        {
            int prev = ((int)_activeType - 1 + ColorBlindnessTypeExtensions.Count)
                       % ColorBlindnessTypeExtensions.Count;
            _activeType = (ColorBlindnessType)prev;
        }
    }
}
