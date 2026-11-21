using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosMeteor : ModProjectile
    {
        private bool spawned;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Meteor1);
            Projectile.DamageType = DamageClass.Default;
            Projectile.friendly = false;
            Projectile.hostile = true;

            CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.timeLeft = 120 * Projectile.MaxUpdates;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.width = 24;
            Projectile.height = 24;

            Projectile.aiStyle = 0;
        }
        public ref float Variant => ref Projectile.ai[2];
        public override void AI()
        {
            if (!spawned)
            {
                spawned = true;
                //Projectile.frame = Main.rand.Next(3);
            }

            if (Projectile.localAI[1] == 0)
                Projectile.localAI[1] = Main.rand.NextBool() ? 1 : -1;

            Projectile.rotation += Projectile.localAI[1] * MathHelper.TwoPi / 24f;

            if (++Projectile.localAI[0] % 2 == 1)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Projectile.velocity.X, Projectile.velocity.Y);
                Main.dust[d].noGravity = true;
            }

            if (Main.rand.NextBool(6))
            {
                float rot = Main.rand.NextFloat(MathF.Tau);
                ParticleSpawnSettings p = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = -Projectile.velocity, DrawColor = Color.Gray, Lifetime = 50, Scale = new(0.6f) } ;
                SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.1f, rotationOffset: rot);
            }
        }

        public override void OnKill(int timeLeft) //vanilla explosion code echhhhhhhhhhh
        {
            SoundEngine.PlaySound(SoundID.Item89, Projectile.position);

            Projectile.position = Projectile.Center;
            Projectile.width = (int)(64 * (double)Projectile.scale);
            Projectile.height = (int)(64 * (double)Projectile.scale);
            Projectile.Center = Projectile.position;

            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (FargoSoulsUtil.HostCheck)
            {
                int i = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero,
                    ModContent.ProjectileType<MeteorExplosion>(), 0, 0, Projectile.owner);
                float scale = Projectile.scale / 2f;
                if (i.IsWithinBounds(Main.maxProjectiles))
                {
                    Projectile p = Main.projectile[i];
                    p.position = p.Center;
                    p.scale *= scale;
                    p.width = (int)(p.width * scale);
                    p.height = (int)(p.height * scale);
                    p.Center = p.position;
                }
            }
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (NPC.AnyNPCs(ModContent.NPCType<CosmosChampion>()))
            {
                modifiers.ScalingArmorPenetration += 0.25f;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 120);
            else target.AddBuff(BuffID.OnFire, 300);
            Projectile.timeLeft = 0;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = (Projectile.scale - 0.6f) * Projectile.width * 5f;
            float ratio = MathF.Pow(completionRatio, 1.5f);
            return MathHelper.SmoothStep(baseWidth, 7.7f, ratio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            Color color = Color.Lerp(MeteorEnchantMeatball.OrangeColor, Color.SkyBlue, completionRatio);
            float opacity = 0.7f;
            return color * opacity;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

            MeteorEnchantMeatball.DrawMeteor(Projectile, Texture, false, ref lightColor, 0.5f);
            return false;
        }
    }
}