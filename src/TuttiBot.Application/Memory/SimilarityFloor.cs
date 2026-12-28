using System.Globalization;
using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Memory;

/// <summary>What a memory must score to count as similar (ADR 0020).</summary>
public sealed class SimilarityFloor(ISettingStore settings)
{
    private const double Default = 0.10;

    public double Value => double.TryParse(
        settings.Get(SettingKeys.SimilarityFloor), NumberStyles.Float, CultureInfo.InvariantCulture, out var floor) ? floor : Default;
}
