using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinThief : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.GoblinThief);
        public int PossibleWeapon = -1;
        public int HeldWeapon = -1;
        public int Timer;
        public override void OnKill(NPC npc)
        {

            base.OnKill(npc);
        }
        public override bool SafePreAI(NPC npc)
        {
            bool walkNormal = true;
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
            }
            else
            {
                
                if (PossibleWeapon >= 0 && HeldWeapon == -1 )
                {
                    Timer++;
                    Projectile proj = FargoSoulsUtil.ProjectileExists(PossibleWeapon);
                    if (proj != null)
                    {
                        walkNormal = false;
                        FargoSoulsUtil.FighterAI(npc, 3, 9, 0.1f, proj.Hitbox);
                        if (npc.Hitbox.Intersects(proj.Hitbox))
                        {
                            proj.ai[0] = npc.whoAmI;
                            HeldWeapon = proj.whoAmI;
                            PossibleWeapon = -1;
                            Timer = 0;
                        }
                        //if this guy isnt able to reach this sword other ones probably cant either so just kill it
                        if (Timer >= 600)
                        {
                            PossibleWeapon = -1;
                            Timer = 0;
                            proj.Kill();
                        }
                    }
                    
                }
                if (HeldWeapon >= 0)
                {
                    Player player = Main.player[npc.target];
                    Projectile proj = FargoSoulsUtil.ProjectileExists(HeldWeapon);
                    walkNormal = false;
                    FargoSoulsUtil.FighterAI(npc, 1.3f, 9, 0.1f);
                    Timer++;
                    //Timer = 0;
                    if (Timer >= 100 && npc.Distance(player.Center) < 300)
                    {
                        if (proj != null)
                        {
                            proj.ai[1] = 2;
                            proj.ai[0] = -2;
                            proj.ai[2]++;
                            proj.velocity = npc.DirectionTo(player.Center) * 12;
                            SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                        }
                        HeldWeapon = -1;
                        PossibleWeapon = -1;
                        Timer = 0;
                    }
                }
            }
            if (walkNormal)
            {
                FargoSoulsUtil.FighterAI(npc, 3, 9, 0.1f);
            }
            return false;
        }
    }
}
