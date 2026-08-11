using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksSwitch : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityWiring[Type] = 538;
        }
        public override void SetDefaults()
        {
            Item.rare = ItemRarityID.White;
            Item.mech = true;
            Item.value = 2000;
            Item.DefaultToPlaceableTile(ModContent.TileType<PlanksSwitchTile>(), Item.placeStyle);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Materials.Planks>(), 5)
                .AddIngredient(ItemID.Wire, 4)
                .AddTile(TileID.Anvils)
                .DisableDecraft()
                .Register();
        }
    }

    public class PlanksSwitchTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileObsidianKill[Type] = true;

            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileID.Sets.IsATrigger[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.StyleSwitch);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);

            TileObjectData.newAlternate.CopyFrom(TileObjectData.StyleSwitch);
            TileObjectData.newAlternate.AnchorLeft = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide | AnchorType.Tree | AnchorType.AlternateTile, TileObjectData.newTile.Height, 0);
            TileObjectData.newAlternate.AnchorAlternateTiles = TileID.Sets.IsBeam.GetTrueIndexes().ToArray();
            TileObjectData.newAlternate.DrawXOffset = 2;
            TileObjectData.addAlternate(1);

            TileObjectData.newAlternate.CopyFrom(TileObjectData.StyleSwitch);
            TileObjectData.newAlternate.AnchorRight = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide | AnchorType.Tree | AnchorType.AlternateTile, TileObjectData.newTile.Height, 0);
            TileObjectData.newAlternate.AnchorAlternateTiles = TileID.Sets.IsBeam.GetTrueIndexes().ToArray();
            TileObjectData.newAlternate.DrawXOffset = -2;
            TileObjectData.addAlternate(2);

            TileObjectData.newAlternate.CopyFrom(TileObjectData.StyleSwitch);
            TileObjectData.newAlternate.AnchorWall = true;
            TileObjectData.addAlternate(3);

            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;
            RegisterItemDrop(ModContent.ItemType<PlanksSwitch>());
            AddMapEntry(new Color(191, 142, 111), Language.GetText("ItemName.Switch"));
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<PlanksSwitch>();
        }
        public override bool RightClick(int i, int j)
        {
            Wiring.HitSwitchAndSync(i, j);
            return true;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return true;
        }
        public override void HitSwitch(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));
            Wiring.TripWire(i, j, 1, 1);

            Tile tile = Main.tile[i, j];
            short frameAdjustment = (short)(tile.TileFrameY >= 18 ? -18 : 18);

            Main.tile[i, j].TileFrameY += frameAdjustment;
        }
    }
}