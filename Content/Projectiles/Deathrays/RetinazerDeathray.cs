using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class RetinazerDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public RetinazerDeathray() : base(240) { }
        private float laserSpeed = 0.01f;
        private float laserAccel = 0.1f;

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
            if (WorldSavingSystem.MasochistModeReal)
            {
                maxScale = 5f;
                FargoSoulsUtil.ScreenshakeRumble(6);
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
        public virtual float WidthFunction(float x)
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

            List<Vector2> laserPositions = Projectile.GetLaserControlPoints(12, drawDistance);

            FargoSoulsUtil.RenderTrail(laserPositions.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Deathray.Shader, 50, BlendState.AlphaBlend);
            return false;
        }
    }
}