using System;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies
{
    public class AngryDandelion : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Dandelion);

        public override void AI(NPC npc)
        {
            npc.TargetClosest(false);
            Player target = Main.player[npc.target];
            if (target == null || !target.Alive())
                return;

            //re-enabling vanilla shooting logic when it would normally not shoot
            if (npc.ai[0] == 0 && Math.Abs(npc.Center.X - target.Center.X) <= 600 && Math.Abs(npc.Center.Y - target.Center.Y) <= 250)
            {
                npc.ai[0] = 1;

                if (npc.localAI[0] != 1f)
                    return;

                npc.localAI[1] += 1f;
                if (npc.localAI[1] > 80f)
                {
                    npc.ai[0] = 0f;
                    npc.netUpdate = true;
                }
                else
                {
                    if (npc.localAI[1] != 40f)
                        return;

                    for (int i = 0; i < 1 + Main.rand.Next(3); i++)
                    {
                        int dir = (int)npc.HorizontalDirectionTo(target.Center);

                        Vector2 vector = new(dir * Main.rand.Next(-2, 10), 10 + Main.rand.Next(-6, 6));
                        Vector2 vel = new Vector2(2f * dir, -2f) + (vector * 0.25f);
                        if (vel.Y > -3f)
                            vel.Y = -3f;
                        if (vel.X.NonZeroSign() != Math.Sign(Main.windSpeedCurrent))
                            vel.X /= 2;
                        Vector2 pos = npc.Center + vector + (Vector2.UnitX * 6 * dir);
                        Projectile.NewProjectile(npc.GetSource_FromAI(), pos, vel, ProjectileID.DandelionSeed, 7, 1f, Main.myPlayer, 0f, npc.target);
                    }

                    npc.netUpdate = true;
                }
            }
        }

        public override void FindFrame(NPC npc, int frameHeight) //because vanilla sets direction in findframe fsr
        {
            Player target = Main.player[npc.target];
            if (target == null || !target.Alive())
                return;

            if (npc.ai[0] == 1 && Math.Abs(npc.Center.X - target.Center.X) <= 600 && Math.Abs(npc.Center.Y - target.Center.Y) <= 250)
                npc.spriteDirection = (int)-npc.HorizontalDirectionTo(target.Center);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Dazed, 60);
        }
    }

    public class DandelionGlobalProjectile : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.type == ProjectileID.DandelionSeed;
        public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(BuffID.Dazed, 60);
        }
    }
}
