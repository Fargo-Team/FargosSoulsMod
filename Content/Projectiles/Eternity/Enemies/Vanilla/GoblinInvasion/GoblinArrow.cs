 
using FargowiltasSouls.Content.Buffs.Eternity;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    public class GoblinArrow : ModProjectile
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
        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.Techno1Noise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 25);


            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, rotation: Projectile.rotation + MathHelper.PiOver2);
            return false;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            Projectile.velocity.Y += 0.2f;
            if (Main.netMode != NetmodeID.Server && Projectile.ai[1] == 1 && Main.rand.NextBool(5))
            {
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.ShadowbeamStaff);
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
    }
}
