 
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Lifelight
{

    public class LifeRunespearHitbox : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.Lifelight.LifeRunespearHitbox.KEY;
        public const int Length = 260;

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1;
            Projectile.timeLeft = 6000;

            Projectile.Opacity = 0;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //line collision, needed because of the speed they move at when creating the arena, to form a solid wall
        {
            float collisionPoint = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.rotation.ToRotationVector2() * Length, Projectile.width, ref collisionPoint))
            {
                return true;
            }
            return false;
        }
        public bool HitboxActive = false;
        public override void AI()
        {
            NPC lifelight = Main.npc[(int)Projectile.ai[0]];
            if (!lifelight.TypeAlive<Lifelight>())
            {
                Projectile.Kill();
            }
            Lifelight lifelightMNPC = lifelight.As<Lifelight>();

            Projectile.Center = lifelight.Center + lifelightMNPC.LockVector1;
            Projectile.rotation = lifelightMNPC.LockVector2.ToRotation();

            if (Projectile.timeLeft > (int)Projectile.ai[1])
                Projectile.timeLeft = (int)Projectile.ai[1];

            if (Projectile.timeLeft > 10)
                Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1f, 0.2f);
            else Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 10f);

            HitboxActive = lifelightMNPC.HitPlayer;

        }
        public override bool? CanDamage()
        {
            return HitboxActive ? base.CanDamage() : false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<SmiteBuff>(), 60 * 4);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            //Projectile.scale = 2;
            //Main.spriteBatch.End();
            //Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            Vector2 drawPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Length;
            Texture2D t = TextureAssets.Projectile[Type].Value;
            if (Projectile.Opacity >= 1f)
            {
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 1f * Projectile.scale;
                    Color glowColor = new Color(0f, 1f, 1f, 0f) * 0.7f;
                    Main.EntitySpriteDraw(t, drawPos + afterimageOffset - Main.screenPosition, null, glowColor, Projectile.rotation + MathHelper.PiOver4, t.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
                }
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Projectile.GetAlpha(Color.White * Projectile.Opacity), drawPos: drawPos, rotation: Projectile.rotation + MathHelper.PiOver4);
            //Main.spriteBatch.End();
            //Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            return false;
        }

    }
}
