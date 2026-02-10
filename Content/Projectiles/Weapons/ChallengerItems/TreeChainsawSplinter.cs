using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class TreeChainsawSplinter : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontApplyParryDamageBuff[Type] = true;
        }
        public override void SetDefaults()
        {
            AIType = ProjectileID.Bullet;
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 5;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;

            //Projectile.scale = 1.5f;
        }
        public override void AI()
        {

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(3))
            {
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, Scale: 0.8f);
                l.noGravity = true;
                l.velocity = Projectile.velocity * 0.5f;
            }

            if (++Projectile.ai[2] > 8)
            {
                Projectile.Opacity -= 1f / 8;
                if (Projectile.Opacity < 0.2f)
                    Projectile.Kill();
            }
        }
        public override void OnKill(int timeLeft)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            for (int d = 0; d < 3; d++)
            {
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, Scale: 0.8f);
                l.noGravity = true;
                l.velocity += Projectile.velocity * 0.5f;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
