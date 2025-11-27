using FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Desert;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.ComponentModel;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class Necromancer : DungeonTeleporters
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.Necromancer, NPCID.NecromancerArmored);
        //in addition to this there will be a high chance to turn into an armored bones instead
        public static int[] Spawnees = [NPCID.GiantCursedSkull, NPCID.RaggedCaster, NPCID.DiabolistRed, NPCID.SkeletonSniper];
        public override void OnFirstTick(NPC npc)
        {
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
            }
            //tp on spawn
            if (npc.HasValidTarget)
            {
                Vector2 spot = Main.player[npc.target].Center;
                Vector2 tile = Vector2.Zero;
                if (npc.AI_AttemptToFindTeleportSpot(ref tile, (int)spot.X / 16, (int)spot.Y / 16) )
                {
                    npc.ai[2] = tile.X;
                    npc.ai[3] = tile.Y;
                    npc.netUpdate = true;
                }
            }
            base.OnFirstTick(npc);
        }
        public override bool SafePreAI(NPC npc)
        {
            //tp on spawn (done here instead of first tick for netcode reasons)
            if (npc.ai[2] != 0)
            {
                tpDust();
                npc.Center = new Vector2(npc.ai[2] * 16 + 8, npc.ai[3]*16 - npc.height/2);
                npc.netOffset *= 0;
                npc.velocity = Vector2.Zero;
                npc.ai[2] = 0;
                npc.ai[3] = 0;
                npc.netUpdate = true;
                npc.ai[1] = 1;
                tpDust();
                if (FargoSoulsUtil.HostCheck) {
                    int guys = Main.rand.Next(2, 4);
                    for (int i = 0; i < guys; i++)
                    {
                        Vector2 spot = npc.Center;
                        Vector2 tile = Vector2.Zero;
                        int type = Main.rand.NextFromList(Spawnees);

                        if (Main.rand.NextBool()) type = Main.rand.NextFromList(AngryBones.AllBones);
                        if (npc.AI_AttemptToFindTeleportSpot(ref tile, (int)spot.X / 16, (int)spot.Y / 16, 5, 5))
                        {
                            NPC n = NPC.NewNPCDirect(npc.GetSource_FromAI(), tile * 16, type);
                            n.GetGlobalNPC<NecromancedEnemy>().Owner = npc.whoAmI;
                        }
                    }
                }
            }
            if (npc.HasValidTarget)
            {
                npc.direction = npc.Center.X < Main.player[npc.target].Center.X ? 1 : -1;
            }
            npc.velocity.X *= 0.90f;
            //raise hands for a time
            if (npc.ai[1] > 0)
            {
                npc.ai[1]++;
                if (npc.ai[1] >= 60)
                {
                    npc.ai[1] = 0;
                }
            }
            //dusted up
            if (Main.rand.Next(2) == 0)
            {
                int d = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y + 2f), npc.width, npc.height, DustID.ShadowbeamStaff);
                Dust dust = Main.dust[d];
                dust.velocity.X *= 0.5f;
                dust.velocity.Y *= 0.5f;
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
            return false;
        }
        public override void AI(NPC npc)
        {
            
            base.AI(npc);
        }
    }
    public class NecromancedEnemy : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchTypeRange([.. Necromancer.Spawnees, .. AngryBones.AllBones]);
        }
        
        public override bool InstancePerEntity => true;

        public int AnimTimer = 0;
        public int Owner = -1;
        public int immuneTimer = 0;
        public Vector2 start = Vector2.Zero;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(Owner);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Owner = binaryReader.Read7BitEncodedInt();
        }
        
        public override void OnFirstTick(NPC npc)
        {
            if (Owner >= 0)
            {
                npc.position.Y += npc.height;
                start = npc.Center;
                npc.behindTiles = true;
            }
            base.OnFirstTick(npc);
        }
        public override void DrawBehind(NPC npc, int index)
        {
            base.DrawBehind(npc, index);
        }
        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            if (Owner >= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < npc.Distance(Main.npc[Owner].Center); i++)
                    {
                        Dust dust = Dust.NewDustDirect(npc.Center + npc.DirectionTo(Main.npc[Owner].Center) * i, 1, 1, DustID.ShadowbeamStaff);
                        dust.velocity *= 0.3f;
                    }
                }
                Main.npc[Owner].ai[1] = 40;
                modifiers.ModifyHitInfo += (ref NPC.HitInfo hitInfo) => hitInfo.Null();
            }
            base.ModifyHitByAnything(npc, player, ref modifiers);
        }
        public override void SafeModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (Owner >= 0 && projectile.penetrate >= 0)
            {
                immuneTimer = 30;
                projectile.penetrate += 1;
            }
        }
        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (Owner >= 0)
            {
                return immuneTimer == 0;
            }
            return base.CanBeHitByProjectile(npc, projectile);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (Owner < 0)
            {
                return base.CanHitPlayer(npc, target, ref cooldownSlot);
            }
            return AnimTimer < 60;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (Owner < 0)
            {
                return base.SafePreAI(npc);
            }
            npc.DelBuff(0);
            if (Main.rand.Next(2) == 0)
            {
                int d = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y + 2f), npc.width, npc.height, DustID.ShadowbeamStaff);
                Dust dust = Main.dust[d];
                dust.velocity.X *= 0.5f;
                dust.velocity.Y *= 0.5f;
            }
            //int animationTime = 60;
            if (AnimTimer < 60+1)
            {
                AnimTimer++;
            }
            
            if (immuneTimer > 0)
            {
                immuneTimer--;
            }
            npc.behindTiles = false;
            if (AnimTimer < 30)
            {
                if (AnimTimer == 1)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                    Collision.HitTiles(npc.position, new Vector2(0, -5), npc.width, npc.height);
                }
                float x = AnimTimer / 30f;
                npc.velocity = new Vector2(0, 0);
                npc.Center = Vector2.Lerp(start, start + new Vector2(0, -npc.height/2), 1 - MathF.Pow(1 - x, 5));
                npc.behindTiles = true;
                return false;
            }
            if (AnimTimer < 40)
            {
                if (AnimTimer == 30)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                    Collision.HitTiles(npc.position, new Vector2(0, -5), npc.width, npc.height);
                }
                float x = (AnimTimer - (30)) / (10f);
                npc.velocity = new Vector2(0, 0);
                npc.Center = Vector2.Lerp(start + new Vector2(0, -npc.height / 2),start + new Vector2(0, -npc.height), x);
                npc.behindTiles = true;
                return false;
            }
            if (AnimTimer == 40)
            {
                npc.velocity.Y -= 5;
            }
            if (!ValidOwner(npc))
            {
                npc.StrikeInstantKill();
            }
            return base.SafePreAI(npc);
        }
        public bool ValidOwner(NPC npc)
        {
            if (Owner < 0 || Main.npc[Owner] == null || !Main.npc[Owner].active || (Main.npc[Owner].type != NPCID.Necromancer && Main.npc[Owner].type != NPCID.NecromancerArmored))
            {
                return false;
            }
            return true;
        }
    }
}
