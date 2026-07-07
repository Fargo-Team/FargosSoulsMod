using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class BoxLantern : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);

        public int[] BoxLanternType = [ModContent.TileType<BoxLanternTile>(), ModContent.TileType<BoxLanternTileTwo>(), ModContent.TileType<BoxLanternTileThree>()];
        public int index;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(BoxLanternType[index]);
        }
        public override void HoldItem(Player player)
        {
            Item.createTile = BoxLanternType[index];
            index = Player.FlexibleWandCycleOffset.ModulusPositive(3);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ModContent.ItemType<Materials.Planks>(), 6)
                .AddIngredient(ItemID.Torch)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }

    public class BoxLanternTileDefaults : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", "BoxLanternTile");
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileWaterDeath[Type] = false;

            DustType = DustID.Cobalt;

            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.MultiTileSway[Type] = true;

            RegisterItemDrop(ModContent.ItemType<BoxLantern>());
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(9, 8, 28), name);
        }

        public override void HitWire(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            int topY = j - tile.TileFrameY / 18 % 1;
            int DividedX = tile.TileFrameX / 18;
            short frameAdjustment = (short)(DividedX == 0 || DividedX == 2 || DividedX == 4 ? 18 : -18);

            Main.tile[i, topY].TileFrameX += frameAdjustment;
            Main.tile[i, topY + 1].TileFrameX += frameAdjustment;
            if (DividedX == 2 || DividedX == 3)
                Main.tile[i, topY + 2].TileFrameX += frameAdjustment;

            Wiring.SkipWire(i, topY);
            Wiring.SkipWire(i, topY + 1);
            if (DividedX == 2 || DividedX == 3)
                Wiring.SkipWire(i, topY + 2);

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendTileSquare(-1, i, topY + 1, 1, 2, TileChangeType.None);

                if (DividedX == 2 || DividedX == 3)
                    NetMessage.SendTileSquare(-1, i, topY + 2, 1, 3, TileChangeType.None);

                if (DividedX == 4 || DividedX == 5)
                    NetMessage.SendTileSquare(-1, i, topY + 2, 1, 4, TileChangeType.None);
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            int FrameX = Main.tile[i, j].TileFrameX;
            int FrameY = Main.tile[i, j].TileFrameY;
            int DividedX = FrameX / 18;
            int DividedY = FrameY / 18;
            if ((DividedX == 0 && DividedY == 1)
                || (DividedX == 2 && DividedY == 2)
                || (DividedX == 4 && DividedY == 3))
            {
                r = 1f;
                g = 1f;
                b = 0f;
            }
            else
                r = g = b = 0f;
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, Terraria.GameContent.Drawing.TileDrawing.TileCounterType.MultiTileVine);
            return false;
        }
    }
    public class BoxLanternTile : BoxLanternTileDefaults
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleLineSkip = 2;
            TileObjectData.newTile.DrawYOffset = -2;

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;
            TileObjectData.addAlternate(0);

            TileObjectData.addTile(Type);
        }
    }

    public class BoxLanternTileTwo : BoxLanternTileDefaults
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
            TileObjectData.newTile.Style = 2;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16];
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleLineSkip = 2;
            TileObjectData.newTile.DrawYOffset = -2;
                
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;
            TileObjectData.addAlternate(2);

            TileObjectData.addTile(Type);

        }

    }

    public class BoxLanternTileThree : BoxLanternTileDefaults
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
            TileObjectData.newTile.Style = 4;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleLineSkip = 2;
            TileObjectData.newTile.DrawYOffset = -2;

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;
            TileObjectData.addAlternate(4);

            TileObjectData.addTile(Type);
        }
    }
}
