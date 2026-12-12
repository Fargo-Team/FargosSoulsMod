using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class PhantasmalEyeHoming : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantEye.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            if (--Projectile.ai[1] < 0)
            {
                Projectile.tileCollide = true;

                if (Projectile.ai[0] == -1) //no target atm
                {
                    if (Projectile.ai[1] % 6 == 0)
                    {
                        Projectile.ai[0] = FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 2000, true);
                        Projectile.netUpdate = true;
                        if (Projectile.ai[0] == -1)
                        {
                            Projectile.Kill();
                            return;
                        }
                    }
                }
                else //currently have target
                {
                    NPC npc = Main.npc[(int)Projectile.ai[0]];

                    if (npc.active && npc.CanBeChasedBy()) //target is still valid
                    {
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(npc.Center).ToRotation(), 0.3f);
                    }
                    else //target lost, reset
                    {
                        Projectile.ai[0] = -1;
                        Projectile.netUpdate = true;
                    }
                }
            }

            if (Projectile.ai[1] < 0)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MathHelper.Lerp(Projectile.velocity.Length(), 24f, 0.02f);

            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2;

            if (Projectile.localAI[0] < ProjectileID.Sets.TrailCacheLength[Type])
                Projectile.localAI[0] += 0.1f;
            else
                Projectile.localAI[0] = ProjectileID.Sets.TrailCacheLength[Type];

            Projectile.alpha -= 10;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;

            Projectile.Animate(6);

            if (Projectile.alpha < 200)
            {
                Vector2 pos = Projectile.Center;
                pos += Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width * 0.7f;
                bool homing = Projectile.velocity.ToRotation() != Projectile.oldVelocity.ToRotation();
                MutantEyeMetaballParticle.SpawnParticle(pos, homing ? Vector2.Zero : Projectile.velocity, 0.08125f * (homing ? 0.5f : 1f), 0.2675f * (homing ? 0.5f : 1f));
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Zombie103 with { MaxInstances = 3, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest, Pitch = 0.6f, Volume = 0.3f }, Projectile.Center);
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 600);
            Projectile.timeLeft = 0;
        }

        public override void OnKill(int timeleft)
        {
            MutantDust.ExplosionDust(5, Projectile.position, Projectile.width, Projectile.height, 1.5f, 5);

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 144;
            Projectile.position.X -= Projectile.width / 2;
            Projectile.position.Y -= Projectile.height / 2;

            if (Projectile.penetrate >= 0)
            {
                Projectile.penetrate = -1;
                Projectile.Damage();
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Projectile.GetTexture();
            Vector2 drawPos = Projectile.GetDrawPosition();
            Rectangle frame = Projectile.GetDefaultFrame();
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 6f * Projectile.scale;
                Color glowColor = Color.LightSkyBlue;

                Main.EntitySpriteDraw(texture, drawPos + afterimageOffset, frame, Projectile.GetAlpha(glowColor)* Projectile.Opacity, Projectile.rotation, frame.Size() / 2, Projectile.scale, spriteEffects);

            }

            Main.spriteBatch.ResetToDefault();
            Main.EntitySpriteDraw(texture, drawPos, frame, Projectile.GetAlpha(Color.White) * Projectile.Opacity, Projectile.rotation, frame.Size() / 2, Projectile.scale, spriteEffects);
            return false;
        }

        public override void PostDraw(Color lightColor)
        {

        }
    }
}