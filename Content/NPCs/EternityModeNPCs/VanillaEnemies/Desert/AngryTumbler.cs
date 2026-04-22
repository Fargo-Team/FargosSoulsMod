using FargowiltasSouls.Content.Bosses.Tyrantlion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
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
        public override bool SafePreAI(NPC npc)
        {
            if (NPC.AnyNPCs(ModContent.NPCType<Tyrantlion>()))
            {
                foreach (var p in Main.ActiveProjectiles)
                {
                    if (p.TypeAlive<TyrantlionSpike>())
                    {
                        if (p.Colliding(p.Hitbox, npc.Hitbox))
                        {
                            npc.StrikeInstantKill();
                            return false;
                        }
                    }
                }
            }
            else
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


                        }

                    }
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
