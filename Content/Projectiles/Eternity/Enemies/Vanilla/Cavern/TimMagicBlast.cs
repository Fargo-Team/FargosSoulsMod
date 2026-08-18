using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class TimMagicBlast : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_30";

        public ref float State => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.maxPenetrate = -1;
        }

        public override void AI()
        {
            Timer++;
            switch (State)
            {
                case 0:
                    if (Timer >= 60)
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GiantCursedSkullBolt, Scale: 1.4f);
                            d.velocity *= 3;
                            d.noGravity = true;
                            d.fadeIn = 0.5f;
                        }
                        SoundEngine.PlaySound(SoundID.Item104, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                        Projectile.velocity *= 0;
                        Projectile.timeLeft = 240;
                        int mult = 5;
                        Projectile.Resize(Projectile.width * mult, Projectile.height * mult);
                        State = 1;
                        Timer = 0;
                    }
                    else
                    {
                        Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame);
                        d.velocity *= Main.rand.NextFloat(0.4f, 0.6f);
                        d.velocity -= Projectile.velocity * Main.rand.NextFloat(0.6f, 0.8f);
                        d.noGravity = true;
                        d.fadeIn = 0.5f;
                        if (Timer >= 50)
                            Projectile.velocity *= 0.9f;
                    }
                    break;
                case 1:
                    if (Timer <= 20)
                    {
                        Projectile.ai[2] = (Timer * Projectile.width) / 40;
                        Projectile.Opacity = (Timer / 20);
                    }
                    Projectile.velocity *= 0;
                    if (Projectile.timeLeft <= 20)
                    {
                        State = 2;
                        Timer = 0;
                    }
                    break;
                case 2:
                    Projectile.ai[2] = Projectile.width - (Timer * Projectile.width) / 40;
                    Projectile.Opacity = 0.8f - (Timer / 20);
                    break;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (State == 0 && Timer >= 10)
            {
                SoundEngine.PlaySound(SoundID.Item104, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Projectile.velocity *= 0;
                Projectile.timeLeft = 240;
                int mult = 5;
                Projectile.Resize(Projectile.width * mult, Projectile.height * mult);
                State = 1;
                Timer = 0;
                return false;
            }
            return base.OnTileCollide(oldVelocity);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width /= 3;
            height /= 3;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 90);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (State == 0)
            {
                FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
                return false;

            }

            Vector2 auraPos = Projectile.Center;
            float radius = Projectile.ai[2] * 1.3f;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.WavyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity;

            Vector4 darkColor = Color.DarkViolet.ToVector4();
            Vector4 midColor = Color.Purple.ToVector4();
            Vector4 lColor = Color.Pink.ToVector4();


            ManagedShader borderShader = ShaderManager.GetShader("FargowiltasSouls.NatureExplosionTelegraphShader");
            borderShader.TrySetParameter("darkColor", darkColor);
            borderShader.TrySetParameter("midColor", midColor);
            borderShader.TrySetParameter("lightColor", lColor);
            borderShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            borderShader.TrySetParameter("radius", radius);
            borderShader.TrySetParameter("anchorPoint", auraPos);
            borderShader.TrySetParameter("screenPosition", Main.screenPosition);
            borderShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            borderShader.TrySetParameter("maxOpacity", maxOpacity);

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, borderShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}
