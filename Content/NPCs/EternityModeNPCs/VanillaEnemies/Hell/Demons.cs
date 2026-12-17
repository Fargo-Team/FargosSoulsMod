using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hell
{
    public class Demons : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Demon,
            NPCID.VoodooDemon,
            NPCID.RedDevil
        );

        public int Counter;
        public float Angle;
        public override void SetDefaults(NPC npc)
        {
            if (npc.type == NPCID.RedDevil)
            {
                if (npc.knockBackResist > 0.2f)
                    npc.knockBackResist = 0.2f;
                if (npc.lifeMax < 800)
                    npc.lifeMax = 800;
            }
            else
            {
                if (NPC.downedMechBossAny)
                {
                    if (npc.lifeMax < 550)
                        npc.lifeMax = 550;
                }
                else
                {
                    if (npc.lifeMax < 200)
                        npc.lifeMax = 200;
                }
            }
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(Angle);
            binaryWriter.Write(Counter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Angle = binaryReader.ReadSingle();
            Counter = binaryReader.ReadInt32();
            int demonCount = binaryReader.ReadInt32();
        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);


            if (npc.type == NPCID.Demon)
            {
                int hordeAmt = Main.rand.Next(5) + 1;
                if (!Main.hardMode)
                    hordeAmt = 2;

                if (Main.rand.NextBool(4) && npc.FargoSouls().CanHordeSplit)
                    EModeGlobalNPC.Horde(npc, hordeAmt);
            }
        }
        public override bool SafePreAI(NPC npc)
        {
            bool lineOfSight = npc.HasPlayerTarget && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0);

            if (npc.type == NPCID.Demon || npc.type == NPCID.VoodooDemon)
            {

                if (npc.HasPlayerTarget && Main.hardMode)
                {
                    npc.noTileCollide = !lineOfSight;
                }
                if (npc.ai[0] == 295f && Counter == 0 && npc.HasPlayerTarget && Main.player[npc.target].Distance(npc.Center) < 800 && lineOfSight && !Main.player[npc.target].npcTypeNoAggro[npc.type])
                {
                    Counter = -1;
                    npc.netUpdate = true;
                }
                if (Counter < 0) // dash attack
                {
                    if (!npc.HasPlayerTarget)
                    {
                        Counter = 0;
                        npc.netUpdate = true;
                    }
                    Counter--;
                    npc.knockBackResist = 0f;

                    int timer = -Counter;

                    int windupTime = 90;
                    int chargeTime = 35 + 15;
                    int endTime = 10;
                    if (timer < windupTime) // windup
                    {
                        if (timer == 2 && FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, npc.velocity, ModContent.ProjectileType<DemonFireballDash>(),
                                0, 0, Main.myPlayer, npc.whoAmI, windupTime, windupTime + chargeTime - 30);

                        Vector2 angle = Main.player[npc.target].DirectionTo(npc.Center).X.NonZeroSign() * Vector2.UnitX; //.RotatedBy(Angle);
                        npc.spriteDirection = npc.direction = -angle.X.NonZeroSign();
                        if (timer < windupTime - chargeTime)
                        {
                            Vector2 windupPos = Main.player[npc.target].Center + angle * 250;
                            float maxSpeed = 18f;
                            float accel = 0.3f;
                            float decel = 0.5f;
                            float resistance = npc.velocity.Length() * accel / maxSpeed;
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, windupPos, npc.velocity, accel - resistance, decel + resistance);
                        }
                        else if (timer == windupTime - chargeTime)
                        {
                            SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.25f }, npc.Center);
                            npc.velocity *= 0;
                        }
                        else
                        {
                            npc.velocity.X += npc.DirectionTo(Main.player[npc.target].Center).X.NonZeroSign() * 0.7f;
                            npc.velocity.Y += Math.Sign(Main.player[npc.target].Center.Y - npc.Center.Y) * 0.15f;
                            npc.noGravity = true;
                        }
                    }
                    else if (timer < windupTime + endTime) // dash end
                    {
                        npc.velocity *= 0.85f;
                    }
                    else
                    {
                        Counter = 0;
                        npc.ai[0] = 296f;
                        npc.netUpdate = true;
                    }
                    return false;
                }
                else
                {
                    npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                }
            }
            else if (npc.type == NPCID.RedDevil)
            {
                if (npc.HasPlayerTarget)
                {
                    npc.noTileCollide = !lineOfSight;
                }
                npc.defense = npc.defDefense;

                int attackDelay = 60 * 4;
                int artilleryWindup = 70;
                int artilleryTelegraph = 40;
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                Counter++;
                if (Counter > attackDelay && Counter < attackDelay + artilleryWindup)
                {
                    npc.knockBackResist = 0f;
                    Vector2 windupPos = Main.player[npc.target].Center + Vector2.UnitX * Main.player[npc.target].DirectionTo(npc.Center).X.NonZeroSign() * 450;
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, windupPos, npc.velocity, 0.8f, 0.8f);
                    npc.direction = npc.spriteDirection = npc.DirectionTo(Main.player[npc.target].Center).X.NonZeroSign();
                    if (Counter > attackDelay + artilleryWindup - artilleryTelegraph)
                    {
                        // dust
                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 vel = new Vector2(npc.direction, -1.7f) * 9;
                            vel.X += Main.rand.NextFloat(-1, 1) * 4f;
                            vel.Y -= Main.rand.NextFloat(0, 1) * 6f;
                            vel *= 2;
                            vel += npc.velocity;
                            int d = Dust.NewDust(npc.Center + vel, 10, 10, DustID.Torch, vel.X, vel.Y, Scale: 2f);
                            Main.dust[d].noGravity = true;
                        }
                    }
                    return false;
                }
                else if (Counter >= attackDelay + artilleryWindup)
                {
                    Counter = 0;
                    // fireballs
                    SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.25f }, npc.Center);
                    npc.velocity.X = npc.direction * 3;
                    npc.velocity.Y = 1.5f;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 vel = new Vector2(npc.direction, -1.7f) * 9;
                            vel.X += Main.rand.NextFloat(-1, 1) * 1.4f;
                            vel.Y -= Main.rand.NextFloat(0, 1) * 3.7f;
                            vel.X += (i - 1) * 5;
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + vel * 2, vel, ModContent.ProjectileType<DemonFireball>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1f);
                        }
                    }
                }
            }

            /*if (npc.type == NPCID.VoodooDemon) //can ignite itself to burn up its doll
            {
                const int dollBurningTime = 600;

                if (npc.lavaWet && npc.HasValidTarget
                    && (npc.DirectionTo(Main.player[npc.target].Center).X < 450 || Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0)))
                {
                    npc.buffImmune[BuffID.OnFire] = false;
                    npc.buffImmune[BuffID.OnFire3] = false;
                    npc.AddBuff(BuffID.OnFire, dollBurningTime + 60);
                }

                if (npc.onFire || npc.onFire3)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = 0.5f }, npc.Center);

                    for (int i = 0; i < 3; i++) //NOTICE ME
                    {
                        int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Torch, 0f, 0f, 0, default, (float)Counter / dollBurningTime * 3f);
                        Main.dust[d].noGravity = !Main.rand.NextBool(5);
                        Main.dust[d].noLight = true;
                        Main.dust[d].velocity *= Main.rand.NextFloat(12f);
                    }

                    if (++Counter > dollBurningTime) //doll fully burned up
                    {
                        npc.Transform(NPCID.Demon);

                        int guide = NPC.FindFirstNPC(NPCID.Guide);
                        if (guide != -1 && Main.npc[guide].active && FargoSoulsUtil.HostCheck)
                        {
                            Main.npc[guide].SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);

                            int p = npc.HasPlayerTarget ? npc.target : npc.FindClosestPlayer();
                            if (p != -1)
                            {
                                for (int i = 0; i < 8; i++)
                                {
                                    int npcType = Main.rand.NextBool() ? NPCID.LeechHead : NPCID.TheHungryII;

                                    FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, npcType,
                                        velocity: new Vector2(Main.rand.NextFloat(-5, 5) * 2, Main.rand.NextFloat(-5, 5) * 2));
                                }

                                if (ModeHandler.MasochistMode && !Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.wallBoss, NPCID.WallofFlesh))
                                {
                                    NPC.SpawnWOF(Main.player[npc.target].Center);
                                }
                            }
                        }
                    }
                }
            }*/
            return base.SafePreAI(npc);
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.lifeRegen >= 0)
                return;
            base.UpdateLifeRegen(npc, ref damage);

            if (npc.type == NPCID.VoodooDemon && npc.onFire)
            {
                damage /= 2;
                npc.lifeRegen /= 2;
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npc, npcLoot);
            FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ItemID.Blindfold, 50));
        }
    }
}
