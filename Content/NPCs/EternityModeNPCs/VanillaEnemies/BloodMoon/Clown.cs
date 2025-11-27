using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.BloodMoon
{
    public class Clown : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Clown);

        public int FuseTimer;

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.lifeMax *= 2;
        }

        public bool BeganFuse;
        public override void AI(NPC npc)
        {
            base.AI(npc);

            /*if (npc.HasValidTarget && npc.Distance(Main.player[npc.target].Center) < 60*15)
            {
                if (!BeganFuse)
                {
                    if (!Main.dedServ)
                    {
                        SoundEngine.PlaySound(SoundID.Clown, npc.Center);
                        EmoteBubble.NewBubble(EmoteID.EmoteLaugh, new WorldUIAnchor(npc), 120);
                    }
                    //npc.AddBuff(ModContent.BuffType<FusedBuff>(), 60 * 20);
                    //Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center - 200f * Vector2.UnitY, Vector2.Zero, ModContent.ProjectileType<FusedBomb>(), 0, 0f, Main.myPlayer, -1, npc.whoAmI);
                    BeganFuse = true;
                }
            }*/
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<FusedBuff>(), 60 * 20);
            //target.AddBuff(ModContent.BuffType<UnluckyBuff>(), 1800);
        }
    }
}
