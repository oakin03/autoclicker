using System.Runtime.InteropServices;
using Avalonia.Input;

using AutoClicker.Services;
namespace AutoClicker.Services.Platform;

public sealed class LinuxX11InputService : IPlatformInputService
{
    private readonly object _sync = new();
    private IntPtr _display;
    private IntPtr _root;
    private readonly string? _initializationError;

    public LinuxX11InputService()
    {
        try
        {
            var session = Environment.GetEnvironmentVariable("XDG_SESSION_TYPE");
            if (string.Equals(session, "wayland", StringComparison.OrdinalIgnoreCase))
            {
                _initializationError = LocalizationService.T("platform.linux.wayland");
                return;
            }

            _display = XOpenDisplay(IntPtr.Zero);
            if (_display == IntPtr.Zero)
            {
                _initializationError = LocalizationService.T("platform.linux.display");
                return;
            }

            var screen = XDefaultScreen(_display);
            _root = XRootWindow(_display, screen);
        }
        catch (DllNotFoundException)
        {
            _initializationError = LocalizationService.T("platform.linux.libs");
        }
        catch (Exception ex)
        {
            _initializationError = ex.Message;
        }
    }

    public string PlatformName => "Linux Mint / X11";
    public bool IsReady => _display != IntPtr.Zero && _initializationError is null;
    public string StatusMessage => _initializationError ?? LocalizationService.T("platform.ready");

    public void LeftClickAt(int x, int y)
    {
        EnsureReady();
        lock (_sync)
        {
            if (XWarpPointer(_display, IntPtr.Zero, _root, 0, 0, 0, 0, x, y) == 0)
                throw new InvalidOperationException(LocalizationService.T("platform.linux.move"));

            if (XTestFakeButtonEvent(_display, 1, true, 0) == 0 ||
                XTestFakeButtonEvent(_display, 1, false, 0) == 0)
                throw new InvalidOperationException(LocalizationService.T("platform.linux.click"));

            XFlush(_display);
        }
    }

    public bool IsKeyPressed(Key key)
    {
        if (!IsReady || !TryGetKeyCode(key, out var keyCode) || keyCode == 0) return false;
        lock (_sync)
        {
            var keys = new byte[32];
            XQueryKeymap(_display, keys);
            var index = keyCode / 8;
            var mask = 1 << (keyCode % 8);
            return index < keys.Length && (keys[index] & mask) != 0;
        }
    }

    public bool SupportsKey(Key key) => IsReady && TryGetKeyCode(key, out var code) && code != 0;

    private bool TryGetKeyCode(Key key, out byte keyCode)
    {
        keyCode = 0;
        var name = GetKeySymName(key);
        if (name is null || _display == IntPtr.Zero) return false;
        var sym = XStringToKeysym(name);
        if (sym == UIntPtr.Zero) return false;
        keyCode = XKeysymToKeycode(_display, sym);
        return keyCode != 0;
    }

    private static string? GetKeySymName(Key key)
    {
        var value = (int)key;
        if (value >= (int)Key.A && value <= (int)Key.Z)
            return ((char)('a' + value - (int)Key.A)).ToString();
        if (value >= (int)Key.D0 && value <= (int)Key.D9)
            return ((char)('0' + value - (int)Key.D0)).ToString();
        if (value >= (int)Key.F1 && value <= (int)Key.F24)
            return $"F{value - (int)Key.F1 + 1}";

        return key switch
        {
            Key.Back => "BackSpace",
            Key.Tab => "Tab",
            Key.Enter => "Return",
            Key.Pause => "Pause",
            Key.CapsLock => "Caps_Lock",
            Key.Escape => "Escape",
            Key.Space => "space",
            Key.PageUp => "Page_Up",
            Key.PageDown => "Page_Down",
            Key.End => "End",
            Key.Home => "Home",
            Key.Left => "Left",
            Key.Up => "Up",
            Key.Right => "Right",
            Key.Down => "Down",
            Key.Insert => "Insert",
            Key.Delete => "Delete",
            Key.NumLock => "Num_Lock",
            Key.Scroll => "Scroll_Lock",
            Key.Multiply => "KP_Multiply",
            Key.Add => "KP_Add",
            Key.Subtract => "KP_Subtract",
            Key.Decimal => "KP_Decimal",
            Key.Divide => "KP_Divide",
            _ when value >= (int)Key.NumPad0 && value <= (int)Key.NumPad9 => $"KP_{value - (int)Key.NumPad0}",
            _ => null
        };
    }

    public void Dispose()
    {
        lock (_sync)
        {
            if (_display != IntPtr.Zero)
            {
                XCloseDisplay(_display);
                _display = IntPtr.Zero;
            }
        }
    }

    private void EnsureReady()
    {
        if (!IsReady)
            throw new InvalidOperationException(StatusMessage);
    }

    [DllImport("libX11.so.6")]
    private static extern IntPtr XOpenDisplay(IntPtr displayName);

    [DllImport("libX11.so.6")]
    private static extern int XCloseDisplay(IntPtr display);

    [DllImport("libX11.so.6")]
    private static extern int XDefaultScreen(IntPtr display);

    [DllImport("libX11.so.6")]
    private static extern IntPtr XRootWindow(IntPtr display, int screenNumber);

    [DllImport("libX11.so.6")]
    private static extern int XWarpPointer(IntPtr display, IntPtr srcWindow, IntPtr destWindow,
        int srcX, int srcY, uint srcWidth, uint srcHeight, int destX, int destY);

    [DllImport("libX11.so.6")]
    private static extern int XFlush(IntPtr display);

    [DllImport("libX11.so.6")]
    private static extern UIntPtr XStringToKeysym([MarshalAs(UnmanagedType.LPStr)] string name);

    [DllImport("libX11.so.6")]
    private static extern byte XKeysymToKeycode(IntPtr display, UIntPtr keysym);

    [DllImport("libX11.so.6")]
    private static extern int XQueryKeymap(IntPtr display, [Out] byte[] keysReturn);

    [DllImport("libXtst.so.6")]
    private static extern int XTestFakeButtonEvent(IntPtr display, uint button, [MarshalAs(UnmanagedType.Bool)] bool isPress, ulong delay);
}
