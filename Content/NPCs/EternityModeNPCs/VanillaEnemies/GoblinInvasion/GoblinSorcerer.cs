using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

//copyright shipmans_agla 2026
namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinSorcerer : Teleporters
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.GoblinSorcerer);
        public override void SetDefaults(NPC entity)
        {
            //getting hit changes the ai values so gotta dot hat
            entity.aiStyle = -1;
            base.SetDefaults(entity);
        }
        public int npcTeleport = -1;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            int frame = 0;
            float rot = 0;
            //arm up when charge orb
            if (npc.localAI[0] > 10 * Goblins.SorcererSpeedModifier)
            {
                frame = 1;
            }
            //arm upper and rotate when orb throw
            if (npc.localAI[0] > 0 && npc.localAI[0] <= (int)(10 * Goblins.SorcererSpeedModifier))
            {
                frame = 2;
                float x = 1 - (npc.localAI[0]) / (10 * Goblins.SorcererSpeedModifier);

                rot = Utils.AngleLerp(0, MathHelper.ToRadians(15) * -npc.spriteDirection, -MathF.Pow(2 * x - 1, 2) + 1);
            }
            //framing and rotating for picking up and throwing something
            if (npcTeleport >= 0)
            {

                if (npc.ai[0] <= -140 * Goblins.SorcererSpeedModifier) frame = 1;
                else if (npc.ai[0] <= 70 * Goblins.SorcererSpeedModifier) frame = 2;
                if (npc.ai[0] > 40 * Goblins.SorcererSpeedModifier && npc.ai[0] < 50 * Goblins.SorcererSpeedModifier)
                {
                    float x = (npc.ai[0] - 40 * Goblins.SorcererSpeedModifier) / (10 * Goblins.SorcererSpeedModifier);

                    rot = Utils.AngleLerp(0, MathHelper.ToRadians(15) * -npc.spriteDirection, -MathF.Pow(2 * x - 1, 2) + 1);
                }
            }
            Rectangle source = new Rectangle(0, t.Height() / Main.npcFrameCount[npc.type] * frame, t.Width(), t.Height() / Main.npcFrameCount[npc.type]);
            spriteBatch.Draw(t.Value, npc.Bottom - new Vector2(0, t.Height() / Main.npcFrameCount[npc.type] / 2 * npc.scale - 2) - Main.screenPosition,
                source,
                npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation + rot, source.Size() / 2, npc.scale, npc.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            return false;
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(npcTeleport);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            npcTeleport = binaryReader.Read7BitEncodedInt();
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {

            if (npc.collideY)
            {
                npc.velocity.X *= 0.9f;
            }
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                npc.ai[0] = 0;
                npc.localAI[0] = 0;
                return false;
            }
            else
            {
                Player target = Main.player[npc.target];
                npc.direction = npc.spriteDirection = npc.Center.X > target.Center.X ? 1 : -1;
                Point targettilepos = target.Center.ToTileCoordinates();
                Vector2 tile = Vector2.Zero;
                npc.ai[0]++;
                //find a teleport spot
                if (npc.ai[0] == (int)(120 * Goblins.SorcererSpeedModifier) && FargoSoulsUtil.HostCheck)
                {
                    npcTeleport = -1;
                    npc.ai[0] = 0;
                    // 1/6 teleport to an npc it can pick up
                    if (Main.rand.NextBool(6))
                    {
                        int[] validNPCs = [ModContent.NPCType<GoblinFlag>(), ModContent.NPCType<GoblinBarrel>(), ModContent.NPCType<AbomCage>()];
                        for (int i = 0; i < Main.maxNPCs; i++)
                        {
                            NPC n = Main.npc[i];
                            if (n.Alive())
                            {
                                bool validNPC = false;
                                for (int j = 0; j < validNPCs.Length; j++)
                                {
                                    if (validNPCs[j] == n.type)
                                    {
                                        validNPC = true;
                                        break;
                                    }
                                }
                                if (validNPC)
                                {
                                    npcTeleport = n.whoAmI;
                                    npc.ai[2] = n.Bottom.X + n.width * 0.5f * npc.spriteDirection;
                                    npc.ai[3] = n.Bottom.Y;
                                    npc.ai[0] = (int)(120 * Goblins.SorcererSpeedModifier);
                                    break;
                                }
                            }
                        }
                    }
                    if (npc.AI_AttemptToFindTeleportSpot(ref tile, targettilepos.X, targettilepos.Y) && npcTeleport == -1)
                    {
                        npc.ai[2] = tile.X * 16;
                        npc.ai[3] = tile.Y * 16;
                        npc.ai[0] = (int)(120 * Goblins.SorcererSpeedModifier);
                    }
                    npc.netUpdate = true;
                }
                //tp
                if (npc.ai[0] == (int)(125 * Goblins.SorcererSpeedModifier) && npc.ai[2] != 0 && npc.ai[3] != 0)
                {
                    tpDust();
                    npc.Bottom = new Vector2(npc.ai[2], npc.ai[3]);
                    npc.ai[2] = 0;
                    npc.ai[3] = 0;
                    npc.ai[0] = (int)(-200 * Goblins.SorcererSpeedModifier);
                    tpDust();
                    npc.netUpdate = true;
                }
                //pick up npc
                if (npcTeleport >= 0)
                {
                    NPC n = Main.npc[npcTeleport];
                    if (!n.Alive())
                    {
                        npcTeleport = -1;
                        npc.ai[0] = (int)(60 * Goblins.SorcererSpeedModifier);
                        return false;
                    }
                    if (npc.ai[0] < -140 * Goblins.SorcererSpeedModifier)
                    {
                        if (n.type == ModContent.NPCType<GoblinFlag>())
                        {
                            n.ai[2] = 1;
                            n.Bottom = Vector2.Lerp(n.Bottom, npc.Center, 0.08f);
                            n.spriteDirection = npc.spriteDirection;
                        }
                        else
                            n.Center = Vector2.Lerp(n.Center, npc.Center - new Vector2(0, 30), 0.08f);
                        n.velocity = Vector2.Zero;
                    }
                    //find spot to tp picked up npc to
                    if (npc.ai[0] == -150 && FargoSoulsUtil.HostCheck)
                    {
                        if (npc.AI_AttemptToFindTeleportSpot(ref tile, targettilepos.X, targettilepos.Y))
                        {
                            npc.ai[2] = tile.X * 16;
                            npc.ai[3] = tile.Y * 16;
                        }
                        npc.netUpdate = true;
                    }
                    //tp itself and child
                    if (npc.ai[0] == (int)(-140 * Goblins.SorcererSpeedModifier))
                    {
                        tpDust();
                        npc.Bottom = new Vector2(npc.ai[2], npc.ai[3]);
                        npc.ai[2] = 0;
                        npc.ai[3] = 0;
                        if (n.type == ModContent.NPCType<GoblinFlag>())
                            n.Bottom = npc.Center;
                        else
                            n.Center = npc.Center - new Vector2(0, 30);
                        tpDust();
                        n.netUpdate = true;
                        npc.netUpdate = true;

                    }
                    //stand still a moment
                    if (npc.ai[0] > -140 * Goblins.SorcererSpeedModifier && npc.ai[0] < -100 * Goblins.SorcererSpeedModifier)
                    {
                        if (n.type == ModContent.NPCType<GoblinFlag>())
                            n.Bottom = npc.Center;
                        else
                            n.Center = npc.Center - new Vector2(0, 30);
                        n.velocity = Vector2.Zero;
                    }
                    //throw child
                    if (npc.ai[0] == (int)(-100 * Goblins.SorcererSpeedModifier))
                    {
                        npc.ai[0] = (int)(40 * Goblins.SorcererSpeedModifier);
                        n.velocity = new Vector2(2 * -npc.direction, -2);
                        if (n.type == ModContent.NPCType<GoblinFlag>())
                            n.ai[2] = 1;
                        n.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack, npc.Center);
                    }
                }
                //shoot fireballs
                else
                {
                    if (npc.ai[0] == (int)(-20 * Goblins.SorcererSpeedModifier))
                    {
                        //used for visual
                        npc.localAI[0] = (int)(70 * Goblins.SorcererSpeedModifier);

                        SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Top - new Vector2(0, 20), Vector2.Zero, ModContent.ProjectileType<ChaosBall>(), FargoSoulsUtil.ScaledProjectileDamage((int)(25 * Goblins.SorcererBuffedModifier)), 1, ai1: npc.whoAmI);
                        npc.ai[1]++;
                        npc.ai[0] = (int)(-100 * Goblins.SorcererSpeedModifier);
                        if (npc.ai[1] >= Goblins.SorcererProjCount)
                        {
                            npc.ai[1] = 0;
                            npc.ai[0] = (int)(-20 * Goblins.SorcererSpeedModifier);
                        }
                    }
                }
                if (npc.localAI[0] > 0)
                {
                    npc.localAI[0]--;
                }
                void tpDust()
                {
                    SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                    for (int i = 0; i < 50; i++)
                    {
                        int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.ShadowbeamStaff);
                        Dust dust = Main.dust[d];
                        dust.velocity *= 2f;
                        dust.scale = 1.4f;
                    }
                }
            }
            return false;
        }
    }
}
