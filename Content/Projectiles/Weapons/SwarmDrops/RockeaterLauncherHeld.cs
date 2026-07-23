using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class RockeaterLauncherHeld : ModProjectile
    {

        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", "EaterLauncher");
        public override void SetDefaults()
        {
            Projectile.width = 102;
            Projectile.height = 56;
            Projectile.alpha = 0;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.hide = true;
            Projectile.ignoreWater = true;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }
        public float ShootTimer;
        public override bool? CanDamage() => false;
        bool canShoot = true;
        public float recoilTime;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (player.dead || !player.active || !player.channel)
                Projectile.Kill();

            Vector2 center = player.RotatedRelativePoint(player.MountedCenter, true);

            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.direction = player.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
                Projectile.velocity = center.DirectionTo(Main.MouseWorld);

                for (int i = 0; i < 5; i++)
                {
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                    Vector2 position = Projectile.Center + new Vector2(12, Projectile.direction > 0 ? 22 : -22).RotatedBy(Projectile.rotation);
                    Projectile.velocity = position.DirectionTo(Main.MouseWorld);
                }
            }

            //Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            //Vector2 centerPos = new Vector2(Projectile.direction == 1 ? 4 : -5, 0) + Projectile.rotation.ToRotationVector2();
            //Projectile.velocity = Vector2.Lerp(Vector2.Normalize(Projectile.velocity), Vector2.Normalize(Projectile.DirectionTo(centerPos)), 0.12f);


            if (player.channel && !player.noItems && !player.CCed)
            {
                Projectile.timeLeft = 60;
                player.SetDummyItemTime(20);
                player.heldProj = Projectile.whoAmI;

                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;

                //Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

                player.ChangeDir(Projectile.direction);
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);

                //int aura = ModContent.ProjectileType<RockeaterAuraProj>();
                //if (player.ownedProjectileCounts[aura] <= 0)
                //    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), player.Center, player.velocity, aura, 0, 0);

                if (recoilTime >= 0)
                {
                    recoilTime -= 0.18f;
                }

                Projectile.Center += new Vector2(MathHelper.Lerp(0, 4, recoilTime), 0).RotatedBy(Projectile.rotation);
                //Projectile.rotation += (recoilTime * -0.04f * Projectile.direction);

                Vector2 dir = Vector2.Normalize(Projectile.velocity);
                Vector2 velocity = dir * 24f;
                Vector2 position = Projectile.Center + new Vector2(12, Projectile.direction > 0 ? 14 : -14).RotatedBy(Projectile.rotation) + dir * Projectile.width * 0.62f;

                ShootTimer += player.FargoSouls().CachedAttackSpeed;
                if (ShootTimer > 5 && canShoot)
                {
                    canShoot = false;
                    SoundEngine.PlaySound(SoundID.Item156 with { Volume = 0.4f }, Projectile.Center);
                    recoilTime = 1;
                    Item item = player.HeldItem;
                    Dictionary<int, Item> Dict = ContentSamples.ItemsByType;
                    if (player.PickAmmo(item, out int type, out _, out _, out _, out int usedAmmo) && Dict[usedAmmo].consumable && !player.IsAmmoFreeThisShot(item, Dict[usedAmmo], type))
                    {
                        Item ammo = player.FindAmmo([usedAmmo]);
                        CombinedHooks.OnConsumeAmmo(player, item, ammo);
                        if (ammo.stack-- <= 0)
                        {
                            ammo.active = false;
                            ammo.TurnToAir();
                        }
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 vel = velocity;
                        int damage = Projectile.damage;
                        if (i != 1)
                            damage = Math.Max(Projectile.damage / 2, 1);
                        if (Main.myPlayer == Projectile.owner)
                        {
                            Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), position, vel, ModContent.ProjectileType<EaterRocket>(), damage, 6f, ai2: i - 1);
                        }

                        for (int j = 0; j < 5; j++)
                        {
                            Color color = Color.Lerp(Color.Lime, Color.Black, Main.rand.NextFloat(0.3f, 0.7f));
                            int lifetime = Main.rand.Next(16, 24);
                            new SmokeParticle(position, player.velocity + vel * Main.rand.NextFloat(0.3f, 0.65f), color, lifetime, 0.5f, 0.02f, MathF.Tau / 4 + Main.rand.NextFloat(MathF.Tau / 4)).Spawn();
                        }

                    }

                }

                if (ShootTimer >= 20)
                {
                    canShoot = true;
                    ShootTimer = 0;
                }



            }
            else
            {
                Projectile.Kill();
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glowTexture = FargoAssets.GetTexture2D("Content/Items/Weapons/SwarmDrops", "EaterLauncher_glow").Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * player.gfxOffY;
            float rot = Projectile.rotation + MathHelper.Pi;
            int direction = Main.player[Projectile.owner].direction;
            Rectangle frame = new(0, 0, texture.Width, texture.Height);
            SpriteEffects flip = direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            if (player.channel)
            {
                Main.EntitySpriteDraw(texture, drawPos, null, lightColor, rot, new Vector2(42, player.direction > 0 ? 42 : 12), Projectile.scale, flip);
                Main.EntitySpriteDraw(glowTexture, drawPos, null, Color.White, rot, new Vector2(42, player.direction > 0 ? 42 : 12), Projectile.scale, flip);
            }
            return false;
        }
    }
}
