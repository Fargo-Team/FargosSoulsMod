using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using static FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries.AdvisorCategoryManager;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{

    [CollectionBuilder(typeof(AccessoryEntryBuilder), nameof(AccessoryEntryBuilder.Create))]
    public struct AccessoryEntry : IEnumerable<int>
    {
        public AccessoryEntry(int acc)
        {
            Accessories = [acc];
        }

        public AccessoryEntry(List<int> accs)
        {
            Accessories = accs;
        }

        public AccessoryEntry(params int[] args)
        {
            Accessories = [.. args];
        }

        public List<int> Accessories;

        public readonly int Current
        {
            get
            {
                int timer = (int)Main.GlobalTimeWrappedHourly;
                return Accessories[timer % Accessories.Count];
            }
        }

        public static implicit operator AccessoryEntry(int acc)
        {
            return new AccessoryEntry(acc);
        }

        public IEnumerator<int> GetEnumerator() => Accessories.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static class AccessoryEntryBuilder
    {
        public static AccessoryEntry Create(ReadOnlySpan<int> values)
        {
            return new AccessoryEntry(values.ToArray());
        }
    }
    public class AdvisorAccessoryPanel : UIFargoPanel
    {
        public AdvisorEntry entry;
        DamageClass? classChoice;

        public AdvisorAccessoryPanel(AdvisorEntry entry)
        {
            this.classChoice = null;
            this.entry = entry;
            SetPadding(6);

            RebuildList();
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (Main.GameUpdateCount % 4 == 0)
            {

            }
        }

        void Swap(DamageClass newClass)
        {
            this.classChoice = newClass;
            RebuildList();
        }

        void RebuildList()
        {
            RemoveAllChildren();

            if (!entry.IsUnlocked())
                return;

            var list = new UIList();
            list.Width.Set(300 + 6 + 120, 0f);
            list.Height.Set(250, 0f);
            list.Left.Set(0, 0);
            list.Top.Set(0, 0);
            list.VAlign = 0.5f;

            AdvisorCategoryPanel damagePanel = null;
            List<AdvisorCategoryPanel> panels = [];
            DamageClass maxClass = classChoice == null ? Main.LocalPlayer.FargoSouls().StrongestClass : classChoice;
            foreach (var cat in entry.AccessoryCategories)
            {
                if (entry.CombatOnly && cat.Key != "Combat")
                    continue;
                if (TryGetCategory(cat.Key, out var c))
                {
                    List<AccessoryEntry> accs = [.. cat.Value];
                    entry.ModifyAccessoryList(cat.Key, accs);
                    if (c.damageClass != null)
                    {
                        if (maxClass != DamageClass.Generic && !c.damageClass.CountsAsClass(maxClass))
                            continue;

                        damagePanel = new AdvisorCategoryPanel(c, accs, Swap);
                        damagePanel.Height.Set(75f, 0f);
                        damagePanel.Width.Set(0f, 1f);
                        damagePanel.Left.Set(0, 0);
                        damagePanel.Top.Set(0, 0);
                    }

                    var panel = new AdvisorCategoryPanel(c, accs, Swap);
                    panel.Height.Set(75f, 0f);
                    panel.Width.Set(0f, 1f);
                    panel.Left.Set(0, 0);
                    panel.Top.Set(0, 0);
                    panels.Add(panel);
                }
            }

            list.AddRange(panels);
            if (damagePanel != null)
                list.Add(damagePanel);
            Append(list);
        }

        private DamageClass GetHighestDamageClass(IReadOnlyList<DamageClass> classes)
        {
            Player player = Main.LocalPlayer;
            DamageClass ret = classes[0];
            float max = player.ActualClassDamage(classes[0]);
            for (int i = 1; i < classes.Count; i++)
            {
                float dmg = player.ActualClassDamage(classes[i]);
                if (dmg > max)
                {
                    ret = classes[i];
                    max = dmg;
                }
            }
            return ret;
        }

        public override void OnInitialize()
        {
            base.OnInitialize();


        }
    }

    internal class AdvisorCategoryPanel : UIPanel
    {
        AdvisorCategory category;
        List<AccessoryEntry> accessories;
        Asset<Texture2D>? icon;
        int hoverTime;
        public Action<DamageClass> Swap;

        Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
        internal AdvisorCategoryPanel(AdvisorCategory category, List<AccessoryEntry> accessories, Action<DamageClass> swap)
        {
            this.category = category;
            this.accessories = accessories;
            this.Swap = swap;
            hoverTime = 0;

            if (!ModContent.RequestIfExists<Texture2D>(category.categoryIconPath, out icon, AssetRequestMode.ImmediateLoad))
                icon = null;

            if (accessories.Count > 0)
            {
                var accList = new AccessoryList(accessories)
                {
                    Left = new StyleDimension(56, 0),
                    Height = new StyleDimension(0, 1f),
                    Width = new StyleDimension(300 - 56 - 24 + 6 + 120, 0f),
                };
                Append(accList);
            }
            else
            {
                var noneText = new UIText(Language.GetTextValue("Mods.FargowiltasSouls.UI.EModeAdvisor.NoneText"))
                {
                    Left = new StyleDimension(56, 0),
                    Height = new StyleDimension(0, 1f),
                    Width = new StyleDimension(300 - 56 - 24, 0f),
                    TextOriginY = 0.5f
                };
                Append(noneText);
            }

            var header = new CategoryHeader(icon, category)
            {
                Left = new StyleDimension(0, 0),
                Height = new StyleDimension(0, 1f),
                Width = new StyleDimension(50, 0f),
            };
            Append(header);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (hoverTime == 1)
                SoundEngine.PlaySound(SoundID.MenuTick);

            if (ContainsPoint(Main.MouseScreen))
            {
                base.DrawSelf(spriteBatch);
                if (hoverTime < 30) hoverTime++;
                Rectangle frame = line.Frame();
                Vector2 pos = GetInnerDimensions().Position() + new Vector2(65, GetInnerDimensions().Height * 0.5f);
                Vector2 scale = new Vector2((hoverTime / 30f) * 0.1f, (GetOuterDimensions().Height / frame.Height) - 2);
                float frontRatio = 3f;
                float backRatio = 1.25f;
                spriteBatch.Draw(line.Value, pos + frontRatio * scale.X * frame.Width / 2 * Vector2.UnitX, frame, Color.LightGray * 0.3f, 0f, frame.Size() / 2, new Vector2(frontRatio, 1) * scale, SpriteEffects.None, 0f);
                spriteBatch.Draw(line.Value, pos - backRatio * scale.X * frame.Width / 2 * Vector2.UnitX, frame, Color.LightGray * 0.3f, 0f, frame.Size() / 2, new Vector2(backRatio, 1) * scale, SpriteEffects.FlipHorizontally, 0f);
            }
            else
            {
                hoverTime = 0;
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);
        }

        private class CategoryHeader : UIPanel
        {
            Asset<Texture2D> swapIcon = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/UI/SwapIcon");
            Asset<Texture2D> swapGlow = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/UI/SwapIcon_glow");
            Asset<Texture2D>? icon;
            string text;
            AdvisorCategory category;

            public CategoryHeader(Asset<Texture2D>? icon, AdvisorCategory category)
            {
                SetPadding(0);
                this.icon = icon;
                this.text = category.GetText();
                this.category = category;
                OverrideSamplerState = SamplerState.PointClamp;

                UIText title = new UIText(text, 0.75f)
                {
                    Left = new StyleDimension(0, 0),
                    Top = new StyleDimension(-4, 0),
                    Height = new StyleDimension(0, 1f),
                    Width = new StyleDimension(50, 0f),
                    TextOriginY = icon != null ? 0.0f : 0.5f,
                    TextOriginX = 0.5f
                };
                Append(title);
            }

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {

                //base.DrawSelf(spriteBatch);

                if (icon != null)
                {
                    Vector2 pos = GetInnerDimensions().Center() + new Vector2(0, GetOuterDimensions().Height * 0.15f) + Vector2.One;
                    Rectangle frame = icon.Frame();
                    spriteBatch.Draw(icon.Value, pos, frame, Color.White, 0f, frame.Size() / 2, 1.5f, SpriteEffects.None, 0f);
                }

                if (category.damageClass != null && Parent.ContainsPoint(Main.MouseScreen))
                {
                    Vector2 pos = GetOuterDimensions().Position() + new Vector2(GetOuterDimensions().Width * 0.8f, GetOuterDimensions().Height * 0.9f);
                    Rectangle frame = swapIcon.Frame();
                    spriteBatch.Draw(swapIcon.Value, pos, frame, Color.White, 0f, frame.Size() / 2, 1f, SpriteEffects.None, 0f);

                    if (ContainsPoint(Main.MouseScreen))
                    {
                        Rectangle glowFrame = swapGlow.Frame();
                        spriteBatch.Draw(swapGlow.Value, pos, glowFrame, Color.White, 0f, glowFrame.Size() / 2, 1f, SpriteEffects.None, 0f);
                    }
                }
            }

            public override void LeftClick(UIMouseEvent evt)
            {
                if (category.damageClass != null)
                {
                    int index = AdvisorCategoryManager.DamageClasses.IndexOf(category.damageClass);
                    if (index == -1 || index >= AdvisorCategoryManager.DamageClasses.Count - 1)
                        index = 0;
                    else
                        index++;
                    DamageClass newClass = AdvisorCategoryManager.DamageClasses[index];
                    if (Parent is AdvisorCategoryPanel p)
                    {
                        p.Swap.Invoke(newClass);
                    }
                }
                base.LeftClick(evt);
            }
        }

        private class AccessoryList : UIPanel
        {
            List<AccessoryEntry> accs;
            int index;
            int moveProgress;
            int hoverTimer;
            static Asset<Texture2D> arrowTexture = ModContent.Request<Texture2D>("Terraria/Images/UI/TexturePackButtons");

            internal AccessoryList(List<AccessoryEntry> accs)
            {
                this.accs = accs;
                index = 0;
                moveProgress = 0;
                hoverTimer = 0;
                OverrideSamplerState = SamplerState.PointClamp;
            }

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                HoverSide hover = IsHoveringSide();
                if (hoverTimer != 0) // hovering
                {
                    if ((hover == HoverSide.Left && index - 1 >= 0) || (hover == HoverSide.Right && index + 1 <= accs.Count - 1))
                    {
                        float timeInterval = 45;

                        bool left = hoverTimer < 0;
                        Rectangle arrowFrame = arrowTexture.Frame(2, 2, left ? 0 : 1, 1);
                        int dir = left ? -1 : 1;
                        float x = timeInterval * dir - (hoverTimer % timeInterval);
                        float xOffset = 0.005f * (timeInterval - (MathF.Pow(x, 2) / timeInterval));
                        Vector2 pos = GetOuterDimensions().Center() + new Vector2(dir * xOffset * GetOuterDimensions().Width, 0f);
                        for (int i = 3; i >= 0; i--)
                        {
                            float oldX = timeInterval * dir - ((hoverTimer - dir * i) % timeInterval);
                            float oldXOffset = 0.005f * (timeInterval - (MathF.Pow(oldX, 2) / timeInterval));
                            Vector2 oldPos = GetOuterDimensions().Center() + new Vector2(dir * oldXOffset * GetOuterDimensions().Width, 0f);
                            spriteBatch.Draw(arrowTexture.Value, oldPos, arrowFrame, Color.White * 0.075f * MathHelper.Lerp(1f, 0.5f, (float)i / 4f), 0f, arrowFrame.Size() / 2, 1.5f, SpriteEffects.None, 0f);
                        }

                        spriteBatch.Draw(arrowTexture.Value, pos, arrowFrame, Color.White * 0.075f, 0f, arrowFrame.Size() / 2, 1.5f, SpriteEffects.None, 0f);

                    }
                }

                //base.DrawSelf(spriteBatch);
                int[] order = [-3, 3, -2, 2, -1, 1, 0]; // Ordered for proper layering
                foreach (var i in order)
                {
                    int drawIndex = i + index;
                    if (drawIndex < 0 || drawIndex > accs.Count - 1)
                        continue;

                    Item item = new(accs[drawIndex].Current);
                    float iLerp = MathHelper.Lerp(i, i + 1, moveProgress / 15f);
                    float itemDist = GetOuterDimensions().Width * 0.2f * MathF.Sqrt((6.5f - (iLerp * iLerp)) / 5);
                    Vector2 pos = GetOuterDimensions().Center() + new Vector2(itemDist * i, 0f) + new Vector2(MathHelper.Lerp(0, itemDist, moveProgress / 15f), 0);
                    float scale = 1 - 0.2f * Math.Abs(iLerp);

                    if (i == 0 && moveProgress == 0)
                    {
                        scale *= 1.35f;
                    }

                    ItemSlot.DrawItemIcon(item, ItemSlot.Context.InventoryItem, spriteBatch, pos, 1.5f * scale, GetOuterDimensions().Height * 0.5f, Color.White * (1f - 0.12f * (iLerp * iLerp)) * scale);


                }

                if (hover == HoverSide.Center && moveProgress == 0)
                {
                    Item item = new(accs[index].Current);
                    Main.HoverItem = item.Clone();
                    Main.hoverItemName = item.Name;
                    Main.instance.MouseTextHackZoom(string.Empty);
                }
            }

            public override void LeftDoubleClick(UIMouseEvent evt)
            {
                base.LeftDoubleClick(evt);
                if (IsHoveringSide() == HoverSide.Center && moveProgress == 0)
                {
                    if (FargowiltasSouls.RecipeBrowserQueryItemKey is string queryKey && FargowiltasSouls.RecipeBrowserPlayer is ModPlayer recipeBrowserPlayer)
                    {
                        PlayerInput.Triggers.JustPressed.KeyStatus[queryKey] = true;
                        recipeBrowserPlayer.ProcessTriggers(PlayerInput.Triggers.JustPressed);
                    }
                }
            }

            private enum HoverSide
            {
                None = -2,
                Left = -1,
                Center = 0,
                Right = 1,
            }

            HoverSide IsHoveringSide()
            {
                if (!ContainsPoint(Main.MouseScreen))
                    return HoverSide.None;

                Vector2 pos = Main.MouseScreen - GetOuterDimensions().Position();
                if (pos.X < 0.4f * GetOuterDimensions().Width)
                    return HoverSide.Left;
                if (pos.X > 0.6f * GetOuterDimensions().Width)
                    return HoverSide.Right;

                return HoverSide.Center;
            }

            public override void Update(GameTime gameTime)
            {
                base.Update(gameTime);

                if (moveProgress > 0)
                    moveProgress--;
                else if (moveProgress < 0)
                    moveProgress++;

                if (moveProgress > 0)
                    moveProgress--;
                else if (moveProgress < 0)
                    moveProgress++;

                if (IsHoveringSide() == HoverSide.Right) // right hover
                {
                    if (hoverTimer < 0)
                        hoverTimer = 0;
                    hoverTimer++;
                }
                else if (IsHoveringSide() == HoverSide.Left)
                {
                    if (hoverTimer > 0)
                        hoverTimer = 0;
                    hoverTimer--;
                }
                else
                    hoverTimer = 0;

                if (moveProgress != 0)
                    hoverTimer = 0;

                if (ContainsPoint(Main.MouseScreen) && moveProgress == 0)
                {
                    if (Main.mouseLeft)
                        TryChangeIndex();
                    else if (PlayerInput.ScrollWheelDelta > 0 && index < accs.Count - 1)
                    {
                        index += 1;
                        SoundEngine.PlaySound(SoundID.MenuTick);
                        moveProgress = 15;
                        hoverTimer = 0;
                    }
                    else if (PlayerInput.ScrollWheelDelta < 0 && index > 0)
                    {
                        index -= 1;
                        SoundEngine.PlaySound(SoundID.MenuTick);
                        moveProgress = -15;
                        hoverTimer = 0;
                    }
                }
            }

            public override void LeftClick(UIMouseEvent evt)
            {
                //TryChangeIndex();
                base.LeftClick(evt);
            }

            void TryChangeIndex()
            {
                int moveTime = 15;
                if (moveProgress != 0)
                    return;

                if (IsHoveringSide() == HoverSide.Right)
                {
                    // go right
                    if (index < accs.Count - 1)
                    {
                        ChangeIndex(index + 1, moveTime);
                    }
                }
                else if (IsHoveringSide() == HoverSide.Left)
                {
                    // go left
                    if (index > 0)
                    {
                        ChangeIndex(index - 1, -moveTime);
                    }
                }

                void ChangeIndex(int index, int moveProgress)
                {
                    this.index = index;
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    this.moveProgress = moveProgress;
                    hoverTimer = 0;
                }
            }
        }
    }
}
