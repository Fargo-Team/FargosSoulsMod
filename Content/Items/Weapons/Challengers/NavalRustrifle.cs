using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class NavalRustrifle : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);
        public static readonly SoundStyle PowerShotSound = new("FargowiltasSouls/Assets/Sounds/Weapons/Rustrifle_Powershot");

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 116;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 82;
            Item.height = 24;
            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 15;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item40;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder; //guns just have this, don't ask
            Item.shootSpeed = 30f;

            Item.useAmmo = AmmoID.Bullet;
            Item.noMelee = true;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-20, 0);
        }

        bool EmpoweredShot = false;
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (!modPlayer.RustRifleReloading)
            {
                player.itemRotation = (-Vector2.UnitY * player.direction).RotatedBy(player.direction * MathHelper.Pi / 4f).ToRotation();

                player.itemLocation = (Vector2)player.HandPosition - Vector2.UnitY * 10 -
                    player.itemRotation.ToRotationVector2() * player.direction * (float)Math.Sin(MathHelper.Pi * player.itemAnimation / (float)player.itemAnimationMax) * Item.Size.Length() / 2f;

                if (HoldoutOffset().HasValue) //dont apply holdout offset to reload position
                    player.itemLocation -= HoldoutOffset().Value.RotatedBy(player.itemRotation) * player.direction;
            }
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (EmpoweredShot)
            {
                damage = (int)(damage * 2 * (1 + (player.ActualClassCrit(DamageClass.Ranged) + Item.crit) / 100));
            }
        }

        public override void ModifyWeaponCrit(Player player, ref float crit)
        {
            crit = EmpoweredShot ? 100 : 0;
        }

        public override void ModifyWeaponKnockback(Player player, ref StatModifier knockback)
        {
            if (EmpoweredShot)
                knockback *= 3f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback);
            if (p != null && EmpoweredShot)
            {
                p.GetGlobalProjectile<RustrifleGlobalProjectile>().EmpoweredRustrifleShot = true;
                if (p.extraUpdates < 1)
                    p.extraUpdates = 1;
                else p.extraUpdates += 1;

                if (p.maxPenetrate < 3 && p.maxPenetrate > 0 && !ProjectileID.Sets.CultistIsResistantTo[p.type])
                {
                    p.maxPenetrate = p.penetrate = 3;
                    p.usesLocalNPCImmunity = true;
                    p.localNPCHitCooldown = -1;
                }
            }
            return false;
        }

        public override bool CanUseItem(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.RustRifleReloading)
            {
                float reloadProgress = ReloadProgress(modPlayer.RustRifleTimer);
                if (Math.Abs(reloadProgress - modPlayer.RustRifleReloadZonePos) < 0.15f)
                {
                    EmpoweredShot = true;
                    SoundEngine.PlaySound(SoundID.Item149 with { Pitch = 0.5f }, player.Center);
                    Item.UseSound = PowerShotSound;
                }
                else
                {
                    EmpoweredShot = false;
                    SoundEngine.PlaySound(SoundID.Unlock with { Pitch = 0f }, player.Center);
                    Item.UseSound = SoundID.Item40;
                }
                modPlayer.RustRifleReloading = false;
                modPlayer.RustRifleTimer = 0;

                modPlayer.RustRifleReloadZonePos = 0;
                player.reuseDelay = 20;
                player.FargoSouls().RustRifleTimer = 0;
                return false;
            }
            return base.CanUseItem(player);
        }
        public override bool? UseItem(Player player)
        {
            player.FargoSouls().RustRifleReloading = true;
            player.FargoSouls().RustRifleReloadZonePos = 0.725f;
            player.FargoSouls().RustRifleTimer = 0;
            return base.UseItem(player);
        }

        public static float ReloadProgress(float timer)
        {
            return (1 + (float)Math.Sin(MathHelper.Pi * (timer - 30) / 60f)) / 2f;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<BanishedBaronBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class RustrifleGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool EmpoweredRustrifleShot;
        public int VisualsTimer;
        public override void AI(Projectile projectile)
        {
            if (!EmpoweredRustrifleShot)
                return;

            //velocity increase, cant just multiply shoot speed since most bullet ais cap speed
            projectile.position += projectile.velocity / 2;

            if (VisualsTimer == 0)
            {
                /*for (int i = -2; i <= 2; i++)
                {
                    Particle p = new SmallSparkle(projectile.Center + projectile.velocity * 4 + Main.player[projectile.owner].velocity, projectile.velocity.RotatedBy(0.5f * i) / 4, Color.Lerp(Color.Goldenrod, Color.LightYellow, Main.rand.NextFloat()), 1, 20);
                    p.RotationSpeed = Main.rand.NextFloat(-0.2f, 0.2f);
                    p.Spawn();
                }*/
            }

            if (VisualsTimer++ >= 3)
            {
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustPerfect(projectile.Center - projectile.velocity / 5f * i, DustID.GoldFlame, Vector2.Zero, projectile.alpha, Scale: projectile.scale);
                    d.noGravity = true;
                }
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!EmpoweredRustrifleShot)
                return;

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
            {
                PositionInWorld = projectile.Center,
                MovementVector = Vector2.Zero
            });
        }
    }
}