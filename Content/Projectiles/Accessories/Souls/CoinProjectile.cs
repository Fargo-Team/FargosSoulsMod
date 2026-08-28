using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class CoinProjectile : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 9;
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.timeLeft = 40;

            Projectile.Opacity = 1f;
            Projectile.light = 1;
            Projectile.penetrate = -1;

            Projectile.idStaticNPCHitCooldown = 30;
            Projectile.usesIDStaticNPCImmunity = true;

            Projectile.tileCollide = true;
        }
        public ref float Variant => ref Projectile.ai[0];
        public Color ColorVariant => Variant switch { 1 => Color.Silver, 2 => Color.Gold, _ => Color.Orange };
        public override void AI()
        {
            Projectile.velocity.Y += 0.6f;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (Projectile.numHits >= 5 && Projectile.timeLeft > 10)
                Projectile.timeLeft = 10;

            if (Projectile.timeLeft <= 10)
                Projectile.Opacity -= 1f / 10;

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
        public override bool PreDraw(ref Color lightColor)
        {
            var tex = TextureAssets.Projectile[Type].Value;
            int y = tex.Height / Main.projFrames[Type];
            int x = tex.Width / 3;
            Rectangle frame = new((int)Variant * x, Projectile.frame * y, x, y);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: tex, frame: frame);
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Projectile.GetAlpha(Color.Lerp(ColorVariant, Color.Transparent, completionRatio) * 0.7f);
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.FadedStreak.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
    }
}