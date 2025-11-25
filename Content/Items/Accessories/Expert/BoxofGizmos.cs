using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Items.Accessories.Expert
{
    public class BoxofGizmos : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Expert", Name);
        public override void SetStaticDefaults()
        {
            Terraria.GameContent.Creative.CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        private bool IsWhiteListed(int type) => type == ModContent.Find<ModItem>("Fargowiltas", "AutoSummoner").Type;

        public bool IsItemGizmoStorable(Item item) {
            if (item.favorited || (!FargoSoulsSets.Items.HasPassiveInventoryEffects[item.type] && !IsWhiteListed(item.type)))
                return false;

            foreach (Item i in storedItems)
            {
                if (i.type == item.type)
                    return false;
            }
            return true;
        }

        public List<Item> storedItems = new List<Item>();

        public override void SaveData(TagCompound tag)
        {
            tag[nameof(storedItems)] = storedItems;
        }

        public override void LoadData(TagCompound tag)
        {
            storedItems = tag.Get<List<Item>>(nameof(storedItems));
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            //Item.accessory = true;
            Item.rare = ItemRarityID.Expert;
            Item.value = Item.sellPrice(0, 1);

            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.useTurn = true;

            Item.expert = true;
        }
        

        public override bool AltFunctionUse(Player player) => true;

        void BoxItems(Player player)
        {
            foreach (Item item in player.inventory)
            {
                if (IsItemGizmoStorable(item))
                {
                    storedItems.Add(item.Clone());
                    item.TurnToAir(true);
                }
            }
        }

        void UnboxItems(Player player)
        {
            if (storedItems.Count > 0)
            {
                foreach (Item item in storedItems)
                    Item.NewItem(player.GetSource_FromThis(), player.Center, item);
                storedItems.Clear();
            }
        }
        
        public override bool? UseItem(Player player)
        {
            if (player.altFunctionUse == 2)
                UnboxItems(player);
            else
                BoxItems(player);

            return true;
        }

        public override bool CanRightClick() => true;

        public override bool ConsumeItem(Player player) => false;

        public override void RightClick(Player player)
        {
            UnboxItems(player);
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);

            if (storedItems.Count > 0)
            {
                TooltipLine line = new(Mod, "tooltip", Language.GetTextValue($"Mods.{Mod.Name}.Items.{Name}.Contains"));
                tooltips.Add(line);

                foreach (Item storedItem in storedItems)
                {
                    TooltipLine storedItemLine = storedItem.ModItem == null ? new(Mod, $"tooltipTerraria:{storedItem.type}", $"[i:{storedItem.type}] {storedItem.Name}") : new(Mod, $"tooltip{storedItem.ModItem.Name}", $"[i:{storedItem.type}] {storedItem.Name}");
                    tooltips.Add(storedItemLine);
                }
            }
        }

        void PassiveEffect(Player player)
        {
            foreach (Item storedItem in storedItems)
            {
                if (storedItem.ModItem != null)
                    storedItem.ModItem.UpdateInventory(player);
                else
                {
                    player.RefreshInfoAccsFromItemType(storedItem);
                    player.RefreshMechanicalAccsFromItemType(storedItem.type);
                }
            }
        }

        public override void UpdateInventory(Player player) => PassiveEffect(player);
        public override void UpdateVanity(Player player) => PassiveEffect(player);
        public override void UpdateAccessory(Player player, bool hideVisual) => PassiveEffect(player);
    }

    public class GizmoGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => false;

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(item, tooltips);

            if (FargoSoulsSets.Items.HasPassiveInventoryEffects[item.type])
            {
                TooltipLine line = new(Mod, "gizmo", Language.GetTextValue($"Mods.{Mod.Name}.Items.BoxofGizmos.Storable"));
                tooltips.Add(line);
            }
        }
    }
}
