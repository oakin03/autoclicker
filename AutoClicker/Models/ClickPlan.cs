namespace AutoClicker.Models;

public sealed class ClickPlan
{
    public int Version { get; set; } = 2;
    public List<ClickPoint> Points { get; set; } = new();
    public bool Unlimited { get; set; } = true;
    public int RepeatCount { get; set; } = 10;
}
