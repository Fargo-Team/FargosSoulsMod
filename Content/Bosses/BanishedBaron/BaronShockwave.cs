using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public class BaronShockwave : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public float Radius => 200 * Projectile.scale;
        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.width = 180;
            Projectile.height = 180;
            Projectile.scale = 0.925f;

            Projectile.timeLeft = 60 * 5;

            Projectile.Opacity = 0f;

            Projectile.hide = true;
        }
        public ref float Telegraph => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float NPCID => ref Projectile.ai[2];
        public override void AI()
        {
            if (Telegraph < 0)
            {
                int npcid = (int)NPCID;
                if (!npcid.IsWithinBounds(Main.maxNPCs))
                {
                    Telegraph = 0;
                    return;
                }
                var npc = Main.npc[npcid];
                if (!npc.TypeAlive<BanishedBaron>())
                {
                    Telegraph = 0;
                    return;
                }
                Projectile.Center = npc.Center + npc.rotation.ToRotationVector2() * npc.width * 0.68f;
                Projectile.rotation = npc.rotation;
                Projectile.velocity = Projectile.rotation.ToRotationVector2() * Projectile.velocity.Length();
                Projectile.Opacity += 0.012f;
                if (Projectile.Opacity > 1)
                    Projectile.Opacity = 1;
                
                Telegraph++;
                return;
            }
            int maxspd = 20;
            float scaler = 0.033f;
            float accel = 1.036f;
            if (Telegraph > 0)
                accel = 0.96f;

            int teleDur = 50;
            if (Telegraph > 0 && Projectile.timeLeft > teleDur)
                Projectile.timeLeft = teleDur;

            

            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 0.1f;
            else
            {
                Projectile.Opacity = 1f;
                if (Projectile.timeLeft <= 30)
                {
                    Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 30f);
                }
            }

            if (Projectile.scale < 8)
                Projectile.scale += scaler;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(Radius * MathF.Sqrt(2));
            Projectile.Center = Projectile.position;

            if (Projectile.velocity.Length() < maxspd)
                Projectile.velocity *= accel;
            else
                Projectile.velocity = Projectile.velocity.ClampLength(0, maxspd);

        }

        public override bool CanHitPlayer(Player target)
        {
            if (Telegraph > 0)
                return false;

            Vector2 basePos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * Radius;

            float radius = Radius;
            float visualWidth = MathF.Sqrt(2 * 50 * 50);
            float circumference = radius * MathF.Tau;
            float fraction = visualWidth / circumference;
            float arcWidth = fraction * MathF.Tau * Projectile.scale;
            arcWidth *= 2.2f;

            float rot = FargoSoulsUtil.RotationDifference(Projectile.velocity, basePos.DirectionTo(target.Center));
            rot = Math.Abs(rot);

            if (rot > arcWidth)
                return false;

            if (target.Distance(basePos) < Radius - 20 && target.Distance(basePos) > Radius * 0.75f)
                return base.CanHitPlayer(target);
            return false;
        }
        public override bool? CanDamage()
        {
            if (Telegraph > 0)
                return false;
            return base.CanDamage();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return false;
            }
            Player player = Main.player[Projectile.owner];
            if (!player.Alive())
            {
                Projectile.Kill();
                return false;
            }
            if (player.whoAmI != Main.myPlayer)
                return false;


            Color darkColor = Color.Blue;
            Color mediumColor = Color.LightBlue;

            if (Projectile.ai[2] == 1)
            {
                darkColor = Color.Gray;
                mediumColor = Color.White;
            }

            float radius = Radius;
            radius *= Projectile.Opacity;

            Vector2 auraPos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * radius;

            float visualWidth = MathF.Sqrt(2 * 50 * 50);
            float circumference = radius * MathF.Tau;
            float fraction = visualWidth / circumference;
            float arcWidth = fraction * MathF.Tau * Projectile.scale;
            arcWidth *= 3f;
            arcWidth *= Projectile.Opacity;

            Vector2 nearbyPosition = Projectile.velocity.SafeNormalize(Vector2.Zero);
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.SandyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity;

            ManagedShader innerShader = ShaderManager.GetShader("FargowiltasSouls.BaronShockwave");
            innerShader.TrySetParameter("colorMult", 7.35f);
            innerShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            innerShader.TrySetParameter("radius", radius);
            innerShader.TrySetParameter("anchorPoint", auraPos);
            innerShader.TrySetParameter("screenPosition", Main.screenPosition);
            innerShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            innerShader.TrySetParameter("nearbyPosition", nearbyPosition);
            innerShader.TrySetParameter("maxOpacity", maxOpacity);
            innerShader.TrySetParameter("darkColor", darkColor.ToVector4());
            innerShader.TrySetParameter("midColor", mediumColor.ToVector4());
            innerShader.TrySetParameter("arcWidth", arcWidth);


            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, innerShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            //Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, outerShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            //Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            //Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}