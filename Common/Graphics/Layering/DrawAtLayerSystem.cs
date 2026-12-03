using Daybreak.Common.Rendering;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Layering;

public class DrawAtLayerSystem : ModSystem
{
    public static event Action OnPrepareDraw;
    public static event Action<DrawLayer> OnDrawLayer;
    public static event Action<DrawLayer> OnDrawLayerLate;

    public static event Action OnBeforeTiles;
    public static event Action OnBeforeTiles_Walls;
    public static event Action OnBeforeTiles_NonSolid;
    public static event Action OnBeforeTiles_Solid;
    public static event Action OnBeforeNPCs;
    public static event Action OnAfterNPCs;
    public static event Action OnBeforeProjectiles;
    public static event Action OnAfterProjectiles;
    public static event Action OnAfterPlayers;
    public static event Action OnAfterDusts;
    public static event Action OnAfterEverything;

    public override void OnModLoad()
    {
        On_Main.CheckMonoliths += CheckMonoliths;
        On_Main.DrawBackgroundBlackFill += GeneralDrawLayer_DrawToLayer_BeforeAllTiles;
        On_Main.DoDraw_WallsAndBlacks += GeneralDrawLayer_DrawToLayer_BeforeTiles_Walls;
        On_Main.DoDraw_Tiles_NonSolid += GeneralDrawLayer_DrawToLayer_BeforeTiles_NonSolid;
        On_Main.DoDraw_Tiles_Solid += GeneralDrawLayer_DrawToLayer_BeforeTiles_Solid;
        On_Main.DoDraw_DrawNPCsOverTiles += GeneralDrawLayer_DrawToLayer_NPCs;
        On_Main.DrawProjectiles += GeneralDrawLayer_DrawToLayer_Projectiles;
        On_Main.DrawPlayers_AfterProjectiles += GeneralDrawLayer_DrawToLayer_AfterPlayers;
        On_Main.DrawDust += GeneralDrawLayer_DrawToLayer_AfterDusts;
        On_Main.DrawInfernoRings += GeneralDrawLayer_DrawToLayer_AfterEverything;
    }

    public override void Unload()
    {
        OnPrepareDraw = null;
        OnDrawLayer = null;
        OnDrawLayerLate = null;

        OnBeforeTiles = null;
        OnBeforeTiles_Walls = null;
        OnBeforeTiles_NonSolid = null;
        OnBeforeTiles_Solid = null;
        OnBeforeNPCs = null;
        OnAfterNPCs = null;
        OnBeforeProjectiles = null;
        OnAfterProjectiles = null;
        OnAfterPlayers = null;
        OnAfterDusts = null;
        OnAfterEverything = null;
    }

    private static void GeneralDrawLayer_DrawForLayer(DrawLayer drawLayer)
    {
        OnDrawLayer?.Invoke(drawLayer);
        OnDrawLayerLate?.Invoke(drawLayer);

        var callback = drawLayer switch
        {
            DrawLayer.BeforeTiles => OnBeforeTiles,
            DrawLayer.BeforeTiles_Walls => OnBeforeTiles_Walls,
            DrawLayer.BeforeTiles_NonSolid => OnBeforeTiles_NonSolid,
            DrawLayer.BeforeTiles_Solid => OnBeforeTiles_Solid,
            DrawLayer.BeforeNPCs => OnBeforeNPCs,
            DrawLayer.AfterNPCs => OnAfterNPCs,
            DrawLayer.BeforeProjectiles => OnBeforeProjectiles,
            DrawLayer.AfterProjectiles => OnAfterProjectiles,
            DrawLayer.AfterPlayers => OnAfterPlayers,
            DrawLayer.AfterDusts => OnAfterDusts,
            DrawLayer.AfterEverything => OnAfterEverything,
            _ => null
        };
        callback?.Invoke();
    }

    private static void CheckMonoliths(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        OnPrepareDraw?.Invoke();
    }

    private static void GeneralDrawLayer_DrawToLayer_BeforeAllTiles(On_Main.orig_DrawBackgroundBlackFill orig, Main self)
    {
        if (Main.gameMenu)
        {
            orig(self);
            return;
        }
        Main.spriteBatch.End(out var ss);
        GeneralDrawLayer_DrawForLayer(DrawLayer.BeforeTiles);
        Main.spriteBatch.Begin(ss);
        orig(self);
    }

    private static void GeneralDrawLayer_DrawToLayer_BeforeTiles_Walls(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
    {
        GeneralDrawLayer_DrawForLayer(DrawLayer.BeforeTiles_Walls);
        orig(self);
    }

    private static void GeneralDrawLayer_DrawToLayer_BeforeTiles_NonSolid(On_Main.orig_DoDraw_Tiles_NonSolid orig, Main self)
    {
        GeneralDrawLayer_DrawForLayer(DrawLayer.BeforeTiles_NonSolid);
        orig(self);
    }

    private static void GeneralDrawLayer_DrawToLayer_BeforeTiles_Solid(On_Main.orig_DoDraw_Tiles_Solid orig, Main self)
    {
        GeneralDrawLayer_DrawForLayer(DrawLayer.BeforeTiles_Solid);
        orig(self);
    }

    private static void GeneralDrawLayer_DrawToLayer_NPCs(On_Main.orig_DoDraw_DrawNPCsOverTiles orig, Main self)
    {
        GeneralDrawLayer_DrawForLayer(DrawLayer.BeforeNPCs);
        orig(self);
        GeneralDrawLayer_DrawForLayer(DrawLayer.AfterNPCs);
    }

    private static void GeneralDrawLayer_DrawToLayer_Projectiles(On_Main.orig_DrawProjectiles orig, Main self)
    {
        GeneralDrawLayer_DrawForLayer(DrawLayer.BeforeProjectiles);
        orig(self);
        GeneralDrawLayer_DrawForLayer(DrawLayer.AfterProjectiles);
    }

    private static void GeneralDrawLayer_DrawToLayer_AfterPlayers(On_Main.orig_DrawPlayers_AfterProjectiles orig, Main self)
    {
        orig(self);
        GeneralDrawLayer_DrawForLayer(DrawLayer.AfterPlayers);
    }

    private static void GeneralDrawLayer_DrawToLayer_AfterDusts(On_Main.orig_DrawDust orig, Main self)
    {
        orig(self);
        GeneralDrawLayer_DrawForLayer(DrawLayer.AfterDusts);
    }

    private static void GeneralDrawLayer_DrawToLayer_AfterEverything(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);
        Main.spriteBatch.End(out var ss);
        GeneralDrawLayer_DrawForLayer(DrawLayer.AfterEverything);
        Main.spriteBatch.Begin(ss);
    }
}
