using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Nymph : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.LostGirl, NPCID.Nymph);

        public int Counter = 150;

        public override void SetDefaults(NPC npc)
        {
            npc.lavaImmune = true;
        }

        public override bool SafePreAI(NPC npc)
        {
            if (npc.type == NPCID.Nymph)
            {
                //EModeGlobalNPC.Aura(npc, 250, ModContent.BuffType<HexedBuff>(), true, DustID.PinkTorch);

                if (--Counter < 0)
                {
                    npc.velocity.Y -= 4;
                    npc.velocity.X -= 1 * npc.direction;
                    Counter = (int)MathHelper.Lerp(100, 240, npc.GetLifePercent());

                    SoundEngine.PlaySound(FargosSoundRegistry.DeviHeartCast, npc.Center);

                    if (FargoSoulsUtil.HostCheck && npc.HasPlayerTarget && npc.Distance(Main.player[npc.target].Center) < 1000)
                    {
                        Vector2 spawnVel = npc.DirectionTo(Main.player[npc.target].Center) * 24f;
                        float rotDir = Main.rand.NextBool() ? 1 : -1;
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, spawnVel, ModContent.ProjectileType<BlowKissHeart>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 0f, Main.myPlayer, ai0: rotDir, ai1: 5, ai2: npc.target);
                    }
                }

                if (Counter < 20)
                {
                    FargoSoulsUtil.FighterAI(npc, MathHelper.Lerp(0, 2, Counter / 20), 8);
                    return false;
                }
            }

            return base.SafePreAI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<HexedBuff>(), 300);
            target.FargoSouls().HexedInflictor = npc.whoAmI;
        }
    }
}
