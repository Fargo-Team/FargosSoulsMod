using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.SoulToggler
{
    internal class SoulTogglerSetting : UIElement
    {
        int timeSinceHover;

        public SoulTogglerSetting()
        {
            timeSinceHover = 0;

            Height.Set(50f, 0f);
        }

        public static string BaseTexturePath => "UI/Toggler";

        public virtual string Texture => "Extra_Attack_Toggle";

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            string path = FargoAssets.GetAssetString(BaseTexturePath, Texture);

            Asset<Texture2D> text = ModContent.Request<Texture2D>(Texture, AssetRequestMode.ImmediateLoad);

            int textureIndex = IsActive ? 1 : 0;
            Rectangle frame = text.Frame(1, 2, 0, textureIndex);
            if (ContainsPoint(Main.MouseScreen))
            {
                if (Parent.Parent.Parent is SoulTogglerUI ui)
                {
                    ui.SettingText.SetText(HoverText);
                }

                timeSinceHover++;

                var blackTile = TextureAssets.MagicPixel;
                if (!blackTile.IsLoaded)
                {
                    return;
                }

                float radius = MathHelper.Min(25 + 0.5f * timeSinceHover, 35);
                Color color = Color.Yellow;

                ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.UIGlowShader");
                shader.TrySetParameter("timer", Main.GlobalTimeWrappedHourly);
                shader.TrySetParameter("radius", radius);
                shader.TrySetParameter("gapWidth", MathHelper.PiOver4 / 2f);
                shader.TrySetParameter("gapCount", 6);
                shader.TrySetParameter("anchorPoint", GetDimensions().Center());
                shader.TrySetParameter("spinSpeed", 30f);
                shader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
                shader.TrySetParameter("opacity", 1f);
                shader.TrySetParameter("color", color.ToVector4());

                RasterizerState rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, rasterizerState, shader.WrappedEffect, Main.UIScaleMatrix);
                Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
                Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);
            }
            else
            {
                timeSinceHover = 0;
            }
            spriteBatch.Draw(text.Value, GetDimensions().Center(), frame, Color.White, 0f, text.Size() / 2f, 1f, SpriteEffects.None, 0f);

            base.DrawSelf(spriteBatch);
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);
            OnToggle();
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            base.MouseOver(evt);
        }

        public override void MouseOut(UIMouseEvent evt)
        {
            if (Parent != null && Parent.Parent.Parent is SoulTogglerUI ui)
            {
                ui.SettingText.SetText("");
            }
            base.MouseOut(evt);
        }

        public virtual string HoverText => "";
        public virtual bool IsActive => false;

        public virtual void OnToggle()
        {

        }
    }

    internal class ToggleTabsSetting : SoulTogglerSetting
    {
        public override string Texture => "Expand_Collapse_Toggle";

        private Action toggleFunc;
        internal ToggleTabsSetting(Action func)
        {
            this.toggleFunc = func;
        }

        public override void OnToggle()
        {
            toggleFunc.Invoke();
        }

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs;

        public override string HoverText => !IsActive ? "Open All Tabs" : "Close All Tabs";
    }

    internal class ToggleMinions : SoulTogglerSetting
    {
        public override string Texture => "Minion_Toggle";

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler_MinionsDisabled = !modPlayer.Toggler_MinionsDisabled;
            SoundStyle soundID = modPlayer.Toggler_MinionsDisabled ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => "Toggle Minions";

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_MinionsDisabled;
    }

    internal class ToggleGalacticMinions : SoulTogglerSetting
    {
        public override string Texture => "Minion_Toggle";

        AccessoryEffect Effect;

        public ToggleGalacticMinions(AccessoryEffect effect)
        {
            this.Effect = effect;
        }

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler.Toggles[Effect].ToggleBool = !modPlayer.Toggler.Toggles[Effect].ToggleBool;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                modPlayer.SyncToggle(Effect);

            SoundStyle soundID = modPlayer.Toggler.Toggles[Effect].ToggleBool ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => "Toggle Minions For Damage";

        public override bool IsActive => Main.LocalPlayer.FargoSouls().GalacticMinionsDeactivated;
    }

    internal class ToggleExtraAttacks : SoulTogglerSetting
    {
        public override string Texture => "Extra_Attack_Toggle";

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler_ExtraAttacksDisabled = !modPlayer.Toggler_ExtraAttacksDisabled;
            SoundStyle soundID = modPlayer.Toggler_ExtraAttacksDisabled ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => "Toggle Extra Attacks";

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_ExtraAttacksDisabled;
    }

    internal class ToggleExtraJumps : SoulTogglerSetting
    {
        public override string Texture => "Extra_Jumps_Toggle";

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler_ExtraJumpsDisabled = !modPlayer.Toggler_ExtraJumpsDisabled;
            SoundStyle soundID = modPlayer.Toggler_ExtraJumpsDisabled ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => "Toggle Extra Jumps";

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_ExtraJumpsDisabled;
    }
}
