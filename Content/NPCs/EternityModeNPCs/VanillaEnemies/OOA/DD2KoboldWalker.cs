using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.OOA
{
    public class DD2KoboldWalker : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.DD2KoboldWalkerT2,
            NPCID.DD2KoboldWalkerT3
        );

        public int Counter = 0;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(Counter);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
            Counter = binaryReader.ReadInt32();
        }

        public override bool SafePreAI(NPC npc)
        {
            if (npc.dontTakeDamage && npc.life < npc.lifeMax)
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Torch, Scale: 4f);
                d.velocity.Y -= 2f;

                Counter++;
                npc.velocity.X *= 0;
                if (Counter > 30)
                {
                    npc.dontTakeDamage = false;
                    npc.ai[1] = 2;
                    SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<DD2KoboldDeathExplosion>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.9f), 0f);
                    npc.HitEffect();
                }
                return false;
            }

            return base.SafePreAI(npc);
        }

        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (Counter == 0 && npc.life - hit.Damage < 0 && !npc.dontTakeDamage)
            {
                SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite, npc.Center);
                hit.Null();
                npc.life = 10;
                npc.dontTakeDamage = true;
                npc.ai[0] = 39;
                npc.netUpdate = true;
                return;
            }
            base.HitEffect(npc, hit);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.OnFire, 180);
            //target.AddBuff(ModContent.BuffType<FusedBuff>(), 1800);
        }
    }
}
