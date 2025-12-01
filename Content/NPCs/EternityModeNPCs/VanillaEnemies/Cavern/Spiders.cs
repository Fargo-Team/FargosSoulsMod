using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Spiders : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.BloodCrawler,
            NPCID.BloodCrawlerWall,
            NPCID.JungleCreeper,
            NPCID.JungleCreeperWall,
            NPCID.WallCreeper,
            NPCID.WallCreeperWall,
            NPCID.BlackRecluse,
            NPCID.BlackRecluseWall
        );

        public int Counter;
        public bool TargetIsWebbed;
        public bool MadeSound;
        public override void AI(NPC npc)
        {
            base.AI(npc);

            if (npc.type == NPCID.WallCreeperWall || npc.type == NPCID.BloodCrawlerWall || npc.type == NPCID.JungleCreeperWall)
            {
                if (npc.HasValidTarget && Collision.CanHit(npc, Main.player[npc.target]) && npc.HasValidTarget && npc.Distance(Main.player[npc.target].Center) < 450)
                    Counter += npc.type == NPCID.JungleCreeperWall ? 2 : 1;

                if (npc.type == NPCID.JungleCreeperWall)
                    npc.localAI[0] = 0; //no vanilla spit

                if (Counter >= 300)
                {
                    npc.velocity *= 0.9f;
                    Vector2 spawnpos = new Vector2(npc.Center.X - 5, npc.Center.Y - 5) + npc.rotation.ToRotationVector2() * 6f + npc.velocity;
                    Dust d = Dust.NewDustDirect(spawnpos, 0, 0, DustID.Web, Scale: 1.5f);
                    d.velocity = npc.rotation.ToRotationVector2().RotatedByRandom(MathHelper.Pi / 5) * Main.rand.NextFloat(4f, 6f);
                    d.noGravity = true;
                    d.color = npc.type == NPCID.BloodCrawlerWall ? Color.LightPink : default;
                }

                if (Counter > 420)
                {
                    Counter = 0;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, 14f * npc.SafeDirectionTo(Main.player[npc.target].Center), ProjectileID.WebSpit, 9, 0f, Main.myPlayer);
                        if (p.IsWithinBounds(Main.maxProjectiles))
                            Main.projectile[p].timeLeft /= 2;
                    }
                }
            }

            if (npc.type == NPCID.BlackRecluse || npc.type == NPCID.BlackRecluseWall)
            {
                int t = npc.HasPlayerTarget ? npc.target : npc.FindClosestPlayer();

                if (npc.localAI[0] > 180)
                {
                    Vector2 spawnpos = new Vector2(npc.Center.X - 5, npc.Center.Y - 5) + npc.rotation.ToRotationVector2() * 6f + npc.velocity;
                    Dust d = Dust.NewDustDirect(spawnpos, 0, 0, DustID.Web, Scale: 1.5f);
                    d.velocity = npc.rotation.ToRotationVector2().RotatedByRandom(MathHelper.Pi / 5) * Main.rand.NextFloat(4f, 6f);
                    d.noGravity = true;
                }
                if (t != -1)
                {
                    Player target = Main.player[t];

                    if (++Counter > 10)
                    {
                        Counter = 0;
                        TargetIsWebbed = false;

                        if (t != -1)
                        {
                            int b = target.FindBuffIndex(BuffID.Webbed);
                            TargetIsWebbed = (b != -1) || target.stickyBreak > 0; //remember if target is webbed until counter activates again
                        }
                    }

                    if (TargetIsWebbed)
                    {
                        if (!MadeSound)
                        {
                            EmoteBubble.NewBubble(EmoteID.DebuffPoison, new(npc), 60);
                            SoundEngine.PlaySound(SoundID.Zombie7 with { Pitch = 0.5f }, npc.Center);
                            MadeSound = true;
                        }
                        npc.localAI[0] = 0; //no vanilla spit
                        npc.position += npc.velocity;
                    }
                    else MadeSound = false;
                }
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (npc.type == NPCID.BlackRecluseWall && TargetIsWebbed)
            {
                target.ClearBuff(BuffID.Webbed);
                target.AddBuff(BuffID.Venom, 180);
                SoundEngine.PlaySound(SoundID.NPCDeath22 with {Pitch = 0.5f}, npc.Center);
                target.longInvince = true;
            }
        }

        public override Color? GetAlpha(NPC npc, Color drawColor)
        {
            if (TargetIsWebbed)
            {
                drawColor.R = 255;
                drawColor.G /= 3;
                drawColor.B /= 3;
                return drawColor;
            }

            return base.GetAlpha(npc, drawColor);
        }
    }
}
