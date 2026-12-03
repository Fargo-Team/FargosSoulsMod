using System.Collections.Generic;
using Fargowiltas.Common.Configs;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class GladiatorStandard : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.GladiatorStandard.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 74;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 60 * 600;
            Projectile.hide = true;
        }
        ref float hits => ref Projectile.ai[2];
        public override bool? CanDamage()
        {
            return Projectile.velocity != Vector2.Zero && hits < 5; //only while travelling and hasn't hit more than 5 times
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hits++;
        }
        public static int AuraSize(Player player) => 400;
        public override void AI()
        {
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return;
            }
            if (!Main.player[Projectile.owner].Alive())
            {
                Projectile.Kill();
                return;
            }

            //FargoSoulsUtil.AuraDust(Projectile, AuraSize, DustID.GoldCoin);
            if (FargoSoulsUtil.ClosestPointInHitbox(Main.LocalPlayer.Hitbox, Projectile.Center).Distance(Projectile.Center) < AuraSize(Main.player[Projectile.owner]))
            {
                Main.LocalPlayer.AddBuff(ModContent.BuffType<GladiatorBuff>(), 2);
            }

            Projectile.Animate(5);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }


        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            const int rootAmount = 8;
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);
            Collision.HitTiles(Projectile.Bottom, Vector2.Zero, Projectile.width / 2, Projectile.height / 4);
            Projectile.position += Projectile.velocity;
            Projectile.position += Vector2.UnitY * rootAmount;
            Projectile.velocity = Vector2.Zero;

            for (int i = 0; i < 30; i++)
            {
                Dust.NewDustPerfect(Projectile.Bottom + new Vector2(10, 0), Main.rand.NextBool() ? DustID.Marble : DustID.Gold, new Vector2(Main.rand.NextFloat(-3, 3), -Main.rand.NextFloat(2, 8)), Scale: Main.rand.NextFloat(0.75f, 1f));
            }
            Projectile.tileCollide = false;
            return false;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        private static WrapperShaderData<ShaderEffect.Auras.GenericInnerAura.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return true;
            }
            Player player = Main.player[Projectile.owner];
            if (!player.Alive())
            {
                Projectile.Kill();
                return true;
            }
            Color darkColor = Color.DarkGoldenrod;
            Color mediumColor = Color.Goldenrod;
            Color lightColor2 = Color.Lerp(Color.LightGoldenrodYellow, Color.White, 0.35f);

            Vector2 auraPos = Projectile.Center;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.WavyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;

            Shader ??= ShaderEffect.Auras.GenericInnerAura.CreateAutoloadPass();
            Shader.Parameters.colorMult = 7.35f;
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = AuraSize(player);
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.playerPosition = target.Center;
            Shader.Parameters.maxOpacity = maxOpacity;
            Shader.Parameters.darkColor = darkColor.ToVector4();
            Shader.Parameters.midColor = mediumColor.ToVector4();
            Shader.Parameters.lightColor = lightColor2.ToVector4();
            Shader.Parameters.opacityAmp = 1f;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center - new Vector2(TextureAssets.Projectile[Type].Value.Width / 2.9f, 0));
            return false;
        }
    }
}
