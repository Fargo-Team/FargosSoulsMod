//using FargowiltasSouls.Content.Items.Accessories.Forces;
//using FargowiltasSouls.Content.Projectiles;
using Daybreak.Common.Features.Models;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using JetBrains.Annotations;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
//using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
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

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return ApprenticeSupport.BaseDamage(Main.LocalPlayer);
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);


            FargoSoulsPlayer localSoulsPlayer = Main.LocalPlayer.FargoSouls();
            if (localSoulsPlayer.ApprenticeForceList != null)
            {
                foreach (int force in localSoulsPlayer.ApprenticeForceList)
                {
                    ModItem forceItem = ContentSamples.ItemsByType[force].ModItem;
                    tooltips.Add(new TooltipLine(forceItem.Mod, "apprenticeforce", $"[i:{forceItem.Item.type}]: {Language.GetTextValue($"Mods.FargowiltasSouls.Items.{forceItem.Name}.ApprenticeEffect")}"));
                }
            }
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
            //shootMethod = typeof(Player).GetMethod("ItemCheck_Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
            base.Load();
        }
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, player.ForceEffect<ApprenticeSupport>() ? 150 : 100);

        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool forceEffect = modPlayer.ForceEffect<ApprenticeEnchant>();

            if (modPlayer.TerrariaSoul)
                return;
            bool darkArtist = EffectItem(player).type == ModContent.ItemType<DarkArtistEnchant>();

            player.IncrementCooldownTowards<ApprenticeSupport>(-1, 0);
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("ApprenticeFireballCD", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "ApprenticeEnchant").Value, new(93, 134, 166),
                    () => (Main.LocalPlayer.GetCooldown<ApprenticeSupport>() - 20f) / (100f), true, activeFunction: player.HasEffect<ApprenticeSupport>);

            if (modPlayer.WeaponUseTimer > 0 && player.GetCooldown<ApprenticeSupport>() == 0 && FargoSoulsUtil.HostCheck)
            {
                Vector2 vel = Vector2.Normalize(Main.MouseWorld - player.Center) * 15f;
                int damage = darkArtist ? DarkArtistEnchant.BaseDamage(player) : BaseDamage(player);

                int ai2 = darkArtist ? 1 : 0;

                Projectile.NewProjectile(player.GetSource_EffectItem<ApprenticeSupport>(), player.Center, vel, ModContent.ProjectileType<ApprenticeFireball>(), damage, 5f, ai1: damage, ai2: ai2);

                float cooldown = 60 * 2;

                if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<TimberForce>())) cooldown *= 0.8f;

                player.SetCooldown<ApprenticeSupport>(cooldown);

            }

        }
    }
}
