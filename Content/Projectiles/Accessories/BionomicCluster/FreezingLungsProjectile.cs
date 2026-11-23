using FargowiltasSouls.Assets.Sounds;

using FargowiltasSouls.Content.Bosses.DeviBoss;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.SupremeDeathbringerFairy
{
    public class FreezingLungsProjectile : ModProjectile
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

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos.ToWorldCoordinates(), Vector2.Zero, ModContent.ProjectileType<GuyThatKillsIceBlocks>(), 0, 0f, Projectile.owner, pos.X, pos.Y);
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

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }

    public class GuyThatKillsIceBlocks : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.NorthPoleSnowflake);

        public override void SetDefaults()
        {
            Projectile.width = 1;
            Projectile.height = 1;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 900;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;

            int x = (int)Projectile.ai[0];
            int y = (int)Projectile.ai[1];

            if (Main.tile[x, y].TileType == TileID.MagicalIceBlock)
            {
                WorldGen.KillTile(x, y);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y, 127f);
            }
        }
    }
}