using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    [AutoloadEquip(EquipType.Wings)]
    public class BeeEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = ArmorIDs.Wing.Sets.Stats[ArmorIDs.Wing.CreativeWings];
        }
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
            if (equippedItem.wingSlot > -1 && incomingItem.wingSlot > -1)
                return false;
            return base.CanAccessoryBeEquippedWith(equippedItem, incomingItem, player);
        }
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Rectangle rect = new(0, 62 * drawInfo.drawPlayer.wingFrame, 86, 62);
            drawInfo.DrawDataCache.Add(drawData with { sourceRect = rect, origin = rect.Size() / 2f });
            return false;
        }

        public override Color nameColor => new(254, 246, 37);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Orange;
            Item.value = 50000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = modPlayer.ForceEffect(Item.type) ? ArmorIDs.Wing.Sets.Stats[ArmorIDs.Wing.BeeWings] : ArmorIDs.Wing.Sets.Stats[ArmorIDs.Wing.CreativeWings];
            player.AddEffect<BeeEffect>(Item);
            player.strongBees = true;
        }

        public override bool WingUpdate(Player player, bool inUse)
        {
            if (inUse)
            {
                int frameCount = 3;
                if (++player.wingFrameCounter >= 4)
                {
                    player.wingFrameCounter = 0;
                    if (++player.wingFrame >= frameCount)
                    {
                        player.wingFrame = 1;
                    }

                }

            }
            else
            {
                player.wingFrameCounter = 0;
                player.wingFrame = 0;
                if (player.velocity.Y != 0)
                {
                    player.wingFrame = 1;
                }
            }
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BeeHeadgear)
                .AddIngredient(ItemID.BeeBreastplate)
                .AddIngredient(ItemID.BeeGreaves)
                .AddIngredient(ItemID.HiveBackpack)
                .AddIngredient(ItemID.Beenade, 50)
                .AddIngredient(ItemID.Honeyfin)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }

    // beeEf
    public class BeeEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<LifeHeader>();
        public override int ToggleItemType => ModContent.ItemType<BeeEnchant>();
        public override void PostUpdateEquips(Player player)
        {
            if (player.FargoSouls().TerrariaSoul)
            {
                player.AddBuff(ModContent.BuffType<AmbrosiaBuff>(), 2);
            }
        }
    }
}
