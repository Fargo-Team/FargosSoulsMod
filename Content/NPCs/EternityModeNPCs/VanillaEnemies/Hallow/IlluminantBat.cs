using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hallow
{
    public class IlluminantBat : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.IlluminantBat);

        public int Counter;
        public bool IsFakeBat;
        public int State;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            bitWriter.WriteBit(IsFakeBat);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            IsFakeBat = bitReader.ReadBit();
        }

        public override bool SafePreAI(NPC npc)
        {
            if (IsFakeBat)
            {
                Vector2 randpos = npc.position + new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height));
                new SmallSparkle(randpos, Main.rand.NextVector2Circular(3, 3), Color.HotPink, Main.rand.NextFloat(0.6f, 1.2f), 10).Spawn();
            }
            if (State == 1)
            {
                if (Counter == 0)
                {
                    Player culprit = Main.player[npc.lastInteraction];
                    if (culprit != null && culprit.Alive())
                        npc.velocity = Vector2.UnitX.RotateTowards(npc.DirectionTo(culprit.Center).ToRotation(), 5).RotatedByRandom(MathHelper.PiOver2) * -12;
                    else npc.velocity = Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * 8;
                    for (int i = 0; i < 12; i++)
                    {
                        Vector2 randpos = npc.position + new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height));
                        new SmallSparkle(randpos, Main.rand.NextVector2Circular(9, 9), Color.HotPink with { A = 0 }, Main.rand.NextFloat(0.6f, 1.2f), 30).Spawn();
                    }
                }
                npc.dontTakeDamage = true;
                if (Counter++ >= 10)
                {
                    npc.active = false;
                    if (npc.DeathSound != null)
                        SoundEngine.PlaySound(npc.DeathSound.Value with { Pitch = 0.6f }, npc.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = -2; i < 3; i += 2)
                        {
                            Vector2 vel = new(3 * i, 0);
                            int bat = FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, npc.type, velocity: vel);
                            if (bat.IsWithinBounds(Main.maxNPCs))
                            {
                                Main.npc[bat].GetGlobalNPC<IlluminantBat>().State = 2;
                                if (i != 0)
                                {
                                    Main.npc[bat].damage = (int)Math.Round(npc.damage / 1.5);
                                    Main.npc[bat].lifeMax = Main.npc[bat].life = 1;
                                    Main.npc[bat].defense = 0;
                                    Main.npc[bat].lavaImmune = true;
                                    Main.npc[bat].noTileCollide = true;
                                    Main.npc[bat].alpha = 255;
                                    Main.npc[bat].scale *= 0.9f;
                                    Main.npc[bat].ShowNameOnHover = false;
                                    Main.npc[bat].GetGlobalNPC<IlluminantBat>().IsFakeBat = true;
                                    Main.npc[bat].netUpdate = true;
                                }
                                else
                                {
                                    Main.npc[bat].FargoSouls().CanHordeSplit = false;
                                    Main.npc[bat].life = npc.life;
                                    Main.npc[bat].velocity = npc.velocity;
                                    Main.npc[bat].netUpdate = true;
                                }
                            }
                        }
                    }
                }
                return false;
            }
            if (State == 2)
            {
                npc.dontTakeDamage = true;
                if (Counter++ >= 10)
                {
                    npc.dontTakeDamage = false;
                    if (Counter >= 20)
                        State = 0;
                }
            }
            return base.SafePreAI(npc);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);

            if (IsFakeBat)
            {
                if (Main.netMode == NetmodeID.Server && Counter <= 65 && Counter % 15 == 5) //mp sync
                {
                    npc.netUpdate = true;
                    NetSync(npc);
                }
                for (int i = 0; i < NPC.maxBuffs; i++)
                {
                    if (Main.debuff[npc.buffType[i]])
                        npc.DelBuff(i);
                }
                npc.position -= npc.velocity * 0.3f;
            }
            else if (State != 1 && npc.GetLifePercent() <= 0.5f && npc.FargoSouls().CanHordeSplit && NPC.CountNPCS(NPCID.IlluminantBat) < 10)
            {
                State = 1;
                npc.netUpdate = true;
            }

            if (IsFakeBat && npc.life == 0)
            {
                npc.checkDead();
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (IsFakeBat)
            {
                npc.life = 0;
                npc.checkDead();
                npc.netUpdate = true;
            }
        }

        public override bool CheckDead(NPC npc)
        {
            if (IsFakeBat)
            {
                npc.active = false;
                if (npc.DeathSound != null)
                    SoundEngine.PlaySound(npc.DeathSound.Value with { Pitch = 0.6f }, npc.Center);
                for (int i = 0; i < 12; i++)
                {
                    Vector2 randpos = npc.position + new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height));
                    new SmallSparkle(randpos, Main.rand.NextVector2Circular(9, 9), Color.HotPink with { A = 0 }, Main.rand.NextFloat(0.6f, 1.2f), 30).Spawn();
                }
                return false;
            }

            return base.CheckDead(npc);
        }
    }
}
