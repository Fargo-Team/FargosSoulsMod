using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.WallOfFlesh;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern.BiomeMimics;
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
    public abstract class BiomeMimics : EModeNPCBehaviour
    {
        public int AttackCycleTimer;
        public int IndividualAttackTimer;

        public bool DoStompAttack;
        public bool CanDoAttack;


        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackCycleTimer);
            binaryWriter.Write(IndividualAttackTimer);
            bitWriter.WriteBit(DoStompAttack);
            bitWriter.WriteBit(CanDoAttack);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackCycleTimer = binaryReader.ReadInt32();
            IndividualAttackTimer = binaryReader.ReadInt32();
            DoStompAttack = bitReader.ReadBit();
            CanDoAttack = bitReader.ReadBit();
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);

            if (DoStompAttack)
            {
                if (npc.velocity.Y == 0f) //spawn smash
                {
                    DoStompAttack = false;
                    SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Bottom + new Vector2(i * 16 * 4, -48), Vector2.Zero, ModContent.ProjectileType<BigMimicExplosion>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0, Main.myPlayer);
                        }
                    }
                }
            }
            else if (npc.velocity.Y > 0 && npc.noTileCollide) //mega jump
            {
                DoStompAttack = true;
            }
        }
    }

    public class CorruptMimic : BiomeMimics
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BigMimicCorruption);

        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
            target.AddBuff(BuffID.CursedInferno, 180);
        }
    }

    public class CrimsonMimic : BiomeMimics
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BigMimicCrimson);

        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.Ichor, 180);
        }
    }

    public class HallowMimic : BiomeMimics
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BigMimicHallow);

        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.Confused, 180);
        }
    }

    public class JungleMimic : BiomeMimics
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BigMimicJungle);

        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
        }
    }
}
