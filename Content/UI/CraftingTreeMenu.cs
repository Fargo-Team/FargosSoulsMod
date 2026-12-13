using Fargowiltas;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI
{
    public class CraftingTreeMenu : FargoUI
    {
        public override bool MenuToggleSound => true;
        public override int InterfaceIndex(List<GameInterfaceLayer> layers, int vanillaInventoryIndex) => vanillaInventoryIndex + 1;
        public override string InterfaceLayerName => "Fargos: Active Skill Menu";
        public static int BackWidth => Main.screenHeight * 4 / 5;
        public static int BackHeight => Main.screenHeight * 3 / 5;
        public static int DragPanelHeight => 26;
        public static int TopPanelHeight => 40;
        public static int Outline => 6;

        public static int ItemType = ModContent.ItemType<TerrariaSoul>();

        public UIDragablePanel BackPanel;
        public UIPanel TopPanel;
        public UIActiveSkillMenuDrag DragPanel;
        public CraftingTreePanel CraftingTreePanel;
        public UICloseButton CloseButton;
        public override void OnLoad()
        {
            CombinedUI.AddUI<CraftingTreeMenu>(FargoTexture.UI.CombinedUI.CraftingTreeMenu.KEY, Language.GetText("Mods.FargowiltasSouls.UI.CraftingTreeMenu"), 4);
        }
        public override void UpdateUI()
        {
            if (Main.gameMenu || !Main.playerInventory)
                FargoUIManager.Close<CraftingTreeMenu>();
        }
        public override void OnOpen()
        {
            Main.playerInventory = true;
            // debug
            RemoveAllChildren();
            OnInitialize();
        }
        public override void OnClose()
        {

        }

        public override void OnInitialize()
        {
            var config = ClientConfig.Instance;
            var baseOffset = CombinedUI.CenterRight;
            baseOffset.Y -= BackHeight / 2;

            Vector2 offset = baseOffset;

            BackPanel = new UIDragablePanel();
            BackPanel.Left.Set(offset.X, 0f);
            BackPanel.Top.Set(offset.Y, 0);
            BackPanel.Width.Set(BackWidth, 0);
            BackPanel.Height.Set(BackHeight, 0);
            BackPanel.PaddingLeft = BackPanel.PaddingRight = BackPanel.PaddingTop = BackPanel.PaddingBottom = 0;
            BackPanel.BackgroundColor = new Color(29, 33, 70) * 0.7f;

            TopPanel = new UIPanel();
            TopPanel.Left.Set(0, 0f);
            TopPanel.Top.Set(DragPanelHeight, 0);
            TopPanel.Width.Set(BackWidth, 0);
            TopPanel.Height.Set(TopPanelHeight, 0);
            TopPanel.PaddingLeft = TopPanel.PaddingRight = TopPanel.PaddingTop = TopPanel.PaddingBottom = 0;
            TopPanel.BackgroundColor = new Color(73, 94, 171) * 0.9f;

            List<int> tabs =
            [
                ModContent.ItemType<TerrariaSoul>(),
                ModContent.ItemType<MasochistSoul>(),
                ModContent.ItemType<UniverseSoul>(),
                ModContent.ItemType<DimensionSoul>(),
                .. CraftingTreeSystem.AdditionalTabs
            ];

            int x = 0;
            int y = 0;
            int width = TopPanelHeight;
            for (int i = 0; i < tabs.Count; i++)
            {
                var tab = new CraftingTreeTab(tabs[i], width);
                tab.Left.Set(x, 0);
                tab.Top.Set(y, 0);
                x += width + 4;
                TopPanel.Append(tab);
            }

            CloseButton = new UICloseButton();
            CloseButton.Left.Set(-30, 1f);
            CloseButton.Top.Set(8, 0);
            CloseButton.OnLeftClick += CloseButton_OnLeftClick;

            int aboveTreeHeight = DragPanelHeight + TopPanelHeight;

            CraftingTreePanel = new CraftingTreePanel();
            CraftingTreePanel.Left.Set(0, 0f);
            CraftingTreePanel.Top.Set(aboveTreeHeight, 0f);
            CraftingTreePanel.Width.Set(BackWidth, 0);
            CraftingTreePanel.Height.Set(BackHeight - aboveTreeHeight, 0);
            CraftingTreePanel.PaddingLeft = CraftingTreePanel.PaddingRight = CraftingTreePanel.PaddingTop = CraftingTreePanel.PaddingBottom = 0;
            CraftingTreePanel.BackgroundColor = new Color(29, 33, 70) * 0.7f;

            Append(BackPanel);
            BackPanel.Append(TopPanel);
            BackPanel.Append(CloseButton);
            BackPanel.Append(CraftingTreePanel);

            var title = new UIText(Language.GetTextValue("Mods.FargowiltasSouls.UI.CraftingTreeMenu"));
            title.Left.Set(-50, 0.5f);
            title.Top.Set(5, 0);
            BackPanel.Append(title);

            MakeTree(CraftingTreePanel, ItemType);

            base.OnInitialize();
        }
        public static void MakeTree(CraftingTreePanel panel, int coreItem)
        {
            if (CraftingTreeSystem.CraftsFrom == null)
                return;

            panel.Clear();
            panel.ClearConnectors();
            panel.ResetView();

            Vector2 origin = new(BackWidth / 2, panel.Height.Pixels / 2);

            var coreItemUI = new CraftingTreeItem(coreItem, ModContent.ItemType<EternitySoul>(), origin, 2);
            panel.Add(coreItemUI);
            List<int> currentItems = [coreItem];
            List<float> currentRotations = [0];
            List<Vector2> currentPositions = [origin];
            float currentRadius = 0;

            int minRadius = 80;
            int maxRadius = 180;
            float minRot = MathHelper.PiOver2 * 0.1f;
            float maxRot = MathHelper.PiOver2 * 0.25f;

            // hyperparameters
            float GetRadius(int itemCount, int layer)
            {
                float itemSpacing = 24;
                if (layer <= 0)
                    itemSpacing = 80f;
                float newRadius = itemSpacing / (2f * MathF.Sin(MathHelper.Pi / itemCount));
                newRadius = MathHelper.Clamp(newRadius, minRadius, maxRadius);

                return newRadius;
            }

            for (int layer = 0; layer < 4; layer++)
            {
                int itemCount = 0;
                foreach (var item in currentItems)
                {
                    if (CraftingTreeSystem.CraftsFrom[item] != null)
                        itemCount += CraftingTreeSystem.CraftsFrom[item].Count;
                }
                if (itemCount <= 0)
                    return;

                float angle = MathHelper.TwoPi / itemCount;
                if (layer > 0)
                {
                    angle = MathHelper.Clamp(angle, minRot, maxRot);
                }
                float newRadius = GetRadius(itemCount, layer);
                currentRadius += newRadius;

                List<int> newItems = [];
                List<float> newRotations = [];
                List<Vector2> newPositions = [];

                for (int i = 0; i < currentItems.Count; i++)
                {
                    var item = currentItems[i];
                    var pos = currentPositions[i];
                    int matCount = 0;
                    List<int> materials = [];
                    if (CraftingTreeSystem.CraftsFrom[item] != null)
                    {
                        matCount = CraftingTreeSystem.CraftsFrom[item].Count;
                        materials = new List<int>(CraftingTreeSystem.CraftsFrom[item]);
                    }

                    // if materials with further materials are sparse, distribute them evenly
                    int recMatCount = 0;
                    bool[] recList = new bool[matCount];
                    for (int j = 0; j < matCount; j++)
                    {
                        if (CraftingTreeSystem.CraftsFrom[materials[j]] != null && CraftingTreeSystem.CraftsFrom[materials[j]].Count > 0)
                        {
                            recMatCount++;
                            recList[j] = true;
                        }
                    }
                    if (recMatCount < matCount / 2) // sparse, separate them in list
                    {
                        List<int> recursiveMaterials = new List<int>();
                        List<int> otherMaterials = new List<int>();

                        for (int j = 0; j < matCount; j++)
                        {
                            if (recList[j])
                                recursiveMaterials.Add(materials[j]);
                            else
                                otherMaterials.Add(materials[j]);
                        }

                        int recursiveIndex = 0;
                        int otherIndex = 0;

                        for (int j = 0; j < matCount; j++)
                        {
                            int targetRecursiveIndex = (int)Math.Round((double)(j + 1) * recMatCount / matCount);

                            if (targetRecursiveIndex > recursiveIndex && recursiveIndex < recMatCount)
                            {
                                materials[j] = recursiveMaterials[recursiveIndex++];
                            }
                            else
                            {
                                materials[j] = otherMaterials[otherIndex++];
                            }
                        }
                    }

                    if (matCount > 0)
                    {
                        for (int j = 0; j < matCount; j++)
                        {
                            var newItem = materials[j];
                            float o = j - (matCount - 1) / 2f;
                            float dir = currentRotations[i] + angle * o;
                            Vector2 offset = dir.ToRotationVector2() * newRadius;
                            float scaleBonus = layer == 0 ? 0.75f : 0;
                            var newItemUI = new CraftingTreeItem(newItem, item, pos + offset, scaleBonus);
                            panel.Add(newItemUI);

                            panel.AddConnector(pos, pos + offset);

                            newItems.Add(newItem);
                            newRotations.Add(dir);
                            newPositions.Add(pos + offset);
                        }
                    }

                }

                currentItems = newItems;
                currentRotations = newRotations;
                currentPositions = newPositions;
            }
        }
        private void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            FargoUIManager.Close<CraftingTreeMenu>();
        }
        public override void Update(GameTime gameTime)
        {
            if (CraftingTreePanel.ContainsPoint(Main.MouseScreen))
            {
                BackPanel.dragging = false;
            }
            base.Update(gameTime);
        }
        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            base.DrawChildren(spriteBatch);
        }
    }

    public class CraftingTreePanel : UIPannableArea
    {
        private readonly List<(Vector2 Parent, Vector2 Child)> connectors = [];

        public void AddConnector(Vector2 parent, Vector2 child)
        {
            connectors.Add((parent, child));
        }

        public void ClearConnectors()
        {
            connectors.Clear();
        }

        public static void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color colorStart, Color colorEnd, float width)
        {
            float num = Vector2.Distance(start, end);
            Vector2 vector = (end - start) / num;
            Vector2 vector2 = start;
            float rotation = vector.ToRotation();
            float scale = width / 16f;
            for (float num2 = 0f; num2 <= num; num2 += width)
            {
                float amount = num2 / num;
                spriteBatch.Draw(TextureAssets.BlackTile.Value, vector2, null, Color.Lerp(colorStart, colorEnd, amount), rotation, Vector2.Zero, scale, SpriteEffects.None, 0f);
                vector2 = start + num2 * vector;
            }
        }

        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            foreach (var (parent, child) in connectors)
            {
                var dir = (child - parent).SafeNormalize(Vector2.Zero);
                var pos1 = parent + dir * 16;
                var pos2 = child - dir * 16;

                DrawLine(spriteBatch, ContentToScreen(pos1), ContentToScreen(pos2), Color.DarkSlateBlue * 0.8f, Color.DarkSlateBlue * 0.8f, 1f);
            }

            base.DrawChildren(spriteBatch);
        }
    }

    public class CraftingTreeSystem : ModSystem
    {
        public static HashSet<int> Blacklist = [ItemID.JungleRose, ItemID.SilverWatch, ItemID.ObsidianHorseshoe]; // items that should not be displayed

        public static List<int>[] CraftsFrom; // for each SoulsItem; get its material accessories
        public static bool[] CraftingTreeItem; // if item is in crafting tree

        /// <summary>
        /// Additional root items that should appear as tabs in the crafting tree menu.
        /// </summary>
        public static readonly List<int> AdditionalTabs = [];

        /// <summary>
        /// Adds another item as a root tab in the crafting tree menu.
        /// </summary>
        public static void AddTab(int itemType)
        {
            if (!AdditionalTabs.Contains(itemType))
                AdditionalTabs.Add(itemType);
        }

        public override void Load()
        {
            On_Recipe.Create += DetectCraft;
            base.Load();
        }

        public override void Unload()
        {
            On_Recipe.Create -= DetectCraft;
            base.Unload();
        }

        public static void DetectCraft(On_Recipe.orig_Create orig, Recipe self)
        {
            orig(self);
            if (CraftingTreeItem[self.createItem.type])
            {

            }
        }
        public override void PostSetupRecipes()
        {
            SetFactory factory = ItemID.Sets.Factory;
            CraftsFrom = factory.CreateCustomSet<List<int>>(null);
            CraftingTreeItem = factory.CreateBoolSet();
            foreach (SoulsItem modItem in ModContent.GetContent<SoulsItem>())
            {
                if (modItem.Item.accessory)
                {
                    Recipe? recipe = Main.recipe.FirstOrDefault(r => r.createItem.type == modItem.Type, null);
                    if (recipe != null)
                    {
                        List<int> mats;
                        if (modItem.Type == ModContent.ItemType<FlightMasterySoul>())
                            mats = recipe.requiredItem.Where(i => i.accessory && !Blacklist.Contains(i.type) && i.wingSlot < 0).Select(i => i.type).ToList();
                        else
                            mats = recipe.requiredItem.Where(i => i.accessory && !Blacklist.Contains(i.type)).Select(i => i.type).ToList();
                        CraftsFrom[modItem.Type] = mats;
                        foreach (var mat in mats)
                            CraftingTreeItem[mat] = true;
                    }

                }
            }
        }
    }
    public class CraftingTreeTab : UIPanel
    {
        public static DynamicSpriteFont Font => Terraria.GameContent.FontAssets.ItemStack.Value;
        public float Opacity = 1f;
        public int ItemType;

        public CraftingTreeTab(int item, int width = 32)
        {
            ItemType = item;

            Width.Set(width, 0);
            Height.Set(width, 0);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (ContainsPoint(Main.MouseScreen))
            {
                Main.LocalPlayer.mouseInterface = true;
            }
        }
        public virtual void PreDraw(SpriteBatch spriteBatch, Vector2 position) { }
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (CraftingTreeMenu.ItemType != ItemType)
                base.DrawSelf(spriteBatch);
            Vector2 position = GetDimensions().Position();
            PreDraw(spriteBatch, position);

            bool hovering = ContainsPoint(Main.MouseScreen);

            Vector2 itemPos = position + new Vector2(4, 4) * (Height.Pixels / 24);
            float scale = 1f;

            if (hovering && scale == 1)
                scale = 1.2f;

            if (ItemType > -1)
            {
                bool active = true;

                Color drawColor = active ? Color.White : Color.Black;
                ItemSlot.DrawItemIcon(ContentSamples.ItemsByType[ItemType], ItemSlot.Context.InventoryItem, spriteBatch, GetOuterDimensions().Center(), 1f * scale, Height.Pixels, drawColor);
            }
            if (hovering)
            {
                var item = ContentSamples.ItemsByType[ItemType];
                UICommon.TooltipMouseText(item.Name);

                if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    OnClicked();
                }
            }
        }
        public void OnClicked()
        {
            if (CraftingTreeMenu.ItemType != ItemType)
            {
                CraftingTreeMenu.ItemType = ItemType;
                CraftingTreeMenu.MakeTree(FargoUIManager.Get<CraftingTreeMenu>().CraftingTreePanel, ItemType);
            }
        }
    }

    public class CraftingTreeItem : UIPanel
    {
        public static DynamicSpriteFont Font => FontAssets.ItemStack.Value;
        public float Opacity = 1f;
        public int ItemType;
        public int ParentItemType;
        public float ScaleBonus;

        public CraftingTreeItem(int item, int parentItem, Vector2 pos, float scaleBonus, int width = 32)
        {
            ItemType = item;
            ParentItemType = parentItem;
            ScaleBonus = scaleBonus;

            width = (int)(width * (1f + ScaleBonus));

            Left.Set(pos.X - width / 2, 0);
            Top.Set(pos.Y - width / 2, 0);

            Width.Set(width, 0);
            Height.Set(width, 0);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (ContainsPoint(Main.MouseScreen))
            {
                Main.LocalPlayer.mouseInterface = true;
            }
        }
        public virtual void PreDraw(SpriteBatch spriteBatch, Vector2 position) { }
        public static bool Drawing = false;
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Vector2 position = GetDimensions().Position();
            PreDraw(spriteBatch, position);

            bool hovering = ContainsPoint(Main.MouseScreen);

            Vector2 itemPos = position + new Vector2(4, 4);
            float scale = 1f + ScaleBonus;

            if (hovering)
                scale *= 1.2f;

            var fargoPlayer = Main.LocalPlayer.GetModPlayer<FargoPlayer>();
            bool active = fargoPlayer.ItemHasBeenOwned[ItemType];
            if (!active && ParentItemType >= 0 && fargoPlayer.ItemHasBeenOwned[ParentItemType])
            {
                active = true;
                fargoPlayer.ItemHasBeenOwned[ItemType] = true; // propagate own bool down to materials
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    ModPacket syncOneOwned = Fargowiltas.Fargowiltas.Instance.GetPacket();
                    syncOneOwned.Write((byte)Fargowiltas.Fargowiltas.PacketID.SyncOwnedItem);
                    syncOneOwned.Write(ItemType);
                    syncOneOwned.Send();
                }
            }

            if (ItemType > -1)
            {
                Color drawColor = active ? Color.White : Color.Gray * 0.8f;
                ItemSlot.DrawItemIcon(ContentSamples.ItemsByType[ItemType], ItemSlot.Context.InventoryItem, spriteBatch, GetOuterDimensions().Center(), 0.8f * scale, 32, drawColor);
            }
            if (hovering)
            {
                var item = ContentSamples.ItemsByType[ItemType];

                Main.LocalPlayer.mouseInterface = true;
                Main.HoverItem = item.Clone();
                Drawing = true;
                Main.instance.MouseTextHackZoom(item.Name, item.rare);
            }
        }


        public override void LeftDoubleClick(UIMouseEvent evt)
        {
            base.LeftDoubleClick(evt);
            if (FargowiltasSouls.RecipeBrowserQueryItemKey is string queryKey && FargowiltasSouls.RecipeBrowserPlayer is ModPlayer recipeBrowserPlayer)
            {
                PlayerInput.Triggers.JustPressed.KeyStatus[queryKey] = true;
                recipeBrowserPlayer.ProcessTriggers(PlayerInput.Triggers.JustPressed);
            }
        }
    }
    public class CraftingTreeHoverFix : ModSystem // This is stupid. But it works.
    {
        public override void Load()
        {
            On_Main.DrawPendingMouseText += DrawPendingMouseText;
        }
        public static void DrawPendingMouseText(On_Main.orig_DrawPendingMouseText orig)
        {
            var item = Main.HoverItem;
            if (CraftingTreeItem.Drawing)
                Main.HoverItem = new Item();

            orig();

            if (CraftingTreeItem.Drawing)
            {
                CraftingTreeItem.Drawing = false;
                Main.HoverItem = item;
            }

        }
    }
}