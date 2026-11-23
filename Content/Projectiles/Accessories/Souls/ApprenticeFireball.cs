using System;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ApprenticeFireball : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ApprenticeFireball.KEY;

        public ref float DarkArtist => ref Projectile.ai[2];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        Vector2 desiredV;

        public override void SetDefaults()
        {
            Projectile.width = 35;
            Projectile.height = 35;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            AIType = ProjectileID.Bullet;
            Projectile.alpha = 255;
        }

        public override void OnSpawn(IEntitySource source)
        {
            desiredV = Projectile.velocity;

            Projectile.velocity /= 8;

            base.OnSpawn(source);
        }

        public override void AI()
        {
            Projectile.Animate(4);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X.NonZeroSign();

            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            float basedamage = Projectile.ai[1];
            DarkArtist = Projectile.ai[2];

            //Nature Scaling
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<NatureForce>()))
            {
                if (Projectile.scale == 1f) Projectile.scale = 1.5f;
                if (Projectile.scale > 1f) Projectile.scale -= 1 / 45f;
                if (Projectile.scale < 1f) Projectile.scale = 0.999f; //LOL
                float modifier = (Projectile.scale - 1f);
                Projectile.damage = (int)(basedamage + (basedamage * modifier));
            }
            else Projectile.scale = 1f;

            if (DarkArtist > 0) //dartist size change
                Projectile.Resize(40, 40);
            
            if (Projectile.velocity.Length() < desiredV.Length())
                Projectile.velocity *= 1.1f;

            if (Projectile.alpha <= 0)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 3, Projectile.height / 3), DustID.DungeonWater, Scale: 1f);
                d.noGravity = true;
                d.velocity *= -0.1f;
                d.velocity -= Projectile.velocity / 3f;
                int desiredVanillaDustTexture = DustID.FungiHit;
                int frameX = desiredVanillaDustTexture * 10 % 1000;
                int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
                d.frame = new Rectangle(frameX, frameY, 8, 8);

                if (Main.rand.NextBool(9))
                {
                    d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.YellowStarDust, Scale: 0.1f);
                    d.noGravity = true;
                    d.velocity *= 0.05f;
                    d.fadeIn = 1;
                    d.velocity -= Projectile.velocity / 20f;
                }
            }

            // Spirit/Dark Artist Homing
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<SpiritForce>()) || DarkArtist > 0) 
            {
                bool hasBoth = modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<SpiritForce>()) && DarkArtist > 0;
                float desiredFlySpeedInPixelsPerFrame = Projectile.velocity.Length();
                float amountOfFramesToLerpBy = hasBoth ? 10 : 20;
                Projectile.FargoSouls().Homing = true;

                if (Projectile.ai[0]-- < -5) //must count downwards due to arrow aistyle baseclass
                {
                    NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 480));
                    if (n.Alive())
                    {
                        Vector2 desiredVelocity = Projectile.SafeDirectionTo(n.Center) * desiredFlySpeedInPixelsPerFrame;
                        Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                    }
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            //Will Shred
            FargoSoulsGlobalNPC modNPC = target.FargoSouls();
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<WillForce>()))
            {
                modNPC.ApprenticeWillShred = true;
            }
            //Earth Debuff
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<EarthForce>()))
            {
                target.AddBuff(ModContent.BuffType<ApprenticeEarthBuff>(), 120);
            }

            //Cosmos/Death Buff
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<CosmoForce>()) || modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<DeathForce>()))
                player.AddBuff(ModContent.BuffType<ApprenticeBuff>(), 120);

            base.OnHitNPC(target, hit, damageDone);
        }

        public override void OnKill(int timeleft)
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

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

            //Terra Explosion
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<TerraForce>()) && FargoSoulsUtil.HostCheck)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ApprenticeExplosion>(), (int)(Projectile.damage / 2f), 0, Projectile.owner, ai0: DarkArtist);
            }

            //Life Pickup
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<LifeForce>()))
            {
                Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, ModContent.ItemType<ApprenticeBooster>(), noGrabDelay: true);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit(); //because this got balanced with damagetype as summon and i dont wanna rebalance it
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            if (DarkArtist > 0)
                t = FargoTexture.Content.Projectiles.Accessories.Souls.DarkArtistFireball.Asset.Value;
            
            SpriteEffects effect = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: t, drawPos: Projectile.Center - Projectile.velocity, effects: effect);
            return false;
        }

    }
}
