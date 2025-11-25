using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using System.ComponentModel;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class WaterSphere : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.WaterSphere);
        public override bool InstancePerEntity => base.InstancePerEntity;
        public int Bounces = 3;
        public override void SetDefaults(NPC npc)
        {
            npc.dontTakeDamage = true;
            base.SetDefaults(npc);
        }
        public override void AI(NPC npc)
        {
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                npc.noTileCollide = true;
            }
            else
            {
                if (Collision.CanHitLine(npc.position, npc.width, npc.height, Main.player[npc.target].Center, 1, 1))
                {
                    npc.noTileCollide = false;
                }
                if (npc.collideY && npc.oldVelocity.Y != npc.velocity.Y)
                {
                    npc.velocity.Y = -npc.oldVelocity.Y;
                    SoundEngine.PlaySound(SoundID.Item10, npc.Center);
                    Bounces--;
                }
                if (npc.collideX && npc.oldVelocity.X != npc.velocity.X)
                {
                    npc.velocity.X = -npc.oldVelocity.X;
                    SoundEngine.PlaySound(SoundID.Item10, npc.Center);
                    Bounces--;
                }
                if (Bounces == 0) npc.StrikeInstantKill();
            }
                base.AI(npc);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.Wet, 1200);
        }
    }
}
