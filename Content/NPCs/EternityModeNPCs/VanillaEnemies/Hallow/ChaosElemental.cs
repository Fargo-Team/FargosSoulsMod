using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hallow
{
    public class ChaosElemental : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.ChaosElemental);

        int HitCooldown;
        public override void AI(NPC npc)
        {
            if (HitCooldown > 0) HitCooldown--;
            if (npc.justHit && HitCooldown == 0) //onhitbyanything just doesnt work??
            {
                npc.ai[3] = 180; //teleport
                HitCooldown = 60;
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<UnstableBuff>(), 240);
        }
    }
}
