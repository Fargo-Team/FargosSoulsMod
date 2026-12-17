using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.WallOfFlesh
{
    public class CursedFlamethrower : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_101";
        public bool scrollDirection;
        public float[] fadeOutPositions =
            [
            0.88f,
            0.92f,
            0.96f,
            0.98f
            ];
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Generic;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 1000;
            Projectile.width = 100;
            Projectile.height = 2000;
            Projectile.hostile = true;
            Projectile.alpha = 0;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.magic = true;
        }
        public override void AI()
        {
            NPC WoF = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.WallofFlesh);
            if (WoF != null )
            {
                if (WoF.direction == -1)
                    scrollDirection = true;
                if (WoF.direction == 1)
                    scrollDirection = false;

                float xDistance = (2500f - 1800f * WoF.GetGlobalNPC<WallofFlesh>().WorldEvilAttackCycleTimer / 240f) * Math.Sign(WoF.velocity.X);
                Vector2 Center = new(WoF.Center.X + xDistance, WoF.Center.Y);
                Projectile.Center = Center + Vector2.UnitY;

                if (MathF.Abs(Projectile.Center.X - WoF.Center.X) < 800)
                {
                    fadeOutPositions[0] += 0.001f;
                    fadeOutPositions[1] += 0.001f;
                }
                if (MathF.Abs(Projectile.Center.X - WoF.Center.X) < 720)
                {
                    fadeOutPositions[2] += 0.001f;
                    fadeOutPositions[3] += 0.001f;
                }
                if (MathF.Abs(Projectile.Center.X - WoF.Center.X) < 700)
                {
                    Projectile.Kill();
                }
            }
        }
        public override bool? CanCutTiles()
        {
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.CursedInferno, 300, true);
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.CursedFlameWallShader.Parameters>? Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.SmokyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Shader ??= ShaderEffect.Projectiles.CursedFlameWallShader.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.center = Projectile.Center;
            Shader.Parameters.direction = scrollDirection;
            Shader.Parameters.softEdgeStart = fadeOutPositions[0];
            Shader.Parameters.softEdgeEnd = fadeOutPositions[1];
            Shader.Parameters.hardEdgeStart = fadeOutPositions[2];
            Shader.Parameters.hardEdgeEnd = fadeOutPositions[3];
            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Shader.Apply();

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}