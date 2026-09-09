using Avalonia.Input;
using AutoClicker.Services.Platform;

namespace AutoClicker.Services;

public sealed class GlobalHotkeyMonitor : IDisposable
{
    private readonly IPlatformInputService _input;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _loopTask;
    private int _hotkey = (int)Key.F6;
    private int _enabled = 1;
    private int _armed;

    public event EventHandler? ToggleRequested;

    public Key Hotkey => (Key)Volatile.Read(ref _hotkey);

    public GlobalHotkeyMonitor(IPlatformInputService input)
    {
        _input = input;
        _loopTask = Task.Run(PollLoopAsync);
    }

    public void SetHotkey(Key key)
    {
        Volatile.Write(ref _hotkey, (int)key);
        Volatile.Write(ref _armed, 0); // Yeni tuş bırakılmadan tetiklenmesin.
    }

    public void Suspend()
    {
        Volatile.Write(ref _enabled, 0);
        Volatile.Write(ref _armed, 0);
    }

    public void Resume()
    {
        Volatile.Write(ref _armed, 0);
        Volatile.Write(ref _enabled, 1);
    }

    private async Task PollLoopAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                if (Volatile.Read(ref _enabled) == 0 || !_input.IsReady)
                {
                    Volatile.Write(ref _armed, 0);
                }
                else
                {
                    var key = (Key)Volatile.Read(ref _hotkey);
                    var isDown = _input.IsKeyPressed(key);

                    if (Volatile.Read(ref _armed) == 0)
                    {
                        // Başlangıçta/değişiklikten sonra tuşun bir kez bırakılmasını bekle.
                        if (!isDown)
                            Volatile.Write(ref _armed, 1);
                    }
                    else if (isDown)
                    {
                        Volatile.Write(ref _armed, 0);
                        ToggleRequested?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            catch
            {
                // Hotkey izleme hatası click motorunu veya arayüzü çökertmemeli.
                Volatile.Write(ref _armed, 0);
            }

            try
            {
                await Task.Delay(30, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        try { _loopTask.Wait(250); } catch { }
        _cts.Dispose();
    }
}
