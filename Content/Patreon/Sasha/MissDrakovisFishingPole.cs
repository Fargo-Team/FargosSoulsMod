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

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
            ItemID.Sets.CanFishInLava[Type] = true; //why not
        }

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

        public override bool? CanAutoReuseItem(Player player) => player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed ? false : base.CanAutoReuseItem(player);

        public override bool NeedsAmmo(Player player)
        {
            // Fixes a bug where having no ammo in the ranged mode prevents
            // switching.
            return player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed && ItemMode == 1;
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed || ItemMode != 2)
            {
                reduce = 0;
                mult = 0;
            }
        }

        public override void HoldStyle(Player player, Rectangle heldItemFrame)
        {
            if (ItemMode == -1) //fixing vanilla fishing rod position jank
            {
                player.itemLocation += new Vector2(-6 * player.direction, 0);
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
                        damage *= 0.65f;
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

        public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) * (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed ? 2 : 1);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            //right click
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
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
                        //int numBullets = Main.rand.NextBool() ? 5 : 4;
                        for (int i = -4; i <= 4; i++) //bubble shotgun
                        {
                            Vector2 bubbleVel = velocity / 2.5f;
                            Vector2 vel = bubbleVel.RotatedByRandom(MathHelper.Pi / 5) * Main.rand.NextFloat(0.5f, 1);
                            Projectile.NewProjectile(source, position, vel, ModContent.ProjectileType<Bubble>(), damage, knockback, player.whoAmI, ai2: type);

                            for (int j = 0; j < 3; j++)
                            {
                                Vector2 dvel = bubbleVel.RotatedByRandom(MathHelper.Pi / 5) * Main.rand.NextFloat(0.5f, 1);
                                Dust d = Dust.NewDustPerfect(position, DustID.BubbleBurst_Pink, dvel * 2, Alpha: 100, Scale: 1.4f);
                                d.noGravity = true;
                            }
                        }
                    }
                    break;

                //magic
                case 2:
                    {
                        for (int i = -2; i <= 2; i++)
                        {
                            float modifier = 1f - 0.75f / 2f * Math.Abs(i);
                            Projectile.NewProjectile(source, position, modifier * velocity.RotatedBy(MathHelper.ToRadians(9) * i),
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

                //fishing pole
                case -1:
                    return base.Shoot(player, source, position, velocity, type, damage, knockback);
            }

            return false;
        }

        public override bool? UseItem(Player player)
        {
            //fix bug where turning off fishing mode while a bobber is out breaks held anim
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed && ItemMode == -1 && player.ownedProjectileCounts[Item.shoot] > 0)
            {
                return false;
            }
            return base.UseItem(player);
        }

        public override bool AltFunctionUse(Player player)
        {
            ref int mode = ref ItemMode;

            if (mode == -1)
                mode = 0;
            else
            {
                mode++;
                mode %= 4;
                if (player.controlUp && mode != -1)
                    mode = -1;
            }

            SetUpItem(mode);
            return true;
        }

        private void SetUpItem(int mode)
        {
            switch (mode)
            {
                //melee
                case 0:
                    Item.damage = 400;
                    Item.DamageType = DamageClass.Melee;
                    Item.shoot = ModContent.ProjectileType<PufferRang>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 0;
                    Item.fishingPole = 0;
                    Item.buffType = 0;
                    Item.autoReuse = true;

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.holdStyle = ItemHoldStyleID.None;
                    Item.useTime = Item.useAnimation = 15;
                    Item.UseSound = SoundID.Item1;
                    Item.knockBack = 6.9f;
                    Item.shootSpeed = 16f;
                    break;

                //range
                case 1:
                    Item.damage = 400;
                    Item.DamageType = DamageClass.Ranged;
                    Item.shoot = ModContent.ProjectileType<Bubble>();
                    Item.useAmmo = AmmoID.Bullet;
                    Item.mana = 0;
                    Item.fishingPole = 0;
                    Item.buffType = 0;
                    Item.autoReuse = true;

                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.useTime = Item.useAnimation = 60;
                    Item.UseSound = SoundID.Item85;
                    Item.knockBack = 7.45f;
                    Item.shootSpeed = 30f;
                    break;

                //magic
                case 2:
                    Item.damage = 400;
                    Item.DamageType = DamageClass.Magic;
                    Item.shoot = ModContent.ProjectileType<Bubble>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 45;
                    Item.fishingPole = 0;
                    Item.buffType = 0;
                    Item.autoReuse = true;

                    Item.useStyle = ItemUseStyleID.Shoot;
                    Item.useTime = Item.useAnimation = 25;
                    Item.UseSound = SoundID.Item95;
                    Item.knockBack = 3.45f;
                    Item.shootSpeed = 30f;
                    break;

                //minion
                case 3:
                    Item.damage = 360;
                    Item.DamageType = DamageClass.Summon;
                    Item.shoot = ModContent.ProjectileType<FishMinion>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 0;
                    Item.fishingPole = 0;
                    Item.buffType = ModContent.BuffType<FishMinionBuff>();
                    Item.autoReuse = true;

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.useTime = Item.useAnimation = 15;
                    Item.UseSound = SoundID.Item44;
                    Item.knockBack = 3.45f;
                    Item.shootSpeed = 10f;
                    break;

                //fishing pole
                case -1:
                    Item.damage = 0;
                    Item.DamageType = DamageClass.Default;
                    Item.shoot = ModContent.ProjectileType<SpikyLure>();
                    Item.useAmmo = AmmoID.None;
                    Item.mana = 0;
                    Item.buffType = 0;
                    Item.fishingPole = 100;
                    Item.autoReuse = false;

                    Item.useStyle = ItemUseStyleID.Swing;
                    Item.useTime = Item.useAnimation = 8;
                    Item.UseSound = SoundID.Item1;
                    Item.knockBack = 0f;
                    Item.shootSpeed = 18f;
                    break;
            }
        }

        public override void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
        {
            lineOriginOffset = new Vector2(43, -30);
            lineColor = new(182, 83, 181);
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
                .AddIngredient(ItemID.ZephyrFish) //change to barnacle staff in 1.4.5
                .AddIngredient(ItemID.Bone, 200)
                .AddIngredient(ItemID.SoulofNight, 30)
                .AddIngredient(ItemID.LunarBar, 5)

                .AddTile<LuminiteOmniforgeTile>()


                .Register();
            }
        }
    }
}
