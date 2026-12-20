using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.PumpkinMoon
{
    public class PumpkingFireball : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Flamelash;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.tileCollide = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 300;
            Projectile.scale = 1.4f;
            Projectile.hostile = true;

            base.SetDefaults();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire3, 120);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[ProjectileID.Flamelash];

            //forgot this was set to lightdisc when i couldnt figure it out but it looks fine so im not touching it
            //primtrail
            MiscShaderData shader = GameShaders.Misc["LightDisc"];
            shader.UseSaturation(-2.8f);
            shader.UseOpacity(5f);
            shader.Apply(null);
            shader.SetShaderTexture(TextureAssets.Extra[ExtrasID.FlameLashTrailShape]);
            shader.SetShaderTexture2(TextureAssets.Extra[ExtrasID.FlameLashTrailErosion]);
            _strip.PrepareStrip(Projectile.oldPos, Projectile.oldRot, ColorFunction, WidthFunction, -Main.screenPosition + Projectile.Size / 2, null, true);
            _strip.DrawTrail();
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            //ArmorShaderData shader2 = GameShaders.Armor.GetShaderFromItemId(ItemID.PurpleDye);
            //shader2.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            Rectangle source = new Rectangle(0, t.Height() / Main.projFrames[ProjectileID.Flamelash] * Projectile.frame, t.Width(), t.Height() / Main.projFrames[ProjectileID.Flamelash]);
            Main.spriteBatch.Draw(t.Value, Projectile.Center - Main.screenPosition, source, lightColor, Projectile.rotation - MathHelper.PiOver2, new Vector2(source.Width / 2, source.Height * 0.6f), Projectile.scale, SpriteEffects.None, 1);

            //disable dye shader
            Main.spriteBatch.ResetToDefault();
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.damage = 0;
            if (Projectile.timeLeft > 20)
            {
                Projectile.timeLeft = 20;
                
            }
            return false;
            return base.OnTileCollide(oldVelocity);
        }
        public override void AI()
        {
            if (Projectile.velocity.Y < 20)
            {
                Projectile.velocity.Y += 0.8f;
            }
            //shrink
            if (Projectile.timeLeft < 20 )
            {
                float x = Projectile.timeLeft / (20f);
                Projectile.scale = MathHelper.Lerp(0, 1, 1 - MathF.Pow(1 - x, 3));
                Projectile.width = Projectile.height = (int)(10 * Projectile.scale);
            }
            Lighting.AddLight(Projectile.Center, new Vector3(1,0.8f,0.5f));
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[ProjectileID.Flamelash])
                {
                    Projectile.frame = 0;
                }
                Projectile.frameCounter = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            //flames of animation go up when not moving like irl fire
            if (Projectile.velocity == Vector2.Zero)
            {
                Projectile.rotation = MathHelper.PiOver2;
            }
            base.AI();
        }
        public VertexStrip _strip = new VertexStrip();
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 1.5f;
            return MathHelper.SmoothStep(baseWidth, 5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.OrangeRed, Color.Yellow, completionRatio);
        }
    }
}
