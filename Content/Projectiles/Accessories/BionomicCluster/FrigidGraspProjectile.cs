using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.SupremeDeathbringerFairy
{
    public class FrigidGraspProjectile : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.NorthPoleSnowflake);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.NorthPoleSnowflake];
        }
        public static int TravelTime => 6;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = TravelTime;
            Projectile.coldDamage = true;

            Projectile.penetrate = 4;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 60;
        }

        public override void OnSpawn(IEntitySource source)
        {

            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
        }
        public Vector2 Origin = Vector2.Zero;
        public ref float DestinationX => ref Projectile.ai[0];
        public ref float DestinationY => ref Projectile.ai[1];
        public override void AI()
        {
            if (Origin == Vector2.Zero)
            {
                Origin = Projectile.Center;
            }
            var dest = new Point((int)DestinationX, (int)DestinationY);
            var destPos = dest.ToWorldCoordinates();
            Projectile.velocity = (destPos - Origin) / TravelTime;


            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            Projectile.rotation += 0.3f * Projectile.direction;

            var nextPos = (Projectile.Center + Projectile.velocity).ToTileCoordinates();
            if (WorldGen.InWorld(nextPos.X, nextPos.Y) && WorldGen.SolidTile(nextPos))
            {
                Projectile.position -= Projectile.velocity;
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            var pos = Projectile.Center.ToTileCoordinates();
            if (Projectile.owner == Main.myPlayer && WorldGen.PlaceTile(pos.X, pos.Y, 127, mute: false, forced: false, Projectile.owner))
            {
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, pos.X, pos.Y, 127f);
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(200, 200, 200, 25);
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(new(0, 204, 244), Color.Transparent, completionRatio) * 0.7f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.FadedStreak.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
    }
}