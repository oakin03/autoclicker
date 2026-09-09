using Avalonia.Input;

namespace AutoClicker.Services.Platform;

public interface IPlatformInputService : IDisposable
{
    string PlatformName { get; }
    bool IsReady { get; }
    string StatusMessage { get; }
    void LeftClickAt(int x, int y);
    bool IsKeyPressed(Key key);
    bool SupportsKey(Key key);
}
