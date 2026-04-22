using FargowiltasSouls.Content.Bosses.Tyrantlion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class AngryTumbler : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Tumbleweed);

        public int BlastTimer = 100;
        public int TyrantlionTimer = 0;
        public override bool SafePreAI(NPC npc)
        {
            BlastTimer--;
            if (BlastTimer <= 0)
            {
                if (BlastTimer == 0)
                {
                    FargoSoulsUtil.DustRing(npc.Center, 32, DustID.Dirt, 5f, default, 2f);
                    SoundEngine.PlaySound(SoundID.NPCHit54, npc.Center);
                }
                if (BlastTimer <= -30)
                {
                    BlastTimer = 300;
                    if (npc.HasPlayerTarget)
                    {
                        npc.velocity = new Vector2(15f * npc.direction, -5);
                        SoundEngine.PlaySound(SoundID.DoubleJump with { Pitch = 0.75f }, npc.Center);

                        if (NPC.AnyNPCs(ModContent.NPCType<Tyrantlion>()))
                        {
                            npc.velocity.Y = -20f;
                            npc.velocity.X = npc.HorizontalDirectionTo(Main.player[npc.target].Center) * 4f;
                            TyrantlionTimer = 1;
                            npc.noTileCollide = true;
                        }
                    }

                }
            }
            if (TyrantlionTimer > 0)
            {
                TyrantlionTimer++;
                if (TyrantlionTimer > 20 && Collision.SolidCollision(npc.position, npc.width, npc.height))
                {
                    npc.StrikeInstantKill();
                    return false;
                }
            }
            return base.SafePreAI(npc);
        }
        
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
            target.AddBuff(BuffID.Slow, 180);
        }
    }
}
