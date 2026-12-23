using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class CoinProjectile : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.CoinProjectile.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 9;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.timeLeft = 40;
            Projectile.penetrate = -1;
            Projectile.idStaticNPCHitCooldown = 30;
            Projectile.usesIDStaticNPCImmunity = true;
        }
        public ref float Variant => ref Projectile.ai[0];
        public Color ColorVariant => Variant switch { 1 => Color.LightGray, 2 => Color.Goldenrod, _ => Color.SaddleBrown };
        public override void AI()
        {
            if (Projectile.ai[2] == 0)
            {
                Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
                Projectile.timeLeft += Main.rand.Next(-8, 9);
                Projectile.ai[2] = 1;
            }

            Projectile.velocity.Y += 0.6f;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (Projectile.numHits >= 5 && Projectile.timeLeft > 10)
                Projectile.timeLeft = 10;

            if (Projectile.timeLeft <= 10)
                Projectile.Opacity -= 1f / 10;

            if (Main.rand.NextBool(6) && Projectile.timeLeft > 5)
            {
                int type = Variant switch { 2 => DustID.GoldCoin, 1 => DustID.SilverCoin, _ => DustID.CopperCoin };
                Dust d = Dust.NewDustDirect(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, type);
                d.velocity *= 0.1f;
                d.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, (ColorVariant * 0.1f).ToVector3());

            Projectile.Animate(4);
        }
        public override bool? CanDamage()
        {
            if (Projectile.numHits > 5)
                return false;
            return Projectile.Opacity >= 1 ? base.CanDamage() : false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X && Math.Abs(oldVelocity.X) > 1f)
            {
                Projectile.velocity.X = oldVelocity.X * -0.9f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y && Math.Abs(oldVelocity.Y) > 1f)
            {
                Projectile.velocity.Y = oldVelocity.Y * -0.9f;
            }
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(3))
            {
                int type = Variant switch { 2 => ItemID.GoldCoin, 1 => ItemID.SilverCoin, _ => ItemID.CopperCoin };
                int i = Item.NewItem(Projectile.InheritSource(Projectile), Projectile.Hitbox, type);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, i, 1f);
            }
        }
        public override bool? CanCutTiles() => false;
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

            var tex = TextureAssets.Projectile[Type].Value;
            int y = tex.Height / Main.projFrames[Type];
            int x = tex.Width / 3;
            Rectangle frame = new((int)Variant * x, Projectile.frame * y, x, y);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: tex, frame: frame);
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            Color lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
            return Projectile.GetAlpha(Color.Lerp(ColorVariant * 0.6f, Color.Transparent, completionRatio) * 0.7f * lightLevel);
        }
    }
}