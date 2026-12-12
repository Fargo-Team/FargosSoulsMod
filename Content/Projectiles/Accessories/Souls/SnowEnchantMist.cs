using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class SnowEnchantMist : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public static int Duration => 240;
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale = 1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Duration;
            Projectile.penetrate = -1;
            Projectile.Opacity = 1f;
            Projectile.coldDamage = true;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float Radius => ref Projectile.ai[1];
        public ref float BuildupMult => ref Projectile.ai[2]; // from 0 to 1
        bool Frost;
        public override bool? CanDamage() => Projectile.Opacity > 0.2f ? null : false;
        public override bool? CanCutTiles() => false;
        public override bool? CanHitNPC(NPC target)
        {
            if (target.lifeMax <= 5 || target.CountsAsACritter || target.friendly)
                return false;
            else return base.CanHitNPC(target);
        }
        public override void OnSpawn(IEntitySource source)
        {
            float mult = BuildupMult + 1;
            if (BuildupMult > 0)
            {
                Projectile.position = Projectile.Center;
                Projectile.scale *= mult;
                Projectile.width = (int)(Projectile.width * Projectile.scale);
                Projectile.height = (int)(Projectile.height * Projectile.scale);
                Projectile.Center = Projectile.position;
            }

            for (int i = 0; i < 2 * mult; i++)
            {
                if (i % 2 == 0)
                {
                    ParticleSpawnSettings settings = new()
                    {
                        SpawnPosition = Projectile.Center,
                        Velocity = Main.rand.NextVector2Circular(2, 2) * (mult*2),
                        DrawColor = Color.LightSkyBlue,
                        Scale = Vector2.One * Main.rand.NextFloat(0.6f, 1f),
                        Lifetime = Main.rand.Next(40, 80),
                        Rotation = 0
                    };
                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                }
                else
                {
                    ParticleSpawnSettings settings = new()
                    {
                        SpawnPosition = Projectile.Center,
                        Velocity = Main.rand.NextVector2Circular(1, 1) * (mult * 2),
                        DrawColor = Color.LightSkyBlue,
                        Scale = Vector2.One * Main.rand.NextFloat(0.6f, 1.4f)*1.5f,
                        Lifetime = Main.rand.Next(40, 80),
                        Rotation = MathHelper.PiOver4
                    };
                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                }
            }

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.DeviIceOrb, Projectile.Center);
                if (BuildupMult > 0.3f) SoundEngine.PlaySound(SoundID.DD2_BookStaffCast, Projectile.Center);
            }

            if (Projectile.owner.IsWithinBounds(Main.maxPlayers) && Main.player[Projectile.owner].HasEffect<FrostEffect>())
                Frost = true;
        }
        public override void AI()
        {
            Timer += 2 - BuildupMult;
            if (Timer < 10)
            {
                Radius = MathHelper.Lerp(Radius, 1.8f, 0.1f);
            }
            else
            {
                if (Timer < 200)
                    Radius = MathHelper.Lerp(Radius, 1.2f - (Timer / Duration), 0.02f);
                else Radius -= 0.02f;

                if (Radius < 0f) Projectile.Kill();
            }
            Projectile.velocity *= 0.94f;

            int mult = (int)Radius + 1;
            if (Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width * mult, Projectile.height * mult), Frost ? DustID.Frost : DustID.SnowSpray, Scale: 1.5f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return FargoSoulsUtil.CircularHitboxCollision(Projectile.Center, projHitbox.Width / 1.5f * (Radius + 1), targetHitbox);
        }

        private static WrapperShaderData<ShaderEffect.Projectiles.SnowMistShader.Parameters> SnowMistShader;
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 auraPos = Projectile.Center;
            float radius = Projectile.width / 2 * Math.Max(Radius, 0);
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.DottedNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity * ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;

            Color darkColor = Frost ? new(40, 109, 217) : new(186, 240, 237);
            Color midColor = Frost ? new(144, 231, 225) : new(219, 244, 255);
            Color liteColor = Frost ? Color.LightSkyBlue : Color.White;

            SnowMistShader ??= ShaderEffect.Projectiles.SnowMistShader.CreateAutoloadPass();

            SnowMistShader.Parameters.colorMult = 7.35f;
            SnowMistShader.Parameters.time = Main.GlobalTimeWrappedHourly;
            SnowMistShader.Parameters.radius = radius;
            SnowMistShader.Parameters.anchorPoint = auraPos;
            SnowMistShader.Parameters.screenPosition = Main.screenPosition;
            SnowMistShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            SnowMistShader.Parameters.playerPosition = target.Center;
            SnowMistShader.Parameters.maxOpacity = maxOpacity;
            SnowMistShader.Parameters.darkColor = darkColor.ToVector4();
            SnowMistShader.Parameters.midColor = midColor.ToVector4();
            SnowMistShader.Parameters.lightColor = liteColor.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, SnowMistShader.Shader, Main.GameViewMatrix.TransformationMatrix);

            SnowMistShader.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.numHits < 5)
                Projectile.damage = (int)Math.Round(Projectile.damage * 0.8);

            int id = Frost ? BuffID.Frostburn2 : BuffID.Frostburn;
            target.AddBuff(id, 120);
        }
    }
}