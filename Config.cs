using System.Diagnostics.CodeAnalysis;

namespace BetterColas;

[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public class Config
{
    public sbyte Scp207MovementBoost { get; set; }

    public float Scp207DamageMultiplier { get; set; }

    public sbyte Anti207Slowness { get; set; }

    public float Anti207HealMultiplier { get; set; }
}
