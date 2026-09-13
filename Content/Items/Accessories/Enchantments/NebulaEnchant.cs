using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class NebulaEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public static readonly Color NameColor = new(254, 126, 229);
        public override Color nameColor => NameColor;

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Purple;
            Item.value = 400000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<NebulaEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.NebulaHelmet)
                .AddIngredient(ItemID.NebulaBreastplate)
                .AddIngredient(ItemID.NebulaLeggings)
                //.AddIngredient(ItemID.WingsNebula);
                .AddIngredient(ItemID.NebulaArcanum)
                .AddIngredient(ItemID.NebulaBlaze)
                .AddIngredient(ItemID.LastPrism)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            scaling = player.HeldItem.damage + player.FindAmmo([player.HeldItem.useAmmo]).damage;

            scaling = (int)(MathHelper.Clamp((float)scaling, 1200, 3000) * player.ActualClassDamage(DamageClass.Magic));
            if (player.FargoSouls().ForceEffect<NebulaEnchant>())
                scaling = (int)(scaling * 1.66667f);

            damageClass = DamageClass.Magic;
            tooltipColor = null;
            return 100;
        }
    }

    public class NebulaEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<CosmoHeader>();
        public override int ToggleItemType => ModContent.ItemType<NebulaEnchant>();
        public override bool ExtraAttackEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            player.IncrementCooldownTowards<NebulaEffect>(-1, 0);

            int max = 3 * 60;
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("NebulaEnchantCharge", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "NebulaEnchant").Value, NebulaEnchant.NameColor,
                    () => (float)(max - Main.LocalPlayer.GetCooldown<NebulaEffect>()) / max, activeFunction: () => player.HasEffect<NebulaEffect>());

            if (player.setNebula)
                return;

            if (!modPlayer.TerrariaSoul) //cap boosters
            {
                void DecrementBuff(int buffType)
                {
                    for (int i = 0; i < player.buffType.Length; i++)
                    {
                        if (player.buffType[i] == buffType && player.buffTime[i] > 3)
                        {
                            player.buffTime[i] = 3;
                            break;
                        }
                    }
                }

                if (player.nebulaLevelDamage == 3)
                    DecrementBuff(BuffID.NebulaUpDmg3);
                if (player.nebulaLevelLife == 3)
                    DecrementBuff(BuffID.NebulaUpLife3);
                if (player.nebulaLevelMana == 3)
                    DecrementBuff(BuffID.NebulaUpMana3);
            }
        }
    }
}
