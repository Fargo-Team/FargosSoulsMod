using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.DubiousCircuitry
{
    public class RemoteScanTelegraph : ModProjectile
    {
        public ref float Timer => ref Projectile.ai[0];

        public ref float ArcAngle => ref Projectile.ai[1];

        public ref float Width => ref Projectile.ai[2];
        public ref float maxTime => ref Projectile.localAI[2];

        private IEntitySource sauce;

        // Can be anything.
        public override string Texture => "Terraria/Images/Extra_" + ExtrasID.MartianProbeScanWave;

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 10000;

        public override void SetDefaults()
        {
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.width = 1;
            Projectile.height = 1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[1]);
            writer.Write(Projectile.localAI[2]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[1] = reader.ReadSingle();
            Projectile.localAI[2] = reader.ReadSingle();
        }
        public override void OnSpawn(IEntitySource source)
        {
            sauce = source;
        }
        public override void AI()
        {
            Player player = Main.player[Main.myPlayer];
            if (maxTime == 0)
                maxTime = Projectile.timeLeft;
            if (player != null)
            {
                Projectile.rotation = MathHelper.PiOver2;
                Vector2 mousePos = Main.MouseWorld;
                mousePos.Y = player.Center.Y - 545f;
                Vector2 distance = mousePos - Projectile.Center;
                Projectile.Center = Projectile.Center + distance;
            }
            Timer++;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                bool dubious = (sauce is EntitySource_ItemUse parent && parent.Item.type == ModContent.ItemType<Items.Accessories.Eternity.DubiousCircuitry>());
                int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, -Vector2.UnitY * 30, ModContent.ProjectileType<RemoteLightning>(), Projectile.damage, 2f, Projectile.owner, Vector2.UnitY.ToRotation(), ai2: dubious ? 1 : 0);
                if (p.IsWithinBounds(Main.maxProjectiles) && dubious)
                {
                    Main.projectile[p].tileCollide = false;
                }
            }
        }
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.DestroyerScanTelegraph.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Color color = Color.Red;
            Vector2 pos = Projectile.Center;
            float timeLerp = MathF.Pow(Projectile.timeLeft / maxTime, 0.5f);
            float radius = 500 + 500 * timeLerp;
            float arcAngle = Projectile.rotation;
            float arcWidth = ArcAngle * timeLerp;
            var blackTile = TextureAssets.MagicPixel;
            var noise = FargoTexture.Noise.Techno1Noise.Asset;
            if (!blackTile.IsLoaded || !noise.IsLoaded)
            {
                return false;
            }

            var maxOpacity = 0.25f;
            float fade = 0.5f;
            if (timeLerp > 1 - fade)
            {
                float fadeinLerp = (timeLerp - (1 - fade)) / fade;
                maxOpacity *= 1 - fadeinLerp;
            }

            Shader ??= Core.AssetReferences.Assets.Effects.Shaders.DestroyerScanTelegraph.CreateAutoloadPass();

            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.arcAngle = arcAngle.ToRotationVector2();
            Shader.Parameters.arcWidth = arcWidth;
            Shader.Parameters.anchorPoint = pos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = maxOpacity;
            Shader.Parameters.color = color.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return false;
        }
    }
}
