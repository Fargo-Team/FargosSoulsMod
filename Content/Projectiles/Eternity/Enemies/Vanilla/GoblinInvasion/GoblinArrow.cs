using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    public class GoblinArrow : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowHostile;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.tileCollide = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 600;
            Projectile.scale = 1;
            Projectile.hostile = true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, rotation: Projectile.rotation + MathHelper.PiOver2);
            return false;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Player target = Main.player[(int)Projectile.ai[0]];
            if (Projectile.velocity.Y < 0)
            {
                Projectile.velocity.Y += 0.2f;
            }
            Vector2 targetPos = Vector2.Zero;
            if (target != null && target.active && !target.dead && !target.ghost && MathHelper.ToDegrees(Projectile.AngleTo(target.Center)) > 45 && MathHelper.ToDegrees(Projectile.AngleTo(target.Center)) < 135 &&
                (Projectile.Center.X > target.Center.X ? -1 : 1) == (Projectile.velocity.X > 0 ? 1 : -1))
            {
                targetPos = target.Center;
            }else if (Projectile.velocity.Y < 10)
            {
                targetPos = Projectile.Center + new Vector2(0, 20);
            }
            if (Projectile.velocity.Y >= 0 && Projectile.velocity.Length() < 15 && targetPos != Vector2.Zero)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(targetPos) * 20, 0.03f);
            }
            base.AI();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.Center, Projectile.oldVelocity, 1, 1);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            return base.OnTileCollide(oldVelocity);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.ai[1] == 1)
            {
                target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 4 * 60);
            }
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 1.2f;
            return MathHelper.SmoothStep(baseWidth, 2.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            Color color = Color.Gray;
            Color color2 = Color.LightGray;
            if (Projectile.ai[1] == 1)
            {
                color = Color.MediumPurple;
                color2 = Color.DarkViolet;
            }
            return Color.Lerp(color * 0.5f, color2 * 0.5f, completionRatio) * 0.5f;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.Techno1Noise.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 25);

        }
    }
}
