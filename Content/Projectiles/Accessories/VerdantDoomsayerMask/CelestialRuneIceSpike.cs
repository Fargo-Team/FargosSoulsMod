using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.VerdantDoomsayerMask
{
    public class CelestialRuneIceSpike : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Extra_" + ExtrasID.CultistIceshard;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 90;

            //Projectile.penetrate = -1;
            //Projectile.usesIDStaticNPCImmunity = true;
            //Projectile.idStaticNPCHitCooldown = 8;
            //Projectile.FargoSouls().noInteractionWithNPCImmunityFrames = true;

            FargowiltasSouls.MutantMod.Call("LowRenderProj", Projectile);
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.timeLeft += Main.rand.Next(-20, 21);
            Projectile.ai[2] = Main.rand.Next(3);
        }
        public override void AI()
        {
            Projectile.alpha += Projectile.timeLeft > 20 ? -10 : 10;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;
            if (Projectile.alpha > 255)
                Projectile.alpha = 255;

            Projectile.frame = (int)Projectile.ai[2];

            Projectile.position.X += Projectile.ai[0];
            Projectile.position.Y += Projectile.ai[1];

            if (Projectile.velocity != Vector2.Zero)
            {
                if (Projectile.numUpdates == -1)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Utils.RandomVector2(Main.rand, -8f, 8f) / 2f, DustID.Frost, Alpha: 255, Scale: 0.7f);
                    d.noGravity = true;
                    d.velocity *= 0.4f;
                }
                Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
                Lighting.AddLight(Projectile.Center, 0.3f, 0.75f, 0.9f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn2, 240);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.timeLeft > 30)
                Projectile.timeLeft = 30;
            Projectile.position += oldVelocity * 2;
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = new Rectangle(0, texture.Height / 3 * Projectile.frame, texture.Width, texture.Height / 3);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
