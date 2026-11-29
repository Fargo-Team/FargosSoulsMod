using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Vortex
{
	public class AlienQueen : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.VortexHornetQueen);

		public int State;
		public int Timer = 80;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            switch (State)
            {
                case 0: // vanilla
                    {
                        npc.ai[1] = 10; // no spit

                        if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                        {
                            if (npc.Center.Y < p.Center.Y - 400)
                                npc.velocity.Y += 0.4f;
                            if (Math.Abs(npc.Center.X - p.Center.X) > 400)
                            {
                                npc.velocity.X += (p.Center.X - npc.Center.X).NonZeroSign() * 0.4f;
                            }
                            if (npc.Distance(p.Center) < 1000)
                            {
                                var desiredPos = new Vector2(npc.Center.X, Math.Min(npc.Center.Y, p.Center.Y - 200));
                                npc.velocity.Y += (desiredPos.Y - npc.Center.Y).NonZeroSign() * 0.1f;

                                Timer++;

                                if (Timer > 200)
                                {
                                    /*
                                    if (FargoSoulsUtil.HostCheck)
                                    {
                                        Player target = p;
                                        #region Mortar Tech
                                        Vector2 startPos = new(npc.Center.X + 4f * npc.direction, npc.Center.Y + -4f + npc.gfxOffY);
                                        float terminalVelocity = 12f;
                                        float yVelocity = -terminalVelocity;
                                        if (target.Center.Y < startPos.Y)
                                        {
                                            yVelocity += (target.Center.Y - startPos.Y) / 48f;
                                        }

                                        float gravity = 0.66f;
                                        float xDiff = target.Center.X + target.velocity.X * 20f - startPos.X;
                                        float yDiff = target.Center.Y - startPos.Y;
                                        float sqrt = yVelocity * yVelocity + 2 * gravity * yDiff;
                                        if (sqrt < 0)
                                        {
                                            sqrt = 1;
                                        }
                                        float time = (-yVelocity + MathF.Sqrt(sqrt)) / -gravity;
                                        float x = xDiff / time;
                                        int rand = 1;
                                        float factor = 0.1f;
                                        float randX = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                                        float randY = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                                        Vector2 velocity = new(-x + randX, yVelocity + randY);
                                        #endregion Mortar Tech
                                        int type = ModContent.ProjectileType<AlienQueenShot>();
                                        int damage = FargoSoulsUtil.ScaledProjectileDamage(npc.damage);
                                        int proj = Projectile.NewProjectile(npc.GetSource_FromAI(), startPos, velocity, type, damage, 0f, ai0: gravity);

                                        SoundEngine.PlaySound(SoundID.Item17 with { Pitch = -0.5f}, npc.Center);
                                        for (int i = 0; i < 6; i++)
                                        {
                                            var metaball = ModContent.GetInstance<VortexMetaball>();
                                            Vector2 pos = startPos;
                                            pos += Main.rand.NextVector2Circular(12f, 12f);
                                            Vector2 ballVel = velocity.RotatedByRandom(MathHelper.PiOver2 * 0.4f) * Main.rand.NextFloat(0.9f, 1.1f);
                                            metaball.CreateParticle(pos, Main.rand.NextVector2Circular(1f, 1f) + ballVel, 50f);
                                        }
                                    }
                                    */
                                    SoundEngine.PlaySound(SoundID.Item17 with { Pitch = -0.25f }, npc.Center);
                                    if (FargoSoulsUtil.HostCheck)
                                        NPC.NewNPCDirect(npc.GetSource_FromThis(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.VortexHornet, target: npc.target);

                                    var glowColor = Color.Lerp(Color.Cyan, Color.Lime, 0.35f);
                                    int dusts = 300;
                                    for (int i = 0; i < dusts; i++)
                                    {
                                        Vector2 direction = npc.DirectionTo(p.Center);
                                        direction *= Main.rand.NextFloat(2f, 10f);
                                        direction = direction.RotatedByRandom(MathHelper.PiOver2 * 0.4f);

                                        var part = new ScorchParticle(npc.Center + 4 * direction, direction, glowColor, 15, 0.5f, false);
                                        part.Spawn();
                                    }

                                    Timer = Main.rand.Next(-30, 0);
                                    npc.netUpdate = true;
                                }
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
    public class AlienHornet : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.VortexHornet);

        public override void SetDefaults(NPC npc)
        {

        }
        public override void AI(NPC npc)
        {
            base.AI(npc);
            npc.localAI[0] = 10; // no transform
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
