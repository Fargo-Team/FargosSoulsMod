
using FargowiltasSouls.Common.Graphics.Metaballs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Vortex
{
    public class AlienQueenShot : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;

            Projectile.Opacity = 1f;
            Projectile.light = 1;

        }
        public override void AI()
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 pos = Projectile.Center;
                pos += Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2);
                pos += Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width / 2;
                VortexMetaballParticle.SpawnParticle(pos, Main.rand.NextVector2Circular(3f, 3f) + 1f * Projectile.velocity * 0.35f, 0.5f);
            }

            Projectile.velocity.Y += Projectile.ai[0];
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        }
        public override bool? CanDamage()
        {
            return base.CanDamage();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.VortexDebuff, 40);
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}