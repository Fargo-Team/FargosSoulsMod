using FargowiltasSouls.Content.Bosses.BanishedBaron;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.BrainOfCthulhu
{
    public class SolarBomb : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public static int ExplosionRadius => 180;
        public static int ExplosionTime => 120;
        public bool Exploding => Timer >= ExplosionTime;
        public override void SetStaticDefaults()
        {

        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 60 * 10;

            Projectile.Opacity = 0f;
        }
        public ref float TelegraphOpacity => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        NPC Owner = null;
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent src && src.Entity is NPC npc && npc.Alive())
            {
                Owner = npc;
            }
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, TorchID.Orange);

            Timer++;
            int startupTime = 60;

            if (Timer < startupTime)
            {
                Projectile.Opacity = MathF.Pow(Timer / startupTime, 0.5f);
                Projectile.velocity = Vector2.Zero;
                if (Owner != null && Owner.TypeAlive(NPCID.SolarDrakomire))
                {
                    Projectile.Center = Owner.Center + Vector2.UnitX * Owner.direction * Owner.width;
                }
                else
                    Projectile.Kill();
            }
            else if (Timer == startupTime)
            {
                int target = (int)Projectile.ai[0];
                if (target.IsWithinBounds(Main.maxPlayers) && Main.player[target] is Player p && p.Alive())
                {
                    Projectile.velocity = Projectile.DirectionTo(p.Center) * Projectile.Distance(p.Center) / 20f;
                }
            }
            else if (Timer > startupTime)
            {
                if (TelegraphOpacity < 1)
                    TelegraphOpacity += 1f / 40f;
                Projectile.velocity *= 0.94f;
            }

            if (Timer == ExplosionTime)
            {
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = ExplosionRadius * 2;
                Projectile.Center = Projectile.position;
                Projectile.Opacity = 0f;

                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

                float radius = Projectile.width;
                float intensity = 0.33f;
                Vector2 center = Projectile.Center;

                BaronNuke.ExplosionVisual(center, radius, Projectile.InheritSource(Projectile), intensity);
            }
            if (Timer >= ExplosionTime + 4)
            {
                Projectile.Kill();
            }
        }
        public override bool CanHitPlayer(Player target) => Exploding;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //circular hitbox
        {
            int clampedX = projHitbox.Center.X - targetHitbox.Center.X;
            int clampedY = projHitbox.Center.Y - targetHitbox.Center.Y;

            if (Math.Abs(clampedX) > targetHitbox.Width / 2)
                clampedX = targetHitbox.Width / 2 * Math.Sign(clampedX);
            if (Math.Abs(clampedY) > targetHitbox.Height / 2)
                clampedY = targetHitbox.Height / 2 * Math.Sign(clampedY);

            int dX = projHitbox.Center.X - targetHitbox.Center.X - clampedX;
            int dY = projHitbox.Center.Y - targetHitbox.Center.Y - clampedY;

            return Math.Sqrt(dX * dX + dY * dY) <= Projectile.width / 2;
        }
        public override void OnKill(int timeLeft)
        {

        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return base.OnTileCollide(oldVelocity);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            
        }
        private float hazardVisualRotation;
        private float ringScale;
        public float DrawScale => Projectile.scale * 1f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Exploding)
            {
                return false;
            }

            Texture2D texture = Projectile.GetTexture();
            Vector2 drawPos = Projectile.GetDrawPosition();

            //draw glow ring
            if (!Main.gamePaused)
                ringScale += 0.02f;
            if (ringScale >= 1)
                ringScale = 1;

            float bloomOpacity = 0.3f * TelegraphOpacity;
            Texture2D bloomTexture = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
            float bloomScale = ExplosionRadius * ringScale * 0.05f;
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.Goldenrod with { A = 0 } * bloomOpacity, Projectile.rotation, bloomTexture.Size() * 0.5f, bloomScale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.Gold with { A = 0 } * 0.4f * bloomOpacity, Projectile.rotation, bloomTexture.Size() * 0.5f, bloomScale * 0.66f, SpriteEffects.None, 0f);

            //Main.EntitySpriteDraw(ringTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(ringrect), RingColor, Projectile.rotation, ringorigin, MathHelper.Lerp(0, RingScale, ringScale) * 1.5f, SpriteEffects.None, 0);

            lightColor = Color.White;


            int sizeY = texture.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            var frame = new Rectangle(0, frameY, texture.Width / 3, sizeY);

            float drawScale = DrawScale;
            drawScale *= (1f + 0.05f * MathF.Sin(MathHelper.Pi * Main.GlobalTimeWrappedHourly / 0.09f));

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.Lerp(Color.Brown, Color.DarkGoldenrod, 0.5f) * 2f * Projectile.Opacity, Projectile.rotation, bloomTexture.Size() / 2, drawScale, SpriteEffects.None, 0);

            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.White * 2f * 2f * Projectile.Opacity, Projectile.rotation, bloomTexture.Size() / 2, drawScale * 0.66f, SpriteEffects.None, 0f);

            Main.spriteBatch.ResetToDefault();

            return false;
        }
    }
}
