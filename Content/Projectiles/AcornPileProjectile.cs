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
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
            ProjectileID.Sets.ForcePlateDetection[Type] = true;
            ProjectileID.Sets.FallingBlockTileItem[Type] = new(ModContent.TileType<AcornPileTile>(), ModContent.ItemType<AcornPile>());
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.PlatinumCoinsFalling);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            Vector2 center = Projectile.position + new Vector2(Projectile.width, Projectile.height) * 0.5f;
            Vector2 pos = center - new Vector2(width, height) * hitboxCenterFrac;

            Projectile.velocity = Collision.TileCollision(pos, Projectile.velocity, width, height, fallThrough, fallThrough);
            Projectile.velocity = Collision.AnyCollisionWithSpecificTiles(pos, Projectile.velocity, width, height, TileID.Sets.Falling, evenActuated: true);
            return false;
        }
    }
}
        
