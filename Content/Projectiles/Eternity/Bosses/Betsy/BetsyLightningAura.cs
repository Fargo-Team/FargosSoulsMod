using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Betsy
{
    internal class BetsyLightningAura : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles", "Empty");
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

            if (dist > 800 || dist < 100)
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

            int timeToDet = WorldSavingSystem.MasochistModeReal ? 120 : 180;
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
                }
                timer++;
                if (timer == timeToDet)
                {
                    foreach (var proj in Main.ActiveProjectiles)
                    {
                        if (proj.type == ModContent.ProjectileType<BetsyDarkMageClone>())
                            proj.Kill();
                    }
                }

                if (timer > timeToDet)
                {
                    float safeRot = 1.3f * MathHelper.PiOver4;
                    int count = 50;
                    if (timer % 3 == 1)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            float rot = Projectile.AngleTo(betsy.Center) + (safeRot / 2) + Main.rand.NextFloat(0f, MathHelper.TwoPi - (safeRot));
                            float scale = Main._rand.NextFloat(0f, 3f);
                            new ElectricSpark(Projectile.Center, scale * 25 * Vector2.UnitX.RotatedBy(rot), Color.RoyalBlue, scale, 90).Spawn();
                        }


                        // toward betsy
                        for (int i = 0; i < 2; i++)
                        {
                            float rot = Projectile.AngleTo(betsy.Center) - (safeRot / 2) + Main.rand.NextFloat(0f, safeRot);
                            float scale = Main._rand.NextFloat(0f, 2f);
                            new ElectricSpark(Projectile.Center, scale * 6 * Vector2.UnitX.RotatedBy(rot), Color.RoyalBlue, scale, 90).Spawn();
                        }
                    }
                    
                    if (timer % 2 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_SkyDragonsFuryShot with { Pitch = -0.2f}, Projectile.Center);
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

        public override bool PreDraw(ref Color lightColor)
        {
            NPC betsy = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.DD2Betsy);
            if (betsy == null)
            {
                Projectile.Kill();
                return false;
            }
            Projectile.timeLeft++;

            int timeToDet = WorldSavingSystem.MasochistModeReal ? 120 : 180;
            float ai2;
            float retractTime = 20;
            if (Projectile.ai[1] == 0)
            {
                ai2 = MathHelper.Lerp(0, 58, (-1)*(180f+Projectile.ai[2]) / 360f);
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
            float arcWidth = Projectile.ai[1] == 0 ? 0 : MathHelper.Lerp(0, 0.7f * MathHelper.PiOver4, LumUtils.Saturate(Projectile.ai[2] / 90f));
            
            float arcAngle = Projectile.AngleTo(betsy.Center);
            float opac = Projectile.ai[2] > timeToDet ? 0.35f : MathHelper.Lerp(0f, 0.3f, LumUtils.Saturate(ai2 / 58f));

            var blackTile = TextureAssets.MagicPixel;
            var noise = FargoAssets.PerlinNoise;
            if (!blackTile.IsLoaded || !noise.IsLoaded)
            {
                return false;
            }

            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BetsyLightning");
            shader.TrySetParameter("colorMult", 7.35f);
            shader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            shader.TrySetParameter("radius", radius);
            shader.TrySetParameter("innerRadius", innerRadius);
            shader.TrySetParameter("arcAngle", arcAngle.ToRotationVector2());
            shader.TrySetParameter("arcWidth", arcWidth);
            shader.TrySetParameter("anchorPoint", pos);
            shader.TrySetParameter("screenPosition", Main.screenPosition);
            shader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            shader.TrySetParameter("maxOpacity", opac);
            shader.TrySetParameter("color", color.ToVector4());
            
            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, shader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            float timeSinceDet = Projectile.ai[2] - timeToDet;
            float progress = (timeSinceDet / 60f);
            if (timeSinceDet >= 0 && progress <= 1)
            {
                ManagedScreenFilter filter = ShaderManager.GetFilter("FargowiltasSouls.Shockwave");
                filter.SetFocusPosition(Projectile.Center);
                filter.TrySetParameter("progress", progress);
                filter.TrySetParameter("screenPosition", Main.screenPosition);
                filter.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
                filter.TrySetParameter("distortStrength", 200f);
                filter.TrySetParameter("rippleCount", 10f);
                filter.TrySetParameter("rippleSize", 10f);
                filter.TrySetParameter("waveSpeed", 20f);

                filter.Activate();

            }

            return false;
        }
    }
}
