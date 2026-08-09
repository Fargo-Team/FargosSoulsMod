using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Desert;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class SandElemental : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SandElemental);

        public int CurrentAttack;
        public int ReversingAnimation;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(CurrentAttack);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            CurrentAttack = binaryReader.ReadInt32();
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (npc.GetLifePercent() >= 1f)
                return false;
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }

        public override bool SafePreAI(NPC npc)
        {
            Player target = Main.player[npc.target];
            if (npc.ai[0] == 53f && npc.HasValidTarget) //when it would spawn tornados
            {
                List<Point> list = new();
                Vector2 pos = target.Center + new Vector2(target.velocity.X * 30f, 0f);
                if (npc.Distance(pos) < 2000f && FargoSoulsUtil.HostCheck)
                {
                    Point point = pos.ToTileCoordinates();
                    for (int i = 0; i < 1000; i++)
                    {
                        if (list.Count >= 5)
                            break;

                        bool cancel = false;
                        int xOffset = Main.rand.Next(point.X - 60, point.X + 61);
                        foreach (Point p in list)
                        {
                            if (Math.Abs(p.X - xOffset) < 20)
                            {
                                cancel = true;
                                break;
                            }
                        }

                        if (!cancel)
                        {
                            int startY = point.Y - 20;
                            Collision.ExpandVertically(xOffset, startY, out var _, out var bottomY, 1, 51);
                            if (StrayMethods.CanSpawnSandstormHostile(new Vector2(xOffset, bottomY - 15) * 16f, 15, 15))
                                list.Add(new Point(xOffset, bottomY - 15));
                        }
                    }

                    foreach (Point p in list)
                    {
                        int mark = Projectile.NewProjectile(npc.GetSource_FromAI(), p.ToWorldCoordinates(), Vector2.Zero, ProjectileID.SandnadoHostileMark, 0, 0f, 0);
                        if (mark.IsWithinBounds(Main.maxProjectiles))
                        {
                            //Main.projectile[mark].extraUpdates += 1; //evil
                            Main.projectile[mark].ai[2] = CurrentAttack == 1 ? 2 : 1;
                        }
                    }
                }

                npc.ai[0] = 55f; //just so i dont need to copy the rest of the code to make everything else function for one frame
            }


            if (ReversingAnimation > 1)
            {
                npc.ai[0]--;
                ReversingAnimation--;
            }

            if (npc.ai[0] == 125f)
            {
                if (ReversingAnimation == 0)
                    ReversingAnimation = 60;

                if (CurrentAttack == 1) //spawning bones
                {
                    if (ReversingAnimation % 6 == 0)
                    {
                        float progress = ReversingAnimation / 60f;
                        float x = MathHelper.Lerp(0, 1600, progress) * -Math.Sign(Main.windSpeedCurrent);
                        x += Main.rand.NextFloat(-60, 60);
                        npc.TargetClosest();
                        Vector2 pos = target.Center + Vector2.UnitX * x + Vector2.UnitY * -Main.rand.NextFloat(600, 800);

                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(npc.GetSource_FromAI(), pos, new(Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(0, 4)), ModContent.ProjectileType<BoneRain>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0);
                    }

                    if (ReversingAnimation == 60) //bone rain indicator
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            for (int j = -10; j < 10; j++)
                            {
                                Vector2 pos = target.Center + new Vector2(120 * j * -Math.Sign(Main.windSpeedCurrent), -500);
                                pos.Y -= i * 30;
                                new SmokeCloudParticle(pos + target.velocity, new(10 * Math.Sign(Main.windSpeedCurrent), 12), Color.SandyBrown, Main.rand.Next(50, 70), 1f, 1f).Spawn();
                            }
                        }

                        SoundEngine.PlaySound(SoundID.NPCHit54 with { Pitch = 0.5f }, npc.Top);
                    }
                }
            }

            if (npc.ai[0] == 1)
            {
                if (CurrentAttack == 0)
                    CurrentAttack = Main.rand.Next(1, 3);
                else
                    CurrentAttack = CurrentAttack == 1 ? 2 : 1;
                ReversingAnimation = 0;
                NetSync(npc);
            }

            //FargoSoulsUtil.PrintAI(npc);
            return base.SafePreAI(npc);
        }
    }

    public class SandnadoGlobalProjectile : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.type == ProjectileID.SandnadoHostile && WorldSavingSystem.EternityMode)
            {
                FargoSoulsUtil.GetOrigin(projectile, source, out Projectile? sourceProj);
                if (sourceProj != null && sourceProj.type == ProjectileID.SandnadoHostileMark)
                {
                    projectile.ai[2] = sourceProj.ai[2];
                    if (sourceProj.ai[2] != 0)
                        projectile.Center += new Vector2(0, projectile.height / 6);
                }
            }
        }

        public override void AI(Projectile projectile)
        {
            if (projectile.type == ProjectileID.SandnadoHostile && projectile.ai[2] != 0 && WorldSavingSystem.EternityMode)
            {
                projectile.Center += new Vector2(0, projectile.height / 6); //makes it shorter

                if (projectile.ai[1] == 0 && projectile.ai[2] == 1)
                {
                    //spawn waves
                    if (projectile.ai[0] >= 60 && projectile.ai[0] <= 90 && (Main.rand.NextBool(12) || projectile.ai[0] == 90))
                    {
                        projectile.ai[1] = 1;
                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 vel = Vector2.UnitX * 1f * i;
                            Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Bottom + Vector2.UnitY * 48, vel, ModContent.ProjectileType<SandWave>(), projectile.damage, projectile.knockBack, projectile.owner);
                        }
                    }

                    //dust indic
                    for (int i = -1; i <= 1; i += 2)
                    {
                        Vector2 pos = FargoSoulsUtil.FindGround(projectile.Bottom) + Main.rand.NextVector2Circular(projectile.width, 8);
                        Vector2 vel = new(Main.rand.NextFloat(6, 9) * i, -Main.rand.NextFloat(3, 6));
                        Dust d = Dust.NewDustPerfect(pos, DustID.SandstormInABottle, vel, Scale: 1.3f);
                        d.noGravity = true;
                    }
                }
            }
        }
    }
}
