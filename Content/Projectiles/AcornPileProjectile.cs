using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Placables;
using FargowiltasSouls.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles
{
    public class AcornPileProjectile : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles", Name);
        private bool falling = true;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
            ProjectileID.Sets.ForcePlateDetection[Type] = true;
            ProjectileID.Sets.FallingBlockTileItem[Type] = new(ModContent.TileType<AcornPileTile>(), ModContent.ItemType<AcornPile>());
        }
        public override void SetDefaults()
        {
            Projectile.knockBack = 6f;
            Projectile.width = 14;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(5))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture);
                Main.dust[dust].velocity.X *= 0.4f;
            }
            Projectile.tileCollide = true;

            Projectile.velocity.Y += 1f;
            Projectile.rotation += 0.1f;

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            if (falling)
                Projectile.velocity = Collision.AnyCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, true);
            else
                Projectile.velocity = Collision.TileCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, fallThrough, fallThrough, 1);

            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer && !Projectile.noDropItem)
            {
                int tileX = (int)(Projectile.position.X + Projectile.width / 2) / 16;
                int tileY = (int)(Projectile.position.Y + Projectile.width / 2) / 16;

                Tile tile = Main.tile[tileX, tileY];
                Tile tileBelow = Main.tile[tileX, tileY + 1];

                if (!tile.HasTile)
                {
                    WorldGen.PlaceTile(tileX, tileY, ModContent.TileType<AcornPileTile>(), false, true);

                    if (tile.HasTile && tile.TileType == ModContent.TileType<AcornPileTile>())
                    {
                        if (tileBelow.BlockType == BlockType.HalfBlock || tileBelow.Slope != 0)
                        {
                            WorldGen.SlopeTile(tileX, tileY + 1, 0);

                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 14, tileX, tileY + 1);
                        }

                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, tileX, tileY, ModContent.TileType<AcornPileTile>());
                    }
                }
            }
        }
    }
}
