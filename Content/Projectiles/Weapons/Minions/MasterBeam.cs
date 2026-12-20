using System;
using Fargowiltas.Common.Configs;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class MasterBeam : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.NatureDeathray.KEY;
        public MasterBeam() : base(15, drawDistance: 3600) { }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.General;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;

            Projectile.FargoSouls().CanSplit = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            int byIdentity = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, (int)Projectile.ai[0], ModContent.ProjectileType<TrueEyeMinion>());
            if (byIdentity != -1)
            {
                Projectile.Center = Main.projectile[byIdentity].Center + Vector2.UnitY * 6f + Main.projectile[byIdentity].velocity * 3;
            }
            int target = (int)Projectile.ai[1];
            if (target.IsWithinBounds(Main.maxNPCs) && Main.npc[target] is NPC npc && npc.Alive() && npc.CanBeChasedBy(Projectile))
            {
                Projectile.velocity = Vector2.Normalize(npc.Center - Projectile.Center);
                Projectile.ai[2] = Projectile.Distance(npc.Center);
            }
            if (Projectile.localAI[0] == 0f)
            {
                Vector2 spawnPos = Projectile.Center;
                //SoundEngine.PlaySound(SoundID.Item130 with { Volume = 0.6f, Pitch = 0.5f}, spawnPos);
                SoundEngine.PlaySound(SoundID.DD2_BetsyFlameBreath with { Volume = 0.2f, Pitch = 0.5f }, spawnPos);
            }
            float num801 = 1f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 1f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }
            float num804 = Projectile.velocity.ToRotation();
            Projectile.rotation = num804 - 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = Projectile.ai[0] == 0f ? 6000f : 3000f;
            for (int i = 0; i < array3.Length; i++)
            {
                if (array3[i] > Projectile.ai[2])
                    array3[i] = Projectile.ai[2];
            }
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
        }

        public override void Load()
        {
            DrawAtLayerSystem.OnBeforeNPCs += StartDrawFunc;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.LithoDeathray.Parameters> Shader;
        public static void StartDrawFunc()
        {
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.ModProjectile is MasterBeam m)
                {
                    Main.spriteBatch.Begin();
                    m.DrawFunc();
                    Main.spriteBatch.End();
                }
            }
        }

        public void DrawFunc()
        {
            Shader ??= ShaderEffect.Trails.LithoDeathray.CreateAutoloadPass();

            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.mainColor = Color.Violet.ToVector4();
            Shader.Parameters.secondColor = Color.Cyan.ToVector4();
            Shader.Parameters.realopacity = FargoClientConfig.Instance.TransparentFriendlyProjectiles;

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Shader.Apply();

            // Get the laser end position.
            Vector2 laserEnd = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitY) * Projectile.localAI[1];

            // Create 8 points that span across the draw distance from the projectile center.
            Vector2 initialDrawPoint = Projectile.Center - Projectile.velocity * 5f;
            Vector2[] baseDrawPoints = new Vector2[8];
            for (int i = 0; i < baseDrawPoints.Length; i++)
                baseDrawPoints[i] = Vector2.Lerp(initialDrawPoint, laserEnd, i / (float)(baseDrawPoints.Length - 1f));

            FargoSoulsUtil.RenderTrail(baseDrawPoints, WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 15);
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public float WidthFunction(float _) => Projectile.width * Projectile.scale * 0.6f;
        public static Color ColorFunction(float _) => Color.DarkSlateBlue with { A = 255 };
    }
}