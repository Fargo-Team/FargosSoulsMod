
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Betsy
{
    internal class BetsyLightningAura : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public override void SetDefaults()
        {
            Projectile.hostile = true;
            Projectile.width = 800;
            Projectile.height = 800;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float dist = targetHitbox.Distance(Projectile.Center);

            if (dist > 2000)
                return false;

            if (dist > 800)
                return true;

            if (Projectile.ai[1] == 1 && Projectile.ai[2] > 180)
            {
                float rotToBetsy = Projectile.Center.AngleTo(Main.npc[(int)Projectile.ai[0]].Center);
                float rotToPlayer = Projectile.Center.AngleTo(targetHitbox.Center());
                if (Math.Abs(rotToBetsy - rotToPlayer) > (MathHelper.PiOver4 / 2f))
                {
                    return true;
                }
            }

            return false;
        }

        public override void AI()
        {
            ref float timer = ref Projectile.ai[2];

            NPC betsy = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.DD2Betsy);
            if (betsy == null)
            {
                Projectile.Kill();
                return;
            }
            betsy.GetGlobalNPC<Content.Bosses.VanillaEternity.Betsy>().heldProj = Projectile.whoAmI;
            int timeToDet = ModeHandler.MasochistMode ? 120 : 180;
            if (Projectile.ai[1] == 1)
            {
                if (timer < 0)
                    timer = 0;

                if (timer == 0)
                {
                    Vector2 pos = betsy.Center + 270 * Vector2.UnitX.RotatedBy(betsy.AngleTo(Projectile.Center));
                    SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaiveImpactGhost with { Pitch = -0.5f }, pos);
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos, Vector2.Zero, ModContent.ProjectileType<BetsyDD2Shield>(), 0, 0, ai0: Projectile.whoAmI);
                    Projectile.netUpdate = true;
                }
                timer++;
                if (timer == timeToDet)
                {
                    foreach (var proj in Main.ActiveProjectiles)
                    {
                        if (proj.type == ModContent.ProjectileType<BetsyDarkMageClone>())
                            proj.Kill();
                    }
                    Projectile.netUpdate = true;
                }

                if (timer > timeToDet)
                {
                    float safeRot = 1.3f * MathHelper.PiOver4;
                    int count = 50;
                    if (timer % 3 == 1 && Main.netMode != NetmodeID.Server)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            float rot = Projectile.AngleTo(betsy.Center) + (safeRot / 2) + Main.rand.NextFloat(0f, MathHelper.TwoPi - (safeRot));
                            float scale = Main._rand.NextFloat(0f, 3f);
                            ElectricSpark.Spawn(Projectile.Center, scale * 25 * Vector2.UnitX.RotatedBy(rot), Color.RoyalBlue, scale, 90);
                        }


                        // toward betsy
                        for (int i = 0; i < 2; i++)
                        {
                            float rot = Projectile.AngleTo(betsy.Center) - (safeRot / 2) + Main.rand.NextFloat(0f, safeRot);
                            float scale = Main._rand.NextFloat(0f, 2f);
                            ElectricSpark.Spawn(Projectile.Center, scale * 6 * Vector2.UnitX.RotatedBy(rot), Color.RoyalBlue, scale, 90);
                        }
                    }

                    if (timer % 2 == 0 && Main.netMode != NetmodeID.Server)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_SkyDragonsFuryShot with { Pitch = -0.2f }, Projectile.Center);
                    }

                }

                if (timer > timeToDet + 180)
                {
                    Projectile.Kill();
                }
            }
            else
            {
                timer--;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(BuffID.Electrified, 180);
        }
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.BetsyLightning.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            NPC betsy = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.DD2Betsy);
            if (betsy == null)
            {
                Projectile.Kill();
                return false;
            }
            Projectile.timeLeft++;

            int timeToDet = ModeHandler.MasochistMode ? 120 : 180;
            float ai2;
            float retractTime = 20;
            if (Projectile.ai[1] == 0)
            {
                ai2 = MathHelper.Lerp(0, 58, (-1) * (180f + Projectile.ai[2]) / 360f);
            }
            else
            {
                if (Projectile.ai[2] > timeToDet)
                {
                    ai2 = 2f * (Projectile.ai[2] - timeToDet);
                }
                else if (Projectile.ai[2] > timeToDet - retractTime)
                {
                    ai2 = MathHelper.Lerp(0, 58, (retractTime - (Projectile.ai[2] - timeToDet + retractTime)) / retractTime);
                }
                else
                {
                    ai2 = 58;
                }
            }
            ai2 = MathHelper.Clamp(ai2, 0, 58);

            Color color = Color.RoyalBlue;
            Vector2 pos = Projectile.Center;

            // aimed to betsy

            float innerRadius = 20 * MathHelper.Min(15, ai2);
            float radius = Projectile.ai[1] == 0 ? 20 * 58 : 20 * ai2;
            float arcWidth = Projectile.ai[1] == 0 ? 0 : MathHelper.Lerp(0, 0.7f * MathHelper.PiOver4, MathHelper.Clamp(Projectile.ai[2] / 90f, 0, 1));

            float arcAngle = Projectile.AngleTo(betsy.Center);
            float opac = Projectile.ai[2] > timeToDet ? 0.35f : MathHelper.Lerp(0f, 0.3f, MathHelper.Clamp(ai2 / 58f, 0, 1));

            var blackTile = TextureAssets.MagicPixel;
            var noise = FargoTexture.Noise.BlurryPerlinNoise.Asset;
            if (!blackTile.IsLoaded || !noise.IsLoaded)
            {
                return false;
            }

            Shader ??= Core.AssetReferences.Assets.Effects.Shaders.BetsyLightning.CreateAutoloadPass();

            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.innerRadius = innerRadius;
            Shader.Parameters.arcAngle = arcAngle.ToRotationVector2();
            Shader.Parameters.arcWidth = arcWidth;
            Shader.Parameters.anchorPoint = pos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = opac;
            Shader.Parameters.color = color.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            float timeSinceDet = Projectile.ai[2] - timeToDet;
            float progress = (timeSinceDet / 60f);
            if (timeSinceDet >= 0 && progress <= 1)
            {
                Filter filter = Filters.Scene["FargowiltasSouls:Shockwave"];

                filter.GetShader().Shader.Parameters["progress"].SetValue(progress);
                filter.GetShader().Shader.Parameters["screenPosition"].SetValue(Main.screenPosition);
                filter.GetShader().Shader.Parameters["screenSize"].SetValue(Main.ScreenSize.ToVector2());
                filter.GetShader().Shader.Parameters["distortStrength"].SetValue(200f);
                filter.GetShader().Shader.Parameters["rippleCount"].SetValue(10f);
                filter.GetShader().Shader.Parameters["rippleSize"].SetValue(10f);
                filter.GetShader().Shader.Parameters["waveSpeed"].SetValue(20f);

                filter.Activate(Projectile.Center);
            }

            return false;
        }
    }
}
