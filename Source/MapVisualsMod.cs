using HarmonyLib;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace FCP.MapVisuals;

internal enum WorldLabelStyle
{
    Outlined,
    Classic,
    Disabled
}

internal enum OceanStyle
{
    Murky,
    Soft,
    Disabled
}

public sealed class MapVisualsSettings : ModSettings
{
    internal WorldLabelStyle style = WorldLabelStyle.Classic;
    internal OceanStyle oceanStyle = OceanStyle.Murky;
    internal bool atmosphericEffects = true;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref style, "worldLabelStyle", WorldLabelStyle.Classic);
        bool legacyMurky = true;
        if (Scribe.mode == LoadSaveMode.LoadingVars)
            Scribe_Values.Look(ref legacyMurky, "murkyOceans", true);
        Scribe_Values.Look(ref oceanStyle, "oceanStyle", legacyMurky ? OceanStyle.Murky : OceanStyle.Disabled);
        Scribe_Values.Look(ref atmosphericEffects, "atmosphericEffects", true);
    }
}

public sealed class MapVisualsMod : Mod
{
    internal static string RootDir { get; private set; }
    internal static MapVisualsSettings Settings { get; private set; }

    public MapVisualsMod(ModContentPack content) : base(content)
    {
        RootDir = content.RootDir;
        Settings = GetSettings<MapVisualsSettings>();
        new Harmony("Rick.FCP.MapVisuals").PatchAll(typeof(MapVisualsMod).Assembly);
    }

    public override string SettingsCategory() => "FCP Map Visuals";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);
        listing.Label("World map labels");
        listing.GapLine();

        WorldLabelStyle selected = Settings.style;
        if (listing.RadioButton("Outlined", selected == WorldLabelStyle.Outlined, tooltip: "Dark lettering with a white outline."))
            selected = WorldLabelStyle.Outlined;
        if (listing.RadioButton("Classic", selected == WorldLabelStyle.Classic, tooltip: "Translucent white lettering."))
            selected = WorldLabelStyle.Classic;
        if (listing.RadioButton("Disabled", selected == WorldLabelStyle.Disabled, tooltip: "Use vanilla world labels."))
            selected = WorldLabelStyle.Disabled;

        listing.Gap();
        listing.Label("Ocean style");
        listing.GapLine();
        OceanStyle ocean = Settings.oceanStyle;
        if (listing.RadioButton("Murky", ocean == OceanStyle.Murky, tooltip: "Dark green-grey water on the surface and in orbit."))
            ocean = OceanStyle.Murky;
        if (listing.RadioButton("Soft", ocean == OceanStyle.Soft, tooltip: "A subtle blue-green tint on the surface only."))
            ocean = OceanStyle.Soft;
        if (listing.RadioButton("Disabled", ocean == OceanStyle.Disabled, tooltip: "Use vanilla oceans."))
            ocean = OceanStyle.Disabled;

        listing.GapLine();
        bool previousAtmosphere = Settings.atmosphericEffects;
        listing.CheckboxLabeled("Atmospheric effects", ref Settings.atmosphericEffects,
            "Soften clouds and give the planet a subtle teal glow when zoomed out.");
        listing.End();

        if (previousAtmosphere != Settings.atmosphericEffects &&
            Find.World is { renderer: { } worldRenderer, grid.Surface: { } root })
        {
            worldRenderer.SetDirty<WorldDrawLayer_Clouds>(root);
            worldRenderer.SetDirty<WorldDrawLayer_Glow>(root);
        }

        if (ocean != Settings.oceanStyle)
        {
            Settings.oceanStyle = ocean;
            OceanTexture.Apply();
            if (Find.World is { renderer: { } renderer, grid.Surface: { } surface })
            {
                renderer.SetDirty<WorldDrawLayer_Terrain>(surface);
                renderer.SetDirty<WorldDrawLayer_UngeneratedPlanetParts>(surface);
            }
        }

        if (selected == Settings.style)
            return;

        Settings.style = selected;
        if (Find.World?.features is { } features)
            features.textsCreated = false;
    }
}
