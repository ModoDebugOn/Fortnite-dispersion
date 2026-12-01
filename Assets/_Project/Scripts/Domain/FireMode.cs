namespace Spread.Domain
{
    /// <summary>The four things we compare (keys F1 to F4).</summary>
    public enum FireMode
    {
        NoSpread,
        Bloom,
        Recoil,
        BloomAndRecoil
    }

    public static class FireModes
    {
        public static bool HasBloom(this FireMode mode) =>
            mode == FireMode.Bloom || mode == FireMode.BloomAndRecoil;

        public static bool HasRecoil(this FireMode mode) =>
            mode == FireMode.Recoil || mode == FireMode.BloomAndRecoil;
    }
}
