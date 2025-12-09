using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Jellyfishes : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.BloodJelly,
            NPCID.BlueJellyfish,
            NPCID.GreenJellyfish,
            NPCID.PinkJellyfish,
            NPCID.FungoFish
        );

        public override void AI(NPC npc)
        {
            base.AI(npc);
            bool hardmode = npc.type == NPCID.GreenJellyfish || npc.type == NPCID.BloodJelly || npc.type == NPCID.FungoFish;
            int range = hardmode ? 200 : 120;
            if (npc.wet && npc.ai[1] == 1f) //when they be electrocuting
            {
                Player p = Main.LocalPlayer;
                if (npc.Distance(p.Center) < range && p.wet && Collision.CanHitLine(p.Center, 2, 2, npc.Center, 2, 2))
                    p.AddBuff(BuffID.Electrified, 2);

                int type = DustID.Electric;
                switch (npc.type)
                {
                    case NPCID.GreenJellyfish: type = DustID.FireworkFountain_Green; break;
                    case NPCID.PinkJellyfish: type = DustID.FireworkFountain_Pink; break;
                    case NPCID.BloodJelly: type = DustID.FireworkFountain_Red; break;
                }
                for (int i = 0; i < (hardmode ? 10 : 5); i++)
                {
                    Vector2 offset = new();
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    offset.X += (float)(Math.Sin(angle) * range);
                    offset.Y += (float)(Math.Cos(angle) * range);
                    if (Framing.GetTileSafely(npc.Center + offset - new Vector2(4, 4)).LiquidAmount == 0) //dont display outside liquids
                        continue;
                    Dust dust = Dust.NewDustDirect(npc.Center + offset - new Vector2(4, 4), 0, 0, type);
                    dust.velocity = npc.velocity;
                    if (Main.rand.NextBool(3))
                        dust.velocity += Vector2.Normalize(offset) * (hardmode ? -6f : -3f);
                    dust.noGravity = true;
                }
            }
        }
    }
}
