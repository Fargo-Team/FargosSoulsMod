using System;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Shadow
{
    public class ShadowSpinScythe : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.SpookySpinScythe.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hostile = true;
            Projectile.Opacity = 0.66f;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public ref float Owner => ref Projectile.ai[0];
        public ref float CanHit => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public ref float Direction => ref Projectile.localAI[0];
        public override void AI()
        { 
            NPC dchamp = FargoSoulsUtil.NPCExists(EModeGlobalNPC.championBoss, ModContent.NPCType<ShadowChampion>());
            if (dchamp == null || !dchamp.Alive())
            {
                Projectile.Kill();
                return;
            }

            Timer++;
            float windup = 25;
            float spin = 30;

            float rotation;
            float size;

            float rotStart = -MathHelper.PiOver2 * 1f;
            float rotEnd = MathF.Tau;
            if (Timer < windup)
            {
                CanHit = 0;
                if (Direction == 0)
                    Direction = dchamp.direction;

                float progress = Timer / windup;
                float sqrtProgress = MathF.Pow(progress, 0.5f);

                rotation = rotStart * sqrtProgress;
                size = 7f * sqrtProgress;
            }
            else
            {

                if (Timer == windup) // first frame of spin
                {

                }
                if (Timer == windup + (int)(spin / 3)) // spin picking up speed
                {
                    SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
                    CanHit = 1;
                }
                float progress = (Timer - windup) / spin;

                rotation = MathHelper.SmoothStep(rotStart, rotEnd, progress);
                size = 7f;
                float fadeStart = 0.7f;
                if (progress > fadeStart)
                {
                    CanHit = 0;
                    float fadeProgress = (progress - fadeStart) / (1 - fadeStart);
                    size *= MathF.Pow(1 - fadeProgress, 0.5f);
                }
                if (progress >= 1)
                    Projectile.Kill();
            }
            Projectile.rotation = Direction * rotation;

            Projectile.scale = size / 5;
            Projectile.width = Projectile.height = (int)(100 * size);
            Projectile.Center = dchamp.Center - new Vector2(46f * Direction, -56f);
        }

        public override bool CanHitPlayer(Player target)
        {
            if (CanHit == 0)
                return false;
            return base.CanHitPlayer(target);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<MarkedforDeathBuff>(), 900);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            //barely clips outside on corners but prec seal probably makes it fine :hms:
            Rectangle hitbox = Projectile.Hitbox;
            Point p = ((Projectile.rotation - MathHelper.PiOver4 * Direction).ToRotationVector2() * 100 * Direction * Projectile.scale).ToPoint();
            hitbox.Offset(p);
            hitbox.Inflate((int)(-Projectile.width / 3.33f), (int)(-Projectile.height / 3.33f));
            return targetHitbox.Intersects(hitbox);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), null, Projectile.GetAlpha(lightColor), Projectile.rotation, t.Size() / 2, Projectile.scale, effects);
            return false;
        }
    }
}