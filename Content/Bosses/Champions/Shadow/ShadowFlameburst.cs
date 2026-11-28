using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Shadow
{
    public class ShadowFlameburst : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.DarkArtistFireball.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 3, Projectile.height / 3), DustID.DungeonWater, Scale: 2f);
                    d.noGravity = true;
                    d.velocity = Projectile.velocity.RotatedByRandom(0.3f) * Main.rand.NextFloat(0f, 10f);
                    int desiredVanillaDustTexture = DustID.FungiHit;
                    int frameX = desiredVanillaDustTexture * 10 % 1000;
                    int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
                    d.frame = new Rectangle(frameX, frameY, 8, 8);
                }
            }
            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 0.05f;
            Projectile.Animate(4);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X.NonZeroSign();

            if (++Projectile.localAI[0] > 30 && Projectile.localAI[0] < 120)
            {
                Projectile.velocity *= Projectile.ai[0];
            }

            if (Projectile.localAI[0] > 60 && Projectile.localAI[0] < 180)
            {
                if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<ShadowChampion>()))
                {
                    float rotation = Projectile.velocity.ToRotation();
                    Vector2 vel = Main.player[Main.npc[EModeGlobalNPC.championBoss].target].Center - Projectile.Center;
                    float targetAngle = vel.ToRotation();
                    Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, Projectile.ai[1]));
                }
            }

            if (Projectile.alpha <= 0 && Projectile.velocity.Length() > 3f)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 3, Projectile.height / 3), DustID.DungeonWater, Scale: 1f);
                d.noGravity = true;
                d.velocity *= -0.1f;
                int desiredVanillaDustTexture = DustID.FungiHit;
                int frameX = desiredVanillaDustTexture * 10 % 1000;
                int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
                d.frame = new Rectangle(frameX, frameY, 8, 8);
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_FlameburstTowerShot, Projectile.Center);
            int max = 12;
            for (int i = 0; i < max; i++)
            {
                Vector2 vector6 = Vector2.UnitX.RotatedBy(Projectile.rotation) * 6f;
                vector6 = vector6.RotatedBy((i - (max / 2 - 1)) * 6.28318548f / max, default) + Projectile.Center;
                Vector2 vector7 = vector6 - Projectile.Center;
                vector7.Y *= 0.4f;

                int num228 = Dust.NewDust(vector6 + vector7, 0, 0, DustID.MagicMirror, 0f, 0f, 0, default, 2f);
                Main.dust[num228].noGravity = true;
                Main.dust[num228].velocity = vector7;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 300);
            else target.AddBuff(BuffID.OnFire, 300);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            SpriteEffects effect = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center - Projectile.velocity.ToRotation().ToRotationVector2() * t.Width / 2, effects: effect);
            return false;
        }
    }
}