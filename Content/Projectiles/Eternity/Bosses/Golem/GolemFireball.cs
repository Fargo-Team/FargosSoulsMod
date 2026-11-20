using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow
{
    public class GolemFireball : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.Fireball);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            Main.projFrames[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
        }

        public override void OnSpawn(IEntitySource source)
        {
            
        }
        public override void AI()
        {

            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = oldVelocity.X * -1;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = oldVelocity.Y * -1;
            }
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Color color = (recolor ? Color.Lerp(Color.Cyan, Color.LightSkyBlue, 0.5f) : Color.OrangeRed);
            return color with { A = 25 };
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Color color = (recolor ? Color.Lerp(Color.Cyan, Color.LightSkyBlue, 0.5f) : Color.OrangeRed);
            return Color.Lerp(color, Color.Transparent, completionRatio) * 0.3f;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = recolor ? FargoTexture.Trails.PixieTrail.Asset.Value : FargoTexture.Trails.MagmaStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

            Texture2D t = recolor ? TextureAssets.Npc[NPCID.DungeonSpirit].Value : TextureAssets.Projectile[Type].Value;
            int sizeY = t.Height / (recolor ? Main.npcFrameCount[NPCID.DungeonSpirit] : 1); //ypos of lower right corner of sprite to draw
            int frameY = recolor ? 2 * sizeY : 0;
            Rectangle rectangle = new(0, frameY, t.Width, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            Color c = recolor ? new Color(200, 200, 200, 0) : Color.White;
            float rot = recolor ? Projectile.velocity.ToRotation() - MathHelper.PiOver2 : Projectile.rotation;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), rectangle, c, rot, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}