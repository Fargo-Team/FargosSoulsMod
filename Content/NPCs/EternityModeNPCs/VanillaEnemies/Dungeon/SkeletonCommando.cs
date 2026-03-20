using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class SkeletonCommando : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SkeletonCommando);
        int mineTimer;
        int jumpTimer = 120;
        float realOldvelY;//idk why npc.oldvelocity.y is just the same as npc.velocity.y
        bool shotMissile;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(mineTimer);
            binaryWriter.Write7BitEncodedInt(jumpTimer);
            binaryWriter.Write(shotMissile);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            mineTimer = binaryReader.Read7BitEncodedInt();
            jumpTimer = binaryReader.Read7BitEncodedInt();
            shotMissile = binaryReader.ReadBoolean();
        }
        public override bool SafePreAI(NPC npc)
        {
            if (npc.HasValidTarget)
            {
                Player target = Main.player[npc.target];
                if (target.Distance(npc.Center) < 700 && mineTimer == 0)
                {
                    mineTimer = 30;
                }
            }
            if (mineTimer > 0 && npc.collideY)
            {
                npc.velocity.X = 0;
                mineTimer--;
                if (mineTimer == 10 && FargoSoulsUtil.HostCheck) Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<Landmine>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage * 2), 1);
                if (mineTimer == 0)
                {
                    mineTimer = -1;
                }
                return false;
            }
            //forces stop shooting
            if (mineTimer < 0 && mineTimer > -120)
            {
                npc.ai[2] = 0;
                mineTimer--;
            }
            return base.SafePreAI(npc);
        }
        public override void AI(NPC npc)
        {
            for (int i = 0; i < 10; i++)
            {
                if (WorldGen.SolidTile(Main.tile[npc.Top.ToTileCoordinates() - new Point(0, i)]))
                {
                    if (jumpTimer < 120)
                    jumpTimer = 120;
                    break;
                }
            }
            if (jumpTimer > 0)
            {
                jumpTimer--;
            }
            if (jumpTimer == 0)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Bottom, Vector2.Zero, ModContent.ProjectileType<Landmine>(), 0, 1, -1, 21);
                }
                jumpTimer = 300;
                npc.velocity.Y = -14;
                shotMissile = false;
                npc.knockBackResist = 0;
            }
            //Main.NewText(npc.oldVelocity.Y + ", " + npc.velocity.Y);
            if (jumpTimer > 120 && realOldvelY < 0 && npc.velocity.Y > 0 && !shotMissile && npc.HasValidTarget)
            {
                shotMissile = true;
                npc.ai[2] = 1;
                npc.ai[1] = 46;
                npc.velocity = npc.DirectionFrom(Main.player[npc.target].Center) * 3;
                npc.knockBackResist = ContentSamples.NpcsByNetId[npc.type].knockBackResist;
            }
            
            realOldvelY = npc.velocity.Y;
        }
    }
}
