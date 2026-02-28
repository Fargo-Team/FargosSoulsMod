using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI.Elements;
using Terraria.Graphics.Effects;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;
using Terraria.UI.Chat;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{
    public class AdvisorPortraitPanel : UIPanel
    {
        public readonly AdvisorEntry entry;
        BestiaryEntry? bestiaryEntry;
        List<AdvisorEntry> equalEntries;
        public AdvisorPortraitPanel(AdvisorEntry entry)
        {
            this.entry = entry;
            equalEntries = AdvisorEntryManager.GetEquivalentEntries(entry);

            Top.Set(14, 0);
            Left.Set(300 + 6 + 120 + 6 + 6, 0);
            Width.Set(200, 0);
            Height.Set(170, 0);
            SetPadding(0);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            //base.DrawSelf(spriteBatch);
        }

        public void CreatePortrait()
        {
            RemoveAllChildren();
            this.bestiaryEntry = entry.NPCType >= 0 ? BestiaryDatabaseNPCsPopulator.FindEntryByNPCID(entry.NPCType) : null;

            if (bestiaryEntry != null)
            {
                // have to manually calculate the size because this game SUCKS SO BAD DUDE
                string _text = entry.GetEntryNameText();
                float scale = ChatManager.GetStringSize(FontAssets.MouseText.Value, _text, Vector2.One).X;
                scale = scale > 200f ? 200f / scale : 1f;
                var title = new UIText(_text, scale)
                {
                    Top = new StyleDimension(6, 0),
                    Width = new StyleDimension(200f, 0f),
                    HAlign = 0.5f,
                    TextOriginX = 0.5f,
                    TextOriginY = 0.5f
                };
                Append(title);

                var picture = ProvideUIElement(new BestiaryUICollectionInfo() with { OwnerEntry = bestiaryEntry, UnlockState = BestiaryEntryUnlockState.CanShowPortraitOnly_1 });
                Append(picture);
            }
        }

        private CalculatedStyle GetDimensionsBasedOnParentDimensions(UIElement child, CalculatedStyle parentDimensions)
        {
            Main.NewText($"start: {child.Width.Pixels}");
            CalculatedStyle result = default(CalculatedStyle);
            result.X = child.Left.GetValue(parentDimensions.Width) + parentDimensions.X;
            result.Y = child.Top.GetValue(parentDimensions.Height) + parentDimensions.Y;
            Main.NewText($"container: {parentDimensions.Width}");
            Main.NewText($"minPixels: {child.MinWidth.Pixels}, minPrecent: {child.MinWidth.Precent}");
            float value = child.MinWidth.GetValue(parentDimensions.Width);
            float value2 = child.MaxWidth.GetValue(parentDimensions.Width);
            Main.NewText($"min: {value}, max: {value2}");
            float value3 = child.MinHeight.GetValue(parentDimensions.Height);
            float value4 = child.MaxHeight.GetValue(parentDimensions.Height);
            result.Width = MathHelper.Clamp(child.Width.GetValue(parentDimensions.Width), value, value2);
            result.Height = MathHelper.Clamp(child.Height.GetValue(parentDimensions.Height), value3, value4);
            result.Width += child.MarginLeft + child.MarginRight;
            result.Height += child.MarginTop + child.MarginBottom;
            result.X += parentDimensions.Width * child.HAlign - result.Width * child.HAlign;
            result.Y += parentDimensions.Height * child.VAlign - result.Height * child.VAlign;
            return result;
        }



        private UIElement ProvideUIElement(BestiaryUICollectionInfo info)
        {
            UIElement uIElement = new UIElement
            {
                Width = new StyleDimension(200f, 0f),
                Height = new StyleDimension(112f, 0f),
                Top = new StyleDimension(30f, 0),
                Left = new StyleDimension(0f, 0)
            };
            uIElement.SetPadding(0f);
            BestiaryEntry bestiaryEntry = new BestiaryEntry();
            Asset<Texture2D> portraitBackgroundAsset = null;
            Color portraitColor = Color.White;
            bestiaryEntry.Icon = info.OwnerEntry.Icon.CreateClone();
            bestiaryEntry.UIInfoProvider = info.OwnerEntry.UIInfoProvider;
            List<IBestiaryBackgroundOverlayAndColorProvider> list = new List<IBestiaryBackgroundOverlayAndColorProvider>();
            bool flag = info.UnlockState > BestiaryEntryUnlockState.NotKnownAtAll_0;
            if (flag)
            {
                List<IBestiaryInfoElement> list2 = new List<IBestiaryInfoElement>();
                IEnumerable<IBestiaryBackgroundImagePathAndColorProvider> source = info.OwnerEntry.Info.OfType<IBestiaryBackgroundImagePathAndColorProvider>();
                IEnumerable<IPreferenceProviderElement> preferences = info.OwnerEntry.Info.OfType<IPreferenceProviderElement>();
                IEnumerable<IBestiaryBackgroundImagePathAndColorProvider> enumerable = source.Where((IBestiaryBackgroundImagePathAndColorProvider provider) => preferences.Any((IPreferenceProviderElement preference) => preference.Matches(provider)));
                bool flag2 = false;
                foreach (IBestiaryBackgroundImagePathAndColorProvider item in enumerable)
                {
                    Asset<Texture2D> backgroundImage = item.GetBackgroundImage();
                    if (backgroundImage != null)
                    {
                        portraitBackgroundAsset = backgroundImage;
                        flag2 = true;
                        Color? backgroundColor = item.GetBackgroundColor();
                        if (backgroundColor.HasValue)
                        {
                            portraitColor = backgroundColor.Value;
                        }
                        break;
                    }
                }
                foreach (IBestiaryInfoElement item2 in info.OwnerEntry.Info)
                {
                    if (item2 is IBestiaryBackgroundImagePathAndColorProvider bestiaryBackgroundImagePathAndColorProvider)
                    {
                        Asset<Texture2D> backgroundImage2 = bestiaryBackgroundImagePathAndColorProvider.GetBackgroundImage();
                        if (backgroundImage2 == null)
                        {
                            continue;
                        }
                        if (!flag2)
                        {
                            portraitBackgroundAsset = backgroundImage2;
                        }
                        Color? backgroundColor2 = bestiaryBackgroundImagePathAndColorProvider.GetBackgroundColor();
                        if (backgroundColor2.HasValue)
                        {
                            portraitColor = backgroundColor2.Value;
                        }
                    }
                    if (!flag2 && item2 is IBestiaryBackgroundOverlayAndColorProvider bestiaryBackgroundOverlayAndColorProvider && bestiaryBackgroundOverlayAndColorProvider.GetBackgroundOverlayImage() != null)
                    {
                        list2.Add(item2);
                    }
                }
                list.AddRange(from x in list2.OrderBy(GetSortingValueForElement)
                              select x as IBestiaryBackgroundOverlayAndColorProvider);
            }
            if (!entry.IsUnlocked())
            {
                portraitBackgroundAsset = null;
                list.Clear();
            }
            var element = new AdvisorPortraitFrame(bestiaryEntry, portraitBackgroundAsset, portraitColor, list, entry)
            {
                Left = new StyleDimension(0f, 0f),
                HAlign = 0.5f
            };
            uIElement.Append(element);
            return uIElement;
        }

        private float GetSortingValueForElement(IBestiaryInfoElement element)
        {
            if (element is IBestiaryBackgroundOverlayAndColorProvider bestiaryBackgroundOverlayAndColorProvider)
            {
                return bestiaryBackgroundOverlayAndColorProvider.DisplayPriority;
            }
            return 0f;
        }

        Asset<Texture2D> swapIcon = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/UI/SwapIcon");
        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            base.DrawChildren(spriteBatch);

            if (entry.IsUnlocked() && equalEntries.Count > 0)
            {
                Vector2 pos = GetOuterDimensions().Position() + new Vector2(GetOuterDimensions().Width * 0.5f, GetOuterDimensions().Height * 0.8f);

                Rectangle frame = swapIcon.Frame();
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, new RasterizerState { CullMode = CullMode.None, ScissorTestEnable = true }, null, Main.UIScaleMatrix);
                spriteBatch.Draw(swapIcon.Value, pos, frame, Color.White, 0f, frame.Size() / 2, 1f, SpriteEffects.None, 0f);
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.None, new RasterizerState { CullMode = CullMode.None, ScissorTestEnable = true }, null, Main.UIScaleMatrix);

                if (Main.MouseScreen.Distance(pos) <= 20)
                {
                    string text = Language.GetTextValue("Mods.FargowiltasSouls.UI.EModeAdvisor.EqualEntry");
                    foreach (var ent in equalEntries)
                        text += $"\n> {ent.GetEntryNameText()}";
                    UICommon.TooltipMouseText(text);
                }
            }
        }
    }

    internal class AdvisorPortraitFrame : UIElement
    {
        int photoTimer;
        int photoIndex;
        List<AdvisorPortraitPhoto> photos;
        public BestiaryEntry Entry { get; private set; }
        AdvisorEntry advEntry;

        public AdvisorPortraitFrame(BestiaryEntry entry, Asset<Texture2D> portraitBackgroundAsset, Color portraitColor, List<IBestiaryBackgroundOverlayAndColorProvider> overlays, AdvisorEntry advEntry)
        {
            this.advEntry = advEntry;
            this.Entry = entry;
            Left.Set(0f, 0f);
            Height.Set(112f, 0f);
            Width.Set(193f, 0f);
            HAlign = 0.5f;
            SetPadding(0f);
            UIElement uIElement = new UIElement
            {
                Width = new StyleDimension(-4f, 1f),
                Height = new StyleDimension(-4f, 1f),
                IgnoresMouseInteraction = true,
                OverflowHidden = true,
                HAlign = 0.5f,
                VAlign = 0.5f
            };
            uIElement.SetPadding(0f);
            if (portraitBackgroundAsset != null)
            {
                uIElement.Append(new UIImage(portraitBackgroundAsset)
                {
                    HAlign = 0.5f,
                    VAlign = 0.5f,
                    ScaleToFit = true,
                    Width = new StyleDimension(0f, 1f),
                    Height = new StyleDimension(0f, 1f),
                    Color = portraitColor
                });
            }
            for (int i = 0; i < overlays.Count; i++)
            {
                Asset<Texture2D> backgroundOverlayImage = overlays[i].GetBackgroundOverlayImage();
                Color? backgroundOverlayColor = overlays[i].GetBackgroundOverlayColor();
                uIElement.Append(new UIImage(backgroundOverlayImage)
                {
                    HAlign = 0.5f,
                    VAlign = 0.5f,
                    ScaleToFit = true,
                    Width = new StyleDimension(0f, 1f),
                    Height = new StyleDimension(0f, 1f),
                    Color = (backgroundOverlayColor.HasValue ? backgroundOverlayColor.Value : Color.Lerp(Color.White, portraitColor, 0.5f))
                });
            }
            var element = new AdvisorPortraitPhoto(entry, advEntry.IsUnlocked()) { shouldDraw = true };
            photos = [element];
            photoTimer = 0;
            photoIndex = 0;
            uIElement.Append(element);
            if (advEntry.IsUnlocked())
            {
                foreach (var alt in advEntry.AltNPCTypes)
                {
                    Main.NewText(alt);
                    var altPhoto = new AdvisorPortraitPhoto(BestiaryDatabaseNPCsPopulator.FindEntryByNPCID(alt), advEntry.IsUnlocked()) { shouldDraw = false };
                    photos.Add(altPhoto);
                    uIElement.Append(altPhoto);
                }
            }
            base.Append(uIElement);
            base.Append(new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Portrait_Front"))
            {
                Left = new StyleDimension(0, 0),
                Top = new StyleDimension(0, 0),
                Width = new StyleDimension(0, 1),
                Height = new StyleDimension(0, 1),
                VAlign = 0.5f,
                HAlign = 0.5f,
                IgnoresMouseInteraction = true
            });
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (++photoTimer % 120 == 0)
            {
                photos[photoIndex].shouldDraw = false;
                if (++photoIndex >= photos.Count)
                    photoIndex = 0;
                photos[photoIndex].shouldDraw = true;
            }
        }
    }

    internal class AdvisorPortraitPhoto : UIElement
    {
        private BestiaryEntry _entry;
        bool unlocked;
        public bool shouldDraw = false;
        private BestiaryUICollectionInfo _collectionInfo;

        public AdvisorPortraitPhoto(BestiaryEntry entry, bool unlocked)
        {
            this.unlocked = unlocked;
            this._entry = entry;
            base.IgnoresMouseInteraction = true;
            base.OverrideSamplerState = Main.DefaultSamplerState;
            base.UseImmediateMode = true;
            base.Width.Set(0f, 1f);
            base.Height.Set(0f, 1f);
            this._collectionInfo = this._entry.UIInfoProvider.GetEntryUICollectionInfo();
            _collectionInfo.UnlockState = unlocked ? BestiaryEntryUnlockState.CanShowPortraitOnly_1 : BestiaryEntryUnlockState.NotKnownAtAll_0;
        }

        public override void Update(GameTime gameTime)
        {
            this._collectionInfo = this._entry.UIInfoProvider.GetEntryUICollectionInfo();
            _collectionInfo.UnlockState = unlocked ? BestiaryEntryUnlockState.CanShowPortraitOnly_1 : BestiaryEntryUnlockState.NotKnownAtAll_0;
            CalculatedStyle dimensions = base.GetDimensions();
            this._entry.Icon.Update(this._collectionInfo, dimensions.ToRectangle(), new EntryIconDrawSettings
            {
                iconbox = dimensions.ToRectangle(),
                IsPortrait = true,
                IsHovered = false
            });
            base.Update(gameTime);
        }

        Asset<Texture2D> lockedIcon = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Locked");
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (!shouldDraw) return;

            CalculatedStyle dimensions = base.GetDimensions();
            if (unlocked)
            {
                _entry.Icon.Draw(this._collectionInfo, spriteBatch, new EntryIconDrawSettings
                {
                    iconbox = dimensions.ToRectangle(),
                    IsPortrait = true,
                    IsHovered = false
                });
            }
            else
            {
                Texture2D value = lockedIcon.Value;
                spriteBatch.Draw(value, dimensions.Center(), null, Color.White * 0.5f, 0f, value.Size() / 2f, 1f, SpriteEffects.None, 0f);
            }
        }
    }
}
