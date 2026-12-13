using HarmonyLib;
using UnityEngine;
using Verse;

namespace FCP.MapVisuals;

internal enum WorldLabelStyle
{
    Outlined,
    Classic
}

public sealed class MapVisualsSettings : ModSettings
{
    internal WorldLabelStyle style = WorldLabelStyle.Classic;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref style, "worldLabelStyle", WorldLabelStyle.Classic);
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
        if (listing.RadioButton("Outlined", selected == WorldLabelStyle.Outlined))
            selected = WorldLabelStyle.Outlined;
        listing.Label("Dark lettering with a white outline.");
        listing.Gap();
        if (listing.RadioButton("Classic", selected == WorldLabelStyle.Classic))
            selected = WorldLabelStyle.Classic;
        
        listing.Label("Translucent white lettering.");
        listing.End();

        if (selected == Settings.style)
            return;

        Settings.style = selected;
        if (Find.World?.features is { } features)
            features.textsCreated = false;
    }
}
