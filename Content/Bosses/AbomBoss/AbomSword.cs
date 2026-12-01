using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Assets;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomSword : AbomSpecialDeathray
    {
        public AbomSword() : base(300, Length) { }

        public int counter;
        public float timer;
        public bool spawnedHandle;
        public float swordLerp;
        public bool Swinging;

        public static int positionTime => 20;
        public static int startTime => 10;
        public static int windbackTime => ModeHandler.MasochistMode ? 40 : 75;
        public static int slashTimeMaso => 70;
        public static int slashTimeEmode => 70;
        public static int slashTime => ModeHandler.MasochistMode ? slashTimeMaso : slashTimeEmode;

        public bool soundCheck = false;

        public static int Length => 950;

        Vector2 cachedRotation = Vector2.Zero;
        public Vector2 OldCenter;
        public Vector2 OldVelocity;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.FargoSouls().DeletionImmuneRank = 2;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 0;
            Projectile.netImportant = true;

            maxTime = (startTime + windbackTime + slashTime) * Projectile.MaxUpdates * 2;
        }
        public override void AI()
        {
            base.AI();

            OldCenter = Projectile.Center;
            OldVelocity = Projectile.velocity;

            bool slashing = false;
            bool noFire = false;

            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC abom = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<AbomBoss>());
            if (abom == null)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                Projectile.Center = abom.Center;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            float num801 = 1f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * MathF.PI / maxTime) * num801 * 3;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }
            float rotation = Projectile.velocity.ToRotation();
            if (true)
            {
                float windbackStart = startTime;
                float slashFrac = 1f;
                float slashFracTime = (int)(slashTime * slashFrac);
                float slashWaitTime = slashTime - slashFracTime;

                float slashStart = windbackStart + windbackTime;
                float slashEnd = slashStart + slashFracTime;

                float windbackStart2 = slashEnd + startTime + slashWaitTime;
                float slashStart2 = windbackStart2 + windbackTime / 2;
                float slashEnd2 = slashStart2 + slashFracTime;


                timer += 1f / Projectile.MaxUpdates;
                Vector2 slashStartDir = -Vector2.UnitY - Vector2.UnitX * abom.direction * 2f;
                Vector2 slashStartDir2 = Vector2.UnitY - Vector2.UnitX * abom.direction * 2f;

                float slashModifier = 0.05f * 1.05f * 1.4f;

                Projectile.spriteDirection = abom.spriteDirection;
                Swinging = false;

                if (timer == slashStart)
                {
                    if (!Main.dedServ)
                    {
                        //SoundEngine.PlaySound(FargosSoundRegistry.StyxGazer with { Volume = 1.5f }, Projectile.Center);
                        //SoundEngine.PlaySound(FargosSoundRegistry.GenericDeathray, Projectile.Center);
                    }
                }
                if (timer < windbackStart)
                {
                    soundCheck = true;
                }
                else if (timer < slashStart)
                {
                    float progress = (timer - windbackStart) / (slashStart - windbackStart);
                    float originalAngle = -Vector2.UnitY.ToRotation();
                    rotation = originalAngle.AngleTowards(slashStartDir.ToRotation(), MathHelper.SmoothStep(0, 1, progress));
                    swordLerp = progress;
                }
                else if (timer < slashEnd)
                {
                    float progress = (timer - slashStart) / (slashEnd - slashStart);
                    float rotFactor = MathHelper.PiOver2 * slashModifier;
                    float sine = LumUtils.Convert01To010(MathHelper.SmoothStep(0, 1, progress));
                    sine *= sine * sine;
                    rotation += abom.direction * sine * rotFactor;

                    if (progress > 0.33f && soundCheck)
                    {
                        soundCheck = false;
                        SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.5f }, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.5f }, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.Item60 with { Pitch = -1f }, Projectile.Center);
                        SoundEngine.PlaySound(FargosSoundRegistry.GeminiSpaz with { Pitch = -0.7f }, Projectile.Center);
                    }

                    if (progress > 0.2f && progress < 0.75f)
                    {
                        slashing = true;
                    }

                    Swinging = true;

                    cachedRotation = rotation.ToRotationVector2();
                }
                else if (timer < windbackStart2)
                {
                    float progress = (timer - slashEnd) / (windbackStart2 - slashEnd);
                    //rotation = (cachedRotation).RotateTowards(Vector2.UnitY.ToRotation(), MathHelper.SmoothStep(0, 1, progress)).ToRotation();

                    soundCheck = true;
                }
                else if (timer < slashStart2)
                {

                    float progress = (timer - windbackStart2) / (slashStart2 - windbackStart2);
                    rotation = rotation.AngleTowards(slashStartDir2.ToRotation(), 0.025f) * rotation.ToRotationVector2().Length();
                }
                else if (timer < slashEnd2)
                {

                    float progress = (timer - slashStart2) / (slashEnd2 - slashStart2);
                    float rotFactor = MathHelper.PiOver2 * slashModifier;
                    float sine = LumUtils.Convert01To010(MathHelper.SmoothStep(0, 1, progress));
                    sine *= sine * sine;
                    rotation -= abom.direction * sine * rotFactor;

                    if (progress > 0.33f && soundCheck)
                    {
                        soundCheck = false;
                        SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.5f }, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.5f }, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.Item60 with { Pitch = -1f }, Projectile.Center);
                        SoundEngine.PlaySound(FargosSoundRegistry.GeminiSpaz with { Pitch = -0.7f }, Projectile.Center);
                    }

                    Swinging = true;

                    if (progress > 0.2f && progress < 0.75f)
                    {
                        slashing = true;
                    }
                    if (progress > 0.75f)
                        noFire = true;
                }
                else
                    noFire = true;
            }

            Projectile.rotation = rotation - 1.57079637f;
            Projectile.velocity = rotation.ToRotationVector2();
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
                array3[i] = Length;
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
            if (Projectile.localAI[0] % 2 == 0)
            {
                if (!noFire)
                {
                    float fires = 50f * swordLerp;
                    for (int i = 0; i < fires; i++)
                    {
                        float fireScale = Main.rand.NextFloat(0.25f, 1.8f) * 0.8f;
                        Color fireColor = Color.Lerp(darkColor, midColor, Main.rand.NextFloat());


                        float lerper = i + 0.1f;
                        lerper /= fires;
                        lerper = MathF.Pow(lerper, 0.5f);
                        lerper += Main.rand.NextFloat(-0.7f, 0.7f) / fires;
                        Vector2 spawnPos = Projectile.Center + lerper * Projectile.velocity * Length; // pow 0.5 biases towards the edge of the sword
                        spawnPos += Projectile.velocity * 200f;
                        spawnPos += Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1f, 1f) * swordLerp * 10;

                        Vector2 vel = Projectile.velocity.RotatedBy(Math.PI / 2 * -Math.Sign(Projectile.ai[0]));
                        vel *= Main.rand.NextFloat(6, 12f);
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.3f);
                        vel *= 1.3f;

                        FireParticle fire = new(spawnPos, vel, fireColor, (int)(Main.rand.Next(20, 42) * (slashing ? 4 : 1f)), fireScale, invertOpacity: slashing);
                        fire.Spawn();
                    }
                }


                if (slashing)
                {

                    // spark visuals
                    float sparks = 20 * swordLerp;
                    for (int i = 2; i < sparks; i++)
                    {
                        if (Main.rand.NextBool(6))
                        {
                            float lerper = i + Main.rand.NextFloat(-0.7f, 0.7f);
                            Vector2 spawnPos = Projectile.Center + lerper * Projectile.velocity * Length / sparks;
                            Vector2 vel = Projectile.velocity.RotatedBy(Math.PI / 2 * -Math.Sign(Projectile.ai[0]));
                            vel *= Main.rand.NextFloat(6, 12f);
                            vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.3f);
                            ParticleSpawnSettings p = new() { SpawnPosition = spawnPos, Velocity = vel, DrawColor = Color.OrangeRed, Lifetime = Main.rand.Next(20, 40), Scale = new Vector2(0.33f, 1f) * Main.rand.NextFloat(0.8f, 1.6f) };
                            SparkParticleEmitter.SpawnGravitySpark(p, 0.33f);
                            SparkParticleEmitter.SpawnGravitySpark(p with { DrawColor = Color.Yellow * 0.5f }, 0.33f);
                        }
                    }
                    float smoke = 20 * swordLerp;
                    for (int i = 2; i < smoke; i++)
                    {
                        if (Main.rand.NextBool(10))
                        {
                            float lerper = i + Main.rand.NextFloat(-0.7f, 0.7f);
                            Vector2 spawnPos = Projectile.Center + lerper * Projectile.velocity * Length / smoke;
                            Vector2 vel = Projectile.velocity.RotatedBy(Math.PI / 2 * -Math.Sign(Projectile.ai[0]));
                            vel *= Main.rand.NextFloat(2f, 4f);
                            vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.3f);

                            Particle p = new SmokeCloudParticle(spawnPos, vel, Color.Orange, Main.rand.Next(20, 30), Vector2.One / 2f, 1f);
                            p.Spawn();
                        }
                    }
                }
            }

            if (!spawnedHandle)
            {
                spawnedHandle = true;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            var ret = base.Colliding(projHitbox, targetHitbox);
            if (!ret.HasValue || !ret.Value)
            {
                int iter = 20;
                for (int i = 0; i < iter; i++)
                {
                    float lerp = (float)i / iter;
                    Vector2 center = Vector2.Lerp(OldCenter, Projectile.Center, lerp);
                    Vector2 vel = Vector2.Lerp(OldVelocity, Projectile.velocity, lerp);

                    float num6 = 0f;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), center, Projectile.Center + vel * Projectile.localAI[1] * 1.15f, 22f * Projectile.scale * hitboxModifier, ref num6))
                    {
                        return true;
                    }
                }
                
            }
            return ret;
        }
        public override bool? CanDamage()
        {
            if (swordLerp <= 0 || Projectile.scale < 1 || !Swinging)
                return false;
            return base.CanDamage();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.velocity.X = target.Center.X < Main.npc[(int)Projectile.ai[1]].Center.X ? -15f : 15f;
            target.velocity.Y = -10f;

            Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), target.Center + Main.rand.NextVector2Circular(100, 100), Vector2.Zero, ModContent.ProjectileType<AbomBlast>(), 0, 0f, Projectile.owner);

            target.AddBuff(BuffID.Bleeding, 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<AbomFangBuff>(), 240);
        }

        public override Color? GetAlpha(Color lightColor) => null;

        public float WidthFunction(float completionRatio) 
        {
            float widthFactor = MathHelper.Lerp(0.75f, 1f, completionRatio);
            return widthFactor * Projectile.width * Projectile.scale * 1.5f * swordLerp;
        }
        public static Color FromDecimal(double r, double g, double b, double a) => new((int)(r * 255), (int)(g * 255), (int)(b * 255), (int)(a * 255));
        public static readonly Color darkColor = FromDecimal(0.75, 0.36, 0.08, 1);
        public static readonly Color midColor = FromDecimal(0.96, 0.60, 0.09, 1);
        public static readonly Color lightColor = FromDecimal(0.98, 0.95, 0.79, 1);

        public static Color ColorFunction(float x) => darkColor * LumUtils.InverseLerp(1.1f, 0.8f, x);

        public override bool PreDraw(ref Color lightColor)
        {
            DrawStyxGazerDeathray(Projectile, drawDistance * swordLerp * Projectile.scale, WidthFunction);
            return false;
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.PrimitiveBloomShader.Parameters> BloomShader;
        private static Core.WrapperShaderData<ShaderEffect.Trails.FlameSwordShader.Parameters> FlameShader;
        public static void DrawStyxGazerDeathray(Projectile projectile, float drawDistance, Func<float, float> widthFunction, bool drawHandle = true, bool fadeStart = false)
        {
            // This should never happen, but just in case
            if (projectile.velocity == Vector2.Zero)
                return;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            //ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.StyxGazerShader");
            Texture2D hiltTexture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/AbomBoss/AbomSword").Value;

            Vector2 direction = projectile.velocity.SafeNormalize(Vector2.UnitY);
            Vector2 offset = direction * projectile.scale * hiltTexture.Height;
            if (!drawHandle)
                offset = direction;

            // Get the laser positions.
            Vector2 laserStartOffset = direction * -198 * projectile.scale;
            Vector2 laserStart = projectile.Center + offset * 2 + laserStartOffset;
            Vector2 laserEnd = laserStart + direction * drawDistance;

            // Create 8 points that span across the draw distance from the projectile center.

            // This allows the drawing to be pushed back, which is needed due to the shader fading in at the start to avoid
            // sharp lines.
            Vector2 initialDrawPoint = laserStart;
            Vector2[] baseDrawPoints = new Vector2[8];
            for (int i = 0; i < baseDrawPoints.Length; i++)
                baseDrawPoints[i] = Vector2.Lerp(initialDrawPoint, laserEnd, i / (float)(baseDrawPoints.Length - 1f));

            BloomShader ??= ShaderEffect.Trails.PrimitiveBloomShader.CreateAutoloadPass();
            BloomShader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            BloomShader.Parameters.innerGlowIntensity = 0.29f;

            float BloomWidthFunction(float completionRatio)
            {
                float widthFactor = MathHelper.SmoothStep(0.75f, 1f, LumUtils.InverseLerp(0.012f, 0.115f, completionRatio)) * 1.4f;
                return widthFunction(1f) * widthFactor * 1.75f;
            }

            Color BloomColorFunction(float completionRatio)
            {
                float opacity = projectile.Opacity * LumUtils.InverseLerp(1.1f, 0.8f, completionRatio);
                return darkColor * opacity * 0.4f;
            }

            BloomShader.Apply();

            FargoSoulsUtil.RenderTrail(baseDrawPoints, BloomWidthFunction, BloomColorFunction, Vector2.Zero, BloomShader.Shader, 40, BlendState.Additive);

            FlameShader ??= ShaderEffect.Trails.FlameSwordShader.CreateAutoloadPass();
            FlameShader.Parameters.localTime = Main.GlobalTimeWrappedHourly;
            FlameShader.Parameters.glowPower = 2.5f;
            FlameShader.Parameters.glowColor = midColor.ToVector4();
            FlameShader.Parameters.edgeFadeThreshold = 0.1f;

            Main.graphics.GraphicsDevice.Textures[1] = MiscTexturesRegistry.WavyBlotchNoise.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FlameShader.Apply();

            FargoSoulsUtil.RenderTrail(baseDrawPoints, widthFunction, x => projectile.GetAlpha(ColorFunction(x)), Vector2.Zero, FlameShader.Shader, 40, BlendState.Additive);

            /*
            // Set shader parameters. This one takes a fademap and a color.

            // The laser should fade to this in the middle.
            Color brightColor = midColor;
            shader.TrySetParameter("mainColor", brightColor);
            shader.TrySetParameter("fadeStart", fadeStart);
            shader.TrySetParameter("lengthScale", drawDistance / 3000f);

            // GameShaders.Misc["FargoswiltasSouls:MutantDeathray"].UseImage1(); cannot be used due to only accepting vanilla paths.
            Texture2D fademap = FargoAssets.MagmaStreak.Value;
            FargoSoulsUtil.SetTexture1(fademap);
            for (int j = 0; j < 2; j++)
            {
                PrimitiveSettings primSettings = new(widthFunction, x => projectile.GetAlpha(ColorFunction(x)), Shader: shader);
                PrimitiveRenderer.RenderTrail(baseDrawPoints, primSettings, 30);
            }
            */

            if (drawHandle)
            {
                var spef = projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                // glow
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 6f;
                    Color glowColor = darkColor;

                    Main.EntitySpriteDraw(hiltTexture, projectile.Center + offset + afterimageOffset - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), null, projectile.GetAlpha(glowColor),
                        direction.ToRotation() + MathHelper.PiOver2, Vector2.UnitX * hiltTexture.Width / 2, projectile.scale, spef, 0);
                }
                Main.spriteBatch.ResetToDefault();

                Main.EntitySpriteDraw(hiltTexture, projectile.Center + offset - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), null, projectile.GetAlpha(lightColor),
                    direction.ToRotation() + MathHelper.PiOver2, Vector2.UnitX * hiltTexture.Width / 2, projectile.scale, spef, 0);
            }
            else
            {
                Main.spriteBatch.ResetToDefault();
            }
        }
    }
}