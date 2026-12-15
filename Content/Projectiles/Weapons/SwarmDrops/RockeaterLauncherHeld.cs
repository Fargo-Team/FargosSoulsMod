
using FargowiltasSouls.Common.Utilities;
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
        public override string Texture => FargoTexture.Content.Items.Weapons.SwarmDrops.EaterLauncher.KEY;
        public override void SetDefaults()
        {
            Projectile.width = 102;
            Projectile.height = 56;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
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

            if (!player.Alive() || !player.channel)
                Projectile.Kill();

            Vector2 center = player.RotatedRelativePoint(player.MountedCenter, true);

            Projectile.direction = player.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).X.NonZeroSign();
            Projectile.velocity = center.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width));

            for (int i = 0; i < 5; i++)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                Vector2 position = Projectile.Center + new Vector2(12, Projectile.direction > 0 ? 22 : -22).RotatedBy(Projectile.rotation);
                Projectile.velocity = position.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width));
            }

            if (player.channel && !player.WillSwapItemNextUse() && !player.noItems && !player.CCed)
            {
                Projectile.timeLeft = 60;
                player.SetDummyItemTime(player.itemAnimationMax);
                player.heldProj = Projectile.whoAmI;

                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;

                player.ChangeDir(Projectile.direction);
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);

                if (recoilTime >= 0)
                {
                    recoilTime -= 0.18f;
                }

                Projectile.Center += new Vector2(MathHelper.Lerp(0, 4, recoilTime), 0).RotatedBy(Projectile.rotation);
                Projectile.rotation += (recoilTime * -0.04f * Projectile.direction);

                Vector2 dir = Vector2.Normalize(Projectile.velocity);
                Vector2 velocity = dir * 24f;
                Vector2 position = Projectile.Center + new Vector2(12, Projectile.direction > 0 ? 14 : -14).RotatedBy(Projectile.rotation) + dir * Projectile.width * 0.62f;

                ShootTimer++;
                if (canShoot)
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
                        int damage = i != 1 ? Math.Max(Projectile.damage / 2, 1) : Projectile.damage;
                        if (Main.myPlayer == Projectile.owner)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, position.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)) * player.HeldItem.shootSpeed, ModContent.ProjectileType<EaterRocket>(), damage, 6f, ai2: i - 1);
                        }
                    }
                }

                if (ShootTimer >= player.itemAnimationMax)
                {
                    canShoot = true;
                    ShootTimer = 0;
                    player.ApplyItemAnimation(player.HeldItem);
                }
            }
            else
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            Main.player[Projectile.owner].SetDummyItemTime(Main.player[Projectile.owner].itemAnimationMax);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glowTexture = FargoTexture.Content.Items.Weapons.SwarmDrops.EaterLauncher_glow.Asset.Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * player.gfxOffY;
            float rot = Projectile.rotation + MathHelper.Pi;
            SpriteEffects flip = Main.player[Projectile.owner].direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            if (player.channel)
            {
                Main.EntitySpriteDraw(texture, drawPos, null, lightColor, rot, new Vector2(42, player.direction > 0 ? 42 : 12), Projectile.scale, flip);
                Main.EntitySpriteDraw(glowTexture, drawPos, null, Color.White, rot, new Vector2(42, player.direction > 0 ? 42 : 12), Projectile.scale, flip);
            }
            return false;
        }
    }
}
