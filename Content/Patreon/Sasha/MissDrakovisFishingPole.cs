using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class MissDrakovisFishingPole : PatreonModItem
    {
        // Which class mode this item is currently in
        internal int ItemMode = 0;
        // The string to save this item's current mode between sessions. DO NOT MODIFY THIS IF YOU DON'T KNOW WHAT YOU'RE DOING!
        private readonly string modeString = "FargowiltasSouls_MDFP_ItemMode";
        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.width = 24;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 15);
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.autoReuse = true;
            Item.noMelee = true;

            SetUpItem(ItemMode);
        }
        public override bool? PrefixChance(int pre, UnifiedRandom rand) => false;

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-8, -8);
        }

        public override bool? CanAutoReuseItem(Player player)
        {
            bool? val = base.CanAutoReuseItem(player);
            if (player.altFunctionUse == 2)
            {
                val = false;
            }
            return val;
        }

        public override bool NeedsAmmo(Player player)
        {
            // Fixes a bug where having no ammo in the ranged mode prevents
            // switching.
            return player.altFunctionUse != 2 && ItemMode == 1;
        }
        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return ItemMode == 1 && Main.rand.NextBool();
        }
        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2 || ItemMode != 2)
            {
                reduce = 0;
                mult = 0;
            }
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            switch (ItemMode)
            {
                case 0: // melee
                    {
                        damage *= 0.7f;
                    }
                    break;

                case 1: // ranged
                    {
                        damage *= 1.3f; // buff ranged mode for now until rework is done
                    }
                    break;

                case 2: // magic
                    {
                        damage *= 0.45f;
                    }
                    break;

                case 3: // summoner
                    {
                        damage *= 0.3f;
                    }
                    break;
            }
            // use this to replace the silly mults on NewProjectile damage parameters when rebalancing
        }

        public override float UseSpeedMultiplier(Player player)
        {
            var val = base.UseSpeedMultiplier(player);
            if (player.altFunctionUse == 2)
            {
                val *= 2; // Make sure it swaps fast
            }
            return val;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            //right click
            if (player.altFunctionUse == 2)
            {
                return false;
            }

            switch (ItemMode)
            {
                //melee
                case 0:
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, 1f);
                    break;

                //range
                case 1:
                    {
                        Vector2 speed = velocity;

                        //int numBullets = Main.rand.NextBool() ? 5 : 4;
                        for (int num130 = -2; num130 <= 2; num130++) //shotgun blast
                        {
                            float modifier = 1f - 0.75f / 2f * Math.Abs(num130);
                            Projectile.NewProjectile(source, position, modifier * speed.RotatedBy(MathHelper.ToRadians(9) * num130), ModContent.ProjectileType<Bubble>(), damage, knockback, player.whoAmI, ai2: type);


                            Vector2 bulletSpeed = speed * Main.rand.NextFloat(0.95f, 1.05f);
                            bulletSpeed.X += Main.rand.NextFloat(-1f, 1f);
                            bulletSpeed.Y += Main.rand.NextFloat(-1f, 1f);
                            for (int i = 0; i < 3; i++)
                            {
                                Dust d = Dust.NewDustPerfect(position, DustID.ShimmerTorch, (bulletSpeed + player.velocity).RotatedByRandom(MathHelper.Pi / 10) * Main.rand.NextFloat(0.5f, 1), Scale: Main.rand.NextFloat(1.5f, 3f));
                                d.noGravity = true;
                                d.fadeIn = 1f;
                            }
                        }

                        /*foreach (NPC npc in Main.ActiveNPCs) //shoot an extra bullet at every nearby enemy
                        {
                            if (npc.active && npc.CanBeChasedBy() && player.Distance(npc.Center) < 1000f)
                            {
                                Vector2 bulletSpeed = 2f * speed.Length() * player.SafeDirectionTo(npc.Center);
                                Projectile.NewProjectile(source, position, bulletSpeed, type, damage / 2, knockback, player.whoAmI);

                                for (int j = 0; j < 3; j++)
                                {
                                    Dust d = Dust.NewDustPerfect(position, DustID.ShimmerTorch, (bulletSpeed / 2 + player.velocity).RotatedByRandom(MathHelper.Pi / 10) * Main.rand.NextFloat(0.5f, 1), Scale: Main.rand.NextFloat(1.5f, 3f));
                                    d.noGravity = true;
                                    d.fadeIn = 1f;
                                }
                            }
                        }*/
                    }
                    break;

                //magic
                case 2:
                    {
                        Vector2 speed = velocity;
                        for (int i = -2; i <= 2; i++)
                        {
                            float modifier = 1f - 0.75f / 2f * Math.Abs(i);
                            Projectile.NewProjectile(source, position, modifier * speed.RotatedBy(MathHelper.ToRadians(9) * i),
                                type, damage, knockback, player.whoAmI);
                        }
                    }
                    break;

                //summon
                case 3:
                    {
                        player.AddBuff(Item.buffType, 2);
                        StatModifier statModifier = new(1f, 1f);
                        CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
                        FargoSoulsUtil.NewSummonProjectile(source, position, velocity, type, (int)statModifier.ApplyTo(Item.damage), knockback, player.whoAmI);
                    }
                    break;

                    //throwing
                    /*default:
                        for (int i = 0; i < 10; i++)
                        {
                            Projectile.NewProjectile(source, position, 4f * new Vector2(velocity.X + Main.rand.Next(-2, 2), velocity.Y + Main.rand.Next(-2, 2)), type, damage, knockback, player.whoAmI);
                        }
                        break;*/
            }

            return false;
        }

        public override bool AltFunctionUse(Player player)
        {
            ref int mode = ref ItemMode;
            mode++;
            mode %= 4;
            SetUpItem(mode);
            return true;
        }

        private void SetUpItem(int mode)
        {
            switch (mode)
            {
                //melee
                case 0:
                    Item.DamageType = DamageClass.Melee;
                    Item.shoot = ModContent.ProjectileType<PufferRang>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 0;
                    Item.buffType = 0;

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.useTime = Item.useAnimation = 15;
                    Item.UseSound = SoundID.Item1;
                    Item.knockBack = 6.9f;
                    Item.shootSpeed = 16f;
                    break;

                //range
                case 1:
                    Item.DamageType = DamageClass.Ranged;
                    Item.shoot = ModContent.ProjectileType<Bubble>();
                    Item.useAmmo = AmmoID.Bullet;
                    Item.mana = 0;
                    Item.buffType = 0;

                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.useTime = Item.useAnimation = 60;
                    Item.UseSound = SoundID.Item36;
                    Item.knockBack = 7.45f;
                    Item.shootSpeed = 12f;
                    break;

                //magic
                case 2:
                    Item.DamageType = DamageClass.Magic;
                    Item.shoot = ModContent.ProjectileType<Bubble>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 45;
                    Item.buffType = 0;

                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.useTime = Item.useAnimation = 25;
                    Item.UseSound = SoundID.Item85;
                    Item.knockBack = 3.45f;
                    Item.shootSpeed = 30f;
                    break;

                //minion
                case 3:
                    Item.DamageType = DamageClass.Summon;
                    Item.shoot = ModContent.ProjectileType<FishMinion>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 0;
                    Item.buffType = ModContent.BuffType<FishMinionBuff>();

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.useTime = Item.useAnimation = 15;
                    Item.UseSound = SoundID.Item44;
                    Item.knockBack = 3.45f;
                    Item.shootSpeed = 10f;
                    break;

                    //throwing
                    /*case 4:
                        Item.DamageType = DamageClass.Throwing;
                        Item.shoot = ModContent.ProjectileType<SpikyLure>();

                        Item.useStyle = ItemUseStyleID.Swing;
                        Item.shootSpeed = 5f;
                        Item.knockBack = 1f;
                        Item.UseSound = SoundID.Item1;
                        Item.useAnimation = 15;
                        Item.useTime = 15;
                        break;*/
            }
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write((byte)ItemMode);
        }

        public override void NetReceive(BinaryReader reader)
        {
            ItemMode = reader.ReadByte();
        }

        public override void SaveData(TagCompound tag)
        {
            tag.Add(modeString, ItemMode);
        }
        public override void LoadData(TagCompound tag)
        {
            ItemMode = tag.Get<int>(modeString);
            SetUpItem(ItemMode);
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
