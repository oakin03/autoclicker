using Avalonia.Input;

using AutoClicker.Services;
namespace AutoClicker.Services.Platform;

public static class PlatformInputFactory
{
    public static IPlatformInputService Create()
    {
        if (OperatingSystem.IsWindows()) return new WindowsInputService();
        if (OperatingSystem.IsLinux()) return new LinuxX11InputService();
        if (OperatingSystem.IsMacOS()) return new MacOsInputService();
        return new UnsupportedInputService();
    }

    private sealed class UnsupportedInputService : IPlatformInputService
    {
        public string PlatformName => LocalizationService.T("platform.unsupported");
        public bool IsReady => false;
        public string StatusMessage => LocalizationService.T("platform.unsupported.status");
        public void LeftClickAt(int x, int y) => throw new PlatformNotSupportedException(StatusMessage);
        public bool IsKeyPressed(Key key) => false;
        public bool SupportsKey(Key key) => false;
        public void Dispose() { }
    }
}
