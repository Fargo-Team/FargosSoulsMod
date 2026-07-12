using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle
{
    public class Hornets : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Hornet,
            NPCID.HornetFatty,
            NPCID.HornetHoney,
            NPCID.HornetLeafy,
            NPCID.HornetSpikey,
            NPCID.HornetStingy,
            NPCID.BigHornetFatty,
            NPCID.BigHornetHoney,
            NPCID.BigHornetLeafy,
            NPCID.BigHornetSpikey,
            NPCID.BigHornetStingy,
            NPCID.BigMossHornet,
            NPCID.GiantMossHornet,
            NPCID.LittleHornetFatty,
            NPCID.LittleHornetHoney,
            NPCID.LittleHornetLeafy,
            NPCID.LittleHornetSpikey,
            NPCID.LittleHornetStingy,
            NPCID.LittleMossHornet,
            NPCID.MossHornet,
            NPCID.TinyMossHornet
        );

        public int Timer;
        public int ShootTimer;
        public bool DoingTheThing = false;

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.Poisoned] = true;
            npc.buffImmune[BuffID.Venom] = true;
        }
        public override bool SafePreAI(NPC npc)
        {
            DoingTheThing = false;
            int timeMax = 140;
            ShootTimer++;
            ShootTimer %= (timeMax + 1);
            //put here so they dont all dash at once after you get swarming
            if (++Timer > (WorldSavingSystem.MasochistModeReal ? 240 : 420))
            {
                Timer = 0;
            }
            npc.ai[0] = -3000; // no vanilla stingers
            if (npc.HasPlayerTarget)
            {
                bool lineOfSight = Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0) && npc.Distance(Main.player[npc.target].Center) < 1000;
                if (lineOfSight)
                {
                    DoingTheThing = true;
                    var target = Main.player[npc.target];
                    npc.direction = npc.spriteDirection = (int)npc.HorizontalDirectionTo(target.Center);
                    npc.rotation = npc.velocity.X / 10;



                    npc.direction = npc.spriteDirection = (int)npc.HorizontalDirectionTo(target.Center);

                    int teleTime = 30;
                    if (ShootTimer == timeMax - teleTime)
                    {
                        npc.velocity -= npc.DirectionTo(target.Center) * 5;
                    }
                    if (ShootTimer > timeMax - teleTime)
                    {
                        npc.velocity *= 0.96f;
                    }
                    else
                    {
                        Vector2 offset = Vector2.UnitX * 120 * -npc.direction + Vector2.UnitY * 140 * Math.Sign(npc.position.Y - target.position.Y);

                        Vector2 pos = target.Center + offset;
                        for (int i = 0; i <= 10; i++)
                        {
                            if (!Collision.SolidCollision(pos - npc.Size / 2, npc.width, npc.height))
                                break;
                            pos = target.Center + Vector2.Lerp(offset, offset / 4, i / 10f);

                        }

                        float maxSpeed = 8f;
                        float accel = 0.08f;
                        float decel = 0.3f;
                        float resistance = npc.velocity.Length() * accel / maxSpeed;
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, pos, npc.velocity, accel - resistance, decel + resistance);

                        foreach (var n in Main.ActiveNPCs)
                        {
                            if (n.whoAmI != npc.whoAmI && n.TryGetGlobalNPC(out Hornets h) && h.DoingTheThing && npc.DistanceSQ(n.Center) < n.width * 7)
                            {
                                npc.velocity += n.DirectionTo(npc.Center);
                            }
                        }
                        //npc.velocity = npc.velocity.ClampLength(0, 4);
                    }
                    if (ShootTimer == timeMax)
                    {
                        SoundEngine.PlaySound(SoundID.Item17, npc.position);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            float num20 = 8f;
                            Vector2 vector4 = new Vector2(npc.position.X + (float)npc.width * 0.5f, npc.position.Y + (float)(npc.height / 2));
                            float num21 = target.Center.X - vector4.X + (float)Main.rand.Next(-20, 21);
                            float num22 = target.Center.Y - vector4.Y + (float)Main.rand.Next(-20, 21);

                            float num23 = (float)Math.Sqrt(num21 * num21 + num22 * num22);
                            num23 = num20 / num23;
                            num21 *= num23;
                            num22 *= num23;
                            int num24 = (int)(10f * npc.scale);
                            if (npc.type == NPCID.MossHornet)
                            {
                                num24 = (int)(30f * npc.scale);
                            }
                            int num25 = 55;
                            int num26 = Projectile.NewProjectile(npc.GetSource_FromAI(), vector4.X, vector4.Y, num21, num22, num25, num24, 0f, Main.myPlayer);
                            Main.projectile[num26].timeLeft = 300;
                            npc.netUpdate = true;
                        }
                    }
                    return false;

                }
                else
                {
                    bool shouldNotTileCollide = npc.HasValidTarget
                       && Main.player[npc.target].FargoSouls().Swarming
                       && !Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0);
                    if (shouldNotTileCollide)
                        npc.noTileCollide = true;
                    else if (npc.noTileCollide && !Collision.SolidCollision(npc.position, npc.width, npc.height)) //still intangible, but should stop, and isnt on tiles
                        npc.noTileCollide = false;

                    if (npc.noTileCollide || (npc.HasValidTarget && Main.player[npc.target].FargoSouls().Swarming))
                    {
                        int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.JungleSpore, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f);
                        Main.dust[d].noGravity = true;

                        if (Timer == 0) //if player behind blocks, periodically dash closer
                        {
                            if (!Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0))
                                npc.velocity = Math.Min(6f, npc.velocity.Length()) * npc.SafeDirectionTo(Main.player[npc.target].Center);

                            //move in more frequently when especially far away
                            if (npc.Distance(Main.player[npc.target].Center) > 1200)
                                Timer += 90;

                            npc.netUpdate = true;
                            NetSync(npc);
                        }
                    }
                }
            }

            return base.SafePreAI(npc);
        }

        public override bool CheckDead(NPC npc)
        {
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.beeBoss, NPCID.QueenBee))
            {
                npc.active = false;
                if (npc.DeathSound != null)
                    SoundEngine.PlaySound(npc.DeathSound.Value, npc.Center);
                return false;
            }

            return base.CheckDead(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<SwarmingBuff>(), 600);
        }
    }
}
