using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class GiantShelly : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.GiantShelly,
            NPCID.GiantShelly2
            );

        public int BounceCount;
        public override void AI(NPC npc)
        {
            base.AI(npc);

            //kb immune during any part of spin
            if (npc.ai[0] > 0)
                npc.knockBackResist = 0f;
            else npc.knockBackResist = npc.FargoSouls().defKnockBackResist;

            //bounce during spin
            if (npc.ai[0] == 3 && npc.ai[1] >= 10 && (npc.collideY || npc.collideX) && BounceCount < 4)
            {
                if (npc.velocity != npc.oldVelocity)
                {
                    BounceCount++;
                    if (!Main.dedServ) 
                        SoundEngine.PlaySound(SoundID.GlommerBounce with {MaxInstances = 1}, npc.Center);
                }
                if (npc.velocity.X != npc.oldVelocity.X)
                    npc.velocity.X = -npc.oldVelocity.X;
                if (npc.velocity.Y != npc.oldVelocity.Y)
                    npc.velocity.Y = -npc.oldVelocity.Y;
            }
            if (npc.ai[0] == 4) 
                BounceCount = 0;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
            target.AddBuff(BuffID.Slow, 120);
        }

        public override void OnHitByAnything(NPC npc, Player player, NPC.HitInfo hit, int damageDone)
        {
            npc.justHit = false; //dont interrupt spin timer
        }
    }
}
