using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using System.IO;
using System.Runtime.InteropServices.Marshalling;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.OOA
{
    public class DD2KoboldFlyer : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.DD2KoboldFlyerT2,
            NPCID.DD2KoboldFlyerT3
        );

        public bool Dying = false;

        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax /= 2;
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(Dying);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
            Dying = binaryReader.ReadBoolean();
        }

        public override bool SafePreAI(NPC npc)
        {
            if (Dying)
            {
                Dust.NewDust(npc.position, npc.width, npc.height, DustID.Torch, Scale: 4f);
                npc.velocity.Y += 0.2f;

                npc.direction = npc.spriteDirection = (int)npc.HorizontalDirectionTo(npc.Center + npc.velocity);
                npc.rotation = npc.AngleTo(npc.Center + npc.velocity);
                if (npc.direction == -1)
                    npc.rotation += MathHelper.Pi;

                if (Collision.SolidCollision(npc.position + npc.velocity, npc.width, npc.height))
                {
                    npc.dontTakeDamage = false;
                    npc.ai[0] = 3;
                    npc.ai[1] = 0;
                    npc.ai[2] = 0;
                    npc.ai[3] = 0;
                    npc.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<DD2KoboldDeathExplosion>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.9f), 0f);
                    npc.HitEffect();
                }
                return false;
            }

            return base.SafePreAI(npc);
        }

        public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position)
        {
            if (Dying)
                return false;
            return base.DrawHealthBar(npc, hbPosition, ref scale, ref position);
        }

        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (!Dying && npc.life - hit.Damage < 0)
            {
                npc.velocity = new Vector2(3 * hit.HitDirection, -2);
                SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite, npc.Center);
                SoundEngine.PlaySound(SoundID.DD2_KoboldFlyerChargeScream, npc.Center);
                hit.Null();
                npc.life = 10;
                npc.dontTakeDamage = true;
                npc.ai[0] = 1;
                npc.ai[1] = 0;
                npc.ai[2] = 0;
                npc.ai[3] = 0;
                Dying = true;
                npc.noTileCollide = true;
                npc.netUpdate = true;
                return;
            }
            base.HitEffect(npc, hit);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.OnFire, 180);
            //target.AddBuff(ModContent.BuffType<FusedBuff>(), 1800);
        }
    }

    internal class DD2KoboldDeathExplosion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles", "Empty");

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.penetrate = -1;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.position.X = Projectile.position.X + Projectile.width / 2f;
            Projectile.position.Y = Projectile.position.Y + Projectile.height / 2f;
            Projectile.position.X = Projectile.position.X - Projectile.width / 2f;
            Projectile.position.Y = Projectile.position.Y - Projectile.height / 2f;

            for (int i = 0; i < 50; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width,
                    Projectile.height, DustID.Smoke, 0f, 0f, 100, default, 3f);
                Main.dust[dust].velocity *= 1.4f;
            }

            for (int i = 0; i < 30; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width,
                    Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 7f;
                dust = Dust.NewDust(Projectile.position, Projectile.width,
                    Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                Main.dust[dust].velocity *= 3f;
            }

            for (int i = 0; i < 5; i++)
            {
                float scaleFactor9 = 0.5f;
                if (i == 1 || i == 3) scaleFactor9 = 1f;

                for (int j = 0; j < 4; j++)
                {
                    int gore = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center,
                        default,
                        Main.rand.Next(61, 64));

                    Main.gore[gore].velocity *= scaleFactor9;
                    Main.gore[gore].velocity.X += 1f;
                    Main.gore[gore].velocity.Y += 1f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.OnFire, 180);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!target.friendly)
            {
                modifiers.FinalDamage *= 15;
                modifiers.SetCrit();
            }

            base.ModifyHitNPC(target, ref modifiers);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(ModContent.BuffType<FusedBuff>(), 900);
        }
    }
}
