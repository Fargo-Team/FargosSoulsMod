using System;
using System.Collections.Generic;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Effects;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class PenetratorBigDeathray : MutantSpecialDeathray
    {
        public PenetratorBigDeathray() : base(60, 1.5f) { }
        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.General;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().TimeFreezeImmune = true;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.hide = true;
            Projectile.penetrate = -1;

            Projectile.GetGlobalProjectile<AttackSpeedScalingGlobalProjectile>().UseAttackSpeedToDoubleHit = true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public Vector2 TipOffset => 9f * Projectile.velocity * Projectile.scale; //offset to look like is at tip proper

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.Distance(FargoSoulsUtil.ClosestPointInHitbox(targetHitbox, Projectile.Center)) < TipOffset.Length() * 2)
                return true;

            return base.Colliding(projHitbox, targetHitbox);
        }

        public override void AI()
        {
            base.AI();

            Player player = Main.player[Projectile.owner];

            if (Main.LocalPlayer.active)
                CameraSystem.StartUniversalScreenshake(6, 5);

            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            Projectile spear = FargoSoulsUtil.ProjectileExists(FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, (int)Projectile.ai[1], ModContent.ProjectileType<PenetratorWand>()));
            if (spear != null)
            {
                Projectile.timeLeft = 2;
                Projectile.velocity = (spear.rotation - MathHelper.ToRadians(135)).ToRotationVector2();
                Projectile.Center = spear.Center + Main.rand.NextVector2Circular(5, 5);

                Projectile.position += Projectile.velocity * 164 * spear.scale * 0.45f; //offset by part of spear's length (wand)

                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
                Projectile.knockBack = player.GetWeaponKnockback(player.HeldItem, player.HeldItem.knockBack);
            }
            else if (++Projectile.localAI[0] > 5) //leeway for mp lag
            {
                Projectile.Kill();
                return;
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

            if (Projectile.localAI[0] == maxTime / 2)
            {
                if (Projectile.owner == Main.myPlayer && !(player.controlUseTile && player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed && player.HeldItem.type == ModContent.ItemType<Items.Weapons.FinalUpgrades.Penetrator>()))
                    Projectile.localAI[0] += 1f; //if stop firing, proceed to die
                else
                    Projectile.localAI[0] -= 1f; //otherwise, stay (also for multiplayer!)
            }
            else
            {
                Projectile.localAI[0] += 1f;
            }

            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 1.5f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }

            Projectile.scale *= spear.scale / 1.3f;
            Projectile.position += TipOffset;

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
            
            Projectile.position -= Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() - 1.57079637f;

            if (++Projectile.ai[0] > 60)
            {
                Projectile.ai[0] = 0;

                SoundEngine.PlaySound(SoundID.Item84 with { Pitch = 0.3f, Volume = 0.8f }, Projectile.Center);

                if (Projectile.owner == Main.myPlayer)
                {
                    const int ringMax = 10;
                    const float speed = 12f;
                    const float rotation = 0.5f;
                    for (int i = 0; i < ringMax; i++)
                    {
                        Vector2 vel = speed * Projectile.velocity.RotatedBy(2 * Math.PI / ringMax * i);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), player.Center, vel, ModContent.ProjectileType<PenetratorSphereRing>(),
                            Projectile.damage, Projectile.knockBack, Projectile.owner, rotation, speed);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), player.Center, vel, ModContent.ProjectileType<PenetratorSphereRing>(),
                            Projectile.damage, Projectile.knockBack, Projectile.owner, -rotation, speed);
                    }
                }
            }
        }

        public override void PostAI()
        {
            base.PostAI();

            Projectile.hide = true;

            if (!Main.dedServ)
            {
                Filter filter = Terraria.Graphics.Effects.Filters.Scene["FargowiltasSouls:FinalSpark"];
                filter.Activate(Vector2.Zero);
                if (SoulConfig.Instance.ForcedFilters && Main.WaveQuality == 0)
                    Main.WaveQuality = 1;
            }
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 1; //balanceing
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 600);
        }

        public override void Particles()
        {
            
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

            List<Vector2> laserPositions = Projectile.GetLaserControlPoints(12, drawDistance);

            FargoSoulsUtil.RenderTrail(laserPositions.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Deathray.Shader, 50, BlendState.AlphaBlend);
            return false;
        }
    }
}