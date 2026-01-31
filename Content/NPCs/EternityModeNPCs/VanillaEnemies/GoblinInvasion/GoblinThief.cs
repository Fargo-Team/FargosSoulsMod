using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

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
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(PossibleWeapon);
            binaryWriter.Write7BitEncodedInt(HeldWeapon);
            binaryWriter.Write7BitEncodedInt(Timer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            PossibleWeapon = binaryReader.Read7BitEncodedInt();
            HeldWeapon = binaryReader.Read7BitEncodedInt();
            Timer = binaryReader.Read7BitEncodedInt();
        }
        public override bool SafePreAI(NPC npc)
        {
            float speedMult = (npc.TryGetGlobalNPC(out Goblins goblin) && goblin.BuffedTime > 0) ? 1.5f : 1;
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
                    //reset if possible weapon doesnt exist
                    if (proj == null || !proj.active)
                    {
                        HeldWeapon = -1;
                        PossibleWeapon = -1;
                        npc.netUpdate = true;
                    }
                    if (proj != null)
                    {
                        walkNormal = false;
                        FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed * speedMult * 0.6f, 9, 0.2f, proj.Hitbox);
                        //pick up possible weapon (becomes held weapon)
                        if (npc.Hitbox.Intersects(proj.Hitbox))
                        {
                            proj.ai[0] = npc.whoAmI;
                            HeldWeapon = proj.whoAmI;
                            PossibleWeapon = -1;
                            Timer = 0;
                            npc.netUpdate = true;
                            proj.netUpdate = true;
                        }
                        //if this guy isnt able to reach this sword other ones probably cant either so just kill it
                        if (Timer >= 600)
                        {
                            PossibleWeapon = -1;
                            Timer = 0;
                            proj.Kill();
                            proj.netUpdate = true;
                            npc.netUpdate = true;
                        }
                    }
                    
                }
                if (HeldWeapon >= 0)
                {
                    Player player = Main.player[npc.target];
                    Projectile proj = FargoSoulsUtil.ProjectileExists(HeldWeapon, ModContent.ProjectileType<GoblinSword>());
                    walkNormal = false;
                    FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed * speedMult, 9, 0.2f);
                    Timer++;
                    
                    //throw weapon
                    if (Timer >= 100 && npc.Distance(player.Center) < 300)
                    {
                        if (proj != null)
                        {
                            proj.ai[1] = 2;
                            proj.ai[0] = -2;
                            proj.ai[2]++;
                            proj.velocity = npc.DirectionTo(player.Center + new Microsoft.Xna.Framework.Vector2(0, -20)) * 12;
                            proj.netUpdate = true;
                            SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                        }
                        HeldWeapon = -1;
                        PossibleWeapon = -1;
                        Timer = 0;
                        npc.netUpdate = true;
                    }
                }
            }
            if (walkNormal)
            {
                FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed * speedMult, 9, 0.2f);
            }
            return false;
        }
    }
}
