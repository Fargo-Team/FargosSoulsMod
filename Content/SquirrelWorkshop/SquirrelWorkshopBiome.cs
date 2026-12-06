using FargowiltasSouls.Content.SquirrelWorkshop.NPCs;
using FargowiltasSouls.Content.SquirrelWorkshop.Tiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop;

public class SquirrelWorkshopBiome : ModBiome
{
    public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
    public override LocalizedText DisplayName => Language.GetText("Mods.FargowiltasSouls.UI.Biomes.SquirrelWorkshop");

    public override string BestiaryIcon => FargoTexture.UI.BestiaryIcons.SquirrelWorkshopBestiaryIcon.KEY;

    public override string MapBackground => FargoTexture.UI.MapBackgrounds.SquirrelWorkshopMapBackground.KEY;

    public override string BackgroundPath => FargoTexture.UI.MapBackgrounds.SquirrelWorkshopMapBackground.KEY;

    public override int Music  
    {
        get
        {
            if (ModLoader.TryGetMod(FargowiltasSouls.MusicMod.Name, out Mod musicMod))
                return MusicLoader.GetMusicSlot(musicMod, "Assets/Music/SquirrelWorkshop");
            return MusicID.OtherworldlyUnderground;
        }
    }

    public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;


    public static List<int> WorkshopEnemies = [ModContent.NPCType<SquirrelSquire>(),
            ModContent.NPCType<SquirrelMage>(),
            ModContent.NPCType<Chipmunk>(),
            ModContent.NPCType<SquirrelBrute>()
        ];

    public override bool IsBiomeActive(Player player)
    {
        // check each room rectangle for player hitbox
        foreach (Rectangle rect in SquirrelWorkshopGenSystem.SquirrelWorkshopRooms)
        {
            // inflate rectangle a bit so detection works properly.
            Rectangle trueRect = rect with { X = rect.X * 16, Y = rect.Y * 16, Width = rect.Width * 16, Height = rect.Height * 16 };
            if (trueRect.Intersects(player.Hitbox))
                return true;
            
        }
        
        return false;
    }

    public static bool InBiome(Player player) => player.InModBiome<SquirrelWorkshopBiome>();

    public static bool NotTooManyNearbySquirrels(Player player)
    {
        int count = 0;
        foreach (NPC n in Main.ActiveNPCs)
        {
            if (WorkshopEnemies.Contains(n.type) && n.Distance(player.Center) < 16*15)
                count++;
            if (count >= 3)
                return false;
        }
        return true;
    }

    public static bool NPCInBiome(Vector2 spawnPosition)
    {
        var walls = SquirrelWorkshopUnsafeWalls.Types;
        int type = Main.tile[spawnPosition.ToTileCoordinates()].WallType;
        if (walls.Contains(type))
            return true;
        return false;
    }
}

