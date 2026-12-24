using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Matthew
{
    [AutoloadBossHead]
    public partial class Matthew : ModNPC
    {
        private static Asset<Texture2D> SmallSparkleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.SmallSparkle.Asset;
        private static Asset<Texture2D> HeartilleryTelegraphShine => AssetReferences.Assets.Effects.LifeStar.Asset;

        #region Variables
        public enum BehaviorStates
        {
            SearchForTarget = -3,
            SpawnAnimation = -2,
            DeathAnimation = -1,
            FlyTowardsPlayer,
            Cooldown,

            Dash,
            Heartillery,
            HeartRainDash,
        }

        public enum AnimationState
        { 
            Idle,
            SpinStart,
            SpinLoop,
            SpinEnd,
            HeartilleryStart,
            HeartilleryLoop,
            HeartilleryEnd,
            Splat,
        }

        public static int AnimationSpeed => 6;
        public static int HitboxSize => 32;

        public bool HasCompletedSpawnAnimation;
        public bool HasCompletedDeathAnimation;
        public Dictionary<BehaviorStates, float> AttackWeightMultipliers = [];

        public Vector2 ShakeVector = Vector2.Zero;
        public Vector2 SquashVector = Vector2.One;
        public float TrailOpacity;
        public int Frame;
        public int CurrentAnimation;
        public int OldAnimation;
        private ParticleRenderer heartilleryParticleRenderer = new();

        public ref float AIState => ref NPC.ai[0];
        public ref float Timer => ref NPC.ai[1];
        public ref float LocalAIState => ref NPC.ai[2];
        public ref float AttackCounter => ref NPC.ai[3];
        #endregion

        public override string Texture => FargoTexture.Content.Bosses.Matthew.Matthew_Bosses.KEY;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 9;
            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.TrailCacheLength[Type] = 16;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPC.AddDebuffImmunities(
            [
                BuffID.Confused
            ]);
            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Position = new Vector2(0f, -20f),
                PortraitPositionYOverride = -40f,
            });
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}"),
            });

            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], quickUnlock: true);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 110;
            NPC.defense = 0;
            NPC.damage = 10;
            NPC.knockBackResist = 0f;

            NPC.width = HitboxSize;
            NPC.height = HitboxSize;

            NPC.npcSlots = 3;
            NPC.rarity = 2;

            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;

            NPC.HitSound = SoundID.NPCHit15;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.value = Item.buyPrice(0, 0, 10);

            // Set attack weight multipliers.
            foreach (BehaviorStates state in Enum.GetValues<BehaviorStates>())
            {
                if (state < BehaviorStates.Dash)
                    continue;
                AttackWeightMultipliers.Add(state, 1f);
            }
        }

        public override void BossHeadSlot(ref int index)
        {
            // hide boss icon while hiding.
            if (AIState == (int)BehaviorStates.SpawnAnimation || AIState == (int)BehaviorStates.DeathAnimation)
                index = -1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(HasCompletedSpawnAnimation);
            writer.Write(HasCompletedDeathAnimation);

            writer.Write(AttackWeightMultipliers.Count);
            foreach (var pair in AttackWeightMultipliers)
            {
                writer.Write((byte)pair.Key);
                writer.Write((byte)pair.Value);
            }

            for (int i = 0; i < NPC.localAI.Length; i++)
                writer.Write(NPC.localAI[i]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            HasCompletedSpawnAnimation = reader.ReadBoolean();
            HasCompletedDeathAnimation = reader.ReadBoolean();

            int attackWeightCount = reader.ReadInt32();
            for (int i = 0; i < attackWeightCount; i++)
                AttackWeightMultipliers[(BehaviorStates)reader.ReadByte()] = (float)reader.ReadByte();

            for (int i = 0; i < NPC.localAI.Length; i++)
                NPC.localAI[i] = reader.ReadSingle();
        }

        public override bool CheckDead()
        {
            if (!HasCompletedDeathAnimation)
            {
                if (!WorldSavingSystem.downedMatthew)
                {
                    WorldSavingSystem.matthewCanSpawn = false;
                    WorldSavingSystem.downedMatthew = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Main.BestiaryTracker.Kills.RegisterKill(NPC);

                SoundEngine.PlaySound(SoundID.NPCHit47.WithPitchOffset(0.12f).WithVolume(1.2f), NPC.Center);
                NPC.life = NPC.lifeMax;
                NPC.damage = 0;
                NPC.dontTakeDamage = true;
                NPC.noTileCollide = false;
                NPC.noGravity = false;
                NPC.ShowNameOnHover = false;
                HasCompletedDeathAnimation = true;

                float xSpeed = 6f * -(NPC.velocity.X > 0f).ToDirectionInt() * (MathHelper.Clamp(MathF.Abs(NPC.velocity.X), 1f, 5f) / 5f);
                NPC.velocity = new Vector2(xSpeed, -8f);

                SwitchBehaviorState(BehaviorStates.DeathAnimation);
                return false;
            }
            return true;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            Vector2 hitSquish = new Vector2(-0.2f, 0.2f);
            Vector2 hitSquash = new Vector2(0.2f, -0.2f);
            SquashVector += Main.rand.NextFromCollection([hitSquish, hitSquash]);
        }

        #region Drawing and Animation
        public override void FindFrame(int frameHeight)
        {
            int frameWidth = 56;

            int width = frameWidth;
            int height = frameHeight;

            var rect = new Rectangle(0, 0, width, height);

            int frameCount = Main.projFrames[Type];
            int fps = 10;
            bool loop = true;

            switch ((AnimationState)CurrentAnimation)
            {
                case AnimationState.Idle: // floating
                    {
                        frameCount = 6;
                    }
                    break;
                case AnimationState.SpinStart: // spin start
                    {
                        frameCount = 4;
                        loop = false;
                    }
                    break;
                case AnimationState.SpinLoop: // spin loop
                    {
                        frameCount = 5;
                    }
                    break;
                case AnimationState.SpinEnd: // spin end
                    {
                        loop = false;
                    }
                    break;
                case AnimationState.HeartilleryStart: // shot start
                    {
                        loop = false;
                        frameCount = 8;
                    }
                    break;
                case AnimationState.HeartilleryLoop: // shot loop
                    {
                        frameCount = 3;
                    }
                    break;
                case AnimationState.HeartilleryEnd: // shot end
                    {
                        frameCount = 4;
                        break;
                    }
                case AnimationState.Splat: // flat
                    {
                        frameCount = 1;
                        loop = false;
                    }
                    break;
            }

            if (OldAnimation != CurrentAnimation)
            {
                OldAnimation = CurrentAnimation;
                Frame = 0;
                NPC.frameCounter = 0;
            }

            float fpf = 60f / fps; // frames (time unit) per frame (animation)
            if (++NPC.frameCounter >= fpf)
            {
                NPC.frameCounter = 0;
                if (++Frame >= frameCount)
                {
                    if (loop)
                        Frame = 0;
                    else
                        Frame = frameCount - 1;
                }
            }
            rect.X = CurrentAnimation * width;
            rect.Y = Frame * height;
            NPC.frame = rect;
        }

        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
                return NPC.GetBestiaryEntryColor();
            return base.GetAlpha(drawColor);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var texture = TextureAssets.Npc[Type].Value;
            Vector2 offset = Vector2.Zero;
            if (CurrentAnimation == 7)
                offset.Y -= 6;

            Vector2 shakeOffset = Main.rand.NextVector2Circular(ShakeVector.X * 0.5f, ShakeVector.Y * 0.5f);
            Rectangle rectangle = NPC.frame;
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 scale = NPC.scale * SquashVector;
            SpriteEffects spriteEffects = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (TrailOpacity > 0.05f)
            {
                var trailLength = NPCID.Sets.TrailCacheLength[Type];
                for (int i = 0; i < trailLength; i++)
                {
                    Color oldColor = (Color.HotPink * 0.75f) * ((float)(trailLength - i) / trailLength) * TrailOpacity;
                    Vector2 trailDrawPosition = NPC.oldPos[i] + NPC.Size * 0.5f + offset + shakeOffset - screenPos + new Vector2(0f, NPC.gfxOffY);
                    spriteBatch.Draw(texture, trailDrawPosition, rectangle, NPC.GetAlpha(oldColor) with { A = 0 }, NPC.oldRot[i], origin, scale, spriteEffects, 0);
                }
            }

            Vector2 drawPos = NPC.Center + offset + shakeOffset - screenPos + new Vector2(0f, NPC.gfxOffY);
            spriteBatch.Draw(texture, drawPos, rectangle, NPC.GetAlpha(drawColor), NPC.rotation, origin, scale, spriteEffects, 0);

            // Heartillery charge-up visuals.
            if (AIState == (int)BehaviorStates.Heartillery && !NPC.IsABestiaryIconDummy)
            {
                Vector2 hatTipDrawPosition = drawPos + new Vector2(12f * NPC.spriteDirection, -16f);
                using (spriteBatch.Scope())
                {
                    using var lease = RenderTargetPool.Shared.Rent(Main.graphics.GraphicsDevice, Main.screenWidth / 2, Main.screenHeight / 2);
                    using (lease.Scope(clearColor: Color.Transparent))
                    {
                        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Matrix.CreateScale(0.5f, 0.5f, 1f));

                        heartilleryParticleRenderer.Settings.AnchorPosition = hatTipDrawPosition;
                        heartilleryParticleRenderer.Draw(spriteBatch);

                        spriteBatch.End();
                    }

                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
                    spriteBatch.Draw(lease.Target, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 2f, 0, 0f);
                    spriteBatch.End();
                }

                // Shine telegraph visual.
                float heartilleryInterpolant = Utils.GetLerpValue(AnimationSpeed * 5f, AnimationSpeed * 8f, Timer, true);
                if (heartilleryInterpolant > 0.02f)
                {
                    float spin = MathHelper.TwoPi * Timer / (MathHelper.Lerp(75f, 10000f, Easing.InExpo(heartilleryInterpolant)));
                    float shineRotation = NPC.rotation + spin * NPC.direction;
                    float shineScale = NPC.scale * MathHelper.Lerp(0.4f, 0.325f, heartilleryInterpolant);

                    spriteBatch.Draw(HeartilleryTelegraphShine.Value, hatTipDrawPosition, null, (NPC.GetAlpha(Color.LightPink) * Easing.OutCubic(1f - heartilleryInterpolant)) with { A = 0 }, shineRotation, HeartilleryTelegraphShine.Size() * 0.5f, shineScale, 0, 0f);
                    spriteBatch.Draw(HeartilleryTelegraphShine.Value, hatTipDrawPosition, null, (NPC.GetAlpha(Color.White) * 0.7f * Easing.OutCubic(1f - heartilleryInterpolant)) with { A = 0 }, shineRotation, HeartilleryTelegraphShine.Size() * 0.5f, shineScale * 0.64f, 0, 0f);
                }
            }

            return false;
        }
        #endregion
    }
}