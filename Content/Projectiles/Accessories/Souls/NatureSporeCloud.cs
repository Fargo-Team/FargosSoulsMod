using Fargowiltas.Common.Configs;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class NatureSporeCloud : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }
        public static int Duration => 240;
        public int Target = -1;
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.scale = 1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Duration;
            Projectile.penetrate = -1;
            Projectile.Opacity = 1f;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float Radius => ref Projectile.ai[1];
        public ref float BuildupMult => ref Projectile.ai[2]; // from 0 to 1
        public ref float HealCooldown => ref Projectile.localAI[1];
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
            if (Target < 0)
            {
                NPC npc = Projectile.FindTargetWithinRange(450, false);
                if (npc != null && npc.Alive())
                {
                    Target = npc.whoAmI;
                    Projectile.netUpdate = true;
                }
            }

            float mult = 1 + BuildupMult;
            if (BuildupMult > 0)
            {
                Projectile.position = Projectile.Center;
                Projectile.scale *= 1 + BuildupMult + 0.75f;
                Projectile.width = (int)(Projectile.width * Projectile.scale);
                Projectile.height = (int)(Projectile.height * Projectile.scale);
                Projectile.Center = Projectile.position;
            }

            for (int i = 0; i < 6 * mult; i++)
            {
                Color color = Main.rand.NextFromList(Color.OrangeRed, Color.LightBlue, Color.DarkBlue, Color.Crimson);
                if (Main.rand.NextBool()) color = Color.DarkOliveGreen;

                if (i % 2 == 0)
                {
                    ParticleSpawnSettings settings = new()
                    {
                        SpawnPosition = Projectile.Center,
                        Velocity = Main.rand.NextVector2Circular(4, 4) * (mult),
                        DrawColor = color,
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
                        Velocity = Main.rand.NextVector2Circular(2, 2) * (mult),
                        DrawColor = color,
                        Scale = Vector2.One * Main.rand.NextFloat(0.6f, 1.4f)*1.5f,
                        Lifetime = Main.rand.Next(40, 80),
                        Rotation = MathHelper.PiOver4
                    };
                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                }
            }

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item65 with { Pitch = -0.5f }, Projectile.Center);
                if (BuildupMult > 0.3f) SoundEngine.PlaySound(SoundID.Item84 with { Pitch = -0.15f }, Projectile.Center);
            }
        }
        public override void AI()
        {
            bool movement = false;
            if (Target < 0) // has no target
            {
                NPC npc = Projectile.FindTargetWithinRange(450, false);
                if (npc != null && npc.Alive())
                {
                    Target = npc.whoAmI;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                NPC npc = Main.npc[Target];
                if (npc != null && npc.Alive())
                {
                    float modifier = 0.3f;
                    Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, npc.Center, Projectile.velocity, modifier, modifier);
                    movement = true;
                }
                else
                    Target = -2;
            }
            if (!movement)
                Projectile.velocity *= 0.94f;
            if (HealCooldown > 0) HealCooldown--;
            if (Timer++ < 10)
                Radius = MathHelper.Lerp(Radius, 1.8f, 0.1f);
            else
            {
                if (Timer < 200)
                    Radius = MathHelper.Lerp(Radius, 1.2f - (Timer / Duration), 0.02f);
                else Radius -= 0.02f;

                if (Radius < 0f) Projectile.Kill();
            }

            if (Main.rand.NextBool(6))
            {
                int mult = (int)Radius + 1;
                int type = Main.rand.NextFromList(DustID.InfernoFork, DustID.Frost, DustID.MushroomSpray, DustID.CrimsonSpray);
                if (Main.rand.NextBool()) type = DustID.JungleSpore;
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width * mult, Projectile.height * mult), type, Scale: 1.5f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return FargoSoulsUtil.CircularHitboxCollision(Projectile.Center, projHitbox.Width / 1.5f * (Radius + 1), targetHitbox);
        }

        private static WrapperShaderData<ShaderEffect.Projectiles.SporeCloudShader.Parameters> SporeCloudShader;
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

            SporeCloudShader ??= ShaderEffect.Projectiles.SporeCloudShader.CreateAutoloadPass();
            SporeCloudShader.Parameters.colorMult = 7.35f;
            SporeCloudShader.Parameters.time = Main.GlobalTimeWrappedHourly;
            SporeCloudShader.Parameters.radius = radius;
            SporeCloudShader.Parameters.anchorPoint = auraPos;
            SporeCloudShader.Parameters.screenPosition = Main.screenPosition;
            SporeCloudShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            SporeCloudShader.Parameters.playerPosition = target.Center;
            SporeCloudShader.Parameters.maxOpacity = maxOpacity;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, SporeCloudShader.Shader, Main.GameViewMatrix.TransformationMatrix);

            SporeCloudShader.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn2, 120);
            target.AddBuff(BuffID.OnFire3, 120);

            Player player = Main.player[Projectile.owner];
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
                return;

            if (player.HasEffect<MoltenEffect>())
            {
                int moltenDebuff = ModContent.BuffType<MoltenAmplifyBuff>();
                if (target.FindBuffIndex(moltenDebuff) == -1)
                    target.AddBuff(moltenDebuff, 20);
            }

            if (player.HasEffect<CrimsonEffect>() && !player.HasBuff(BuffID.PotionSickness) && hit.Damage > 2)
            {
                int heal = 3;
                player.FargoSouls().HealPlayer(heal);
                player.lifeSteal -= heal;
                HealCooldown = 20;
            }

            if (player.HasEffect<RainUmbrellaEffect>())
            {
                player.FargoSouls().RainDRTimer = 60;
            }
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Target);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Target = reader.ReadInt16();
        }
    }
}