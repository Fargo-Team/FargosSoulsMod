 


using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantHeal : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 1800;
            //Projectile.hostile = true;
            Projectile.scale = 0.8f;

            Projectile.FargoSouls().TimeFreezeImmune = true;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                if (Projectile.localAI[1] == 0)
                {
                    Projectile.localAI[1] = Main.rand.NextFloat(MathHelper.ToRadians(1f)) * (Main.rand.NextBool() ? 1 : -1);
                    Projectile.netUpdate = true;
                }

                Projectile.velocity = Vector2.Normalize(Projectile.velocity).RotatedBy(Projectile.localAI[1]) * (Projectile.velocity.Length() - Projectile.ai[1]);

                if (Projectile.velocity.Length() < 0.01f)
                {
                    Projectile.localAI[0] = 1;
                    Projectile.netUpdate = true;
                }
            }
            else if (Projectile.localAI[0] == 1)
            {
                for (int i = 0; i < 2; i++) //make up for real spectre bolt having 3 extraUpdates
                {
                    Projectile.position += Projectile.velocity;

                    Vector2 change = Vector2.Normalize(Projectile.velocity) * 5f;
                    Projectile.velocity = (Projectile.velocity * 29f + change).RotatedBy(Projectile.localAI[1] * 3) / 30f;
                }

                if (Projectile.velocity.Length() > 4.5f)
                {
                    Projectile.localAI[0] = 2;
                    Projectile.netUpdate = true;

                    Projectile.timeLeft = 180 * 2; //compensating for extraUpdates
                }
            }
            else
            {
                Projectile.extraUpdates = 1;

                int ai0 = (int)Math.Abs(Projectile.ai[0]);
                bool feedPlayer = Projectile.ai[0] < 0;
                if (feedPlayer)
                {
                    ai0 -= 1;

                    if (WorldSavingSystem.MasochistModeReal)
                    {
                        Projectile.Kill();
                        return;
                    }
                }

                if (ai0 < 0 || (feedPlayer ? ai0 >= Main.maxPlayers || !Main.player[ai0].active || Main.player[ai0].ghost || Main.player[ai0].dead : ai0 >= Main.maxNPCs || !Main.npc[ai0].active))
                {
                    Projectile.Kill();
                    return;
                }

                Entity target = feedPlayer ? Main.player[ai0] : Main.npc[ai0];

                if (Projectile.Distance(target.Center) < 5f)
                {
                    if (feedPlayer) //die and feed player
                    {
                        if (Main.player[ai0].whoAmI == Main.myPlayer)
                        {
                            Main.player[ai0].ClearBuff(ModContent.BuffType<MutantFangBuff>());
                            Main.player[ai0].statLife += Projectile.damage;
                            Main.player[ai0].HealEffect(Projectile.damage);
                            if (Main.player[ai0].statLife > Main.player[ai0].statLifeMax2)
                                Main.player[ai0].statLife = Main.player[ai0].statLifeMax2;
                            Projectile.Kill();
                        }
                    }
                    else
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            if (Projectile.damage > 0)
                            {
                                Main.npc[ai0].life += Projectile.damage;
                                Main.npc[ai0].HealEffect(Projectile.damage);
                                if (Main.npc[ai0].life > Main.npc[ai0].lifeMax || Main.npc[ai0].life < 0) //for overflow avoidance
                                    Main.npc[ai0].life = Main.npc[ai0].lifeMax;
                                Main.npc[ai0].netUpdate = true;
                            }
                            Projectile.Kill();
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < 2; i++) //make up for real spectre bolt having 3 extraUpdates
                    {
                        Vector2 change = Projectile.SafeDirectionTo(target.Center) * 5f;
                        Projectile.velocity = (Projectile.velocity * 29f + change) / 30f;
                    }

                    Projectile.position += (target.position - target.oldPosition) / 2;
                }

                for (int i = 0; i < 3; i++) //make up for real spectre bolt having 3 extraUpdates
                {
                    Projectile.position += Projectile.velocity;
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        public override void OnKill(int timeLeft)
        {
            MutantDust.ExplosionDust(3, Projectile.position, Projectile.width, Projectile.height, 1f, velocityMult: 3);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return (new Color(51, 255, 191, 210)) * Projectile.Opacity * 0.8f;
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

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 10);


            Texture2D texture = TextureAssets.Projectile[Type].Value;
            // Draw the base sprite.
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, FargoSoulsUtil.AprilFools ? Color.Orange : Color.Cyan, Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.9f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(FargoSoulsUtil.AprilFools ? Color.Orange : Color.Cyan, Color.Transparent, completionRatio) * 0.7f;
        }
    }
}