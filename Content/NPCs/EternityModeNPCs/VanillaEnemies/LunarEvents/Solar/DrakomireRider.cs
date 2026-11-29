using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.BrainOfCthulhu;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Solar
{
    public class DrakomireRider : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SolarDrakomireRider);

        public int State;
        public int Timer;
        public float ChargeupRatio;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
        }
        public override void AI(NPC npc)
        {
            base.AI(npc);
            
            switch (State)
            {

            }
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
    public class Drakomire: EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SolarDrakomire);

        public int State;
        public int Timer;
        public float ChargeupRatio;
        bool HasRider;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
        }
        public override void AI(NPC npc)
        {
            base.AI(npc);
            bool hasRider = Main.npc.Any(n => n.TypeAlive(NPCID.SolarDrakomireRider) && n.ai[0] == npc.whoAmI);

            if (HasRider)
            {
                if (!hasRider)
                {
                    int dif = npc.lifeMax - npc.life;
                    npc.life = npc.lifeMax;
                    npc.netUpdate = true;
                }
                
            }
            HasRider = hasRider;
            switch (State)
            {
                case 0:
                    {
                        if (npc.ai[2] == 120 && HasRider)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && npc.Distance(p.Center) < 600 && Math.Abs(npc.Center.Y - p.Center.Y) < 300)
                            {
                                State = 1;
                                Timer = 0;
                                break;
                            }
                        }
                        if (npc.ai[2] <= -2)
                        {
                            npc.ai[2] = -2;
                            Timer++;
                            if (Timer >= 15 && (npc.frameCounter < 11 || npc.frameCounter >= 42))
                            {
                                npc.frameCounter = 11;
                            }

                            if (Timer == 1 && npc.HasPlayerTarget)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + Vector2.UnitX * npc.direction * npc.width, Vector2.Zero, ModContent.ProjectileType<SolarBomb>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1f, Main.myPlayer, npc.target);
                                }
                            }
                                
                            if (Timer > 60)
                            {
                                npc.ai[2] = 220;
                                Timer = 0;
                            }
                        }
                            
                    }
                    break;
                case 1: // spear charge
                    {
                        npc.ai[2] = 120;

                        Timer++;

                        int windup = 45;
                        int chargeTime = 18;
                        int endlag = 20;

                        if (Timer < windup)
                        {
                            ChargeupRatio = MathF.Pow((float)Timer / windup, 0.5f);

                            npc.velocity.X *= 0.8f;
                        }
                        else if (Timer == windup)
                        {
                            npc.velocity.Y = 0;
                            npc.velocity.X = npc.direction * 30;
                        }
                        else if (Timer > windup && Timer < windup + chargeTime)
                        {

                        }
                        else if (Timer >= windup + chargeTime && Timer < windup + chargeTime + endlag)
                        {
                            npc.velocity.X *= 0.9f;
                        }
                        else
                        {
                            State = 0;
                            Timer = 0;
                            npc.netUpdate = true;
                            NetSync(npc);
                        }

                        if (Timer < windup + chargeTime)
                        {
                            float fires = Timer < windup ? 2f : 4f;
                            for (int i = 0; i < fires; i++)
                            {
                                float fireScale = Main.rand.NextFloat(0.25f, 1f) * 0.35f;
                                Color fireColor = Color.Lerp(Drakanian.darkColor, Drakanian.midColor, Main.rand.NextFloat());


                                float lerper = i + 0.1f;
                                lerper /= fires;
                                lerper = MathF.Pow(lerper, 0.5f);
                                lerper += Main.rand.NextFloat(-0.7f, 0.7f) / fires;
                                Vector2 spawnPos = Main.rand.NextVector2FromRectangle(npc.Hitbox);

                                Vector2 vel = Timer < windup ? -npc.direction * Vector2.UnitX * 2 : -npc.velocity.RotateRandom(MathHelper.PiOver2 * 0.12f) * 0.1f;
                                vel *= Main.rand.NextFloat(6, 12f);

                                FireParticle fire = new(spawnPos, vel, fireColor * (Timer < windup ? 0.6f : 1f), (int)(Main.rand.Next(20, 42) * 4f), fireScale, invertOpacity: true);
                                fire.Spawn();
                            }
                        }
                    }
                    break;
            }
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
    public class Drakanian : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SolarSpearman);

		public int State;
		public int Timer;
        public float ChargeupRatio;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
        }
        public static Color FromDecimal(double r, double g, double b, double a) => new((int)(r * 255), (int)(g * 255), (int)(b * 255), (int)(a * 255));
        public static readonly Color darkColor = FromDecimal(0.75, 0.36, 0.08, 1);
        public static readonly Color midColor = FromDecimal(0.96, 0.60, 0.09, 1);
        public override void AI(NPC npc)
		{
			base.AI(npc);
            if (ChargeupRatio > 0f)
                ChargeupRatio -= 1f / 30;
            switch (State)
            {
                case 0: // vanilla
                    {
                        if (Timer > 140 && npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && npc.Distance(p.Center) < 600 && Math.Abs(npc.Center.Y - p.Center.Y) < 300)
                        {
                            State = 1;
                            Timer = 0;
                            break;
                        }
                        Timer++;
                    }
                    break;
                case 1: // spear charge
                    {
                        Timer++;

                        int windup = 45;
                        int chargeTime = 18;
                        int endlag = 20;

                        if (Timer < windup)
                        {
                            ChargeupRatio = MathF.Pow((float)Timer / windup, 0.5f);

                            npc.velocity.X *= 0.8f;
                        }
                        else if (Timer == windup)
                        {
                            npc.velocity.Y = 0;
                            npc.velocity.X = npc.direction * 30;
                        }
                        else if (Timer > windup && Timer < windup + chargeTime)
                        {
                            
                        }
                        else if (Timer >= windup + chargeTime && Timer < windup + chargeTime + endlag)
                        {
                            npc.velocity.X *= 0.9f;
                        }
                        else
                        {
                            State = 0;
                            Timer = 60;
                            npc.netUpdate = true;
                            NetSync(npc);
                        }

                        if (Timer < windup + chargeTime)
                        {
                            float fires = Timer < windup ? 2f : 4f;
                            for (int i = 0; i < fires; i++)
                            {
                                float fireScale = Main.rand.NextFloat(0.25f, 1f) * 0.35f;
                                Color fireColor = Color.Lerp(darkColor, midColor, Main.rand.NextFloat());


                                float lerper = i + 0.1f;
                                lerper /= fires;
                                lerper = MathF.Pow(lerper, 0.5f);
                                lerper += Main.rand.NextFloat(-0.7f, 0.7f) / fires;
                                Vector2 spawnPos = Main.rand.NextVector2FromRectangle(npc.Hitbox);

                                Vector2 vel = Timer < windup ? -npc.direction * Vector2.UnitX * 2 : -npc.velocity.RotateRandom(MathHelper.PiOver2 * 0.12f) * 0.1f;
                                vel *= Main.rand.NextFloat(6, 12f);

                                FireParticle fire = new(spawnPos, vel, fireColor * (Timer < windup ? 0.6f : 1f), (int)(Main.rand.Next(20, 42) * 4f), fireScale, invertOpacity: true);
                                fire.Spawn();
                            }
                        }
                    }
                    break;
            }
		}
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
