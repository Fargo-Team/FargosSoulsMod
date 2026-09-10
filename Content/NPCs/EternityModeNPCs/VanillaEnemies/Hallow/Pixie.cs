using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hallow
{
    public class Pixie : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Pixie);

        public int Counter;

        public override void AI(NPC npc)
        {
            base.AI(npc);

            if (npc.HasPlayerTarget)
            {
                //if (npc.velocity.Y < 0f && npc.position.Y < Main.player[npc.target].position.Y)
                //npc.velocity.Y = 0f;

                float yToPlayer = Main.player[npc.target].Center.Y - npc.Center.Y;
                if (yToPlayer < 0)
                {
                    if (yToPlayer < -300)
                        yToPlayer = -300;
                    npc.velocity += Vector2.UnitY * yToPlayer / 1250;
                }


                if (Vector2.Distance(Main.player[npc.target].Center, npc.Center) < 200)
                    Counter++;
            }
            if (Counter >= 120 && Main.rand.NextBool(1000))
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/VanillaEternity/Navi"), npc.Center);
                Counter = 0;
            }
            //EModeGlobalNPC.Aura(npc, 100, ModContent.BuffType<SqueakyToyBuff>());
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<SqueakyToyBuff>(), 180);
        }
    }
}
