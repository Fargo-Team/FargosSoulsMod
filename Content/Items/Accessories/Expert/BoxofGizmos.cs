using Fargowiltas.Content.Items.Misc;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Common.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace FargowiltasSouls.Content.Items.Accessories.Expert
{
    // UI code inspired by Spirit Reforged
    // If you have a problem with this, let me know @Javyz
    public class BoxofGizmos : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Expert.BoxofGizmos.KEY;

        public static int MaxItems => 12;

        private static bool IsWhiteListed(int type) => type == ModContent.ItemType<AutoSummoner>();
        public static bool GizmoApplicable(Item item) => true; //!(item.favorited || (!SoulsItemSets.HasPassiveInventoryEffects[item.type] && !IsWhiteListed(item.type)));
        public bool IsItemGizmoStorable(Item item)
        {
            if (!GizmoApplicable(item))
                return false;
            foreach (Item i in storedItems)
            {
                if (i.type == item.type)
                    return false;
            }
            return true;
        }

        public Item[] storedItems;
        public void PrepareItemArray()
        {
            if (storedItems is null)
            {
                storedItems = new Item[MaxItems];

                for (int i = 0; i < MaxItems; i++)
                    storedItems[i] = new Item();
            }
        }
        public override ModItem Clone(Item newEntity)
        {
            ModItem clone = base.Clone(newEntity);
            if ((clone as BoxofGizmos) != null)
            {
                (clone as BoxofGizmos)!.storedItems = storedItems;
            }
            return clone;
        }

        public override void SaveData(TagCompound tag)
        {
            for (int i = 0; i < storedItems.Length; i++)
            {
                if (storedItems[i] is not null && !storedItems[i].IsAir)
                    tag.Add("item" + i, ItemIO.Save(storedItems[i]));
            }
        }

        public override void LoadData(TagCompound tag)
        {
            PrepareItemArray();

            for (int i = 0; i < storedItems.Length; i++)
            {
                if (tag.TryGet("item" + i, out TagCompound itemTag))
                    storedItems[i] = ItemIO.Load(itemTag);
                else
                    storedItems[i] = new Item();
            }
        }
        public override void NetSend(BinaryWriter writer)
        {
            foreach (var item in storedItems)
                ItemIO.Send(item, writer, true);
        }

        public override void NetReceive(BinaryReader reader)
        {
            foreach (var item in storedItems)
                ItemIO.Receive(item, reader, true);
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

            PrepareItemArray();
        }


        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (Main.LocalPlayer.chest != -1)
                return false;
            return base.CanUseItem(player);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                Main.playerInventory = true;
                FargoUIManager.Toggle<GizmoItemUI>();
            }
            return true;
        }

        public override bool CanRightClick() => Main.LocalPlayer.chest == -1;

        public override bool ConsumeItem(Player player) => false;

        public override void RightClick(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                Main.playerInventory = true;
                FargoUIManager.Toggle<GizmoItemUI>();
            }
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);

            if (storedItems.Any(i => i != null && !i.IsAir))
            {
                TooltipLine line = new(Mod, "tooltip", Language.GetTextValue($"Mods.{Mod.Name}.Items.{Name}.Contains"));
                tooltips.Add(line);

                foreach (Item storedItem in storedItems)
                {
                    if (storedItem.IsAir)
                        continue;
                    TooltipLine storedItemLine = storedItem.ModItem == null ? new(Mod, $"tooltipTerraria:{storedItem.type}", $"[i:{storedItem.type}] {storedItem.Name}") : new(Mod, $"tooltip{storedItem.ModItem.Name}", $"[i:{storedItem.type}] {storedItem.Name}");
                    tooltips.Add(storedItemLine);
                }
            }
        }

        void PassiveEffect(Player player)
        {
            player.GetModPlayer<GizmoPlayer>().BoxofGizmos = this;
            foreach (Item storedItem in storedItems)
            {
                if (!storedItem.IsAir)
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
        }

        public override void UpdateInventory(Player player) => PassiveEffect(player);
        public override void UpdateVanity(Player player) => PassiveEffect(player);
        public override void UpdateAccessory(Player player, bool hideVisual) => PassiveEffect(player);

        public override void HoldItem(Player player)
        {
            // fixes the menu instantly closing if it's used when held with cursor instead of hotbar or inventory
            player.GetModPlayer<GizmoPlayer>().BoxofGizmos = this;
        }

        // UI 
        public GizmoItemSlot SetupSlot(int number, Vector2 position)
        {
            var pixelDimension = StyleDimension.FromPixels(32);
            return new GizmoItemSlot(storedItems, number, ItemSlot.Context.ChestItem)
            {
                Left = new StyleDimension(position.X, 0),
                Top = new StyleDimension(position.Y, 0),
                Width = pixelDimension,
                Height = pixelDimension
            };
        }

    }

    public class GizmoGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => false;

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(item, tooltips);

            if (SoulsItemSets.HasPassiveInventoryEffects[item.type])
            {
                //TooltipLine line = new(Mod, "gizmo", "[s:FargowiltasSouls/CanBeStoredInGizmosBox] " + Language.GetTextValue($"Mods.{Mod.Name}.Items.BoxofGizmos.Storable"));
                //tooltips.Add(line);
            }
        }
    }
    public class GizmoPlayer : ModPlayer
    {
        public BoxofGizmos BoxofGizmos;

        public override void ResetEffects()
        {
            BoxofGizmos = null;
        }
    }

    public class GizmoItemSlot : UIElement
    {
        private Item[] _itemArray;
        private int _itemIndex;
        private int _itemSlotContext;

        public GizmoItemSlot(Item[] itemArray, int itemIndex, int itemSlotContext)
        {
            _itemArray = itemArray;
            _itemIndex = itemIndex;
            _itemSlotContext = itemSlotContext;
            Width = new StyleDimension(48f, 0f);
            Height = new StyleDimension(48f, 0f);
        }

        private void HandleItemSlotLogic()
        {
            if (base.IsMouseHovering)
            {
                if (ContainsPoint(Main.MouseScreen) && !PlayerInput.IgnoreMouseInterface)
                {
                    Main.LocalPlayer.mouseInterface = true;
                    if (Main.mouseItem == null || Main.mouseItem.IsAir || BoxofGizmos.GizmoApplicable(Main.mouseItem))
                    {
                        GizmoAnglerHack.HijackGizmoData = true;
                        ItemSlot.Handle(ref _itemArray[_itemIndex], _itemSlotContext);
                        GizmoAnglerHack.HijackGizmoData = false;
                    }
                    Item item = _itemArray[_itemIndex];
                    Main.HoverItem = item.Clone();
                    Main.hoverItemName = item.Name;
                    Main.instance.MouseTextHackZoom(string.Empty);
                }
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            HandleItemSlotLogic();
            Item inv = _itemArray[_itemIndex];
            Vector2 position = GetDimensions().Center() + new Vector2(52f, 52f) * -0.5f * Main.inventoryScale;
            ItemSlot.Draw(spriteBatch, ref inv, _itemSlotContext, position);
        }
    }

    public class GizmoItemUI : FargoUI
    {
        private Item? gizmoItem;
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!Main.playerInventory || Main.LocalPlayer.chest != -1)
            {
                FargoUIManager.Close<GizmoItemUI>();
                return;
            }

            if (Main.LocalPlayer.GetModPlayer<GizmoPlayer>().BoxofGizmos is BoxofGizmos box && box != null)
            {
                if (box?.Item != gizmoItem)
                {
                    SetStorageSlots(false);
                }
                gizmoItem = box?.Item;
            }
            else
            {
                if (gizmoItem != null)
                {
                    SetStorageSlots(true);
                }
                gizmoItem = null;
            }
        }
        internal void SetStorageSlots(bool clear)
        {
            List<UIElement> removals = [];

            foreach (var item in Children)
                if (item is GizmoItemSlot or UIText)
                    removals.Add(item);

            foreach (var item in removals)
                RemoveChild(item);

            if (!clear)
            {
                const float spacing = 33.5f;
                int baseX = 20;

                int xOff = 0, yOff = 0;

                float baseY = 280;
                float textScale = 0.725f;

                var mPlayer = Main.LocalPlayer.GetModPlayer<GizmoPlayer>();
                var gizmos = mPlayer.BoxofGizmos;

                Append(new UIText(gizmos.DisplayName, textScale, false)
                {
                    Left = new StyleDimension(baseX, 0),
                    Top = new StyleDimension(baseY - 20, 0),
                    Width = StyleDimension.FromPixels(32),
                    Height = StyleDimension.FromPixels(32),
                    TextColor = Color.White * 0.95f,
                    ShadowColor = Color.Transparent
                });




                for (int i = 0; i < BoxofGizmos.MaxItems; ++i) //Add backpack storage slots
                {
                    Append(gizmos.SetupSlot(i, new(baseX + xOff * spacing, baseY + yOff * spacing)));

                    xOff++;
                }
            }
        }
    }
    public class GizmoAnglerHack : ModSystem
    {
        internal static bool HijackGizmoData;
        public override bool HijackSendData(int whoAmI, int msgType, int remoteClient, int ignoreClient, NetworkText text, int number, float number2, float number3, float number4, int number5, int number6, int number7)
        {
            if (msgType == MessageID.SyncChestItem && HijackGizmoData)
            {
                HijackGizmoData = false;
                // Could use a modpacket here if needed
                return true;
            }
            return base.HijackSendData(whoAmI, msgType, remoteClient, ignoreClient, text, number, number2, number3, number4, number5, number6, number7);
        }
        public override void Load()
        {
            IL_Player.DropAnglerAccByMissing += CountBoxofGizmos;
        }
        public static void CountBoxofGizmos(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchCallvirt<List<int>>("get_Count")))
            {
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate((List<int> list, Player player) =>
            {
                Item[]? items = player.GetModPlayer<GizmoPlayer>().BoxofGizmos?.storedItems;
                if (items == null)
                    return list;
                for (int i = 0; i < items.Length; i++)
                {
                    player.RemoveAnglerAccOptionsFromRewardPool(list, items[i]);
                }
                return list;
            });
        }
    }
}
