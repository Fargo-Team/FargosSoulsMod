using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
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
        private static Asset<Texture2D> MutantEye_Glow;

        protected bool spawned;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            if (!Main.dedServ)
            {
                MutantEye_Glow = FargoTexture.Content.Bosses.MutantBoss.MutantEye_Glow.Asset;
            }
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
            return target.hurtCooldowns[1] == 0 && base.CanHitPlayer(target);
        }

        public override bool PreAI()
        {
            if (Main.rand.NextBool(3))
            {
                int index2 = Dust.NewDust(Projectile.position + new Vector2(-10, 10), Projectile.width + 20, Projectile.height + 20, DustID.DungeonSpirit, 0.0f, 0.0f, 0, new Color(), 2f);
                Main.dust[index2].noGravity = true;
                Dust dust = Main.dust[index2];
                dust.position = Projectile.Center + new Vector2(4f, 0).RotatedByRandom(MathHelper.TwoPi);
                dust.velocity = Projectile.velocity * 0.1f;
                dust.scale *= 0.7f;
            }

            if (!spawned)
            {
                spawned = true;
                Projectile.scale = 0f;
                SoundEngine.PlaySound(SoundID.NPCDeath7, Projectile.Center);
                Projectile.timeLeft = (int)Projectile.ai[0];
            }
            return base.PreAI();
        }

        public override void AI()
        {
            Projectile.velocity *= 1 + Projectile.ai[1];
            Projectile.rotation = MathHelper.Lerp(Projectile.rotation, 0f, 0.1f);
            Projectile.localAI[0]++;
            Projectile.scale = 1;
        }

        public override void OnKill(int timeLeft) //vanilla explosion code echhhhhhhhhhh
        {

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
            float trailLength = Projectile.velocity.Length() / (Projectile.type == ModContent.ProjectileType<CosmosInvader>() ? 36f : 12f);

            if (Projectile.localAI[0] > 20)
                for (float i = 0; i < 3; i++)
                    Main.EntitySpriteDraw(tex2.Value, Projectile.Center - Main.screenPosition + Offset, tex2.Frame(), new Color(20, 40, 100, 0), Projectile.velocity.ToRotation() + MathHelper.PiOver2, new(65, 30), new Vector2((0.1f + (i * 0.1f)), (1f + (i * 0.33f)) * (trailLength)) * new Vector2(1f, (float)(1f + (Math.Sin((GlobalTimer.Value / 20f) + (i / 4f)) * 0.2f))), SpriteEffects.None);

            float rot = Projectile.timeLeft - Projectile.ai[0] > -10 ? MathHelper.Lerp(MathHelper.Pi, 0, (Projectile.timeLeft - Projectile.ai[0]) / -10f) : 0;
            for (float i = 0; i < 3; i++)
                Main.EntitySpriteDraw(tex.Value, Projectile.Center - Main.screenPosition + Offset, tex.Frame(), Color.Gray.MultiplyRGBA(new(Projectile.scale, Projectile.scale, Projectile.scale, Projectile.scale)).MultiplyRGBA(new(0.3f, 0.3f, 0.5f, 0f)), rot, tex.Frame().Size() / 2f, (1f + ((0.3f + (float)(Math.Sin(GlobalTimer.Value / 50f) * 0.15f)) * i)) * sc, SpriteEffects.None);
            Main.EntitySpriteDraw(tex.Value, Projectile.Center - Main.screenPosition + Offset, tex.Frame(), Color.White.MultiplyRGBA(new(Projectile.scale, Projectile.scale, Projectile.scale, Projectile.scale)), rot, tex.Frame().Size() / 2f, sc, SpriteEffects.None);

            return false;
        }
    }
}