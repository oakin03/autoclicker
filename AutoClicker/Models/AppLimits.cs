namespace AutoClicker.Models;

public static class AppLimits
{
    public const int MaxPoints = 500;
    public const long MaxPlanFileBytes = 5 * 1024 * 1024;
    public const int MaxCoordinate = 100_000;
    public const int MinRepeatCount = 0;
    public const int MaxRepeatCount = 100_000;

    // Kullanıcı tarafından istenen minimum interval değerleri.
    public const decimal MinDelayMilliseconds = 100m;
    public const decimal MinDelaySeconds = 1m;
    public const decimal MinDelayMinutes = 1m;

    // Bir noktada en fazla 24 saat bekleme. Birim değişse de toplam limit aynı kalır.
    public const decimal MaxDelayMilliseconds = 86_400_000m;
    public const decimal MaxDelaySeconds = 86_400m;
    public const decimal MaxDelayMinutes = 1_440m;

    // Validasyon dışından veri gelirse motor yine de 100 ms altına düşmez.
    public const int SafetyMinimumDelayMilliseconds = 100;

    public static decimal MinDelayFor(DelayUnit unit) => unit switch
    {
        DelayUnit.Second => MinDelaySeconds,
        DelayUnit.Minute => MinDelayMinutes,
        _ => MinDelayMilliseconds
    };

    public static decimal MaxDelayFor(DelayUnit unit) => unit switch
    {
        DelayUnit.Second => MaxDelaySeconds,
        DelayUnit.Minute => MaxDelayMinutes,
        _ => MaxDelayMilliseconds
    };
}
