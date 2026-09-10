using Fargowiltas.Content.Projectiles;
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantQueenSlime : ModProjectile, ILocalizedModType
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureNPC(NPCID.QueenSlimeBoss);
        public ref float WingTimer => ref Projectile.ai[1];
        public ref float WingFrame => ref Projectile.ai[2];

        private NPC mutant => Main.npc[(int)Projectile.ai[0]];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.npcFrameCount[NPCID.QueenSlimeBoss];
        }

        public override void SetDefaults()
        {
            Projectile.width = 114;
            Projectile.height = 100;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }
        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (!mutant.active || mutant.ai[0] != 12 || mutant.ai[1] > 460)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = mutant.Center;
            //Projectile.velocity = mutant.velocity;
            /*Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (Projectile.rotation > 0.4f)
                Projectile.rotation = 0.4f;
            if (Projectile.rotation < -0.4f)
                Projectile.rotation = -0.4f;*/

            if (Projectile.Opacity < 1f)
            {
                Projectile.Opacity += 0.025f;
                for (int i = 0; i < 6; i++)
                    SpawnQueenSlimeDust(Projectile.position, Vector2.Zero);
            }

            if (mutant.ai[1] > 60 && mutant.ai[1] < 370 && mutant.ai[1] % 60 > 30)
            {
                for (int i = 0; i < 5; i++)
                    SpawnQueenSlimeDust(Projectile.position, Projectile.velocity * 0.25f);
            }

            if (Projectile.frame < 20)
                Projectile.frame = 20;
            if (Projectile.frameCounter++ >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame > 23)
                    Projectile.frame = 20;
            }
        }

        public void SpawnQueenSlimeDust(Vector2 position, Vector2 velocity, float scale = 1.5f)
        {
            Color color = NPC.AI_121_QueenSlime_GetDustColor();
            color.A = 150;
            Dust spawnUp = Dust.NewDustDirect(position, Projectile.width, Projectile.height, DustID.TintableDust, velocity.X, velocity.Y, 50, color, scale);
            spawnUp.noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath64, Projectile.Center);
            for (int i = 0; i < 50; i++)
                SpawnQueenSlimeDust(Projectile.position, Vector2.Zero, 2f);

            // doesn't work, no idea why
            if (!Main.dedServ)
            {
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(8f, 8f), ModContent.Find<ModGore>(Mod.Name, $"Gore_{GoreID.QueenSlimeWing}").Type);
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(8f, 8f), ModContent.Find<ModGore>(Mod.Name, $"Gore_{GoreID.QueenSlimeWing}").Type);
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(8f, 8f), ModContent.Find<ModGore>(Mod.Name, $"Gore_{GoreID.QueenSlimeCrown}").Type);
            }
        }

        private static MiscShaderData queenSlimeBuffer;
        public override bool PreDraw(ref Color lightColor)
        {
            // If using resprite, change the Queen Slime shader temporarily
            bool resprite = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
            if (resprite)
            {
                queenSlimeBuffer = GameShaders.Misc["QueenSlime"];
                GameShaders.Misc["QueenSlime"] = GameShaders.Misc["FargowiltasSouls:QueenSlime"];
            }

            // Set up draw values
            SpriteEffects sp = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Color baseColor = Lighting.GetColor((int)Projectile.Center.X / 16, (int)(Projectile.Center.Y / 16.0));
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Bottom - Main.screenPosition + Vector2.UnitY * 2f;
            Vector2 shakeMult = Main.rand.NextVector2CircularEdge(4.5f, 4.5f) * Math.Max((mutant.ai[1] - 370) / 90, 0);
            int frameCount = Main.projFrames[Type];
            int frameCounter = Projectile.frame / tex.Height;
            Rectangle frame = tex.Frame(2, 16, frameCounter / frameCount, frameCounter % frameCount);
            frame.Inflate(0, -2);
            Vector2 origin = frame.Size() * new Vector2(0.5f, 1f);
            Color originColor = Color.Lerp(Color.White, baseColor, 0.5f);

            // Draw wings
            if (++WingTimer >= (mutant.ai[1] > 400 ? 10 : 6))
            {
                WingFrame++;
                WingTimer = 0;
                if (WingFrame >= 4)
                {
                    WingFrame = 0;
                }
            }

            Texture2D wing = TextureAssets.Extra[ExtrasID.QueenSlimeWing].Value;
            Rectangle rectangle = wing.Frame(1, 4, 0, (int)WingFrame);
            float wingScale = 0.8f * Projectile.scale;
            for (int i = 0; i < 2; i++)
            {
                float x = i == 1 ? 0f : 1f;
                float xOff = i == 1 ? 2f : 0f;
                SpriteEffects effects = (SpriteEffects)i;

                Vector2 wingOrigin = rectangle.Size() * new Vector2(x, 0.5f);
                Vector2 draw = (Projectile.Center + Vector2.UnitX * xOff).RotatedBy(Projectile.rotation, Projectile.Bottom) - Main.screenPosition;

                float extraRot = MathHelper.Clamp(Projectile.velocity.Y, -6f, 6f) * -0.07f;
                if (i == 0)
                    extraRot *= -1f;

                Main.EntitySpriteDraw(wing, draw + shakeMult, rectangle, originColor * Projectile.Opacity, Projectile.rotation + extraRot, wingOrigin, wingScale, effects, 0f);
            }

            // Draw Queen Slime herself
            GameShaders.Misc["QueenSlime"].Apply();
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.Transform);
            DrawData qs = new(tex, position + shakeMult, frame, Projectile.GetAlpha(originColor), Projectile.rotation, origin, Projectile.scale, sp ^ SpriteEffects.FlipHorizontally);
            GameShaders.Misc["QueenSlime"].Apply(qs);
            qs.Draw(Main.spriteBatch);

            // Draw the crown
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
            Texture2D crown = TextureAssets.Extra[ExtrasID.QueenSlimeCrown].Value;
            Rectangle crownFrame = crown.Frame();
            Vector2 crownOrig = crownFrame.Size() * 0.5f;
            Vector2 crownPos = new Vector2(Projectile.Center.X, Projectile.Top.Y - crownFrame.Bottom + 44f);
            float crownOffset = 0f;
            switch (frameCounter)
            {
                case 20:
                    crownOffset = -14f;
                    break;
                case 21:
                case 23:
                    crownOffset = -18f;
                    break;
                case 22:
                    crownOffset = -22f;
                    break;
                default:
                    break;
            }
            crownPos.Y += crownOffset;
            crownPos = crownPos.RotatedBy(Projectile.rotation, Projectile.Bottom) - Main.screenPosition;
            Main.EntitySpriteDraw(crown, crownPos + shakeMult, crownFrame, originColor * Projectile.Opacity, Projectile.rotation, crownOrig, Projectile.scale, sp ^ SpriteEffects.FlipHorizontally);

            // Reset Queen Slime shader
            if (resprite)
            {
                GameShaders.Misc["QueenSlime"] = queenSlimeBuffer;
            }
            return false;
        }
    }
}
