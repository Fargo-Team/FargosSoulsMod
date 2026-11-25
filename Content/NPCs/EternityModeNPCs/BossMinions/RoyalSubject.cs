using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions
{
    public class RoyalSubject : ModNPC
    {
        //public override string Texture => "FargowiltasSouls/Assets/ExtraTextures/Resprites/NPC_222";
        public int ContactDamageTimer = 0;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 7;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type] = NPCID.Sets.SpecificDebuffImmunity[NPCID.QueenBee];

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.QueenBee;
            AIType = NPCID.QueenBee;
            NPC.damage = 35;
            NPC.defense = 8;
            NPC.lifeMax = 440;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath16 with { Pitch = -0.6f };
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.timeLeft = NPC.activeTime * 30;
            NPC.npcSlots = 7f;
            NPC.scale = 1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.7 * System.Math.Max(1.0, balance / 2));
            NPC.damage = (int)(NPC.damage * 0.9);
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return ContactDamageTimer >= 60;
        }
        public ref float ParentID => ref NPC.ai[0];
        public ref float XOffset => ref NPC.ai[1];
        public ref float YOffset => ref NPC.ai[2];
        public int Timer;
        public override bool PreAI()
        {
            ContactDamageTimer++;

            if (Timer == 0)
            {
                if (!NPC.HasPlayerTarget)
                {
                    NPC.active = false;
                    return false;
                }
                Player player = Main.player[NPC.target];
                var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(NPC.Center) * (380 + XOffset) + Vector2.UnitY * YOffset;
                QueenBee.Movement(NPC, desiredPos, 1, 15);

                NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(player.Center).NonZeroSign();

                if (NPC.Distance(desiredPos) < 30)
                {
                    Timer = 1;
                }

            }
            else
            {
                int telegraphTime = WorldSavingSystem.MasochistModeReal ? 28 : 38;
                int dashTime = 120;
                Timer++;
                if (Timer < telegraphTime)
                {
                    float rot = MathHelper.PiOver2 * 0.22f;
                    NPC.rotation = MathHelper.Lerp(NPC.rotation, rot * -NPC.direction, 0.1f);
                    NPC.velocity.X = -NPC.direction * 2;
                    NPC.velocity.Y *= 0.8f;
                }
                else if (Timer < telegraphTime + dashTime)
                {
                    if (Timer == telegraphTime)
                    {
                        var dashSound = QueenBee.DashSound;
                        dashSound.Pitch += 0.2f;
                        SoundEngine.PlaySound(dashSound, NPC.Center);
                    }
                        

                    NPC.localAI[0] = 1;
                    NPC.velocity.X = NPC.direction * 24;
                    NPC.rotation = 0;
                    NPC.velocity.Y = 0;

                    if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                    {
                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = Main.rand.NextVector2FromRectangle(NPC.Hitbox),
                            Velocity = -NPC.velocity,
                            DrawColor = Color.Goldenrod,
                            Scale = new(0.5f),
                            Lifetime = 14
                        });
                    }
                }
                else
                {
                    NPC.active = false;
                    return false;
                }
            }

            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Poisoned, Main.rand.Next(60, 180));
            //target.AddBuff(ModContent.BuffType<SwarmingBuff>(), 600);
        }

        public override bool CanBeHitByNPC(NPC attacker)
        {
            if (attacker.type == NPCID.Bee || attacker.type == NPCID.BeeSmall)
                return false;
            return base.CanBeHitByNPC(attacker);
        }

        public override bool CheckDead()
        {
            if (NPC.DeathSound != null)
                SoundEngine.PlaySound(NPC.DeathSound.Value, NPC.Center);

            NPC.active = false;

            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 12; i++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Bee, 2 * hit.HitDirection, -2f);
                    if (Main.rand.NextBool())
                    {
                        d.noGravity = true;
                        d.scale = 1.5f;
                    }
                    else d.scale = 0.8f;
                }

                for (int i = 303; i <= 308; i++)
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity / 2, i, NPC.scale / 2);
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Bee, 2 * hit.HitDirection, -2f);
                    if (Main.rand.NextBool())
                    {
                        d.noGravity = true;
                        d.scale = 1.5f;
                    }
                    else d.scale = 0.8f;
                }
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.localAI[0] == 1)
            {
                if (NPC.frameCounter > 4)
                {
                    NPC.frame.Y += frameHeight;
                    NPC.frameCounter = 0;
                }
                if (NPC.frame.Y >= 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
            else
            {
                if (NPC.frameCounter > 4)
                {
                    NPC.frame.Y += frameHeight;
                    NPC.frameCounter = 0;
                }
                if (NPC.frame.Y < 3 * frameHeight)
                    NPC.frame.Y = 3 * frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight)
                    NPC.frame.Y = 3 * frameHeight;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Texture2D texture = recolor ? ModContent.Request<Texture2D>(Texture + "22").Value : Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = NPC.spriteDirection < 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color color = NPC.GetAlpha(drawColor);
            Main.EntitySpriteDraw(texture, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), rectangle, color, NPC.rotation, origin2, NPC.scale, effects, 0);
            return false;
        }
        //public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        //{
        //    if (!Terraria.GameContent.TextureAssets.Npc[NPCID.QueenBee].IsLoaded)
        //        return false;

        //    Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPCID.QueenBee].Value;
        //    Rectangle rectangle = NPC.frame;
        //    Vector2 origin2 = rectangle.Size() / 2f;

        //    SpriteEffects effects = NPC.spriteDirection < 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        //    Color color = NPC.GetAlpha(drawColor);
        //    Main.EntitySpriteDraw(texture2D13, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color, NPC.rotation, origin2, NPC.scale, effects, 0);
        //    return true;
        //}
    }
}