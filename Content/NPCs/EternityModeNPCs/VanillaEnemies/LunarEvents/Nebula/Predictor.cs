using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Nebula
{
	public class Predictor : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.NebulaSoldier);

		public int State;
		public int Timer;
        public int AttackCooldown;
        public int FrameOverride = 0;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 5;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
        public override bool SafePreAI(NPC npc)
        {
            switch (State)
            {
                case 0: // movement
                    {
                        FrameOverride = 0;
                        AttackCooldown--;
                        if (AttackCooldown <= 0 && npc.velocity.Y == 0)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && Math.Abs(npc.Center.X - p.Center.X) < 300)
                            {
                                State = 1;
                                Timer = 0;
                                if (FargoSoulsUtil.HostCheck)
                                    AttackCooldown = Main.rand.Next(60 * 2, 60 * 5);
                                npc.netUpdate = true;
                                return false;
                            }
                        }
                        FargoSoulsUtil.FighterAI(npc, 7f, 10f, 0.3f);
                        return false;
                    }
                    return false;
                case 1: // attack
                    {
                        float telegraph = 60f;
                        float endlag = 60f;
                        npc.velocity *= 0;
                        if (Timer == 0)
                        {
                            // projs
                            if (FargoSoulsUtil.HostCheck)
                            {
                                for (int i = -2; i <= 2; i++)
                                {

                                    Vector2 dir = (-Vector2.UnitY);
                                    if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                                    {
                                        dir = npc.DirectionTo(p.Center);
                                    }
                                    float spread = Main.rand.NextFloat(0.22f, 0.35f);
                                    dir = dir.RotatedBy(i * MathHelper.PiOver2 * spread);
                                    Projectile.NewProjectile(npc.GetSpawnSource_ForProjectile(), new Vector2(npc.Center.X - (float)(npc.spriteDirection * 4), npc.Center.Y + 6f), dir * 1.4f, ProjectileID.NebulaBolt, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, 0f, npc.whoAmI);
                                }
                            }
                            
                        }
                        if (Timer < telegraph)
                        {
                            FrameOverride = 1;
                        }
                        else if (Timer < telegraph + endlag)
                        {
                            FrameOverride = 2;
                        }
                        else
                        {
                            Timer = 0;
                            State = 0;
                            npc.netUpdate = true;
                        }
                        Timer++;
                        
                    }
                    return false;
            }
            return true;
        }
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (FrameOverride == 0)
                return;
            if (FrameOverride == 1)
                npc.frame.Y = 10 * frameHeight;
            if (FrameOverride == 2)
                npc.frame.Y = 11 * frameHeight;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
    public class PredictorShotGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.NebulaBolt;
        bool applies = false;
        Vector2 savedDir = Vector2.Zero;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            
            if (source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.TypeAlive(NPCID.NebulaSoldier) && npc.TryGetGlobalNPC(out Predictor p) && p.RunEmodeAI)
            {
                applies = true;
            }

        }
        public override void PostAI(Projectile projectile)
        {
            if (!ModeHandler.EternityMode || !ModeHandler.EternityVanillaBehaviour || !applies)
                return;
            if (projectile.ai[0] == 10f)
                savedDir = projectile.velocity.SafeNormalize(Vector2.Zero);

            if (projectile.ai[0] == 90f)
            {
                projectile.velocity = savedDir * Main.rand.NextFloat(11f, 16f);
            }
        }
    }
}
