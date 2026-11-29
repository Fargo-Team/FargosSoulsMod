using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Solar
{
	public class Selenian : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SolarSolenian);

		public int State;
		public int Timer;
        public float ChargeupRatio = 0f;
        public bool Spinning = false;
        public float SavedTimer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 6;
            npc.knockBackResist *= 0f;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            Spinning = false;
            if (npc.reflectsProjectiles)
            {
                Spinning = true;
                npc.reflectsProjectiles = false;
            }


            switch (State)
            {
                case 0: // vanilla
                    {
                        if (npc.ai[2] == -7)
                        {
                            npc.velocity *= 1.2f;
                        }
                        if (Spinning)
                        {
                            if (npc.ai[2] > 0)
                            {
                                if (npc.velocity.Y != 0)// stop it from canceling spin on hit
                                    npc.ai[2] = SavedTimer;
                                else // explod
                                {
                                    if (ChargeupRatio > 0)
                                    {
                                        ChargeupRatio = 0f;

                                        int radius = 250;


                                        SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                                        BaronNuke.ExplosionVisual(npc.Center, radius, npc.GetSource_FromThis(), 0.5f);

                                        // damage
                                        foreach (var player in Main.ActivePlayers)
                                        {
                                            if (player.Hitbox.ClosestPointInRect(npc.Center).DistanceSQ(npc.Center) < radius * radius)
                                            {
                                                player.Hurt(PlayerDeathReason.ByNPC(npc.whoAmI), npc.damage, npc.HorizontalDirectionTo(player.Center).NonZeroSign(), false, false, false, -1, npc.IsDamageDodgeable());
                                            }

                                        }
                                    }
                                }

                            }
                            else
                                SavedTimer = npc.ai[2];
                        }
                        else
                            ChargeupRatio = 0;
                        if (npc.ai[2] < 0 && npc.ai[0] > -3)
                        {
                            float prepTime = 45;
                            if (Timer < prepTime)
                            {
                                if (Timer == 0)
                                {
                                    npc.velocity.Y *= 0;
                                }
                                float mult = 0.89f;
                                npc.velocity.Y -= mult * MathF.Pow(1f - Timer / prepTime, 2);
                                Timer++;
                                npc.ai[2] = -2;
                            }

                        }
                        else
                        {
                            Timer = 0;
                        }
                    }
                    break;
            }
		}
        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            if (Spinning)
            {
                ChargeupRatio = 1f;
                modifiers.Null();
            }
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (ChargeupRatio > 0)
            {
                FargoSoulsUtil.DrawGlow(TextureAssets.Npc[npc.type], npc.Center - Vector2.UnitY * npc.scale * 3 + Main.rand.NextVector2Circular(ChargeupRatio * 2f, ChargeupRatio * 2f), npc.rotation, npc.scale, Color.OrangeRed, ChargeupRatio * 10f, true, npc.frame, npc.frame.Size() / 2, -npc.spriteDirection);
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
