using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class MissDrakovisFishingPole : PatreonModItem
    {
        private int mode = 1;

        int modeSwitchCD;

        public override void SetDefaults()
        {
            Item.damage = 360;
            Item.width = 24;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 15);
            Item.rare = ItemRarityID.Red;
            Item.autoReuse = true;

            SetUpItem();
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-8, -8);
        }

        public override bool AltFunctionUse(Player player)
        {
            return modeSwitchCD <= 0;
        }

        public override void HoldItem(Player player)
        {
            if (modeSwitchCD > 0)
                modeSwitchCD--;
        }

        public override bool NeedsAmmo(Player player)
        {
            // Fixes a bug where having no ammo in the ranged mode prevents
            // switching.
            return player.altFunctionUse != 2;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            //right click
            if (player.altFunctionUse == 2)
            {
                if (++mode > 4)
                    mode = 1;

                SetUpItem();

                modeSwitchCD = Item.useTime;
                return false;
            }

            switch (mode)
            {
                //melee
                case 1:
                    Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.75), knockback, player.whoAmI, 0f, 1f);
                    break;

                //range
                case 2:
                    {
                        Vector2 speed = velocity;

                        int numBullets = Main.rand.NextBool() ? 5 : 4;
                        for (int num130 = 0; num130 < numBullets; num130++) //shotgun blast
                        {
                            Vector2 bulletSpeed = speed * Main.rand.NextFloat(0.95f, 1.05f);
                            bulletSpeed.X += Main.rand.NextFloat(-1f, 1f);
                            bulletSpeed.Y += Main.rand.NextFloat(-1f, 1f);
                            Projectile.NewProjectile(source, position, bulletSpeed, type, damage, knockback, player.whoAmI);

                            for (int i = 0; i < 3; i++)
                            {
                                Dust d = Dust.NewDustPerfect(position, DustID.ShimmerTorch, (bulletSpeed + player.velocity).RotatedByRandom(MathHelper.Pi / 10) * Main.rand.NextFloat(0.5f, 1), Scale: Main.rand.NextFloat(1.5f, 3f));
                                d.noGravity = true;
                                d.fadeIn = 1f;
                            }
                        }

                        for (int i = 0; i < Main.maxNPCs; i++) //shoot an extra bullet at every nearby enemy
                        {
                            if (Main.npc[i].active && Main.npc[i].CanBeChasedBy() && player.Distance(Main.npc[i].Center) < 1000f)
                            {
                                Vector2 bulletSpeed = 2f * speed.Length() * player.SafeDirectionTo(Main.npc[i].Center);
                                Projectile.NewProjectile(source, position, bulletSpeed, type, damage / 2, knockback, player.whoAmI);

                                for (int j = 0; j < 3; j++)
                                {
                                    Dust d = Dust.NewDustPerfect(position, DustID.ShimmerTorch, (bulletSpeed / 2 + player.velocity).RotatedByRandom(MathHelper.Pi / 10) * Main.rand.NextFloat(0.5f, 1), Scale: Main.rand.NextFloat(1.5f, 3f));
                                    d.noGravity = true;
                                    d.fadeIn = 1f;
                                }
                            }
                        }
                    }
                    break;

                //magic
                case 3:
                    {
                        Vector2 speed = velocity;
                        for (int i = -2; i <= 2; i++)
                        {
                            float modifier = 1f - 0.75f / 2f * Math.Abs(i);
                            Projectile.NewProjectile(source, position, modifier * speed.RotatedBy(MathHelper.ToRadians(9) * i),
                                type, damage / 2, knockback, player.whoAmI);
                        }
                    }
                    break;

                //summon
                case 4:
                    FargoSoulsUtil.NewSummonProjectile(source, position, velocity, type, (int)(Item.damage / 2 / 3), knockback, player.whoAmI);
                    break;

                //throwing
                default:
                    for (int i = 0; i < 10; i++)
                    {
                        Projectile.NewProjectile(source, position, 4f * new Vector2(velocity.X + Main.rand.Next(-2, 2), velocity.Y + Main.rand.Next(-2, 2)), type, damage, knockback, player.whoAmI);
                    }
                    break;
            }

            return false;
        }

        private void SetUpItem()
        {
            ResetDamageType();

            switch (mode)
            {
                //melee
                case 1:
                    Item.DamageType = DamageClass.Melee;
                    Item.shoot = ModContent.ProjectileType<PufferRang>();

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.useTime = 12;
                    Item.useAnimation = 12;
                    Item.UseSound = SoundID.Item1;
                    Item.knockBack = 6;
                    Item.noMelee = true;
                    Item.shootSpeed = 15f;
                    break;

                //range
                case 2:
                    Item.DamageType = DamageClass.Ranged;
                    Item.shoot = ProjectileID.Bullet;

                    Item.knockBack = 6.5f;
                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.useAnimation = 65;
                    Item.useTime = 65;
                    Item.useAmmo = AmmoID.Bullet;
                    Item.UseSound = SoundID.Item36;
                    Item.shootSpeed = 12f;
                    Item.noMelee = true;
                    break;

                //magic
                case 3:
                    Item.DamageType = DamageClass.Magic;
                    Item.mana = 45;
                    Item.shoot = ModContent.ProjectileType<Bubble>();

                    Item.knockBack = 3f;
                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.useAnimation = 25;
                    Item.useTime = 25;
                    Item.UseSound = SoundID.Item85;
                    Item.shootSpeed = 30f;
                    Item.noMelee = true;
                    break;

                //minion
                case 4:
                    Item.DamageType = DamageClass.Summon;
                    Item.mana = 10;
                    Item.shoot = ModContent.ProjectileType<FishMinion>();

                    Item.useTime = 36;
                    Item.useAnimation = 36;
                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.noMelee = true;
                    Item.knockBack = 3;
                    Item.UseSound = SoundID.Item44;
                    Item.shootSpeed = 10f;
                    Item.buffType = ModContent.BuffType<FishMinionBuff>();
                    Item.buffTime = 3600;
                    Item.autoReuse = true;
                    break;

                //throwing
                case 5:
                    Item.DamageType = DamageClass.Throwing;
                    Item.shoot = ModContent.ProjectileType<SpikyLure>();

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.shootSpeed = 5f;
                    Item.knockBack = 1f;
                    Item.UseSound = SoundID.Item1;
                    Item.useAnimation = 15;
                    Item.useTime = 15;
                    Item.noMelee = true;
                    break;
            }
        }

        private void ResetDamageType()
        {
            Item.DamageType = DamageClass.Generic;
            Item.mana = 0;
            Item.useAmmo = AmmoID.None;
        }

        public override void AddRecipes()
        {
            if (SoulConfig.Instance.PatreonFishingRod)
            {
                CreateRecipe()
                .AddIngredient(ItemID.GoldenFishingRod)
                .AddIngredient(ItemID.ObsidianSwordfish)
                .AddIngredient(ItemID.Toxikarp)
                .AddIngredient(ItemID.CrystalSerpent)
                .AddIngredient(ItemID.ZephyrFish)
                .AddIngredient(ItemID.Bone, 200)
                .AddIngredient(ItemID.SoulofNight, 30)
                .AddIngredient(ItemID.LunarBar, 5)

                .AddTile<LuminiteOmniforgeTile>()


                .Register();
            }
        }
    }
}
