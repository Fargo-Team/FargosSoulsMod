using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosInvader : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_539";

        protected bool spawned;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.scale = 0f;
            Projectile.rotation = 2f;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.hurtCooldowns[1] == 0;
        }

        public override bool PreAI()
        {
            if (Main.rand.NextBool(3))
            {
                int index2 = Dust.NewDust(Projectile.position + new Vector2(-10, 10), Projectile.width + 20, Projectile.height + 20, DustID.DungeonSpirit, 0.0f, 0.0f, 0, new Color(), 2.7f);
                Main.dust[index2].noGravity = true;
                Dust dust = Main.dust[index2];
                dust.position = Projectile.Center + new Vector2(4f, 0).RotatedByRandom(MathHelper.TwoPi);
                dust.velocity = Projectile.velocity * 0.1f;
                dust.scale *= 0.7f;
            }

            if (!spawned)
            {
                spawned = true;
                Projectile.frame = Main.rand.Next(4);
                Projectile.scale = 0f;

                Projectile.timeLeft = (int)Projectile.ai[0];
            }
            return true;
        }

        public override void AI()
        {
            Projectile.velocity *= 1 + Projectile.ai[1];

            Projectile.rotation = MathHelper.Lerp(Projectile.rotation, 0f, 0.1f);

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            Projectile.localAI[0]++;
        }

        public override void OnKill(int timeLeft) //vanilla explosion code echhhhhhhhhhh
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 80;
            Projectile.Center = Projectile.position;
            SoundEngine.PlaySound(SoundID.Item25 with { Volume = 0.5f, Pitch = 0 }, Projectile.Center);
            for (int index1 = 0; index1 < 2; ++index1)
            {
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0.0f, 0.0f, 100, new Color(), 1.5f);
                Main.dust[index2].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(3.14159274101257) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
            }
            for (int index1 = 0; index1 < 5; ++index1)
            {
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue, 0.0f, 0.0f, 200, new Color(), 3.7f);
                Main.dust[index2].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(3.14159274101257) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
                Main.dust[index2].noGravity = true;
                Dust dust = Main.dust[index2];
                dust.velocity *= 3f;
            }
            for (int index1 = 0; index1 < 5; ++index1)
            {
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonSpirit, 0.0f, 0.0f, 0, new Color(), 2.7f);
                Main.dust[index2].position = Projectile.Center + Vector2.UnitX.RotatedByRandom(3.14159274101257).RotatedBy((double)Projectile.velocity.ToRotation(), new Vector2()) * Projectile.width / 2f;
                Main.dust[index2].noGravity = true;
                Dust dust = Main.dust[index2];
                dust.velocity *= 3f;
            }
            for (int index1 = 0; index1 < 2; ++index1)
            {
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0.0f, 0.0f, 0, new Color(), 1.5f);
                Main.dust[index2].position = Projectile.Center + Vector2.UnitX.RotatedByRandom(3.14159274101257).RotatedBy((double)Projectile.velocity.ToRotation(), new Vector2()) * Projectile.width / 2f;
                Main.dust[index2].noGravity = true;
                Dust dust = Main.dust[index2];
                dust.velocity *= 3f;
            }
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (NPC.AnyNPCs(ModContent.NPCType<CosmosChampion>()))
            {
                modifiers.ScalingArmorPenetration += 0.25f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Obstructed, 20);
            target.AddBuff(BuffID.Blackout, 300);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public Vector2 Offset = Vector2.Zero;

        public override bool PreDraw(ref Color lightColor)
        {
            var tex = AssetReferences.Assets.Textures.Content.Bosses.Eridanus.CosmosStar.Asset;
            var tex2 = AssetReferences.Assets.Textures.AdditiveTextures.BlobGlow.Asset;

            float sc = 2f - Projectile.scale;

            if (Projectile.localAI[0] > 20)
                for (float i = 0; i < 3; i++)
                    Main.EntitySpriteDraw(tex2.Value, Projectile.Center - Main.screenPosition + Offset, tex2.Frame(), new Color(20, 40, 100, 0), Projectile.velocity.ToRotation() + MathHelper.PiOver2, new(65, 30), new Vector2((0.1f + (i * 0.1f)), (1f + (i * 0.33f)) * (Projectile.velocity.Length() / 12f)) * new Vector2(0.5f, (float)(1f + (Math.Sin((GlobalTimer.Value / 20f) + (i / 4f)) * 0.2f))), SpriteEffects.None);

            for (float i = 0; i < 3; i++)
                Main.EntitySpriteDraw(tex.Value, Projectile.Center - Main.screenPosition + Offset, tex.Frame(), Color.Gray.MultiplyRGBA(new(Projectile.scale, Projectile.scale, Projectile.scale, Projectile.scale)).MultiplyRGBA(new(0.3f, 0.3f, 0.5f, 0f)), 0f, tex.Frame().Size() / 2f, (1f + ((0.3f + (float)(Math.Sin(GlobalTimer.Value / 50f) * 0.15f)) * i)) * sc, SpriteEffects.None);
            Main.EntitySpriteDraw(tex.Value, Projectile.Center - Main.screenPosition + Offset, tex.Frame(), Color.White.MultiplyRGBA(new(Projectile.scale, Projectile.scale, Projectile.scale, Projectile.scale)), 0f, tex.Frame().Size() / 2f, sc, SpriteEffects.None);

            return false;
        }
    }
}