using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksClock : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<PlanksClockTile>(), Item.placeStyle);
        }
        public override void HoldItem(Player player)
        {
            Item.placeStyle = Player.FlexibleWandCycleOffset.ModulusPositive(2);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Materials.LivingWoodPlanks>(), 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddIngredient(ItemID.Glass, 6)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }

    public class PlanksClockTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.Clock[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;

            DustType = DustID.WoodFurniture;
            AdjTiles = [TileID.GrandfatherClocks];

            // Placement
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.StyleHorizontal = false;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16];

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.addAlternate(1);

            TileObjectData.addTile(Type);

            RegisterItemDrop(ModContent.ItemType<PlanksClock>());
            AddMapEntry(new Color(200, 200, 200), Language.GetText("ItemName.GrandfatherClock"));
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
            {
                Main.SceneMetrics.HasClock = true;
            }
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return true;
        }
        public override bool RightClick(int x, int y)
        {
            string morningOrEvening = Language.GetTextValue("GameUI.TimeAtMorning");
            // Get current time expressed as ticks since the start of day or night.
            double time = Main.time;
            if (!Main.dayTime)
            {
                // If it's night, we add 15 hours since day lasts that long
                time += 54000.0;
            }

            // Divide by seconds in a day * 24
            time = (time / 86400.0) * 24.0;
            // Subtract 19.5 to convert from time since morning start to midnight.
            time = time - 7.5 - 12.0;
            // And finally add 24 if that subtracting put time negative
            if (time < 0.0)
            {
                time += 24.0;
            }

            if (time >= 12.0)
            {
                morningOrEvening = Language.GetTextValue("GameUI.TimePastMorning");
            }

            int hours = (int)time;
            // Get the decimal points of time.
            double timeRemainder = time - hours;
            // multiply it by 60 to convert it to minutes
            timeRemainder = (int)(timeRemainder * 60.0);
            // This could easily be replaced by timeRemainder.ToString()
            string minutes = string.Concat(timeRemainder);
            if (timeRemainder < 10.0)
            {
                // if timeRemainder is a single digit, which would cause time to display as HH:M instead of HH:MM, add a leading "0" 
                minutes = "0" + minutes;
            }

            if (hours > 12)
            {
                // This is for AM/PM time rather than 24hour time
                hours -= 12;
            }

            if (hours == 0)
            {
                // 0AM = 12AM
                hours = 12;
            }

            // Combine it all together to get a HH:MM output
            Main.NewText(Language.GetTextValue("CLI.Time", $"{hours}:{minutes} {morningOrEvening}"), 255, 240, 20);
            return true;
        }
    }
}
