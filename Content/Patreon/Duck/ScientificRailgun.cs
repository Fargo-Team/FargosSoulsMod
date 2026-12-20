using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Duck
{
    public class ScientificRailgun : PatreonModItem
    {
        public Item? Ammo = null;
        public override void SetDefaults()
        {
            Item.damage = 880;
            Item.crit = 26;
            Item.DamageType = DamageClass.Ranged;
            Item.noMelee = true;
            Item.width = 64;
            Item.height = 26;
            Item.useTime = 120;
            Item.useAnimation = 120;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 20;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ModContent.RarityType<CosmosRarity>();
            //Item.UseSound = SoundID.Item33;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RailgunBlast>();
            Item.shootSpeed = 50f;
            Item.useAmmo = AmmoID.Coin;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity = velocity.SafeNormalize(Vector2.Zero);
            type = Item.shoot;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-18, 0);
        }

        public override void AddRecipes()
        {
            if (SoulConfig.Instance.PatreonRailgun)
            {
                CreateRecipe()
                    .AddIngredient(ItemID.CoinGun)
                    .AddIngredient(ItemID.ChargedBlasterCannon)
                    .AddIngredient(ItemID.LastPrism)
                    .AddIngredient(ItemID.LunarBar, 10)
                    .AddIngredient(ItemID.MartianConduitPlating, 100)
                    .AddTile<LuminiteOmniforgeTile>()
                    .Register();
            }
        }

        public override void Load()
        {
            On_Player.ChooseAmmo += RailgunChooseAmmoFromPortableSlots;
        }

        public Item RailgunChooseAmmoFromPortableSlots(On_Player.orig_ChooseAmmo orig, Player self, Item weapon)
        {
            Item ammoToUse = orig(self, weapon);
            int damage = ammoToUse == null ? 0 : ammoToUse.damage; //tries to find the highest damage because foreach reads from right to left??
            bool hasChosen = false;

            if (weapon.type != Type || ammoToUse != null)
            {
                return orig(self, weapon);
            }
            else
            {
                ScientificRailgun railgun = (weapon.ModItem as ScientificRailgun)!;
                railgun.Ammo = null;
                foreach (Item ammo in self.bank.item)
                {
                    if (ammo.stack > 0 && ItemLoader.CanChooseAmmo(weapon, ammo, self) && ammo.damage > damage)
                    {
                        railgun.Ammo = ammo;
                        damage = ammo.damage;
                        hasChosen = true;
                    }
                }

                if (!hasChosen) // only moves on to safe if theres zero ammo picked instead of trying to find higher damage
                {
                    foreach (Item ammo in self.bank2.item)
                    {
                        if (ammo.stack > 0 && ItemLoader.CanChooseAmmo(weapon, ammo, self) && ammo.damage > damage)
                        {
                            railgun.Ammo = ammo;
                            damage = ammo.damage;
                            hasChosen = true;
                        }
                    }
                }

                if (!hasChosen) // move on to defenders forge
                {
                    foreach (Item ammo in self.bank3.item)
                    {
                        if (ammo.stack > 0 && ItemLoader.CanChooseAmmo(weapon, ammo, self) && ammo.damage > damage)
                        {
                            railgun.Ammo = ammo;
                            damage = ammo.damage;
                            hasChosen = true;
                        }
                    }
                }

                if (!hasChosen) // move on to void bag
                {
                    foreach (Item ammo in self.bank4.item)
                    {
                        if (ammo.stack > 0 && ItemLoader.CanChooseAmmo(weapon, ammo, self) && ammo.damage > damage)
                        {
                            railgun.Ammo = ammo;
                            damage = ammo.damage;
                            hasChosen = true;
                        }
                    }
                }

                return railgun.Ammo!;
            }
        }
    }
}
