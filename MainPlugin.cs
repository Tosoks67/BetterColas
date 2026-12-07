using CustomPlayerEffects;
using HarmonyLib;
using JetBrains.Annotations;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;
using PlayerStatsSystem;

namespace BetterColas;

[UsedImplicitly]
public class MainPlugin : Plugin<Config>
{
    private Harmony? _harmony;

    [UsedImplicitly] public static MainPlugin Instance { get; private set; } = null!;

    // this is here only so that other plugins (e.g. Wylom)
    // may toggle the patches
    [UsedImplicitly] public bool PatchesEnabled { get; set; } = true;

    public override string Name => nameof(BetterColas);
    public override string Description => "extra (anti) SCP-207 configuration";
    public override string Author => "Tosoks67";
    public override Version Version => new(1, 0, 0);
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    // highest as to prevent plugins bundling this plugin from enabling before this
    public override LoadPriority Priority => LoadPriority.Highest;

    public override void Enable()
    {
        Instance = this;

        _harmony = new Harmony("Tosoks67.BetterColas");
        _harmony.PatchAll();

        PlayerEvents.Hurting += OnHurting;
        PlayerEvents.UpdatedEffect += OnUpdatedEffect;
    }

    public override void Disable()
    {
        Instance = null!;

        _harmony?.UnpatchAll(_harmony.Id);
        _harmony = null;

        PlayerEvents.Hurting -= OnHurting;
        PlayerEvents.UpdatedEffect -= OnUpdatedEffect;
    }

    private void OnUpdatedEffect(PlayerEffectUpdatedEventArgs ev)
    {
        if (!PatchesEnabled)
            return;

        var intensity = ev.Intensity;

        switch (ev.Effect)
        {
            case Scp207:
            {
                if (intensity is 0)
                {
                    ev.Player.DisableEffect<MovementBoost>();
                    ev.Player.DisableEffect<Slowness>();
                    return;
                }

                if (Config.Scp207MovementBoost >= 0)
                    ev.Player.EnableEffect<MovementBoost>(
                        (byte)Math.Min(intensity * Config.Scp207MovementBoost, byte.MaxValue)
                    );
                else
                    ev.Player.EnableEffect<Slowness>(
                        (byte)Math.Min(intensity * -Config.Scp207MovementBoost, byte.MaxValue)
                    );
                return;
            }
            case AntiScp207:
            {
                if (intensity is 0)
                {
                    ev.Player.DisableEffect<Slowness>();
                    ev.Player.DisableEffect<MovementBoost>();
                    return;
                }

                if (Config.Anti207Slowness >= 0)
                    ev.Player.EnableEffect<Slowness>(
                        (byte)Math.Min(intensity * Config.Anti207Slowness, byte.MaxValue)
                    );
                else
                    ev.Player.EnableEffect<MovementBoost>(
                        (byte)Math.Min(intensity * -Config.Anti207Slowness, byte.MaxValue)
                    );
                return;
            }
        }
    }

    private void OnHurting(PlayerHurtingEventArgs ev)
    {
        if (!PatchesEnabled
            || ev.DamageHandler is not UniversalDamageHandler universal
            || universal.TranslationId != DeathTranslations.Scp207.Id)
            return;

        var multiplier = Config.Scp207DamageMultiplier;

        universal.Damage *= multiplier;
    }
}
