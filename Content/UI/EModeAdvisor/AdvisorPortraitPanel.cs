using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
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
            Left.Set(14 + 300 + 26 + 120 + 6, 0);
            Width.Set(210, 0);
            Height.Set(170, 0);
            SetPadding(0);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Asset<Texture2D> texture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI/Advisor", "AdvisorPortraitBase"));
            Rectangle frame = texture.Frame();
            spriteBatch.Draw(texture.Value, GetInnerDimensions().Center(), frame, Color.White, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
        }

        public void CreatePortrait()
        {
            RemoveAllChildren();
            this.bestiaryEntry = entry.NPCType >= 0 ? BestiaryDatabaseNPCsPopulator.FindEntryByNPCID(entry.NPCType) : null;

            if (bestiaryEntry != null)
            {
                // have to manually calculate the size because this game SUCKS SO BAD DUDE
                float width = 180f;
                string _text = entry.GetEntryNameText();
                float scale = ChatManager.GetStringSize(FontAssets.MouseText.Value, _text, Vector2.One).X;
                scale = scale > width ? width / scale : 1f;
                var title = new UIText(_text, scale, false)
                {
                    Top = new StyleDimension(0, 0),
                    Width = new StyleDimension(210f, 0f),
                    HAlign = 0.5f,
                    TextOriginX = 0.5f,
                    TextOriginY = 0.5f
                };

                var picture = ProvideUIElement(new BestiaryUICollectionInfo() with { OwnerEntry = bestiaryEntry, UnlockState = BestiaryEntryUnlockState.CanShowPortraitOnly_1 });
                picture.HAlign = 0.5f;
                picture.Left.Set(0, 0f);
                Append(picture);

                Append(title);

                // mutant medal
                if (entry.IsDowned())
                {
                    var medal = new MutantMedal();
                    medal.Top.Set(130, 0f);
                    Append(medal);
                }
            }
        }


        // EVIL ASS vanilla draw code like seriously who came up with this GRAHAHASJHSAIGFOGEJSNAJ
        private UIElement ProvideUIElement(BestiaryUICollectionInfo info)
        {
            UIElement uIElement = new UIElement
            {
                Width = new StyleDimension(210f, 0f),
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
                Vector2 pos = GetOuterDimensions().Position() + new Vector2(GetDimensions().Width * 0.5f, GetDimensions().Height * 0.17f).Floor();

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


        private class MutantMedal : UIElement
        {
            int timer;
            internal MutantMedal()
            {
                timer = 0;
                OverrideSamplerState = SamplerState.PointWrap;

                // texture size
                Width = new StyleDimension(36, 0f);
                Height = new StyleDimension(42, 0f);

                HAlign = 0.5f;
            }

            public override void Update(GameTime gameTime)
            {
                timer++;
                base.Update(gameTime);
            }

            public override void MouseOver(UIMouseEvent evt)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);

                base.MouseOver(evt);
            }

            float scale = 1f;
            private static Asset<Texture2D> medalTexture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI", "MutantMedal"));
            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                base.DrawSelf(spriteBatch);

                DrawGlow(spriteBatch);

                float progress = MathHelper.Clamp(timer / 20f, 0f, 1f);
                scale = 1.2f - (0.2f * progress);


                if (ContainsPoint(Main.MouseScreen))
                {
                    scale += 0.1f;
                    UICommon.TooltipMouseText($"[c/{FargowiltasSouls.EModeColor().Hex3()}:{EModeAdvisorUI.GetText("Defeated")}]");
                }

                Color drawColor = Color.Lerp(Color.Black with { A = 0 }, Color.White, progress);
                Vector2 pos = GetDimensions().Center().Floor();
                Rectangle frame = medalTexture.Frame();
                spriteBatch.Draw(medalTexture.Value, pos, frame, drawColor, 0f, frame.Size() / 2, scale, SpriteEffects.None, 0f);

                if (progress == 1)
                    DrawSparkles(spriteBatch);
            }

            static Asset<Texture2D> sparkleTexture = Main.Assets.Request<Texture2D>("Images/Projectile_79");
            void DrawSparkles(SpriteBatch spriteBatch)
            {
                float timerInterval = timer % 250;

                Vector2 center = GetInnerDimensions().Center() - 5 * scale * Vector2.UnitY;
                Rectangle frame = sparkleTexture.Frame();


                DrawSparkle(center - 7 * scale * Vector2.One, 120, 180, 0.3f);
                DrawSparkle(center + new Vector2(9, 0) * scale, 150, 200, 0.2f);
                DrawSparkle(center + new Vector2(-6, 7) * scale, 180, 240, 0.15f);

                void DrawSparkle(Vector2 pos, float min, float max, float size)
                {
                    if (timerInterval < min || timerInterval > max) return;

                    float scale = MathF.Sin(MathHelper.Pi * ((timerInterval - min) / (max - min)));
                    spriteBatch.Draw(sparkleTexture.Value, pos, frame, Color.White, 0f, frame.Size() / 2, size * scale, SpriteEffects.None, 0f);
                }
            }

            // Glow shader
            private WrapperShaderData<ShaderEffect.UI.UIGlowShader.Parameters> UIGlowShader;
            void DrawGlow(SpriteBatch spriteBatch)
            {
                float progress = MathHelper.Clamp(timer / 30f, 0f, 1f);
                Color color = Color.White;

                Vector2 pos = GetInnerDimensions().Center() - 5 * scale * Vector2.UnitY;
                float radius = 30 * scale;

                var blackTile = TextureAssets.MagicPixel;
                if (!blackTile.IsLoaded)
                {
                    return;
                }

                float opacity = progress * 0.75f;


                UIGlowShader ??= ShaderEffect.UI.UIGlowShader.CreateAutoloadPass();
                UIGlowShader.Parameters.timer = timer;
                UIGlowShader.Parameters.radius = radius;
                UIGlowShader.Parameters.gapWidth = MathHelper.PiOver4 / 2f;
                UIGlowShader.Parameters.gapCount = 6;
                UIGlowShader.Parameters.anchorPoint = pos;
                UIGlowShader.Parameters.spinSpeed = 1f;
                UIGlowShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
                UIGlowShader.Parameters.opacity = opacity;
                UIGlowShader.Parameters.color = color.ToVector4();

                RasterizerState rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, rasterizerState, UIGlowShader.Shader, Main.UIScaleMatrix);

                UIGlowShader.Apply();
                Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
                Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);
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
                    var altPhoto = new AdvisorPortraitPhoto(BestiaryDatabaseNPCsPopulator.FindEntryByNPCID(alt), advEntry.IsUnlocked()) { shouldDraw = false };
                    photos.Add(altPhoto);
                    uIElement.Append(altPhoto);
                }
            }
            base.Append(uIElement);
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

        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            base.DrawChildren(spriteBatch);

            Asset<Texture2D> portraitFront = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI/Advisor", "AdvisorPortraitFront"));
            Rectangle pFrame = portraitFront.Frame();
            spriteBatch.Draw(portraitFront.Value, GetInnerDimensions().Center() + new Vector2(-2, 0), pFrame, Color.White * 0.85f, 0f, pFrame.Size() / 2f, 1f, SpriteEffects.None, 0f);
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
