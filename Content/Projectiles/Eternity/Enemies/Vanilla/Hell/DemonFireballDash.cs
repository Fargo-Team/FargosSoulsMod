using System;
using System.Collections.Generic;
using FargowiltasSouls.Common.Graphics.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell
{
    public class DemonFireballDash : ModProjectile
    {
        public const int TrailLength = 10;
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.DD2BetsyFireball);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = TrailLength;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.DD2BetsyFireball);
            Projectile.width = Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 5;
            Projectile.Opacity = 0;
            Projectile.scale = 1f;

            Projectile.hide = true;
        }
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float GrowTime => ref Projectile.ai[1];
        public ref float Lifetime => ref Projectile.ai[2];
        public ref float Timer => ref Projectile.localAI[0];
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.scale = 0.1f;
            Projectile.Opacity = 0;
        }
        public override void AI()
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }
            if (Main.npc[npcIndex] is not NPC npc || !npc.TypeAlive([NPCID.Demon, NPCID.VoodooDemon]))
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = npc.Center;

            if (Timer < GrowTime)
                Projectile.scale = MathHelper.SmoothStep(0, 1.5f, MathF.Pow(Timer / GrowTime, 0.25f));
            if (Timer >= Lifetime - 10)
            {
                Projectile.scale = MathHelper.Lerp(Projectile.scale, 0, 0.05f);
                if (Timer >= Lifetime)
                {
                    Projectile.Kill();
                    return;
                }
            }
            Timer++;

            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2f;
            if (Projectile.scale < 0.15f)
                Projectile.Opacity = 0f;
            else
                Projectile.Opacity = 1f;

            for (int i = 0; i < 6; i++)
            {
                Color fireColor = Color.Lerp(new(190, 91, 20), new(244, 153, 23), Main.rand.NextFloat()) * 0.7f;
                FireParticle fire = new(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 1.75f, Projectile.height / 1.75f), Main.rand.NextVector2Circular(4, 4) + Projectile.velocity, fireColor, (int)(Main.rand.Next(20, 42)), Main.rand.NextFloat(0.25f, 0.4f), invertOpacity: false);
                fire.Spawn();
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            //target.AddBuff(BuffID.OnFire, 120);
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCs.Add(index);
        }
        //private static Core.WrapperShaderData<ShaderEffect.Projectiles.HellFireballShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            /*float radius = Projectile.width * Projectile.scale / 2;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.WavyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;

            Vector2 auraPos = Projectile.Center;
            var maxOpacity = Projectile.Opacity * 0.7f;

            Shader ??= ShaderEffect.Projectiles.HellFireballShader.CreateAutoloadPass();

            Shader.Parameters.colorMult = 7.35f;
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();


            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);

            Vector2[] anchorPoints = new Vector2[ProjectileID.Sets.TrailCacheLength[Type]];
            float[] opacities = new float[ProjectileID.Sets.TrailCacheLength[Type]];

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                var oldOpacity = maxOpacity * (ProjectileID.Sets.TrailCacheLength[Type] - (float)i) / (float)ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 oldCenter = Projectile.oldPos[i] + Projectile.Size / 2;
                anchorPoints[i] = oldCenter;
                opacities[i] = oldOpacity;
            }

            Shader.Parameters.anchorPoints = anchorPoints;
            Shader.Parameters.opacities = opacities;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);
            Shader.Apply();
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);*/
            return false;
        }
    }
}