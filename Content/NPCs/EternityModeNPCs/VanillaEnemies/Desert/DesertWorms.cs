using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class DesertWorms : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.DuneSplicerBody,
            NPCID.DuneSplicerHead,
            NPCID.DuneSplicerTail,
            NPCID.TombCrawlerHead,
            NPCID.TombCrawlerBody,
            NPCID.TombCrawlerTail
        );

        public override void AI(NPC npc)
        {
            if (npc.realLife == npc.whoAmI && npc.localAI[0] == 1)
            {
                Vector2 pos = npc.Center + Vector2.UnitX * npc.width / 2;
                pos += (Vector2.UnitY * npc.height / 4 * Main.rand.NextFloatDirection()).RotatedBy(npc.rotation - MathHelper.PiOver2);
                float scale = npc.type == NPCID.TombCrawlerHead ? 1f : 1.5f;
                Dust d = Dust.NewDustPerfect(pos + Main.rand.NextVector2Circular(1, 1), ModContent.DustType<DuneDiggerDust>(), Scale: scale);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
                d.velocity -= 2 * scale * Vector2.UnitX.RotatedBy(npc.rotation - MathHelper.PiOver2) * npc.direction;
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (npc.realLife == npc.whoAmI) //is the head
            {
                target.FargoSouls().AddBuffNoStack(ModContent.BuffType<StunnedBuff>(), 60);
                target.longInvince = true;
            }
        }
    }
}
