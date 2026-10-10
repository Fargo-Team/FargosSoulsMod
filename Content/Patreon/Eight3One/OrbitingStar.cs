using Fargowiltas;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Eight3One
{
    public class OrbitingStar : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.alpha = 255;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 60;
        }

        public override bool? CanCutTiles() => false;

        public ref float Order => ref Projectile.ai[0];
        public ref float StarIframes => ref Projectile.ai[1];
        public ref float StarHealth => ref Projectile.ai[2];
        public float VisualHitTimer;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (FargoUtils.AnyBossAlive() && !player.FargoSouls().BossAliveLastFrame)
            {
                Projectile.Kill();
                return;
            }
            if (player != null && player.Alive() && player.HasEffect<StargazerEffect>())
            {
                int starCount = 1;
                foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI && p.owner == Projectile.owner))
                {
                    starCount++;
                    if (p.identity > Projectile.identity)
                        p.ai[0]++;
                }

                float distanceFromPlayer = 80;
                float rotation = player.GetCooldown<StargazerEffect>() + MathHelper.Lerp(0, MathHelper.TwoPi, Projectile.ai[0] / starCount);
                Vector2 offset = new Vector2(distanceFromPlayer, 0f).RotatedBy(rotation);
                Vector2 oldCenter = Projectile.Center - offset;
                Vector2 desiredPos = player.Center + offset;
                Projectile.position += Vector2.Lerp(oldCenter, player.Center, 0.5f) - oldCenter;
                Projectile.Center = desiredPos;
                Projectile.rotation = Math.Abs(Projectile.localAI[1]) - MathHelper.PiOver2 / 5f;

                Projectile.ai[0] = 0;

                Projectile.localAI[1] += 0.01f;
                if (Projectile.localAI[1] >= MathHelper.Pi / 5f)
                    Projectile.localAI[1] = -MathHelper.Pi / 5f;

                if (Projectile.timeLeft == ContentSamples.ProjectilesByType[Type].timeLeft) //onspawn
                {
                    for (int i = 0; i < 12; i++)
                    {
                        Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch);
                        d.velocity *= 2;
                        d.noGravity = true;
                    }

                    if (Main.myPlayer == player.whoAmI)
                    {
                        Projectile.localAI[1] = Main.rand.NextFloatDirection() * MathHelper.Pi / 5f;
                        Projectile.netUpdate = true;
                    }
                }
                else Projectile.alpha = 0;
                Projectile.timeLeft = 2;

                if (Main.rand.NextBool(8))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Enchanted_Pink, Alpha: 255);
                    d.velocity /= 2;
                    d.noGravity = true;
                }

                if (StarIframes > 0 && Projectile.IsFinalExtraUpdate())
                    StarIframes--;
                if (VisualHitTimer > 0 && Projectile.IsFinalExtraUpdate())
                    VisualHitTimer--;
                Projectile.frameCounter++;

                if (StarIframes <= 0)
                {
                    foreach (Projectile x in Main.projectile.Where(x => x.active && x.hostile && x.damage > 0 && x.Colliding(x.Hitbox, Projectile.Hitbox) && ProjectileLoader.CanDamage(x) != false && ProjectileLoader.CanHitPlayer(x, player) && FargoSoulsUtil.CanDeleteProjectile(x)))
                    {
                        StarHealth -= x.damage * 2; //compensating for how hostile projs normally deal 2x dmg to players

                        if (StarHealth > 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item50 with { Pitch = -0.5f }, Projectile.Center);
                            SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, Projectile.Center);
                        }
                        for (int i = 0; i < 12; i++)
                            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Enchanted_Pink, Alpha: 150, Scale: 0.8f);
                        x.Kill();
                        StarIframes = 60;
                        VisualHitTimer = 20;
                        break;
                    }
                }

                if (StarHealth <= 0)
                {
                    for (int i = 0; i < 12; i++)
                        Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Enchanted_Pink, Alpha: 150, Scale: 0.8f);

                    for (float i = 0f; i < 2f; i += 0.34f)
                        Dust.NewDustPerfect(Projectile.Center, DustID.FireworksRGB, Vector2.UnitY.RotatedBy(i * MathHelper.TwoPi + Main.rand.NextFloat() * MathHelper.TwoPi * 0.5f) * (4f + Main.rand.NextFloat() * 2f), 150, Color.Lerp(Color.White, Color.HotPink, Main.rand.NextFloat() * 0.5f + 0.5f)).noGravity = true;

                    for (float i = 0f; i < 2f; i += 0.34f)
                        Dust.NewDustPerfect(Projectile.Center, DustID.FireworksRGB, Vector2.UnitY.RotatedBy(i * MathHelper.TwoPi + Main.rand.NextFloat() * MathHelper.TwoPi * 0.5f) * (2f + Main.rand.NextFloat() * 1f), 150, Color.Lerp(Color.White, Color.Purple, Main.rand.NextFloat() * 0.5f + 0.5f)).noGravity = true;

                    SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.5f }, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Shatter with { Pitch = 0.5f }, Projectile.Center);

                    foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == ModContent.ProjectileType<OrbitingStar>() && p.owner == player.whoAmI))
                    {
                        p.ai[1] = 60;
                    }

                    Projectile.Kill();
                }
            }
            else Projectile.Kill();
        }

        public override bool? CanHitNPC(NPC target) => target.damage > 0 && StarIframes == 0 ? base.CanHitNPC(target) : false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            StarHealth -= target.damage;
            if (StarHealth > 0)
            {
                SoundEngine.PlaySound(SoundID.Item50 with { Pitch = -0.5f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, Projectile.Center);
            }
            StarIframes = 60;
            VisualHitTimer = 20;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * (StarIframes > 0 ? 0.5f : 1f);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float scale = MathHelper.Lerp(Projectile.scale, Projectile.scale * 2f, Math.Max(VisualHitTimer / 10f - 1f, 0f));
            float rot = MathHelper.Lerp(Projectile.rotation, Projectile.rotation + MathHelper.TwoPi, VisualHitTimer / 20f);
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), t.Bounds, Projectile.GetAlpha(lightColor), rot, t.Size() / 2, scale, dir);
            return false;
        }
    }
}
