namespace YMH219_FlappyBird
{
    /// <summary>Oyunun içinde bulunabileceği durumlar.</summary>
    public enum OyunDurumu
    {
        /// <summary>Yeni oyun hazır; ilk zıplamayla başlar.</summary>
        Hazir,

        Oynaniyor,

        Duraklatildi,

        /// <summary>Kuş bir engele veya zemine çarptı.</summary>
        Bitti
    }
}
