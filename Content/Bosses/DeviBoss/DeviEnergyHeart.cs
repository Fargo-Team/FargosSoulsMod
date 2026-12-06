using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviEnergyHeart : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.DeviBoss.DeviEnergyHeart.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.alpha = 150;
            Projectile.timeLeft = 80;

            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Siblings/Deviantt/DeviHeartThrow" + Main.rand.Next(1, 3)), Projectile.Center);
            }

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
                if (Projectile.frame >= 5)
                    Projectile.frame = 1;
            }

            // Fade into 50 alpha from 150
            if (Projectile.alpha >= 60)
                Projectile.alpha -= 10;

            Projectile.rotation = Projectile.ai[0];
            Projectile.scale += 0.01f;

            float speed = Projectile.velocity.Length();
            speed += Projectile.ai[1];
            Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * speed;
        }

        public override void OnKill(int timeLeft)
        {
            FargoSoulsUtil.HeartDust(Projectile.Center, Projectile.rotation + MathHelper.PiOver2);
            SoundEngine.PlaySound(FargosSoundRegistry.DeviHeartExplosion with { MaxInstances = 0, Volume = 0.33f }, Projectile.Center);

            for (int i = 0; i < 10; i++)
            {
                Vector2 pos = Projectile.Center;
                Color fireColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat());
                FireParticle fire = new(pos, 1f * Main.rand.NextVector2Circular(4, 4), fireColor, 8 * (int)(Main.rand.Next(25, 40)), 0.5f * Main.rand.NextFloat(0.25f, 0.75f), invertOpacity: true);
                fire.Spawn();

                fireColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat());
                var part = new SmokeCloudParticle(pos,  0.1f * Main.rand.NextVector2Circular(2, 2), fireColor, 60, 0.25f * Projectile.scale, 1f);
                part.Spawn();
            }
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>()))
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.UnitX.RotatedBy(Projectile.rotation + (float)Math.PI / 2 * i),
                            ModContent.ProjectileType<DeviDeathray>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            if (Projectile.GetSourceNPC() != null)
                target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[2] == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 vec = Vector2.UnitX.RotatedBy(Projectile.rotation + (float)Math.PI / 2 * i);
                    Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                    float opacity = 1f * (1f - Projectile.timeLeft / 80f);
                    Main.EntitySpriteDraw(line.Value, Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), null, Color.LightPink * opacity * 0.3f, vec.ToRotation(), new Vector2(0, line.Height() * 0.5f),
                        new Vector2(0.2f * opacity, Projectile.scale * 2 * opacity), SpriteEffects.None);
                }
            }


            return base.PreDraw(ref lightColor);
        }
    }
}