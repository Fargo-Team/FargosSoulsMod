using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class RetinazerDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public static Asset<Texture2D> LightningBoltParticleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.LightningBoltParticle.Asset;
        public RetinazerDeathray() : base(240) { }
        private float laserSpeed = 0.01f;
        private float laserAccel = 0.1f;
        private ParticleRenderer electricityParticleRenderer = new();
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Projectile.hide = true;
            Projectile.tileCollide = false;
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.General;
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], NPCID.Retinazer);
            if (npc != null)
            {
                Vector2 offset = new Vector2(npc.width - 24, 0.5f).RotatedBy(npc.rotation + 1.57079637);
                Projectile.Center = npc.Center + offset;

                if (npc.GetGlobalNPC<Retinazer>().DeathrayState >= 3 && Projectile.localAI[0] < maxTime - 30)
                    Projectile.localAI[0] = maxTime - 30;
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
            float maxScale = 1f;
            if (ModeHandler.MasochistMode)
            {
                maxScale = 5f;
                CameraSystem.StartUniversalScreenshake(6, 5);
            }
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 10f * maxScale;
            if (Projectile.scale > maxScale)
            {
                Projectile.scale = maxScale;
            }
            float num804 = npc.rotation;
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
            Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 2400f, array3);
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

            laserAccel += 0.001f;
            laserSpeed += laserAccel;

            // particles

            ParticleSpawnSettings p = new()
            {
                SpawnPosition = Projectile.Center + Main.rand.Next(drawDistance) * Projectile.velocity,
                Velocity = Vector2.Zero,//new Vector2(MathHelper.Clamp(npc.ai[3], -1, 1) * 20, 0).RotatedBy(npc.rotation),
                DrawColor = Color.Lerp(Color.DarkRed, Color.Red, 0.65f) * 0.7f,
                Lifetime = 5,
                Scale = ModeHandler.MasochistMode ? new Vector2(2f, 2f) : new Vector2(0.5f, 0.5f),
                Rotation = Main.rand.NextFloat(MathHelper.PiOver2)
            }; 

            FadeInOutBackglowParticle particle = GlobalParticlePools.FadeInOutBackglowParticlePool.RequestParticle();
            particle.SetBasicInfo(baseTexture: LightningBoltParticleTexture, maxFramesX: 1, maxFramesY: 4);
            particle.MapSpawnSettings(p);
            particle.ShouldDrawAdditively = p.DrawAdditively ?? true;
            particle.ShouldAdjustToLightingColor = p.AdjustToLightColor ?? false;
            particle.FrameStepY = 4;
            particle.FrameY = Main.rand.Next(4);

            particle.NormalizedFadeInTime = 0.5f;
            particle.NormalizedFadeOutTime = 0.5f;
            particle.FadeEasingFunction = Easing.InOutSine;
            particle.BackingBloomDrawColor = p.DrawColor * 0.65f ?? Color.Red;
            particle.BackingBloomOpacity = 1;
            particle.BackingBloomScale = new Vector2(1.5f, 2);

            electricityParticleRenderer.Update();
            electricityParticleRenderer.Add(particle);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 300);
            target.AddBuff(BuffID.Ichor, 300);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCs.Add(index);
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.RetinazerDeathray.Parameters>? Deathray;
        public float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            float s = 0.08f;
            if (x < s)
                return MathHelper.SmoothStep(width * 0.05f, width, x * 15);
            return width;
        }
        public static Color ColorFunction(float x)
        {
            var col = new Color(255, 212, 212, 255);
            return col;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.Techno1Noise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.Trails.RetinazerDeathray.CreateAutoloadPass();
            Deathray.Parameters.globalTime = laserSpeed;
            Deathray.Parameters.mainColor = new Vector4(0.678f, 0.094f, 0.094f,1);
            Deathray.Parameters.Photosensitive = ClientConfig.Instance.PhotosensitivityMode;

            Deathray.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * drawDistance;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 12; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Deathray.Shader, 20, BlendState.AlphaBlend);

            electricityParticleRenderer.Settings.AnchorPosition = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            electricityParticleRenderer.Draw(Main.spriteBatch);

            return false;
        }
    }
}