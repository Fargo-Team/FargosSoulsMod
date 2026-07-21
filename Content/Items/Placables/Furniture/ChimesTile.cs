using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using static Daybreak.Common.Features.Hooks.GlobalInfoDisplayHooks;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class Chimes : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ChimesTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Chain)
                .AddIngredient(ItemID.CopperBar, 7)
                .AddRecipeGroup(RecipeGroupID.Wood, 3)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }

    public class ChimesTileEntity : ModTileEntity
    {
        public bool MadeSound = false;
        public override bool IsTileValidForEntity(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.HasTile && tile.TileType == ModContent.TileType<ChimesTile>();
        }
        public override void NetSend(BinaryWriter writer)
        {
            writer.WriteFlags(MadeSound);
        }

        public override void NetReceive(BinaryReader reader)
        {
            reader.ReadFlags(out MadeSound);
        }
        public override void Update()
        {
            //use abs
            if ((Main.windSpeedCurrent <= -0.4f && Main.windSpeedCurrent >= -1) 
                || (Main.windSpeedCurrent >= 0.4f && Main.windSpeedCurrent <= 1))
            {
                if (WorldGen.genRand.NextBool(70))
                {
                    MadeSound = true;
                    if (MadeSound)
                        SoundEngine.PlaySound(FargosSoundRegistry.Chimes with { Type = SoundType.Ambient }, Position.ToWorldCoordinates());

                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendData(MessageID.TileEntitySharing, number: ID);
                    }
                }
            }
            if (Main.windSpeedCurrent < -1 || Main.windSpeedCurrent > 1)
            {
                if (WorldGen.genRand.NextBool(40))
                {
                    MadeSound = true;
                    if (MadeSound)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.Chimes with { Type = SoundType.Ambient }, Position.ToWorldCoordinates());
                    }
                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendData(MessageID.TileEntitySharing, number: ID);
                    }
                }
            }
            MadeSound = false;
        }
    }
    public class ChimesTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileWaterDeath[Type] = false;

            TileID.Sets.MultiTileSway[Type] = true;

            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateWidth = 22;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16];
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.DrawYOffset = -2;
            TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<ChimesTileEntity>().Generic_HookPostPlaceMyPlayer;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidBottom | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorAlternateTiles = [ModContent.TileType<TentTile>()];

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;

            TileObjectData.addAlternate(0);
            TileObjectData.addTile(Type);

            DustType = DustID.Copper;
            RegisterItemDrop(ModContent.ItemType<Chimes>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(Color.Goldenrod, name);
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 2 : 5;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            ModContent.GetInstance<ChimesTileEntity>().Kill(i, j);
        }
        public override bool SwitchTiles(int i, int j, Entity entity, Vector2 position, int width, int height, Vector2 oldPosition, int objType)
        {
            Tile tile = Main.tile[i, j];
            if (tile.IsActuated)
            {
                return false;
            }
            var tileCoordinates = new Rectangle(i * 16, j * 16, 16, 16);
            var oldPlayerHitbox = new Rectangle((int)oldPosition.X, (int)oldPosition.Y, width, height);
            var playerHitbox = new Rectangle((int)position.X, (int)position.Y, width, height);
            var nextHitbox = new Rectangle((int)(position.X + entity.velocity.X), (int)(position.Y + entity.velocity.Y), width, height);
            if (!tileCoordinates.Intersects(playerHitbox) && tileCoordinates.Intersects(nextHitbox))
            {
                SoundEngine.PlaySound(FargosSoundRegistry.Chimes with { Type = SoundType.Ambient }, new Vector2(i, j).ToWorldCoordinates());
            }
            return false;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, Terraria.GameContent.Drawing.TileDrawing.TileCounterType.MultiTileVine);
            return false;
        }
    }
}
