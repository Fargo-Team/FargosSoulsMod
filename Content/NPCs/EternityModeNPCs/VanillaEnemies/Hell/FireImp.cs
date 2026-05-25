using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hell
{
    public class FireImp : Teleporters
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.FireImp);

        public override void SetDefaults(NPC npc)
        {
            if (NPC.downedMechBossAny && npc.lifeMax < 650)
            {
                npc.lifeMax = 650;
            }
        }
        public override void OnFirstTick(NPC npc)
        {

        }
        public int Timer = 0;

        public override bool SafePreAI(NPC npc)
        {
            if (npc.ai[1] == 24 && npc.HasPlayerTarget && npc.Distance(Main.player[npc.target].Center) < 800) // frame before it should fire fireball
            {
                npc.velocity *= 0f;
                if (Timer == 0)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Top - Vector2.UnitY * 30, Vector2.Zero, ModContent.ProjectileType<ImpFireOrb>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 3f, ai0: npc.target, ai2: npc.whoAmI);
                    }
                }
                Timer++;
                if (Timer > 60 * 4)
                {
                    return base.SafePreAI(npc);
                }

                npc.ai[0] += 0.25f; //advance teleport timer but by less
                npc.TargetClosest();
                npc.velocity.X *= 0.93f;

                //dumb vanilla dust; here so it doesnt randomly cut out when ai plays
                if (Main.rand.NextBool(2))
                {
                    int num117 = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y + 2f), npc.width, npc.height, 6, npc.velocity.X * 0.2f, npc.velocity.Y * 0.2f, 100, default(Color), 2f);
                    Main.dust[num117].noGravity = true;
                }

                return false;
            }
            else Timer = 0;
            return base.SafePreAI(npc);
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            //make sure animations dont pause
            if (npc.ai[1] == 24 && npc.HasPlayerTarget && npc.Distance(Main.player[npc.target].Center) < 800)
            {
                int val = Timer % 16;
                int frame;
                if (val <= 4.0)
                    frame = 0;
                else if (val <= 8.0)
                    frame = 1;
                else if (val <= 12.0)
                    frame = 2;
                else
                {
                    frame = 3;
                }
                npc.frame.Y = frame * frameHeight;
            }
        }
    }
}
