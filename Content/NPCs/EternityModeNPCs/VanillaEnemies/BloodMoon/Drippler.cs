using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.BloodMoon
{
    public class Drippler : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Drippler);
        public int EatenDemonEyes;
        public NPC? CurrentScrumptiousDemonEye;
        private static List<int> DemonEyes => [NPCID.DemonEye, NPCID.DemonEye2, NPCID.DemonEyeOwl, NPCID.DemonEyeSpaceship,NPCID.CataractEye, NPCID.CataractEye2, NPCID.SleepyEye,
            NPCID.SleepyEye2, NPCID.DialatedEye, NPCID.DialatedEye2, NPCID.GreenEye, NPCID.GreenEye2, NPCID.PurpleEye, NPCID.PurpleEye2];
        public int ShotTimer;
        public override bool SafePreAI(NPC npc)
        {
            if (EatenDemonEyes < 3)
            {
                foreach (NPC n in Main.npc.Where(x => x.active && DemonEyes.Contains(x.type)))
                {
                    // eat
                    if (Collision.CheckAABBvAABBCollision(n.position, new(n.width, n.height), npc.position, new(npc.width, npc.height)))
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath13, npc.Center);
                        npc.scale += 0.5f;
                        npc.width = (int)(28 * npc.scale);
                        npc.height = (int)(30 * npc.scale);
                        npc.Center = npc.Center - 2 * npc.scale * Vector2.UnitY;
                        n.active = false;
                        int healVal = (int)Math.Round((double)(n.life / 2));
                        npc.lifeMax += healVal;
                        if (FargoSoulsUtil.HostCheck)
                        {
                            npc.HealEffect(healVal);
                            npc.life += healVal;
                        }

                        npc.knockBackResist -= 0.5f;
                        if (npc.knockBackResist < 0)
                            npc.knockBackResist = 0;

                        EatenDemonEyes++;
                    }

                    // hover towards nearby alive demon eyes
                    if (n.Distance(npc.Center) < 16 * 8 && Collision.CanHitLine(npc.Center, 0, 0, n.Center, 0, 0) && CurrentScrumptiousDemonEye == null)
                    {
                        CurrentScrumptiousDemonEye = n;
                    }
                    if (CurrentScrumptiousDemonEye != null)
                    {
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, n.Center, npc.velocity, 0.1f, 0.1f);
                        return false;
                    }
                }
            }
            if (CurrentScrumptiousDemonEye != null && !CurrentScrumptiousDemonEye.active)
            {
                CurrentScrumptiousDemonEye = null;
            }
            if (EatenDemonEyes > 0)
            {
                if (CurrentScrumptiousDemonEye == null && npc.HasPlayerTarget && Collision.CanHitLine(npc.Center, 1, 1, Main.player[npc.target].Center, 1, 1))
                {
                    ShotTimer += 1;
                    int start = 120;
                    int teleTime = 80;
                    int freqer = 10;

                    if (ShotTimer > start)
                    {
                        if (ShotTimer < start + teleTime)
                        {
                            if (ShotTimer % 2 == 0)
                            {
                                float randRot = Main.rand.NextFloat(-MathHelper.TwoPi, MathHelper.TwoPi);
                                Vector2 rot = Vector2.UnitX.RotatedBy(randRot);
                                Player player = Main.player[npc.target];
                                SmokeCloudParticle.EasySpawn(npc.Center + Main.rand.NextVector2Circular(npc.width / 3, npc.width / 3), npc.DirectionTo(player.Center).RotatedByRandom(MathHelper.PiOver2 * 0.2f) * 4, Color.Crimson, 40, 0.25f, 1.02f);
                            }
                        }
                        if (ShotTimer >= start + teleTime && (ShotTimer - start - teleTime) % freqer == 0)
                        {
                            if (ShotTimer == start + teleTime + freqer * (EatenDemonEyes - 1))
                                ShotTimer = 0;
                            Player player = Main.player[npc.target];
                            npc.velocity -= npc.DirectionTo(player.Center) * 3f / EatenDemonEyes;

                            if (FargoSoulsUtil.HostCheck)
                            {
                                int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, npc.DirectionTo(player.Center - Vector2.UnitY * 90 * Math.Abs(npc.Center.X - player.Center.X) / 400).RotatedByRandom(MathHelper.PiOver2 * 0.2f) * 7, ProjectileID.BloodShot, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                if (p.IsWithinBounds(Main.maxProjectiles))
                                {
                                    Main.projectile[p].tileCollide = true;
                                    Main.projectile[p].netUpdate = true;
                                }
                            }
                        }
                    }
                }
            }
            return base.SafePreAI(npc);
        }

        public override void ModifyHoverBoundingBox(NPC npc, ref Rectangle boundingBox)
        {
            boundingBox = npc.Hitbox;
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
            if (FargoSoulsUtil.HostCheck)
            {
                for (int i = 0; i < EatenDemonEyes; i++)
                {
                    int n = NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.DemonEye);
                    if (n != Main.maxNPCs)
                    {
                        Main.npc[n].life = Main.npc[n].lifeMax / 2;
                        Main.npc[n].FargoSouls().CanHordeSplit = false;
                        Main.npc[n].velocity = Main.rand.NextVector2Circular(8, 8);
                        Main.npc[n].netUpdate = true;
                    }
                }
            }
        }
    }
}
