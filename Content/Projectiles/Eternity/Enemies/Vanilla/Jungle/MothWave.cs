using System;
using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Jungle
{
    public class MothWave : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
        }

        public ref float AuraSize => ref Projectile.ai[0];
        public ref float RandDebuff => ref Projectile.ai[1];

        public override void AI()
        {
            AuraSize += 10;
            if (AuraSize >= 600)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }

            int debuff = 0;
            float secs = 5;
            switch (RandDebuff)
            {
                case 0: debuff = BuffID.Confused; secs = 7; break;
                case 1: debuff = BuffID.Blackout; secs = 10; break;
                case 2: debuff = BuffID.VortexDebuff; secs = 7; break;
                case 3: debuff = BuffID.Cursed; secs = 3; break;
                case 4: debuff = BuffID.Webbed; secs = 1.5f; break;
                case 5: debuff = ModContent.BuffType<ClippedWingsBuff>(); secs = 8; break;
                case 6: debuff = ModContent.BuffType<SqueakyToyBuff>(); secs = 5; break;
                case 7: debuff = ModContent.BuffType<HexedBuff>(); secs = 5; break;
                case 8: debuff = ModContent.BuffType<MarkedforDeathBuff>(); secs = 12; break;
                case 9: debuff = ModContent.BuffType<BerserkedBuff>(); secs = 9; break;
            }

            if (WorldSavingSystem.MasochistModeReal)
                secs *= 1.5f;

            if (Projectile.alpha == 0)
            {
                foreach (Player p in Main.ActivePlayers)
                {
                    if (p.Alive() && Projectile.Distance(p.Center) < AuraSize && (Projectile.Distance(p.Center) > AuraSize * 0.8f || AuraSize <= 30f) && !p.creativeGodMode && (!p.HasBuff(debuff) || debuff == BuffID.Shimmer))
                    {
                        if (!p.HasBuff(debuff) && !p.buffImmune[debuff])
                            PlayerDust(p);

                        if (!p.HasBuff(debuff) || debuff == BuffID.Shimmer)
                        {
                            FargoSoulsUtil.AddDebuffFixedDuration(p, debuff, (int)(secs * 60));
                            if (debuff == ModContent.BuffType<HexedBuff>())
                                p.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
                        }
                    }
                }

                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(AuraSize, AuraSize), DustID.WitherLightning);
                d.noGravity = true;
                d.noLight = true;
                d.velocity -= d.position.DirectionTo(Projectile.Center) * 8;
            }
        }

        public static void PlayerDust(Player p)
        {
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustPerfect(p.Center + Main.rand.NextVector2CircularEdge(10, 10), DustID.WitherLightning);
                d.noGravity = true;
                d.noLight = true;
                d.velocity -= d.position.DirectionTo(p.Center) * Main.rand.NextFloat(4, 12);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color darkColor = Color.DarkViolet * Projectile.Opacity;
            Color mediumColor = Color.Purple * Projectile.Opacity;
            Color lightColor2 = Color.Magenta * Projectile.Opacity;

            Vector2 auraPos = Projectile.Center;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.WavyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;

            ManagedShader borderShader = ShaderManager.GetShader("FargowiltasSouls.GenericInnerAura");
            borderShader.TrySetParameter("colorMult", 7.35f);
            borderShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            borderShader.TrySetParameter("radius", (int)AuraSize);
            borderShader.TrySetParameter("anchorPoint", auraPos);
            borderShader.TrySetParameter("screenPosition", Main.screenPosition);
            borderShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            borderShader.TrySetParameter("playerPosition", target.Center);
            borderShader.TrySetParameter("maxOpacity", maxOpacity);
            borderShader.TrySetParameter("darkColor", darkColor.ToVector4());
            borderShader.TrySetParameter("midColor", mediumColor.ToVector4());
            borderShader.TrySetParameter("lightColor", lightColor2.ToVector4());
            borderShader.TrySetParameter("opacityAmp", 4f);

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