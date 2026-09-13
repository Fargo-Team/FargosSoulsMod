using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Text;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Accessories.Forces.TimberForce;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class RuneWizardAura : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override Color? GetAlpha(Color lightColor) => lightColor * Projectile.Opacity;

        public override void SetDefaults()
        {
            Projectile.width = OuterDistance * 8;
            Projectile.height = OuterDistance * 8;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60 * 12;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }
        public int Duration => Devi ? WorldSavingSystem.MasochistModeReal ? 95 : 110 : 60 * 12;
        public int InnerDistance => Devi ? WorldSavingSystem.MasochistModeReal ? 220 : 140 : 80;
        public int OuterDistance => Devi ? 350 : 300;
        public int ExplosionTime => 20;
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float FadeIn => ref Projectile.localAI[2];
        public bool Devi
        {
            get
            {
                int npcIndex = (int)NPCIndex;
                if (!npcIndex.IsWithinBounds(Main.maxNPCs))
                    return false;
                return Main.npc[npcIndex].TypeAlive<DeviBoss>();
            }
        }
        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }
        public override bool CanHitPlayer(Player target)
        {
            if (Projectile.timeLeft <= ExplosionTime)
            {
                float dist = Projectile.Distance(target.Center);
                if (dist < InnerDistance || dist > OuterDistance)
                    return true;
            }
            return false;
        }
        public override void AI()
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }
            NPC npc = Main.npc[npcIndex];
            if (!npc.TypeAlive([NPCID.RuneWizard, ModContent.NPCType<DeviBoss>()]))
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.timeLeft > Duration)
                Projectile.timeLeft = Duration;
            Projectile.Center = npc.Center;

            if (Projectile.timeLeft == ExplosionTime)
            {
                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.Center);
            }

            bool allIn = true;
            foreach (var player in Main.ActivePlayers)
            {
                float dist = Projectile.Distance(player.Center);
                if ((dist < InnerDistance || dist > OuterDistance) && dist < OuterDistance * 4)
                {
                    allIn = false;
                    int d = Dust.NewDust(player.position, player.width, player.height, DustID.Firework_Yellow);
                    Main.dust[d].noGravity = true;
                }
            }

            if (!Devi && Projectile.timeLeft > 90 && Projectile.timeLeft < Duration - 60)
            {
                if (allIn)
                    Projectile.timeLeft = 90;
            }


            if (Projectile.timeLeft == ExplosionTime)
            {
                float amt = 300;
                int rand = 45;
                for (int i = 0; i < amt; i++)
                {
                    float frac = i / amt;
                    Vector2 angle = (frac * MathHelper.TwoPi).ToRotationVector2();
                    int d = Dust.NewDust(Projectile.Center - angle * (InnerDistance - rand) - Vector2.One * rand, 2 * rand, 2 * rand, DustID.Firework_Red);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity = angle.RotatedByRandom(MathHelper.PiOver2 * 0.12f) * (Main.rand.NextBool() ? 0 : Main.rand.NextFloat(0f, 5f));
                    d = Dust.NewDust(Projectile.Center - angle * (OuterDistance + rand * 2) - Vector2.One * rand, 2 * rand, 2 * rand, DustID.Firework_Yellow);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity = -angle.RotatedByRandom(MathHelper.PiOver2 * 0.12f) * Main.rand.NextFloat(0f, 30f);
                }
            }

            if (FadeIn < 1)
                FadeIn += 1f / 30;
            else
                FadeIn = 1;

            Projectile.Opacity += 1f / Duration;
        }

        private static WrapperShaderData<ShaderEffect.Auras.RuneWizardInnerAura.Parameters> RuneWizardInnerAura;
        private static WrapperShaderData<ShaderEffect.Auras.RuneWizardOuterAura.Parameters> RuneWizardOuterAura;
        public override bool PreDraw(ref Color lightColor)
        {
            void FadeToWhite(ref Color input)
            {
                if (Projectile.timeLeft < ExplosionTime)
                    input = Color.Lerp(input, Color.White, (float)Projectile.timeLeft / ExplosionTime);
                else if (Projectile.timeLeft < ExplosionTime + 6)
                    input = Color.Lerp(Color.White, input, (float)(Projectile.timeLeft - ExplosionTime) / 6f);
            }



            Vector2 auraPos = Projectile.Center;

            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.WavyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity * FadeIn * 0.8f;

            float radius = InnerDistance;
            Color darkColor = Color.DarkRed;
            Color mediumColor = Color.Red;
            Color lightColor2 = Color.Lerp(Color.Red, Color.White, 0.35f);

            if (Projectile.timeLeft < ExplosionTime)
            {
                FadeToWhite(ref darkColor);
                FadeToWhite(ref mediumColor);
                FadeToWhite(ref lightColor2);
            }

            RuneWizardInnerAura ??= ShaderEffect.Auras.RuneWizardInnerAura.CreateAutoloadPass();

            RuneWizardInnerAura.Parameters.colorMult = 7.35f;
            RuneWizardInnerAura.Parameters.time = Main.GlobalTimeWrappedHourly;
            RuneWizardInnerAura.Parameters.radius = radius * Projectile.scale;
            RuneWizardInnerAura.Parameters.anchorPoint = auraPos;
            RuneWizardInnerAura.Parameters.screenPosition = Main.screenPosition;
            RuneWizardInnerAura.Parameters.screenSize = Main.ScreenSize.ToVector2();
            RuneWizardInnerAura.Parameters.maxOpacity = maxOpacity;
            RuneWizardInnerAura.Parameters.darkColor = darkColor.ToVector4();
            RuneWizardInnerAura.Parameters.midColor = mediumColor.ToVector4();
            RuneWizardInnerAura.Parameters.lightColor = lightColor2.ToVector4();
            RuneWizardInnerAura.Parameters.opacityAmp = 2.5f;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, RuneWizardInnerAura.Shader, Main.GameViewMatrix.TransformationMatrix);

            RuneWizardInnerAura.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            radius = OuterDistance;
            darkColor = Color.Yellow;
            mediumColor = Color.LightGoldenrodYellow;
            lightColor2 = Color.Lerp(Color.LightGoldenrodYellow, Color.White, 0.35f);


            if (Projectile.timeLeft < ExplosionTime)
            {
                FadeToWhite(ref darkColor);
                FadeToWhite(ref mediumColor);
                FadeToWhite(ref lightColor2);
            }

            RuneWizardOuterAura ??= ShaderEffect.Auras.RuneWizardOuterAura.CreateAutoloadPass();
            RuneWizardOuterAura.Parameters.colorMult = 7.35f;
            RuneWizardOuterAura.Parameters.time = Main.GlobalTimeWrappedHourly;
            RuneWizardOuterAura.Parameters.radius = radius * Projectile.scale;
            RuneWizardOuterAura.Parameters.anchorPoint = auraPos;
            RuneWizardOuterAura.Parameters.screenPosition = Main.screenPosition;
            RuneWizardOuterAura.Parameters.screenSize = Main.ScreenSize.ToVector2();
            RuneWizardOuterAura.Parameters.maxOpacity = maxOpacity;
            RuneWizardOuterAura.Parameters.darkColor = darkColor.ToVector4();
            RuneWizardOuterAura.Parameters.midColor = mediumColor.ToVector4();
            RuneWizardOuterAura.Parameters.lightColor = lightColor2.ToVector4();
            RuneWizardOuterAura.Parameters.opacityAmp = 2.5f;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, RuneWizardOuterAura.Shader, Main.GameViewMatrix.TransformationMatrix);

            RuneWizardOuterAura.Apply();
            rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            float baseRot = MathF.Tau * 0.001f * ++Projectile.localAI[1];
            int amt = 12;
            Texture2D runes = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Misc/RuneWizardRunes").Value;
            int runeSprites = 6;
            int frameWidth = runes.Width / runeSprites;
            for (int i = 0; i < amt; i++)
            {
                int rune = i % runeSprites;
                Rectangle frame = new(frameWidth * rune, 0, frameWidth, runes.Height);
                Vector2 origin = frame.Size() / 2;
                float rotation = baseRot + MathF.Tau * i / amt;

                Vector2 drawOffset = rotation.ToRotationVector2();
                int dist = InnerDistance - runes.Height / 2;
                Main.spriteBatch.UseBlendState(BlendState.Additive);
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                    Color glowColor = Color.White;
                    float opacity = 1f;
                    glowColor *= opacity;
                    float scale = Projectile.scale;
                    Main.EntitySpriteDraw(runes, drawPos + drawOffset * dist + afterimageOffset, frame, Color.White * Projectile.Opacity, rotation + MathF.PI / 2, origin, 1f, SpriteEffects.None, 0);
                }
                Main.spriteBatch.ResetToDefault();
                Main.EntitySpriteDraw(runes, drawPos + drawOffset * dist, frame, Color.White * Projectile.Opacity, rotation + MathF.PI / 2, origin, 1f, SpriteEffects.None, 0);

            }
            amt *= 2;
            baseRot += MathF.PI / amt;
            for (int i = 0; i < amt; i++)
            {
                int rune = i % runeSprites;
                Rectangle frame = new(frameWidth * rune, 0, frameWidth, runes.Height);
                Vector2 origin = frame.Size() / 2;
                float rotation = -baseRot + MathF.Tau * i / amt;

                Vector2 drawOffset = rotation.ToRotationVector2();
                int dist = OuterDistance + runes.Height / 2;
                Main.spriteBatch.UseBlendState(BlendState.Additive);
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                    Color glowColor = Color.White;
                    float opacity = 1f;
                    glowColor *= opacity;
                    float scale = Projectile.scale;
                    Main.EntitySpriteDraw(runes, drawPos + drawOffset * dist + afterimageOffset, frame, Color.White * Projectile.Opacity, rotation + MathF.PI / 2, origin, 1f, SpriteEffects.None, 0);
                }
                Main.spriteBatch.ResetToDefault();
                Main.EntitySpriteDraw(runes, Projectile.Center + drawOffset * dist - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), frame, Color.White * Projectile.Opacity, rotation + MathF.PI / 2, origin, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}
