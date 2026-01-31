using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Skeletons : EModeNPCBehaviour
    {
        public static int[] MeleeSkeletons = [
        NPCID.Skeleton,
            NPCID.HeadacheSkeleton,
            NPCID.MisassembledSkeleton,
            NPCID.PantlessSkeleton,
            NPCID.SkeletonTopHat,
            NPCID.SkeletonAstonaut,
            NPCID.SkeletonAlien,
            ];
        public static int[] RangedSkeletons = [
                        NPCID.BoneThrowingSkeleton,
            NPCID.BoneThrowingSkeleton2,
            NPCID.BoneThrowingSkeleton3,
            NPCID.BoneThrowingSkeleton
            ];
        public static int[] AllSkeletons = [.. MeleeSkeletons, .. RangedSkeletons];
        public int AttackTimer;
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(AllSkeletons);
        public int HeldProjectile = -1;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(AttackTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.ReadInt32();
        }
        public override void SetDefaults(NPC npc)
        {
            bool skeletong = false;
            for (int i = 0; i < MeleeSkeletons.Length; i++)
            {
                if (MeleeSkeletons[i] == npc.type)
                {
                    skeletong = true;
                    break;
                }
            }

            if (skeletong)
            {
                npc.lifeMax = (int)(npc.lifeMax * 1.35f);
                npc.knockBackResist *= 0.6f;
            }

        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            if (FargoSoulsUtil.HostCheck && HeldProjectile == -1)
            {
                HeldProjectile = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<BoneSword>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, npc.whoAmI).whoAmI;
            }
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool CheckDead(NPC npc)
        {
            if (FargoSoulsUtil.BossIsAlive(ref EModeGlobalNPC.skeleBoss, NPCID.SkeletronHead))
            {
                npc.life = 0;
                npc.HitEffect();
                return false;
            }

            return base.CheckDead(npc);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
        }
        public static int TelegraphTime => 40;
        public static int AttackTime => 18;
        public static int EndlagTime => 20;
        public override bool SafePreAI(NPC npc)
        {
            npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
            if (AttackTimer < 0) // cd
                AttackTimer++;
            if (AttackTimer == 0 && npc.HasPlayerTarget && Main.player[npc.target] is Player targetable && targetable.Alive())
            {
                Vector2 dif = targetable.Center - npc.Center;
                if (Math.Abs(dif.Y) < npc.height * 1.75f && Math.Sign(dif.X) == npc.direction && Math.Abs(dif.X) < 200) // target
                {
                    AttackTimer = 1;
                    npc.netUpdate = true;
                    NetSync(npc);
                }
            }
            if (AttackTimer > 0)
            {
                if (!npc.HasPlayerTarget)
                {
                    AttackTimer = 0;
                    npc.netUpdate = true;
                    NetSync(npc);
                }
                else if (Main.player[npc.target] is Player player && player.Alive())
                {
                    npc.knockBackResist = 0f;
                    npc.velocity.X *= 0.98f;

                    AttackTimer++;

                    if (AttackTimer < TelegraphTime)
                    {
                        npc.velocity.X *= 0.96f;
                    }
                    else if (AttackTimer == TelegraphTime + 3) // jump forward
                    {
                        npc.velocity = new(npc.direction * 5.75f, -4);
                        SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime) // attacking
                    {

                    }
                    else if (AttackTimer < TelegraphTime + AttackTime + EndlagTime) // endlag
                    {

                    }
                    else
                    {
                        AttackTimer = -90;
                        npc.netUpdate = true;
                        NetSync(npc);
                    }

                    return false;
                }
            }
            return base.SafePreAI(npc);
        }
    }
}
