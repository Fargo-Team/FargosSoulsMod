using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Mimics : EModeNPCBehaviour // Exclude Shadow Mimic
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Mimic,
            NPCID.PresentMimic,
            NPCID.IceMimic,
            NPCID.BigMimicCorruption,
            NPCID.BigMimicCrimson,
            NPCID.BigMimicHallow,
            NPCID.BigMimicJungle
        );

        public int InvulFrameTimer;
        public int AttackTimer = 0;
        public int Attack = 0;
        public int SubState;
        public int SubTimer;
        public int FlightCD = 0;
        public bool Flying = false;

        public Vector2 LockVector = Vector2.Zero;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(RunEmodeAI);
            if (!RunEmodeAI)
                return;
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
            binaryWriter.Write(Attack);
            binaryWriter.Write(FlightCD);
            binaryWriter.Write(LockVector.X);
            binaryWriter.Write(LockVector.Y);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            RunEmodeAI = bitReader.ReadBit();
            if (!RunEmodeAI)
                return;
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
            Attack = binaryReader.ReadInt32();
            FlightCD = binaryReader.ReadInt32();
            LockVector.X = binaryReader.ReadSingle();
            LockVector.Y = binaryReader.ReadSingle();
        }

        public override void SetDefaults(NPC npc)
        {
            if (npc.type == NPCID.IceMimic && !Main.remixWorld)
            {
                npc.life = npc.lifeMax = (int)Math.Round(npc.lifeMax * 0.6);
                npc.defDamage = npc.damage = (int)Math.Round(npc.damage / 2f);
                npc.defDefense = npc.defense = (int)Math.Round(npc.defense / 2f);
                npc.knockBackResist *= 1.25f;
                npc.value /= 2;
            }
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (npc.type == NPCID.Mimic)
            {
                if (npc.position.Y / 16f > Main.UnderworldLayer)
                {// Exclude Shadow Mimic
                    RunEmodeAI = false;
                }
                else if (!Main.remixWorld)
                {// Do this stuff here because it's impossible to discern between Mimic variations in SetDefaults
                    npc.life = npc.lifeMax = (int)Math.Round(npc.lifeMax * 0.6);
                    npc.defDamage = npc.damage = (int)Math.Round(npc.damage / 2f);
                    npc.defDefense = npc.defense = (int)Math.Round(npc.defense / 2f);
                    npc.knockBackResist *= 1.25f;
                    npc.value /= 2;
                }
            }
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (!RunEmodeAI)
                return;
            //pretending to be chest
            if (npc.ai[0] == 0 && !npc.IsABestiaryIconDummy)
            {
                npc.frame.Y = 0;
                npc.frameCounter = 0;
                if (npc.ai[3] == 2f)
                {
                    npc.frame.Y += frameHeight * 6;
                }
            }
            if (Attack == 0 && SubState is 2 or 3)
            {
                npc.frame.Y = 0;
                npc.frameCounter = 0;
                if (npc.ai[3] == 2f)
                {
                    npc.frame.Y += frameHeight * 6;
                }
            }
        }

        public override bool SafePreAI(NPC npc)
        {
            if (npc.type != NPCID.Mimic && npc.type != NPCID.PresentMimic && npc.type != NPCID.IceMimic)
            {
                return base.PreAI(npc);
            }
            if (!npc.HasValidTarget)
                npc.TargetClosest();
            /*{ // does not use TargetClosest as it causes a strange bug when in chest form
                int p = Player.FindClosest(npc.position, npc.width, npc.height);
                if (p.IsWithinBounds(Main.maxPlayers) && Main.player[p].Alive() && Main.player[p].DistanceSQ(npc.Center) < 600 * 6000)
                {
                    npc.target = p;
                }
                else return base.PreAI(npc);
            }*/
            Player player = Main.player[npc.target];

            if (player.active && player.Center.DistanceSQ(npc.Center) > 600 * 600)
            {
                npc.ai[0] = 0f;
                npc.ai[1] = 0f;
                npc.ai[2] = 0f;
                npc.velocity = new Vector2(0, 10);

                npc.position.X = (int)(npc.position.X / 16) * 16;
                npc.dontTakeDamage = true;

                return false;
            }

            bool returnbool = base.SafePreAI(npc);

            if (!Main.hardMode && npc.life > npc.lifeMax * 0.9f)
                return returnbool;

            const int AttackCD = 240; //time between attacks where mimic does the vanilla ai

            if (npc.type == NPCID.Mimic || npc.type == NPCID.PresentMimic || npc.type == NPCID.IceMimic) //delete ice mimic and give it its own attacks later
            {
                if (npc.life < npc.lifeMax && npc.ai[0] == 1 && player.active && !player.dead) //if mimic awake and target active
                {
                    if (AttackTimer == AttackCD - 5) //get random a bit before, for net sync
                    {


                        Attack = Main.rand.Next(3);
                        if (Attack == 2) // double chance for coin spit
                            Attack = 1;
                        if (npc.Distance(player.Center) > 500 || !Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1)) // always slam if far or no LOS
                            Attack = 0;
                        npc.netUpdate = true;
                        NetSync(npc);
                    }
                    if (AttackTimer >= AttackCD)
                    {

                        int timer = AttackTimer - AttackCD;
                        switch (Attack)
                        {
                            case 0: // slam
                                {
                                    if (SubState == 0)
                                    {
                                        if (npc.velocity.Y == 0)
                                        {
                                            SubState = 1;
                                            npc.netUpdate = true;
                                        }
                                    }
                                    else if (SubState == 1)
                                    {

                                        npc.noTileCollide = true;
                                        var desiredPos = player.Center - Vector2.UnitY * 170;
                                        if (npc.Center.Y > player.Center.Y)
                                            desiredPos = new(MathHelper.Lerp(npc.Center.X, desiredPos.X, 0.4f), desiredPos.Y);

                                        npc.noGravity = true;
                                        Movement(npc, desiredPos, 2f, 12);
                                        npc.spriteDirection = npc.direction = npc.DirectionTo(desiredPos).X.NonZeroSign();

                                        if (npc.Distance(desiredPos) < 40 && Math.Abs(npc.Center.X - desiredPos.X) < 15)
                                        {
                                            SubState = 2;
                                            npc.netUpdate = true;
                                        }
                                    }
                                    else if (SubState == 2)
                                    {
                                        npc.velocity *= 0;
                                        npc.noGravity = true;
                                        SubTimer++;
                                        if (SubTimer >= 20)
                                        {
                                            SubState = 3;
                                            npc.velocity.Y += 1;
                                        }
                                    }
                                    else
                                    {
                                        npc.noGravity = true;

                                        if (!Collision.SolidCollision(npc.position, npc.width, npc.height))
                                            npc.noTileCollide = false;

                                        npc.velocity.X *= 0;
                                        if (npc.velocity.Y == 0)
                                        {
                                            if (timer == 1)
                                            {
                                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);

                                                for (int i = -3; i <= 3; i++)
                                                {
                                                    var pos = npc.Bottom + Vector2.UnitX * 16 * i;
                                                    pos.X += Main.rand.NextFloat(-10f, 10f);
                                                    var oldY = pos.Y;
                                                    pos = FargoSoulsUtil.FindGround(pos, true);
                                                    if (Math.Abs(oldY - pos.Y) < 16 * 4)
                                                    {
                                                        Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 7);
                                                        SmokeCloudParticle.EasySpawn(pos, vel, Color.WhiteSmoke, 40, 0.25f, 1f);
                                                    }

                                                }

                                                if (FargoSoulsUtil.HostCheck)
                                                {
                                                    for (int i = -1; i <= 1; i += 2)
                                                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, (-Vector2.UnitY).RotatedBy(MathHelper.PiOver2 * i) * 8, ModContent.ProjectileType<FakeHeart>(), Main.hardMode ? 80 : 40, 0f, Main.myPlayer);
                                                }
                                            }
                                            AttackTimer++;
                                            if (timer >= 30)
                                            {
                                                npc.noGravity = false;
                                                npc.noTileCollide = false;
                                                AttackTimer = 0;
                                                npc.netUpdate = true;
                                            }

                                        }
                                        if (npc.velocity.Y < 20)
                                            npc.velocity.Y += 1f;
                                    }
                                }
                                break;
                            default:
                                {
                                    Attack = 0;
                                }
                                break;
                        }
                        returnbool = false; //don't run AI when attacking
                    }
                    else
                    {
                        SubState = 0;
                        SubTimer = 0;

                        AttackTimer++;

                        if (npc.Distance(player.Center) > 500 || !Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1))
                            AttackTimer++;
                    }

                }
            }

            return returnbool;
        }
        public static void Movement(NPC npc, Vector2 desiredPos, float speedMod, int maxMovementSpeed)
        {
            float Acceleration = 0.25f;

            float accel = Acceleration * speedMod;
            float decel = Acceleration * 5 * speedMod;
            float max = maxMovementSpeed * speedMod;
            float resistance = npc.velocity.Length() * accel / max;
            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, accel - resistance, decel + resistance);
        }
        public override void AI(NPC npc)
        {
            if (!RunEmodeAI)
                return;
            base.AI(npc);

            if (npc.type == NPCID.Mimic || npc.type == NPCID.PresentMimic || npc.type == NPCID.IceMimic)
            {
                npc.dontTakeDamage = false;
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (!RunEmodeAI)
                return;
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<MidasBuff>(), 600);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
        }
    }
}
