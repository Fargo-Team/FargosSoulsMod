using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class CursedSkulls : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.CursedSkull
        );
        public override bool InstancePerEntity => true;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(SkulledPlayer);
            binaryWriter.Write(SkullTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            SkulledPlayer = binaryReader.ReadInt32();
            SkullTimer = binaryReader.ReadInt32();
        }
        public int SkulledPlayer = -1;
        public int SkullTimer;
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return SkulledPlayer != target.whoAmI;
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (SkullTimer == 0 && SkulledPlayer == -1)
            {
                SkulledPlayer = target.whoAmI;
                SkullTimer = 360;
                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    // remember that this is target client side; we sync to server
                    var netMessage = Mod.GetPacket();
                    netMessage.Write((byte)FargowiltasSouls.PacketID.SyncSnatcherGrab);
                    netMessage.Write((byte)npc.whoAmI);
                    netMessage.Write((byte)SkulledPlayer);
                    netMessage.Write(SkullTimer);
                    netMessage.Send();
                }
                NetSync(npc);
            }
        }
        public override void DrawBehind(NPC npc, int index)
        {
            Main.instance.DrawCacheNPCsOverPlayers.Add(index);
            base.DrawBehind(npc, index);
        }
        public override bool SafePreAI(NPC npc)
        {
            if (SkullTimer > 0) SkullTimer--;
            if (SkullTimer < 0) SkullTimer++;
            if (SkulledPlayer != -1)
            {
                
                Player skulled = Main.player[SkulledPlayer];
                if (SkullTimer > 0 && skulled.active && !skulled.ghost && !skulled.dead
                && (npc.Distance(skulled.Center) < 160 || skulled.whoAmI != Main.myPlayer)
                && skulled.FargoSouls().MashCounter < 20){
                    npc.Top = skulled.Top - new Vector2(0, 6);
                    npc.spriteDirection = -skulled.direction;
                    npc.direction = npc.spriteDirection;
                    npc.rotation = MathHelper.ToRadians(skulled.velocity.Y*2);
                    skulled.AddBuff(BuffID.Cursed, 2);
                    skulled.AddBuff(BuffID.Obstructed, 2);
                    skulled.AddBuff(ModContent.BuffType<GrabbedBuff>(), 2);
                    npc.hide = true;
                    return false;
                }
                else if (SkulledPlayer >= 0)
                {
                    npc.hide = false;
                    npc.velocity = new Microsoft.Xna.Framework.Vector2(Main.rand.NextFloat(-8, 8), Main.rand.NextFloat(-8, -4));
                    SkulledPlayer = -1;
                    SkullTimer = -90;
                    NetSync(npc);
                }
            }
            return base.SafePreAI(npc);
        }
    }
}
