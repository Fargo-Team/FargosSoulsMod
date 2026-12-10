 
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Statues
{
    public class MutantStatueGift : MutantStatue
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.Statues.MutantStatueGift.KEY;

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.createTile = ModContent.TileType<MutantStatueGiftTile>();
        }

        public override void AddRecipes()
        {
            if (ModContent.TryFind("Fargowiltas/Mutant", out ModItem mutant))
            {
                CreateRecipe()
                  .AddIngredient(ItemID.StoneBlock, 50)
                  .AddIngredient(mutant)
                  .AddIngredient(ItemID.FallenStar)
                  .AddTile(TileID.HeavyWorkBench)
                  .Register();
            }
        }
    }

    [LegacyName("MutantStatueGift")]
    public class MutantStatueGiftTile : ModTile
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.Statues.MutantStatueGiftTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;


            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.Direction = Terraria.Enums.TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = Terraria.Enums.TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Mutant Statue");
            AddMapEntry(new Color(144, 144, 144), name);

        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            //account for possibly clicking on any part of the multi-tile, negate it to have coords of top left corner
            i -= tile.TileFrameX / 18;
            j -= tile.TileFrameY / 18;
            //add offset to get middle bottom tile
            i += 1;
            j += 2;
        }
        //public override bool CanDrop(int i, int j) => false;

    }
}