using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Betsy
{
    internal class BetsyDarkMageClone : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_565";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.tileCollide = false;
            Projectile.light = 1f;
            Projectile.timeLeft = 1000;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override void AI()
        {
            Projectile.ai[2]++;

            ref float timer = ref Projectile.ai[1];
            timer++;

            Projectile.damage = 0;

            if (!Main.projectile.Any(x => x.Alive() && x.type == ModContent.ProjectileType<BetsyLightningAura>()))
            {
                Projectile.Kill();
                return;
            }

            if (timer <= 30)
            {
                if (Projectile.frameCounter++ > 6)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 4)
                        Projectile.frame = 0;
                }
            }
            else
            {
                if (Projectile.frameCounter++ > 6)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 7)
                        Projectile.frame = 5;
                }
                if (Main.netMode != NetmodeID.Server) {
                    Vector2 sparkDir = Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi);
                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = Projectile.Center + new Vector2(-15 * Projectile.direction, 5) - 3 * sparkDir,
                        Velocity = -3 * sparkDir,
                        DrawColor = Color.Pink * 0.6f,
                        Scale = new(0.2f),
                        Lifetime = 8
                    });
                }
                Vector2 chargeCenter = Projectile.Center - 100 * Vector2.UnitY;
                float scale = MathHelper.Clamp(timer / 240f, 0f, 2f);
                if (timer % 90 == 1)
                {
                    if (Main.netMode != NetmodeID.Server)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.CoffinHandCharge, Projectile.Center);
                        FargoSoulsUtil.DustRing(chargeCenter, 20, DustID.UltraBrightTorch, 3 * scale, scale: scale);
                    }
                    Projectile.ai[2] = -30;
                }

                if (timer % 2 == 0 && Main.netMode != NetmodeID.Server)
                {
                    float r = Main.rand.NextFloat(0f, MathHelper.TwoPi);
                    ElectricSpark.Spawn(chargeCenter + 50 * scale * Vector2.UnitX.RotatedBy(r), -5 * scale * Vector2.UnitX.RotatedBy(r), Color.RoyalBlue, 0.5f * scale, 10);
                }

            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode != NetmodeID.Server) {
                for (int i = 0; i < 5; i++)
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageDeath with { Volume = 2f }, Projectile.Center);
                for (int i = 0; i < 3; i++)
                {
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, 20 * Vector2.UnitY, Main.rand.Next(1009, 1020));
                }
            }
            base.OnKill(timeLeft);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.instance.LoadNPC(NPCID.DD2DarkMageT3);
            Texture2D text = TextureAssets.Npc[NPCID.DD2DarkMageT3].Value;
            Rectangle frame = text.Frame(5, 9, 0, Projectile.frame);
            Vector2 origin2 = frame.Size() / 2;

            Color glowColor = Color.Purple with { A = 0 };
            for (int i = 0; i < 12; i++)
            {
                Vector2 afterImageOffset = 4f * (MathHelper.TwoPi * i / 12f).ToRotationVector2();
                Main.EntitySpriteDraw(text, Projectile.Center - Main.screenPosition + afterImageOffset, frame, glowColor, 0, origin2, Projectile.scale, SpriteEffects.None);
            }

            Main.EntitySpriteDraw(text, Projectile.Center - Main.screenPosition, frame, lightColor * 0.7f, 0, origin2, Projectile.scale, SpriteEffects.None);

            if (Projectile.ai[2] <= 0)
            {
                float speed = 2f * MathF.Floor(Projectile.ai[1] / 60f);

                Filter filter = Filters.Scene["FargowiltasSouls:Shockwave"];

                filter.GetShader().Shader.Parameters["progress"].SetValue((30 + Projectile.ai[2]) / 30f);
                filter.GetShader().Shader.Parameters["screenPosition"].SetValue(Main.screenPosition);
                filter.GetShader().Shader.Parameters["screenSize"].SetValue(Main.ScreenSize.ToVector2());
                filter.GetShader().Shader.Parameters["distortStrength"].SetValue(75f);
                filter.GetShader().Shader.Parameters["rippleCount"].SetValue(2f);
                filter.GetShader().Shader.Parameters["rippleSize"].SetValue(4f);
                filter.GetShader().Shader.Parameters["waveSpeed"].SetValue(speed);

                filter.Activate(Projectile.Center);
            }

            return false;
        }
    }
}
