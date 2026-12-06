
using FargowiltasSouls.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.FramedTiles
{
    public class AcornPile : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.FramedTiles.AcornPile.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 10;
        }

        public override void SetDefaults()
        {
            Item.width = 29;
            Item.height = 29;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            Item.useTurn = true;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.DefaultToPlaceableTile(ModContent.TileType<AcornPileTile>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Acorn, 3)
                .Register();

            Recipe.Create(ItemID.Acorn, 3)
                .AddIngredient(ModContent.ItemType<AcornPile>())
                .Register();
        }
    }

    public class AcornPileTile : ModTile
    {
        public override string Texture => FargoTexture.Content.Items.Placables.FramedTiles.AcornPileTile.KEY;
        public override void SetStaticDefaults()
        {
            MineResist = 0.5f;
            Main.tileSolid[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            Main.tileNoFail[Type] = true;
            Main.tilePile[Type] = true;

            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.Falling[Type] = true;
            TileID.Sets.FallingBlockProjectile[Type] = new TileID.Sets.FallingBlockProjectileInfo(ModContent.ProjectileType<AcornPileProjectile>(), 0);
            TileID.Sets.CanPlaceNextToNonSolidTile[Type] = true;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Color(77, 58, 44));
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 4;
        }
        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            offsetY += 2;
        }

    }
}