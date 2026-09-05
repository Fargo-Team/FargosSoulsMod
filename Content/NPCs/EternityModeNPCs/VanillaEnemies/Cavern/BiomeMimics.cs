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
            /*if (DoStompAttack)
            {
                if (npc.velocity.Y == 0f) //landed from ANY jump
                {
                    //DoStompAttack = false; //this will be handled by base ai anyway

                    for (int i = 0; i < 5; i++)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.position.X + Main.rand.Next(npc.width), npc.position.Y + Main.rand.Next(npc.height),
                              Main.rand.Next(-30, 31) * .1f, Main.rand.Next(-40, -15) * .1f, ModContent.ProjectileType<FakeHeart>(), 20, 0f, Main.myPlayer);
                    }

                    SoundEngine.PlaySound(SoundID.Item14, npc.Center);

                    for (int i = 0; i < 30; i++)
                    {
                        int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Smoke, 0f, 0f, 100, default, 3f);
                        Main.dust[dust].velocity *= 1.4f;
                    }

                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                        Main.dust[dust].noGravity = true;
                        Main.dust[dust].velocity *= 7f;
                        dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                        Main.dust[dust].velocity *= 3f;
                    }

                    float scaleFactor9 = 0.5f;
                    for (int j = 0; j < 4; j++)
                    {
                        int gore = Gore.NewGore(npc.GetSource_FromThis(), npc.Center, default, Main.rand.Next(61, 64));
                        Main.gore[gore].velocity *= scaleFactor9;
                        Main.gore[gore].velocity.X += 1f;
                        Main.gore[gore].velocity.Y += 1f;
                    }
                }
            }
            else if (npc.velocity.Y > 0)
            {
                DoStompAttack = true;
            }*/

            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
        }
    }
}
