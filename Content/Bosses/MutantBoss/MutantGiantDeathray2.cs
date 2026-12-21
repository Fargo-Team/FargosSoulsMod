using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantGiantDeathray2 : BaseDeathray
    {
        public MutantGiantDeathray2() : base(600) { }
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;

        public int dustTimer;
        public static bool stall;
        public bool BeBrighter => Projectile.ai[0] > 0f;
        public float CountUp = 0;
        public float CountUpIncrement = 0.03f;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ProjectileID.Sets.DismountsPlayersOnHit[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.netImportant = true;

            Projectile.FargoSouls().TimeFreezeImmune = true;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            if (ModeHandler.MasochistMode)
                maxTime += 180;
        }

        public override bool? CanDamage()
        {
            Projectile.maxPenetrate = 1;
            return Projectile.scale >= 5f;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            writer.Write(Projectile.localAI[0]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            Projectile.localAI[0] = reader.ReadSingle();
        }

        public override void AI()
        {
            base.AI();

            if (Main.LocalPlayer.active)
                CameraSystem.StartUniversalScreenshake(6, 5);

            Projectile.timeLeft = 2;

            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<MutantBoss>());
            if (npc != null)
            {
                Projectile.Center = npc.Center + Main.rand.NextVector2Circular(5, 5) + Vector2.UnitX.RotatedBy(npc.ai[3]) * (npc.ai[0] == -7 ? 100 : 175) * Projectile.scale / 10f;
                if (npc.ai[0] == -7) //death animation, not actual attack
                {
                    maxTime = 255;
                }
                else if (npc.ai[0] == -5) //final spark
                {
                    if (npc.HasValidTarget && Main.player[npc.target].HasBuff<TimeFrozenBuff>())
                        stall = true;

                    if (npc.localAI[2] > 30) //mutant is forcing a despawn
                    {
                        //so this should disappear too
                        if (Projectile.localAI[0] < maxTime - 90)
                            Projectile.localAI[0] = maxTime - 90;
                    }
                    else if (stall)
                    {
                        Projectile.localAI[0] -= 1;
                        Projectile.netUpdate = true;

                        npc.ai[2] -= 1;
                        npc.netUpdate = true;
                    }
                    else if (Main.getGoodWorld && Projectile.localAI[0] > maxTime - 10 && npc.life > 1)
                    {
                        Projectile.localAI[0] -= 1;
                    }
                }
            }
            else
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Siblings/Deviantt/DeviBigDeathray") with { Volume = 1.5f }, Projectile.Center);
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Siblings/Mutant/FinalSpark") with { Volume = 1.5f }, Projectile.Center);
                }
            }
            float num801 = 10f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }

            float scale = stall ? 1f : (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime);
            stall = false;
            Projectile.scale = scale * 7f * num801;
            if (ModeHandler.MasochistMode)
                Projectile.scale *= 5f;

            if (Projectile.scale > num801)
                Projectile.scale = num801;
            //float num804 = Projectile.velocity.ToRotation();
            //num804 += Projectile.ai[0];
            //Projectile.rotation = num804 - 1.57079637f;
            float num804 = npc.ai[3] - 1.57079637f;
            //if (Projectile.ai[0] != 0f) num804 -= (float)Math.PI;
            float oldRot = Projectile.rotation;
            Projectile.rotation = num804;
            num804 += 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 3000f;
            float num807 = 0f;
            int num3;
            for (int num808 = 0; num808 < array3.Length; num808 = num3 + 1)
            {
                num807 += array3[num808];
                num3 = num808;
            }
            num807 /= num805;
            float amount = 0.5f;
            Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], num807, amount);

            if (Projectile.damage > 0 && Main.LocalPlayer.active && Projectile.Colliding(Projectile.Hitbox, Main.LocalPlayer.Hitbox))
            {
                Main.LocalPlayer.immune = false;
                Main.LocalPlayer.immuneTime = 0;
                Main.LocalPlayer.hurtCooldowns[0] = 0;
                Main.LocalPlayer.hurtCooldowns[1] = 0;
            }
        }

        private int hits;

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            base.ModifyHitPlayer(target, ref modifiers);
            modifiers.FinalDamage *= DamageRampup();
            if (hits > 180)
                target.endurance = 0;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.FinalDamage *= DamageRampup();
        }

        private float DamageRampup()
        {
            stall = true;

            hits++;
            int tempHits = hits - 90;
            if (tempHits > 0)
            {
                const float cap = 100000.0f;
                float modifier = (float)Math.Min(Math.Pow(tempHits, 2), cap);
                return modifier;
            }
            else
            {
                return 0.01f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);

            target.immune = false;
            target.immuneTime = 0;
            target.hurtCooldowns[0] = 0;
            target.hurtCooldowns[1] = 0;

            target.velocity = -0.4f * Vector2.UnitY;

            target.FargoSouls().NoUsingItems = 2;
        }
        private static Core.WrapperShaderData<ShaderEffect.FinalSpark.Parameters>? Deathray;
        public float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            float s = 0.1f;
            if (x < s)
                return MathHelper.SmoothStep(0, width, (float)Math.Sqrt(x) * 3);
            return width;
        }
        public static Color ColorFunction(float x)
        {
            var col = new Color(24, 26, 79, 255);
            var col2 = new Color(68, 45, 138, 255);
            return Color.Lerp(col2, col, x * 2);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.SandyNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;
            Main.graphics.GraphicsDevice.Textures[2] = FargoTexture.Noise.CrustNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[2] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.FinalSpark.CreateAutoloadPass();
            Deathray.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Deathray.Parameters.scalingTime = CountUp;
            Deathray.Parameters.laserDirection = Projectile.velocity;
            Deathray.Parameters.screenPosition = Main.screenPosition;

            Deathray.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * drawDistance;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 12; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Deathray.Shader, 50, BlendState.AlphaBlend);
            return false;
        }

    }
}