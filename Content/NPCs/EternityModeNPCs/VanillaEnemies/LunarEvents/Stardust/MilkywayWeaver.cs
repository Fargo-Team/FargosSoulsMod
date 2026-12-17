using System;
using System.IO;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
	public class MilkywayWeaver : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustWormHead);

		public int State;
		public int Timer;
        public int DashDir;
        public Vector2 InitialPos;
        public Vector2 PosToCutOff;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MustAlwaysDraw[NPCID.StardustWormHead] = true; //so teleport telegraph doesnt disappear
        }
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            npc.ai[2] = Main.rand.Next(0, 501);
            npc.netUpdate = true;
        }
		public override void AI(NPC npc)
		{
            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && p.Distance(npc.Center) < 60 * 100)
            {
                if (PosToCutOff == Vector2.Zero)
                    PosToCutOff = p.Center + p.velocity * 60;
                if (DashDir == 0 && FargoSoulsUtil.HostCheck)
                {
                    DashDir = Main.rand.NextBool() ? 1 : -1;
                    npc.netUpdate = true;
                }

                if (npc.ai[2] < 570)
                    PosToCutOff = Vector2.Lerp(PosToCutOff, p.Center + p.velocity * 50, npc.ai[2] < 540 ? 0.07f : 0.001f);

                //when it would normally spawn starmarks
                if (npc.ai[2] == 569)
                {
                    SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.5f }, npc.Center);
                    SoundEngine.PlaySound(SoundID.Zombie47 with { Pitch = 0.5f }, npc.Center);

                    npc.Center = PosToCutOff;
                    npc.velocity = (npc.SafeDirectionTo(PosToCutOff - (Vector2.UnitX.RotatedBy(MathHelper.PiOver2 * DashDir) * 200)) * 18);
                    for (int i = 0; i < npc.oldPos.Length; i++)
                        npc.oldPos[i] = npc.position;
                    npc.ai[2] = 571; //skip over starmark spawn
                    DashDir = Main.rand.NextBool() ? 1 : -1;
                    npc.netUpdate = true;
                }

                if (npc.ai[2] > 570)
                {
                    npc.ai[2] -= 0.5f; //vanilla ai resets at 600 and ticks up 1
                    npc.velocity = npc.velocity.RotatedBy(Utils.Remap(npc.ai[2], 570, 600, 0.3f, 0.05f) * DashDir);
                    npc.velocity *= 1.015f;

                    if (npc.ai[2] % 4 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Main.rand.NextVector2CircularEdge(1.5f, 1.5f), ModContent.ProjectileType<MilkyWay>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 1, Main.myPlayer, Main.rand.NextFloat(-40, 40), ((npc.ai[2] - 570) / 4));
                    }
                    if (npc.ai[2] == 599)
                    {
                        npc.velocity *= 0.6f;
                        DashDir = Main.rand.NextBool() ? 1 : -1;
                        npc.netUpdate = true;
                    }
                }
            }
		}
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            float lerp = Utils.Remap(npc.ai[2], 0f, 600, 0f, 1f);
            if (!npc.IsABestiaryIconDummy)
                Main.DrawPrettyStarSparkle(lerp, SpriteEffects.None, PosToCutOff - screenPos, new(255, 255, 255, 0), Color.CornflowerBlue, lerp, 0.5f, (600f - 30f) / 600f, (600f - 30f) / 600f, 1f, (float)Math.PI * 2f * lerp, new(2f), new(2f));
        }
    }
}
