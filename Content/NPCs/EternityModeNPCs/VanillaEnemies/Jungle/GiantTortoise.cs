using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle
{
    public class GiantTortoise : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.GiantTortoise, NPCID.IceTortoise);
        public override void AI(NPC npc)
        {
            ref float bounceCount = ref npc.localAI[0];
            if (npc.ai[0] == 3 && bounceCount < 10)
                npc.knockBackResist = 0.8f;
            else if (npc.knockBackResist == 0.8f)
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist;

            if (npc.ai[0] == 3)
            {
                npc.rotation += npc.ai[2] / 2 * npc.direction; //spin faster

                if (npc.velocity.Y > -0.5f) //gravity up
                    npc.GravityMultiplier *= 2;

                if (npc.ai[1] >= 89 && bounceCount < 2) //extend spin if it hasnt bounced twice
                {
                    npc.ai[1] = 30;
                    bounceCount++;
                }
            }
            if (npc.ai[0] == 4)
                bounceCount = 0;
        }

        public override void OnHitByAnything(NPC npc, Player player, NPC.HitInfo hit, int damageDone)
        {
            npc.justHit = false; //dont interrupt spin timer
            if (npc.ai[0] == 3)
            {
                npc.GetTileCollisionParameters(out var cPosition, out var cWidth, out var cHeight);
                ApplyTileCollisionDetour(npc, false, cPosition, cWidth, cHeight);
                npc.localAI[0]++;
            }
        }

        public static bool ApplyTileCollisionDetour(NPC npc, bool fall, Vector2 cPosition, int cWidth, int cHeight)
        {
            if (npc.ai[0] == 3 && npc.ai[1] >= 4 && npc.localAI[0] < 10)
            {
                npc.velocity = Collision.TileCollision(cPosition, npc.velocity, cWidth, cHeight, fall, fall);
                if (npc.velocity != npc.oldVelocity)
                {
                    if (npc.velocity.X != 0f && npc.velocity.X != npc.oldVelocity.X)
                        npc.velocity.X = -npc.oldVelocity.X * 0.8f;

                    if (npc.velocity.Y != 0f && npc.velocity.Y != npc.oldVelocity.Y)
                        npc.velocity.Y = -npc.oldVelocity.Y * 0.8f;

                    npc.ai[3] = npc.velocity.X;
                    npc.localAI[0]++;

                    if (npc.soundDelay == 0)
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit42 with { MaxInstances = 1, Pitch = 0.5f }, npc.Center);
                        npc.soundDelay = 10;
                    }
                }
                return false;
            }

            return true;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
        }
    }
}
