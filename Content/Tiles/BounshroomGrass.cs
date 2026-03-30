using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Tiles
{
    public class BounshroomGrass : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", Name);
        public override void SetStaticDefaults()
        {
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileWaterDeath[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.MushroomBiome[Type] = 1;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);

            DustType = ModContent.DustType<BounshroomDust>();
            HitSound = SoundID.Grass;
            VanillaFallbackOnModDeletion = TileID.MushroomGrass;

            AddMapEntry(Color.MediumPurple);

            //placement
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = [16];
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.StyleMultiplier = 1;
            TileObjectData.newTile.RandomStyleRange = 4;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
        }
        // todo, restrict placement
        /*public override bool CanPlace(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            if ( (WorldGen.SolidTile(i - 1, j, noDoors: true) 
                || WorldGen.SolidTile(i + 1, j, noDoors: true) 
                || WorldGen.SolidTile(i, j - 1) 
                || WorldGen.SolidTile(i, j + 1)))
            {
                return true;
            }

            return false;
        }*/
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 2;
        }

        public override void EmitParticles(int i, int j, Tile tileCache, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
        {
            Tile tile = Main.tile[i, j];
            if (Main.rand.NextBool(150))
            {
                if (TileDrawing.IsVisible(tile))
                {
                    Dust dust = Dust.NewDustDirect(new Vector2(i * 16 + 4, j * 16), 10, 10, ModContent.DustType<BounshroomDust>(), 0f, 0f, 100);
                    dust.position.X += Main.rand.Next(8);
                    dust.alpha += Main.rand.Next(10);
                    dust.velocity *= 0.01f;
                    dust.velocity.Y -= 1f + Main.rand.Next(5) * 0.1f;
                    dust.fadeIn = 0.5f + Main.rand.Next(10) * 0.1f;
                }
            }
            return;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
            var FrameX = tile.TileFrameX;
            var FrameY = tile.TileFrameY;
            float pulse = Main.rand.Next(40, 43) * 0.005f;
            pulse += (140 - Main.mouseTextColor) / 700f;

            if (FrameY >= 9)
            {
                r = 0f;
                g = 0f;
                b = 0f;
            }
            else
            {
                r = 0.467f * 0.75f + pulse;
                g = 0.255f * 0.75f + pulse;
                b = 0.784f * 0.75f + pulse;
            }
        }
      
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {

            Vector2 worldPosition = new Vector2(i, j).ToWorldCoordinates();
            Player nearestPlayer = Main.player[Player.FindClosest(worldPosition, 16, 16)];

            int Item = ModContent.ItemType<Bounshroom>();
            int ItemStack = 1;

             if (nearestPlayer.active)
            {
                ItemStack = 1;
            }

            if (Item > 0 && ItemStack > 0)
            {
                yield return new Item(Item, Main.rand.Next(0,2));
            }
        }

    }
}