namespace InstaDM.Core.Settings;

public enum AppearancePreference
{
    System = 0,
    Light = 1,
    Dark = 2,
}

/// <summary>
/// App-owned preferences only. Credentials and Instagram account content are
/// stored elsewhere and are never serialized into this settings document.
/// </summary>
public sealed class AppSettings
{
    public const string SageAccentHex = "#6B8C5F";

    public AppearancePreference Appearance { get; set; } = AppearancePreference.System;

    /// <summary>Enter fullscreen while the app is focused. Default off.</summary>
    public bool ImmersiveChrome { get; set; }

    public void Normalize()
    {
        if (!Enum.IsDefined(Appearance))
        {
            Appearance = AppearancePreference.System;
        }
    }

    public AppSettings Clone() => new()
    {
        Appearance = Appearance,
        ImmersiveChrome = ImmersiveChrome,
    };
}
