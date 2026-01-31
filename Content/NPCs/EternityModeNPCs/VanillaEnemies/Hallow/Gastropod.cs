using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hallow
{
    public class Gastropod : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Gastropod);

        public bool Shooting;
        public int Frame; //0-2 idle, 3-5 opening, 6 shooting, 7-11 closing
        public Vector2 LockPos;
        public override bool SafePreAI(NPC npc)
        {
            Player target = Main.player[npc.target];
            if (Shooting)
            {
                npc.velocity *= 0.9f;
                if (npc.ai[3]++ < 100)
                {
                    if (npc.ai[3] == 36)
                    {
                        npc.TargetClosest();
                        LockPos = target.Center;
                        npc.knockBackResist = npc.FargoSouls().defKnockBackResist / 2;
                    }
                    if (npc.ai[3] % 9 == 0)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 dist = LockPos - npc.Center;
                            dist.Normalize();
                            dist *= 7f;
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, dist.RotatedByRandom(MathHelper.Pi / 30), ProjectileID.PinkLaser, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.83f), 0f, Main.myPlayer);
                            npc.velocity -= dist / 5;
                        }
                        Frame = 6;
                    }
                    if (npc.ai[3] % 9 == 2)
                        Frame = 5;
                }
                if (npc.ai[3] >= 60)
                {
                    if (npc.ai[3] == 60) Frame = 7;
                    if (npc.ai[3] % 6 == 0) Frame++;
                    if (npc.ai[3] >= 126)
                    {
                        Shooting = false;
                        npc.ai[3] = 0;
                        npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                    }
                }

                if (npc.collideX || npc.collideY)
                {
                    if (npc.velocity.X != npc.oldVelocity.X)
                        npc.velocity.X = -npc.oldVelocity.X;
                    if (npc.velocity.Y != npc.oldVelocity.Y)
                        npc.velocity.Y = -npc.oldVelocity.Y;
                }

                return false;
            }
            return base.SafePreAI(npc);
        }

        public override void AI(NPC npc)
        {
            if (FargoSoulsUtil.HostCheck && npc.ai[3] == 0f && npc.localAI[1] > 0)
                npc.localAI[1] -= 0.5f; //higher shooting cd
            if (npc.ai[3] > 0)
                npc.velocity *= 0.9f;
            if (npc.ai[3] >= 31)
            {
                Shooting = true;
                Frame = 6;
            }
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (Shooting)
                npc.frame.Y = Frame * frameHeight;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Slimed, 240);
        }

        public override void OnKill(NPC npc)
        {
            if (Main.rand.NextBool(10) && FargoSoulsUtil.HostCheck) //pilot down!!!!
                FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, NPCID.Pinky, velocity: new(npc.velocity.X, -12));
        }
        public override void OnHitByAnything(NPC npc, Player player, NPC.HitInfo hit, int damageDone)
        {
            npc.justHit = false; //dont interrupt shot animation
        }
    }
}
