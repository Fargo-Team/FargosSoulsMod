using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FullSerializer.Internal;
using Microsoft.Xna.Framework;
using System;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static AssGen.Assets;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class LivingLeafPlatform : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 200;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<LivingLeafPlatformTile>());
            Item.width = 12;
            Item.height = 8;
        }

        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ItemID.Wood)
                .AddTile(TileID.LivingLoom)
                .Register();
        }
    }
    public class LivingLeafPlatformTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileTable[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.Platforms[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;

            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
            AddMapEntry(new Color(28, 199, 45));
            RegisterItemDrop(ModContent.ItemType<LivingLeafPlatform>());

            HitSound = SoundID.Grass;
            DustType = DustID.Grass;
            AdjTiles = [TileID.Platforms];
            VanillaFallbackOnModDeletion = TileID.Platforms;

            // Placement
            TileObjectData.newTile.CoordinateHeights = [16];
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.UsesCustomCanPlace = false;
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.addTile(Type);
        }

        public override void PostSetDefaults() => Main.tileNoSunLight[Type] = false;

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 3 : 5;
        public override void EmitParticles(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
        {
            if (tile != null && tile.WallType > WallID.None && !WallID.Sets.AllowsWind[tile.WallType])
                return;
            if (j > Main.worldSurface)
                return;

            // this is just from vanilla
            int leafFrequency = 100000;
            float Wind = Math.Abs(Main.WindForVisuals);
            if (Wind <= 0.1f)
                leafFrequency = 2000;
            else if (Wind <= 0.2f)
                leafFrequency = 1000;
            else if (Wind <= 0.3f)
                leafFrequency = 450;
            else if (Wind <= 0.4f)
                leafFrequency = 300;
            else if (Wind <= 0.5f)
                leafFrequency = 200;
            else if (Wind <= 0.6f)
                leafFrequency = 130;
            else if (Wind <= 0.7f)
                leafFrequency = 75;
            else if (Wind <= 0.8f)
                leafFrequency = 50;
            else if (Wind <= 0.9f)
                leafFrequency = 40;
            else if (Wind <= 1f)
                leafFrequency = 30;
            else if (Wind <= 1.1f)
                leafFrequency = 20;
            else
                leafFrequency = 15;

            if (Main.rand.NextBool(leafFrequency))
            {
                Type type = typeof(TileDrawing);
                TileDrawing instance = new TileDrawing(new TilePaintSystemV2());

                MethodInfo Leaves = type.GetMethod("EmitLivingTreeLeaf", FargoSoulsUtil.UniversalBindingFlags);
                Leaves.Invoke(instance, [i, j, GoreID.TreeLeaf_Normal]);
            }

        }
        public override bool SwitchTiles(int i, int j, Entity entity, Vector2 position, int width, int height, Vector2 oldPosition, int objType)
        {
            Tile tile = Main.tile[i, j];
            if (tile.IsActuated)
                return false;

            if (entity is not Player player)
                return false;

            var tileCoordinates = new Rectangle(i * 16, j * 16, 16, 16);
            var playerHitbox = new Rectangle((int)position.X, (int)position.Y, width, height);
            var nextHitbox = new Rectangle((int)(position.X + entity.velocity.X), (int)(position.Y + entity.velocity.Y), width, height);

            Vector2 playerbottom = new Vector2(position.X, playerHitbox.Bottom + 10);

            if (!tileCoordinates.Intersects(playerHitbox) && tileCoordinates.Intersects(nextHitbox) && entity.velocity.Y >= 10)
            {
                for (int t = 1; t < 3; t++)
                {
                    Tile tilebelow = Main.tile[i, j + 1];
                    if (!WorldGen.SolidTile(tile) && tilebelow.LiquidAmount <= 0)
                    {
                        Gore.NewGoreDirect(entity.GetSource_TileInteraction(i, j), playerbottom, new Vector2 (0,entity.oldVelocity.Y), GoreID.TreeLeaf_Normal);
                    }

                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        ModPacket packet = Mod.GetPacket();

                        packet.Write((byte)FargowiltasSouls.PacketID.SyncLeaf);
                        packet.Write(i);
                        packet.Write(j);
                        packet.Write((byte)entity.whoAmI);
                        packet.WriteVector2(playerbottom);
                        packet.Write(entity.oldVelocity.Y);
                        packet.Send(ignoreClient: entity.whoAmI);
                    }
                }
            }
            return false;
        }
    }
}
