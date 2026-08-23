using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Betsy
{
    public class BetsyKoboldClone : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_575";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 10;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 60;
            Projectile.tileCollide = true;
            Projectile.frame = 1;
            Projectile.light = 0.5f;
        }

        float Timer = 0;

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Timer = reader.ReadInt32();
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Timer);
        }

        public override void AI()
        {
            Timer++;
            if (Timer % 2 == 0)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Scale: 2f);

            new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity / 2, Color.WhiteSmoke, 60, 0.15f, 1f).Spawn();

            if (Timer == 1)
            {
                Vector2 target = new Vector2(Projectile.ai[1], Projectile.ai[2]);
                Projectile.velocity = 12 * Projectile.Center.SafeDirectionTo(target);
                Projectile.rotation = MathHelper.Pi + Projectile.velocity.ToRotation();
                Projectile.spriteDirection = (int)Projectile.HorizontalDirectionTo(Projectile.Center - Projectile.velocity);
                Projectile.ai[1] = -1;
                Projectile.ai[2] = 0;
            }
            else if (Timer > 10)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                if (Projectile.ai[1] >= 0)
                {
                    if (Projectile.ai[1] < 10)
                    {
                        Projectile.velocity *= 0.9f;
                    }
                    Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.Center.AngleTo(p.Center), 0.04f);
                    int dir = (int)Projectile.HorizontalDirectionTo(Projectile.Center - Projectile.velocity);
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 + (MathHelper.PiOver2 * dir);
                    Projectile.spriteDirection = dir;
                    if (Projectile.ai[1] > 50)
                        Projectile.Kill();
                    Projectile.ai[1]++;
                    return;
                }

                float detectRange = 4f * Projectile.height;
                if (p.Alive())
                {
                    if (Projectile.Distance(p.Center) < detectRange)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.DD2_KoboldFlyerChargeScream, Projectile.Center);
                        Projectile.ai[1] = 0;
                    }
                    else
                    {
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.Center.AngleTo(p.Center), 0.01f);
                        Projectile.velocity.Y = MathF.Max(Projectile.velocity.Y, 4);
                        int dir = (int)Projectile.HorizontalDirectionTo(Projectile.Center - Projectile.velocity);
                        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 + (MathHelper.PiOver2 * dir);
                        Projectile.spriteDirection = dir;
                    }

                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Timer > 10 && Projectile.ai[1] >= 0)
            {
                float timeToExplode = 50;
                float progress = Projectile.ai[1] / timeToExplode;

                Vector2 auraPos = Projectile.Center;
                float radius = Projectile.width * 4 * progress;
                var blackTile = TextureAssets.MagicPixel;
                var diagonalNoise = FargoAssets.WavyNoise;
                if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                    return false;

                var maxOpacity = 0.9f * Projectile.Opacity * progress;

                Vector4 darkColor = Color.Red.ToVector4();
                Vector4 midColor = Color.Orange.ToVector4();
                Vector4 lColor = Color.Yellow.ToVector4();


                ManagedShader borderShader = ShaderManager.GetShader("FargowiltasSouls.NatureExplosionTelegraphShader");
                borderShader.TrySetParameter("darkColor", darkColor);
                borderShader.TrySetParameter("midColor", midColor);
                borderShader.TrySetParameter("lightColor", lColor);
                borderShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
                borderShader.TrySetParameter("radius", radius);
                borderShader.TrySetParameter("anchorPoint", auraPos);
                borderShader.TrySetParameter("screenPosition", Main.screenPosition);
                borderShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
                borderShader.TrySetParameter("maxOpacity", maxOpacity);

                Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, borderShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
                Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
                Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            }

            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.White, 2);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion, Projectile.Center);
            for (int i = 0; i < 4; i++)
            {
                int goreId = Main.rand.NextFromCollection([GoreID.DD2KoboldFlyerT2_1, GoreID.DD2KoboldFlyerT2_2, GoreID.DD2KoboldFlyerT2_3, GoreID.DD2KoboldFlyerT2_4, GoreID.DD2KoboldFlyerT2_5]);
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.UnitY, goreId);
            }
            int sparkDuration = 20;
            float sparkVel = 200f / sparkDuration;
            int amt = 12;
            for (int i = 0; i < amt; i++)
            {
                Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                vel /= 1.2f;
                Vector2 cloudoffset = Main.rand.NextVector2Circular(200f, 200f);
                cloudoffset /= 30;
                var p = new SmokeCloudParticle(Projectile.Center + cloudoffset, vel, Color.WhiteSmoke, 60, 0.5f, 1f);
                p.Spawn();
            }
            if (FargoSoulsUtil.HostCheck)
                Projectile.NewProjectile(Projectile.InheritSource(Projectile), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BetsyFusedSigilProj>(),
                    Projectile.damage, 0f);
        }
    }
}