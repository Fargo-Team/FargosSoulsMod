using Fargowiltas.Content.UI;
 
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.Elements
{
    public class CooldownBarManager : FargoUI
    {
        public override int InterfaceIndex(List<GameInterfaceLayer> layers, int vanillaInventoryIndex) => vanillaInventoryIndex + 1;
        public override string InterfaceLayerName => "Fargos: Cooldown Bars";
        public static List<UICooldownBar> uiCooldownBars = [];
        public static CooldownBarManager Instance;
        public const int BarWidth = 130;
        public const int BarHeight = 58;
        public const int SpaceBetweenBars = 10;
        public override void OnLoad()
        {
            FargoUIManager.Open<CooldownBarManager>();
        }
        public static void Activate(string nameKey, Texture2D itemTexture, Color fillColor, Func<float> fillRatio, bool displayAtFull = false, int fadeDelay = 0, Func<bool> activeFunction = null, int animationFrames = 1)
        {
            if (!ClientConfig.Instance.CooldownBars)
                return;
            if (Instance.Children.Any(b => b is UICooldownBar cdBar && cdBar.Active && cdBar.NameKey == nameKey))
                return;

            float ratio = fillRatio.Invoke();

            if (ratio <= 0 || !displayAtFull && ratio >= 1 || !activeFunction.Invoke())
                return;

            activeFunction ??= () => true;

            float x = ClientConfig.Instance.CooldownBarsX;
            float y = ClientConfig.Instance.CooldownBarsY;
            int i = Instance.Children.Count();

            // If there's a free unused bar, transform it into the new bar
            if (Instance.Children.FirstOrDefault(b => b is UICooldownBar cdBar && !cdBar.Active) is UICooldownBar freeBar)
            {   
                freeBar.BarTexture ??= FargoTexture.UI.CooldownBar.Asset.Value;
                freeBar.FillTexture ??= FargoTexture.UI.CooldownBarFill.Asset.Value;
                freeBar.TicksTexture ??= FargoTexture.UI.CooldownBarTicks.Asset.Value;

                freeBar.Opacity = 0f;
                freeBar.Active = true;

                freeBar.NameKey = nameKey;
                freeBar.ItemTexture = itemTexture;
                freeBar.FillColor = fillColor;
                freeBar.FillRatio = fillRatio;
                freeBar.DisplayAtFull = displayAtFull;
                freeBar.FadeDelay = fadeDelay;
                freeBar.ActiveFunction = activeFunction;
                freeBar.AnimationFrames = animationFrames;
            }
            else
            {
                UICooldownBar newBar = new(nameKey, FargoTexture.UI.CooldownBar.Asset.Value, FargoTexture.UI.CooldownBarFill.Asset.Value, FargoTexture.UI.CooldownBarTicks.Asset.Value, itemTexture, fillColor, fillRatio, displayAtFull, fadeDelay, activeFunction, animationFrames);
                int nY = i;
                newBar.Left.Set(x, 0);
                newBar.Top.Set(y + nY * (SpaceBetweenBars + BarHeight), 0);
                Instance.Append(newBar);
            }
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
        public override void OnActivate()
        {
            Instance = this;
            base.OnActivate();
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!ClientConfig.Instance.CooldownBars)
                return;
            base.Draw(spriteBatch);
        }
    }
}
