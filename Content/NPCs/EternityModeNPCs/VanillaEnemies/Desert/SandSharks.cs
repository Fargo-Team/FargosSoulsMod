using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class SandSharks : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.SandShark,
            NPCID.SandsharkCorrupt,
            NPCID.SandsharkCrimson,
            NPCID.SandsharkHallow
        );

        public override void AI(NPC npc)
        {
            if (npc.ai[1] != 0)
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, ModContent.DustType<DuneDiggerDust>(), Scale: 1f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
                d.velocity -= 2 * Vector2.UnitX.RotatedBy(-npc.rotation) * npc.direction;
            }
        }
    }
}
