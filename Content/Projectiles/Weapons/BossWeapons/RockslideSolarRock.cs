using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class RockslideSolarRock : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.BoulderStaffOfEarth);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        ref float Timer => ref Projectile.ai[0];
        ref float BounceCount => ref Projectile.ai[1];
        public override void OnSpawn(IEntitySource source)
        {
            Timer = Main.rand.Next(-20, 0);
            BounceCount = 5;
        }
        public override bool? CanDamage() => Timer > 20;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner == null || !owner.Alive())
            {
                Projectile.Kill();
                return;
            }

            //only get tile collision once it has been outside tiles
            if (!Projectile.tileCollide && !Collision.SolidTiles(Projectile.position, Projectile.width, Projectile.height))
                Projectile.tileCollide = true;

            if (Timer < 30) 
                Timer++;
            Projectile.rotation += Projectile.velocity.X * 0.1f;

            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1200, true, true));
            float desiredFlySpeedInPixelsPerFrame = Timer;
            const float amountOfFramesToLerpBy = 25; // minimum of 1, please keep in full numbers even though it's a float!
            if (Timer > 10)
            {
                if (target.Alive())
                {
                    Vector2 desiredVelocity = Projectile.SafeDirectionTo(target.Center) * desiredFlySpeedInPixelsPerFrame;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                }
                else
                {
                    Projectile.velocity.Y += 0.4f;
                    if (Projectile.velocity.Y > 16)
                        Projectile.velocity.Y = 16;
                }
            }
            Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, Alpha: 100, Scale: Main.rand.NextFloat(0.75f, 1.5f));
            d.velocity -= Projectile.velocity / 2;
            d.noGravity = true;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 28;
            height = 28;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Math.Abs(oldVelocity.Y) > 8)
            {
                Point scanAreaStart = Projectile.TopLeft.ToTileCoordinates();
                Point scanAreaEnd = Projectile.BottomRight.ToTileCoordinates();
                Projectile.CreateImpactExplosion(2, Projectile.Center, ref scanAreaStart, ref scanAreaEnd, Projectile.width, out bool causedShockwaves);
                Projectile.CreateImpactExplosion2_FlailTileCollision(Projectile.Center, causedShockwaves, Projectile.velocity);

                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
            }
            else
            {
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
            }
            BounceCount--;
            return BounceCount <= 0 && base.OnTileCollide(oldVelocity);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            //ticks spectre-specific softcaps twice
            Player owner = Main.player[Projectile.owner];
            if (owner != null && owner.Alive())
            {
                if (owner.ghostHurt)
                    owner.ghostDmg += Projectile.damage;
                else if (owner.ghostHeal)
                {
                    float mult = 0.2f - (Projectile.numHits * 0.05f);
                    if (mult > 0)
                    {
                        float heal = Projectile.damage * mult;
                        if (heal > 0 && owner.lifeSteal > 0f)
                            owner.lifeSteal -= heal;
                    }
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 16; i++)
            {
                int type = i % 2 == 0 ? DustID.GoldFlame : DustID.Lihzahrd;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, type, Alpha: 100, Scale: Main.rand.NextFloat(1, 2f));
                d.velocity += Projectile.velocity / 2;
                if (Main.rand.NextBool(3))
                    d.scale *= 0.6f;
                else d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => base.GetAlpha(lightColor);

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.Goldenrod, 2);

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = 0; i < length; i++)
            {
                Color oldColor = Color.Yellow * Projectile.Opacity * 0.25f;
                oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float oldRot = Projectile.oldRot[i];
                Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition, null, Projectile.GetAlpha(oldColor), oldRot, Projectile.GetDefaultFrame().Size() / 2, Projectile.scale - (0.05f * (i - 1)), spriteEffects, 0);
            }

            Texture2D e = TextureAssets.GlowMask[GlowMaskID.BoulderStaffOfEarth].Value;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.White, e);
            return false;
        }
    }
}