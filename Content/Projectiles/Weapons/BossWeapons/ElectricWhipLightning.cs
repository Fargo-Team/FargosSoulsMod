using System;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class ElectricWhipLightning : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.ElectricWhipLightning.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ThunderSpearShot];
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 120 * Projectile.MaxUpdates;
            Projectile.penetrate = -1;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (Projectile.ai[1] != 2)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Lighting.AddLight(Projectile.Center, 0.8f, 0.125f, 0.125f);
                if (Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<ElectricWhipDust>());
                    d.fadeIn = 1;
                    d.noGravity = true;
                    d.velocity *= 2;
                    d.velocity -= Projectile.velocity / 5;
                }

                if (Projectile.numUpdates == -1)
                {
                    if (Projectile.frameCounter++ >= 3)
                    {
                        Projectile.frameCounter = 0;
                        Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
                    }
                }

                NPC target = Main.npc[(int)Projectile.ai[0]];
                if (Projectile.ai[1] != 1)
                {
                    if (target.Alive() && target.CanBeChasedBy(Projectile))
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(target.Center).ToRotation(), 1f);
                    else Projectile.Kill();
                }
            }
            else Projectile.rotation = Projectile.oldRot[1];

            if (Projectile.ai[1] == 1)
            {
                Projectile.ai[1] = 2;
                Projectile.spriteDirection = -1; //direction doesnt influence drawing so we use it to keep track of when it shouldnt draw afterimages
                Projectile.velocity = Vector2.Zero;
                Projectile.timeLeft = 20;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position = Projectile.oldPosition;
            Projectile.velocity = oldVelocity;
            Projectile.ai[1] = 1;
            return false;
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == Projectile.ai[0] ? base.CanHitNPC(target) : false;
        public override bool? CanDamage() => Projectile.ai[1] != 0 ? false : base.CanDamage();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[1] = 1;
            Projectile.damage = 0;

            //target.AddBuff(BuffID.Electrified, 120);
            SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap with { MaxInstances = 4 }, Projectile.Center);

            for (int i = 0; i < 3; i++)
            {
                bool grav = !Main.rand.NextBool(3);
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, grav ? DustID.FireworksRGB : ModContent.DustType<ElectricWhipDust>(), Scale: 1.5f);
                d.velocity *= 2;
                if (grav)
                {
                    d.scale *= 0.7f;
                    d.color = Color.Lerp(Color.White, Color.Red, 0.5f);
                }
                else
                {
                    d.noGravity = true;
                    d.velocity *= 1.5f;
                }
            }

            Projectile.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw

            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = 1; i < length; i++)
            {
                int oldFrameY = Math.Abs(Projectile.frame + (Projectile.frameCounter - i) % Main.projFrames[Type]) * sizeY;
                Rectangle oldRect = new(0, oldFrameY, texture.Width, sizeY);

                Color oldColor = Color.White * Projectile.Opacity;
                oldColor *= ((float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type]) * 2;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float oldRot = Projectile.oldRot[i];

                //using oldSpriteDirection as a tracker of when the trail has stopped and shouldnt draw
                //to give the effect of the trail naturally fading rather than disappearing instantly on hit
                if (Projectile.oldSpriteDirection[i] != -1)
                    Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition, oldRect, Projectile.GetAlpha(oldColor), oldRot, oldRect.Size() / 2, Projectile.scale, 0, 0);
            }

            if (Projectile.spriteDirection != -1)
            {
                int frameY = Projectile.frame * sizeY;
                Rectangle rect = new(0, frameY, texture.Width, sizeY);
                Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, rect.Size() / 2, Projectile.scale, 0, 0);
            }

            return false;
        }
    }
}