using FargowiltasSouls.Core;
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

        private bool stabbed;
        private NPC mutant => Main.npc[(int)Projectile.ai[0]];
        private ref float WingTimer => ref Projectile.ai[1];
        private ref float WingFrame => ref Projectile.ai[2];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.npcFrameCount[NPCID.QueenSlimeBoss];
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1500;
        }

        public override void SetDefaults()
        {
            Projectile.width = 130;
            Projectile.height = 100;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }
        public override bool? CanDamage() => Projectile.Opacity < 1f ? false : null;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int clampedX = projHitbox.Center.X - targetHitbox.Center.X;
            int clampedY = projHitbox.Center.Y - targetHitbox.Center.Y;

            if (Math.Abs(clampedX) > targetHitbox.Width / 2)
                clampedX = targetHitbox.Width / 2 * Math.Sign(clampedX);
            if (Math.Abs(clampedY) > targetHitbox.Height / 2)
                clampedY = targetHitbox.Height / 2 * Math.Sign(clampedY);

            int dX = projHitbox.Center.X - targetHitbox.Center.X - clampedX;
            int dY = projHitbox.Center.Y - targetHitbox.Center.Y - clampedY;

            return Math.Sqrt(dX * dX + dY * dY) <= Projectile.width / 2 * Projectile.scale;
        }

        public override void AI()
        {
            // Kill the Queen Slime if Mutant doesn't exist, is in the wrong attack state, or after enough time as a failsafe
            if (!mutant.active || mutant.ai[0] != 12 || mutant.ai[1] > 260)
            {
                Projectile.Kill();
                return;
            }

            // Spawn animation effects
            if (Projectile.Opacity == 0f)
                Projectile.scale = 0f;
            if (Projectile.Opacity < 1f)
            {
                Projectile.Opacity += 0.025f;
                Projectile.scale += 0.025f;
                for (int i = 0; i < 6; i++)
                    SpawnQueenSlimeDust(Projectile.position, Vector2.Zero);
            }

            // Find a Mutant spear to see if getting stabbed by it
            int index = -1;
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.type == ModContent.ProjectileType<MutantSpearDash>())
                {
                    index = p.whoAmI;
                    break;
                }
            }
            if (index != -1 && Main.projectile[index].Colliding(Main.projectile[index].Hitbox, Projectile.Hitbox))
            {
                stabbed = true;
                Projectile.velocity = mutant.velocity;
            }

            // Kill the Queen Slime if it's stabbed and close enough to its target
            if (stabbed && Vector2.DistanceSquared(Projectile.Center, new Vector2(mutant.ai[2], mutant.ai[3])) < 4096f)
            {
                Projectile.Kill();
                return;
            }

            // Growth
            if (mutant.ai[1] >= 70 && mutant.ai[1] <= 110 && mutant.ai[1] % 20 == 10)
                Projectile.scale += 0.265f;

            // Animation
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
            //FargoSoulsUtil.ScreenshakeRumble(7f);
            for (int i = 0; i < 50; i++)
                SpawnQueenSlimeDust(Projectile.position, Vector2.Zero, 2f);

            if (FargoSoulsUtil.HostCheck)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Top, Vector2.Zero, ModContent.ProjectileType<MutantQueenExplosion>(), Projectile.damage, 0f, Projectile.owner);

                for (int i = 0; i < 150; i++)
                {
                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                    float rotation = Main.rand.NextFloat(0.05f, 0.1675f) * Main.rand.NextBool().ToDirectionInt();
                    Vector2 vel = -Vector2.UnitY.RotatedBy(rotation) * Main.rand.NextFloat(37f, 50f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<MutantSlimeSpike>(), Projectile.damage, 0f, Projectile.owner);
                }
            }

            if (!Main.dedServ)
            {
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)), Projectile.velocity.RotatedByRandom(0.25f) * 0.6f, ModContent.Find<ModGore>(Mod.Name, $"Gore_{GoreID.QueenSlimeWing}").Type);
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)), Projectile.velocity.RotatedByRandom(0.25f) * 0.6f, ModContent.Find<ModGore>(Mod.Name, $"Gore_{GoreID.QueenSlimeWing}").Type);
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)), Projectile.velocity.RotatedByRandom(0.25f) * 0.6f, ModContent.Find<ModGore>(Mod.Name, $"Gore_{GoreID.QueenSlimeCrown}").Type, 1.6f);
            }
        }

        private static MiscShaderData queenSlimeBuffer;
        public override bool PreDraw(ref Color lightColor)
        {
            // If using resprite, change the Queen Slime shader temporarily
            bool resprite = ModeHandler.EternityMode && SoulConfig.Instance.BossRecolors;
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
            Vector2 shaker = stabbed ? Vector2.Zero : Main.rand.NextVector2CircularEdge(Math.Max(0f, (Projectile.scale - 1) * 5f), Math.Max(0f, (Projectile.scale - 1) * 5f));
            position += shaker;
            int frameCount = Main.projFrames[Type];
            int frameCounter = Projectile.frame / tex.Height;
            Rectangle frame = tex.Frame(2, 16, frameCounter / frameCount, frameCounter % frameCount);
            frame.Inflate(0, -2);
            Vector2 origin = frame.Size() * new Vector2(0.5f, 1f);
            Color originColor = Color.Lerp(Color.White, baseColor, 0.5f);

            // Draw wings
            if (mutant.ai[1] > 60) // Wings only animate after the spawn animation
            {
                if (++WingTimer >= (stabbed ? 2 : 6)) // Wings animate faster while stabbed
                {
                    WingFrame++;
                    WingTimer = 0;
                    if (WingFrame >= 4)
                    {
                        WingFrame = 0;
                    }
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
                Vector2 draw = (Projectile.Center + Vector2.UnitX * xOff).RotatedBy(Projectile.rotation, Projectile.Bottom) - Main.screenPosition + shaker;

                float extraRot = MathHelper.Clamp(Projectile.velocity.Y, -6f, 6f) * -0.07f;
                if (i == 0)
                    extraRot *= -1f;

                Main.EntitySpriteDraw(wing, draw, rectangle, originColor * Projectile.Opacity, Projectile.rotation + extraRot, wingOrigin, wingScale, effects, 0f);
            }

            // Draw Queen Slime herself
            GameShaders.Misc["QueenSlime"].Apply();
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.Transform);
            DrawData qs = new(tex, position, frame, Projectile.GetAlpha(originColor), Projectile.rotation, origin, Projectile.scale, sp ^ SpriteEffects.FlipHorizontally);
            GameShaders.Misc["QueenSlime"].Apply(qs);
            qs.Draw(Main.spriteBatch);

            // Draw the crown
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
            Texture2D crown = TextureAssets.Extra[ExtrasID.QueenSlimeCrown].Value;
            Rectangle crownFrame = crown.Frame();
            Vector2 crownOrig = crownFrame.Size() * 0.5f;
            Vector2 crownPos = new Vector2(Projectile.Center.X, Projectile.Top.Y - crownFrame.Bottom + 44f + 100f * (1f - Projectile.scale));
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
            crownPos = crownPos.RotatedBy(Projectile.rotation, Projectile.Bottom) - Main.screenPosition + shaker;
            Main.EntitySpriteDraw(crown, crownPos, crownFrame, originColor * Projectile.Opacity, Projectile.rotation, crownOrig, Projectile.scale, sp ^ SpriteEffects.FlipHorizontally);

            // Reset Queen Slime shader
            if (resprite)
            {
                GameShaders.Misc["QueenSlime"] = queenSlimeBuffer;
            }


            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            if (Projectile.scale > 1f)
            {
                Texture2D bloom = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
                Main.EntitySpriteDraw(bloom, Projectile.Top - Main.screenPosition, null, Color.Magenta * (Projectile.scale - 1f), 0f, bloom.Size() * 0.5f, 16f, SpriteEffects.None);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}
