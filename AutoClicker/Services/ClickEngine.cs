using AutoClicker.Models;
using AutoClicker.Services.Platform;

namespace AutoClicker.Services;

public sealed class ClickEngine : IDisposable
{
    private readonly IPlatformInputService _input;
    private CancellationTokenSource? _cts;
    private int _running;

    public bool IsRunning => Volatile.Read(ref _running) == 1;

    public ClickEngine(IPlatformInputService input) => _input = input;

    public async Task RunAsync(IReadOnlyList<ClickPoint> points, bool unlimited, int repeatCount)
    {
        if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
            return;

        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            var iteration = 0;
            while (!token.IsCancellationRequested && (unlimited || iteration < repeatCount))
            {
                foreach (var point in points)
                {
                    token.ThrowIfCancellationRequested();
                    _input.LeftClickAt(point.X, point.Y);
                    await WaitAfterClickAsync(point.Delay, token);
                }
                iteration++;
            }
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            Interlocked.Exchange(ref _running, 0);
        }
    }

    public void Stop() => _cts?.Cancel();

    private static Task WaitAfterClickAsync(TimeSpan requestedDelay, CancellationToken token)
    {
        // Eski sürüm 330 saniyeyi 20 ms'lik 16.500 Thread.Sleep çağrısına bölüyordu.
        // Her çağrının scheduler sapması biriktiği için dakikalarca gecikme oluşabiliyordu.
        // Burada tek iptal edilebilir bekleme kullanılıyor; sapma artık birikmiyor.
        var minimum = TimeSpan.FromMilliseconds(AppLimits.SafetyMinimumDelayMilliseconds);
        var effectiveDelay = requestedDelay < minimum ? minimum : requestedDelay;
        return Task.Delay(effectiveDelay, token);
    }

    public void Dispose() => Stop();
}
