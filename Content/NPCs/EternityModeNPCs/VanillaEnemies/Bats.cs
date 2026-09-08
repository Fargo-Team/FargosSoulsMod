using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies
{
    public class Bats : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.JungleBat,
            NPCID.IceBat,
            NPCID.SporeBat
        );
        public int HangState;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(HangState);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
            HangState = binaryReader.ReadInt32();
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public static Point FindCeiling(Point p)
        {
            if (WorldGen.SolidTile(p))
            {
                while (WorldGen.SolidTile(p.X, p.Y + 1) && p.Y >= 1)
                    p.Y++;
            }
            else
            {
                while (!WorldGen.SolidTile(p.X, p.Y - 1) && p.Y < Main.maxTilesY)
                    p.Y--;
            }
            return p;
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (HangState == 1)
                npc.frame.Y = 4 * frameHeight;
        }
    }
}
