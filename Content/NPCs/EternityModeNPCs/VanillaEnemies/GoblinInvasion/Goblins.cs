using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class Goblins : EModeNPCBehaviour
    {
        public static float ArcherSpeed = 2;
        public static int ArcherGroupAmount = 6;
        public static int ArcherArrowCD = 180;
        public static float PeonSpeed = 2;
        public static int MaxPeonsNearBarrel = 6;
        public static float WarriorSpeed = 1.7f;
        public static float WarriorDashSpeed = 8;
        public static float WarriorDashSpeedBuffed = 14;
        public static int SorcererProjCount = 3;
        public static float SorcererSpeedModifier = 1;
        public static float SorcererBuffedModifier = 2;
        public static float ThiefSpeed = 3;
        public static int ThiefSwordDurability = 3;

        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.GoblinArcher,
            NPCID.GoblinPeon,
            NPCID.GoblinScout,
            NPCID.GoblinSorcerer,
            NPCID.GoblinSummoner,
            NPCID.GoblinThief,
            NPCID.GoblinWarrior
        );
        public static List<int> GoblinTypes = [NPCID.GoblinArcher,
            NPCID.GoblinPeon,
            NPCID.GoblinScout,
            NPCID.GoblinSorcerer,
            NPCID.GoblinSummoner,
            NPCID.GoblinThief,
            NPCID.GoblinWarrior];
        public int BuffedTime = 0;
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            if (npc.type == NPCID.GoblinWarrior)
                npc.knockBackResist /= 10;
            npc.HitSound = SoundID.DD2_GoblinHurt;
            npc.DeathSound = SoundID.DD2_GoblinDeath;
        }
        //2 hit sounds
        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (npc.life <= 0)
            SoundEngine.PlaySound(SoundID.NPCDeath1);
            base.HitEffect(npc, hit);
        }

        public override bool SafePreAI(NPC npc)
        {
            if (BuffedTime > 0)
            {
                BuffedTime--;
                if (Main.rand.NextBool(1))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.ShadowbeamStaff);
                    d.velocity *= 0;
                }
            }
            return base.SafePreAI(npc);
        }
       
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            
        }
        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);

            
            //if (NPC.downedGoblins && !WorldSavingSystem.HaveForcedAbomFromGoblins)
            //{
            //    WorldSavingSystem.HaveForcedAbomFromGoblins = true;

            //    if (ModContent.TryFind("Fargowiltas", "Abominationn", out ModNPC modNPC) && !NPC.AnyNPCs(modNPC.Type))
            //    {
            //        int p = Player.FindClosest(npc.Center, 0, 0);
            //        if (p != -1)
            //            NPC.SpawnOnPlayer(p, modNPC.Type);
            //    }
            //}
        }
    }
}
