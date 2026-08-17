//using FargowiltasSouls.Content.Items.Accessories.Forces;
//using FargowiltasSouls.Content.Projectiles;
using Daybreak.Common.Features.Models;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
//using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class ApprenticeEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(93, 134, 166);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.LightPurple;
            Item.value = 150000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().ApprenticeEnchantActive = true;
            player.AddEffect<ApprenticeSupport>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ApprenticeHat)
                .AddIngredient(ItemID.ApprenticeRobe)
                .AddIngredient(ItemID.ApprenticeTrousers)
                //magic missile
                //ice rod
                //golden shower
                .AddIngredient(ItemID.BookStaff)
                .AddIngredient(ItemID.GoldenShower)
                .AddIngredient(ItemID.ClingerStaff)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }


        /*public static MethodInfo ApprenticeShootMethod
        {
            get;
            set;
        }
        public override void Load()
        {
            ApprenticeShootMethod = typeof(Player).GetMethod("ItemCheck_Shoot", FargoSoulsUtil.UniversalBindingFlags);
        }
        public static void ApprenticeShoot(Player player, int playerWhoAmI, Item item, int weaponDamage)
        {
            object[] args = new object[] { playerWhoAmI, item, weaponDamage };
            ApprenticeShootMethod.Invoke(player, args);
        }*/

    }
    public class ApprenticeSupport : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<ApprenticeEnchant>();
        public override bool ExtraAttackEffect => true;
        public static List<int> Blacklist = [];
        public static MethodInfo shootMethod;
        public override void Load()
        {
            shootMethod = typeof(Player).GetMethod("ItemCheck_Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
            base.Load();
        }
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool forceEffect = modPlayer.ForceEffect<ApprenticeEnchant>();

            
            //Main.NewText(player.GetCooldown<ApprenticeSupport>());
            //Main.NewText(modPlayer.ApprenticeItemUse);
            //if (FargoSoulsPlayer.ApprenticeSupportItem != null) Main.NewText(FargoSoulsPlayer.ApprenticeSupportItem);
            
            

            bool usedItem = false;
            int length = 3; //seconds

            //update item cd
            if (modPlayer.ApprenticeItemUse > 0) modPlayer.ApprenticeItemUse--;
            if (player.HeldItem != FargoSoulsPlayer.ApprenticeSupportItem || !player.controlUseItem)
                player.IncrementCooldownTowards<ApprenticeSupport>(-1, 0);
            else
            {
                player.SetCooldown<ApprenticeSupport>(length * 60);
            }

            if (player.controlUseItem && /* item != player.HeldItem && */ player.GetCooldown<ApprenticeSupport>() == 0)
            {
                FargoSoulsPlayer.ApprenticeSupportItem = player.HeldItem;
                Item item = FargoSoulsPlayer.ApprenticeSupportItem;
                //non weapons and weapons with no ammo begone
                if (item.damage <= 0 || !player.HasAmmo(item) || (item.mana > 0 && player.statMana < item.mana)
                    || item.createTile != -1 || item.createWall != -1 || item.ammo != AmmoID.None || item.hammer != 0 || item.pick != 0 || item.axe != 0) { FargoSoulsPlayer.ApprenticeSupportItem = null; return; }
            }
            else if (player.GetCooldown<ApprenticeSupport>() > 0 && player.controlUseItem && FargoSoulsPlayer.ApprenticeSupportItem != null && player.HeldItem != FargoSoulsPlayer.ApprenticeSupportItem && player.HeldItem != null) 
            {

                if (player.HasEffect<ShadowForceTendrilEffect>()) //increase shadow tendril every frame
                {
                    player.FargoSouls().AncientShadowCounter += 3f / 60;
                }

                if (modPlayer.ApprenticeItemUse == 0) 
                { //item use cooldown
                    Item item2 = FargoSoulsPlayer.ApprenticeSupportItem;

                    if (item2 != null && item2.damage > 0 && item2.shoot > ProjectileID.None && item2.ammo <= 0 && !item2.channel)
                    {
                        if (!player.HasAmmo(item2) || ContentSamples.ProjectilesByType[item2.shoot].minion || Blacklist.Contains(item2.type))
                            return;

                        if (!PlayerLoader.CanUseItem(player, item2) || !ItemLoader.CanUseItem(item2, player))
                            return;

                        if (player.GetManaCost(item2) is int mana && mana > 0 && !player.CheckMana(item2, mana / 2, false, true))
                            return;

                        int divisor = forceEffect ? 3 : 5; 

                        int damage = player.GetWeaponDamage(item2) / divisor;

                        int itemtime = player.itemTime;
                        int itemtimemax = player.itemTimeMax;
                        shootMethod.Invoke(player, [player.whoAmI, item2, damage]); // all the OnSpawn stuff already runs here
                        SoundEngine.PlaySound(item2.UseSound, player.Center);
                        usedItem = true;

                        modPlayer.ApprenticeItemUse = item2.useAnimation;

                        player.itemTime = itemtime;
                        player.itemTimeMax = itemtimemax;

                        if (player.GetManaCost(item2) is int mana2 && mana2 > 0)
                        {
                            if (player.CheckMana(item2, mana2 / 2, true, false))
                            {
                                player.manaRegenDelay = 300;
                            }
                        }
                        if (item2.consumable)
                        {
                            item2.stack--;
                        }
                    }

                }
            }
        }

    }
}
