using System.ComponentModel;
using System.Runtime.CompilerServices;
using AutoClicker.Services;

namespace AutoClicker.Models;

public enum DelayUnit
{
    Millisecond,
    Second,
    Minute
}

public sealed class ClickPoint : INotifyPropertyChanged
{
    private int _number;
    private int _x;
    private int _y;
    private decimal _delayValue = 500m;
    private DelayUnit _delayUnit = DelayUnit.Millisecond;

    public int Number
    {
        get => _number;
        set => SetField(ref _number, value);
    }

    public int X
    {
        get => _x;
        set => SetField(ref _x, value);
    }

    public int Y
    {
        get => _y;
        set => SetField(ref _y, value);
    }

    public decimal DelayValue
    {
        get => _delayValue;
        set => SetField(ref _delayValue, value);
    }

    public DelayUnit DelayUnit
    {
        get => _delayUnit;
        set
        {
            if (SetField(ref _delayUnit, value))
                OnPropertyChanged(nameof(UnitText));
        }
    }

    public string UnitText => LocalizationService.UnitText(DelayUnit);

    public TimeSpan Delay => DelayUnit switch
    {
        DelayUnit.Second => TimeSpan.FromSeconds((double)DelayValue),
        DelayUnit.Minute => TimeSpan.FromMinutes((double)DelayValue),
        _ => TimeSpan.FromMilliseconds((double)DelayValue)
    };

    public void RefreshLocalization() => OnPropertyChanged(nameof(UnitText));

    public ClickPoint Clone() => new()
    {
        Number = Number,
        X = X,
        Y = Y,
        DelayValue = DelayValue,
        DelayUnit = DelayUnit
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
