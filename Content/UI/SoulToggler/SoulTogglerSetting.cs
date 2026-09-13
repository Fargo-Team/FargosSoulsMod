using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core;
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
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.SoulToggler
{
    public enum TogglerSettingState : byte
    {
        None = 0,
        GalacticMinions,
        Minions,
        Attacks,
        ExtraJumps,
        Default
    }

    internal class SoulTogglerSetting : UIElement
    {
        int timeSinceHover;

        public SoulTogglerSetting()
        {
            timeSinceHover = 0;

            OverrideSamplerState = SamplerState.LinearWrap;
            Height.Set(0f, 1f);
        }

        public Action<string> SetText;

        public static string BaseTexturePath => "UI/Toggler";

        public virtual string Texture => "Extra_Attack_Toggle";

        public virtual TogglerSettingState State => TogglerSettingState.Default;


        private WrapperShaderData<ShaderEffect.UI.UIGlowShader.Parameters> UIGlowShader;
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            string path = FargoAssets.GetAssetString(BaseTexturePath, Texture);

            Asset<Texture2D> text = ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);

            int textureIndex = IsActive ? 1 : 0;
            Rectangle frame = text.Frame(1, 2, 0, textureIndex);
            if (ContainsPoint(Main.MouseScreen) || Main.LocalPlayer.FargoSouls().Toggler_HoveredState == State)
            {
                SetText?.Invoke(HoverText);

                timeSinceHover++;

                var blackTile = TextureAssets.MagicPixel;
                if (!blackTile.IsLoaded)
                {
                    return;
                }

                float radius = MathHelper.Min(20 + 0.5f * timeSinceHover, 30);
                Color color = Color.Yellow;

                UIGlowShader ??= ShaderEffect.UI.UIGlowShader.CreateAutoloadPass();
                UIGlowShader.Parameters.timer = Main.GlobalTimeWrappedHourly;
                UIGlowShader.Parameters.radius = radius;
                UIGlowShader.Parameters.gapWidth = MathHelper.PiOver4 / 2f;
                UIGlowShader.Parameters.gapCount = 6;
                UIGlowShader.Parameters.anchorPoint = GetDimensions().Center();
                UIGlowShader.Parameters.spinSpeed = 30f;
                UIGlowShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
                UIGlowShader.Parameters.opacity = 1f;
                UIGlowShader.Parameters.color = color.ToVector4();

                RasterizerState rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, rasterizerState, UIGlowShader.Shader, Main.UIScaleMatrix);

                UIGlowShader.Apply();
                Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
                Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
                Main.spriteBatch.ResetToDefaultUI();
            }
            else
            {
                timeSinceHover = 0;
            }
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.UIScaleMatrix);
            spriteBatch.Draw(text.Value, GetDimensions().Center(), frame, Color.White, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
            spriteBatch.ResetToDefaultUI();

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
            base.MouseOut(evt);
        }

        public virtual string HoverText => "";
        public virtual bool IsActive => false;

        public virtual void OnToggle()
        {

        }

        public string GetEnableText()
        {
            string suffix = IsActive ? "Enable" : "Disable";
            return Language.GetTextValue($"Mods.FargowiltasSouls.Toggler.{suffix}");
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

        public override string HoverText => !IsActive ? Language.GetTextValue("Mods.FargowiltasSouls.Toggler.OpenTabs") : Language.GetTextValue("Mods.FargowiltasSouls.Toggler.CloseTabs");
    }

    internal class ToggleMinions : SoulTogglerSetting
    {
        public override string Texture => "Minion_Toggle";

        public override TogglerSettingState State => TogglerSettingState.Minions;

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler_MinionsDisabled = !modPlayer.Toggler_MinionsDisabled;
            SoundStyle soundID = modPlayer.Toggler_MinionsDisabled ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => Language.GetTextValue("Mods.FargowiltasSouls.Toggler.DisableAllMinionEffects", GetEnableText());

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_MinionsDisabled;
    }

    internal class ToggleGalacticMinions : SoulTogglerSetting
    {
        public override string Texture => "Minion_Toggle";

        AccessoryEffect Effect;

        public override TogglerSettingState State => TogglerSettingState.GalacticMinions;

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

        public override string HoverText => IsActive ? Language.GetTextValue("Mods.FargowiltasSouls.Toggler.MinionsDeactivatedEffect", GetEnableText()) : Language.GetTextValue("Mods.FargowiltasSouls.Toggler.MinionsDeactivatedEffect", GetEnableText());

        public override bool IsActive => Main.LocalPlayer.FargoSouls().GalacticMinionsDeactivated;
    }

    internal class ToggleExtraAttacks : SoulTogglerSetting
    {
        public override string Texture => "Extra_Attack_Toggle";

        public override TogglerSettingState State => TogglerSettingState.Attacks;

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler_ExtraAttacksDisabled = !modPlayer.Toggler_ExtraAttacksDisabled;
            SoundStyle soundID = modPlayer.Toggler_ExtraAttacksDisabled ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => Language.GetTextValue("Mods.FargowiltasSouls.Toggler.DisableAllAttackEffects", GetEnableText());

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_ExtraAttacksDisabled;
    }

    internal class ToggleExtraJumps : SoulTogglerSetting
    {
        public override string Texture => "Extra_Jumps_Toggle";

        public override TogglerSettingState State => TogglerSettingState.ExtraJumps;

        public override void OnToggle()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            modPlayer.Toggler_ExtraJumpsDisabled = !modPlayer.Toggler_ExtraJumpsDisabled;
            SoundStyle soundID = modPlayer.Toggler_ExtraJumpsDisabled ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);
        }

        public override string HoverText => Language.GetTextValue("Mods.FargowiltasSouls.Toggler.DisableAllExtraJumpEffects", GetEnableText());

        public override bool IsActive => Main.LocalPlayer.FargoSouls().Toggler_ExtraJumpsDisabled;
    }
}
