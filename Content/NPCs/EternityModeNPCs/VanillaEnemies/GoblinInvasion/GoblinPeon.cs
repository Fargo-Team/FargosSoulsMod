 
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinPeon : ArmedFighter
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.GoblinPeon);
        }
        public bool spinning;
        public int Timer;
        public override void SetDefaults(NPC entity)
        {
            armRotation = MathHelper.ToRadians(10);
            swordRotation = 0;
            swordTexture = "Terraria/Images/Item_" + ItemID.SpikyBall;
            ShoulderOffset = new Vector2(7, 4);
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.GoblinArm.KEY;
            swordOrigin = new(12, 12);
            //swordHandleIndent = 4;
            entity.npcSlots = 0.3f;
            base.SetDefaults(entity);
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC barrel && barrel.type == ModContent.NPCType<GoblinBarrel>())
            {
                spinning = true;
                npc.TargetClosest();
                if (npc.HasValidTarget)
                {
                    npc.velocity = new Vector2(4 * npc.direction, -10);
                }
                else
                {
                    npc.velocity = new Vector2(Main.rand.NextFloat(-2, 2), -10);
                }
                npc.lifeMax /= 2;
                npc.life = npc.lifeMax;
                npc.netUpdate = true;
            }
            else if (!NPC.AnyNPCs(ModContent.NPCType<GoblinFlag>()))
            {
                NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, ModContent.NPCType<GoblinFlag>(), ai0: npc.whoAmI);
            }

            base.OnSpawn(npc, source);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy || spinning) return true;
            Asset<Texture2D> body = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.Peon_Armless.Asset;
            int frameNumber = (npc.frame.Y / npc.frame.Height);
            Rectangle frame = new Rectangle(0, body.Height() / Main.npcFrameCount[npc.type] * frameNumber, body.Width(), body.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(body.Value, npc.Center - Main.screenPosition - new Vector2(0, 6), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);

            bool upShoulder = ((frameNumber >= 3 && frameNumber <= 5) || (frameNumber >= 11 && frameNumber <= 12));
            int time = npc.GetGlobalNPC<Goblins>().BuffedTime;
            if (time > 0)
            {
                DrawSwordGlow(npc, spriteBatch, Color.Lerp(new(0, 0, 0, 0), new Color(50, 0, 100), time / 60f), upShoulder);
            }

            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), upShoulder: upShoulder);
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (spinning && npc.velocity.Y != 0)
            {
                npc.rotation += MathHelper.ToRadians(5 * npc.spriteDirection);
                npc.direction = npc.spriteDirection = Math.Sign(npc.velocity.X);
            }
            else if (npc.collideY && spinning)
            {
                npc.rotation = 0;
                spinning = false;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                for (int i = 0; i < 3; i++)
                {
                    Gore.NewGoreDirect(npc.GetSource_FromAI(), npc.Bottom, new Vector2(2 * (Main.rand.NextBool() ? 1 : -1), 0), Main.rand.Next(11, 14));
                }
                Collision.HitTiles(npc.position, npc.velocity, npc.width, npc.height);
                npc.netUpdate = true;
            }
            if (!spinning)
            {
                if (npc.localAI[0] > 0) npc.localAI[0]--;
                float walkSpeed = Goblins.PeonSpeed;
                if (!npc.HasValidTarget)
                {
                    npc.TargetClosest();
                    Timer = 0;
                    armRotation = MathHelper.ToRadians(10);
                    int dir = Math.Sign(npc.Center.X - Main.spawnTileX * 16);
                    FargoSoulsUtil.FighterAI(npc, walkSpeed, 8, targetRect: npc.Hitbox with { X = (int)npc.position.X + dir * 10 });
                    //npc.EncourageDespawn(120);
                    return false;
                }
                if (npc.HasValidTarget)
                {
                    Player target = Main.player[npc.target];
                    int cooldown = 20;
                    int windup = 12;
                    int punchUp = 10;
                    int punchDown = 10;
                    if (Timer < cooldown || Timer > cooldown || npc.Distance(target.Center) < 50)
                    {
                        Timer++;
                    }
                    if (Timer > cooldown)
                    {
                        walkSpeed *= 0.4f;
                        if (Timer < cooldown + windup)
                        {
                            float x = (Timer - cooldown) / (float)windup;
                            armRotation = Utils.AngleLerp(MathHelper.ToRadians(10), MathHelper.ToRadians(80), x);
                        }
                        else if (Timer < cooldown + windup + punchUp)
                        {
                            float x = (Timer - cooldown - windup) / (float)punchUp;
                            armRotation = Utils.AngleLerp(MathHelper.ToRadians(80), MathHelper.ToRadians(-50), 1 - MathF.Pow(1 - x, 3));
                        }
                        else if (Timer < cooldown + windup + punchUp + punchDown)
                        {
                            float x = (Timer - cooldown - windup - punchUp) / (float)punchDown;
                            armRotation = Utils.AngleLerp(MathHelper.ToRadians(-50), MathHelper.ToRadians(50), 1 - MathF.Pow(1 - x, 3));
                        }
                        else if (Timer == cooldown + windup + punchUp + punchDown)
                        {
                            armRotation = MathHelper.ToRadians(10);
                            Timer = 0;
                        }
                        if ((Timer == cooldown + windup) || Timer == cooldown + windup + punchUp)
                        {
                            npc.localAI[0] = punchUp;
                            SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                            SpawnHitbox(npc, 10, punchUp, MathHelper.PiOver2);
                        }
                    }
                    FargoSoulsUtil.FighterAI(npc, walkSpeed, 8);
                }
            }
            return false;
        }
    }
}
