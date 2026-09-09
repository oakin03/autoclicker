using AutoClicker.Models;

namespace AutoClicker.Services;

public static class PlanValidator
{
    public static void Validate(ClickPlan plan)
    {
        if (plan.Points is null)
            throw new InvalidDataException(LocalizationService.T("validation.points.missing"));

        if (plan.Points.Count > AppLimits.MaxPoints)
            throw new InvalidDataException(LocalizationService.T("validation.points.max", AppLimits.MaxPoints));

        if (plan.RepeatCount < AppLimits.MinRepeatCount || plan.RepeatCount > AppLimits.MaxRepeatCount)
            throw new InvalidDataException(LocalizationService.T("validation.repeat", AppLimits.MinRepeatCount, AppLimits.MaxRepeatCount));

        for (var i = 0; i < plan.Points.Count; i++)
        {
            var p = plan.Points[i];
            if (p.X < 0 || p.X > AppLimits.MaxCoordinate || p.Y < 0 || p.Y > AppLimits.MaxCoordinate)
                throw new InvalidDataException(LocalizationService.T("validation.coordinate", i + 1));

            if (!Enum.IsDefined(p.DelayUnit))
                throw new InvalidDataException(LocalizationService.T("validation.unit", i + 1));

            var min = AppLimits.MinDelayFor(p.DelayUnit);
            var max = AppLimits.MaxDelayFor(p.DelayUnit);
            if (p.DelayValue < min || p.DelayValue > max)
                throw new InvalidDataException(LocalizationService.T("validation.delay", i + 1, min, max));
        }
    }
}
