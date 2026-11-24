using Fargowiltas.Content.UI;
 
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.UI;
using FargowiltasSouls.Content.UI.ActiveSkills;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Content.UI.SoulToggler;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.GameInput;

namespace FargowiltasSouls.Core.ModPlayers
{
    public partial class FargoSoulsPlayer
    {
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            bool stunned = Player.GetCooldown<SpectreEffect>() > 0 || Player.CCed || NoUsingItems > 0;

            var keys = FargowiltasSouls.ActiveSkillKeys;
            for (int i = 0; i < keys.Length; i++)
            {
                AccessoryEffectPlayer aPlayer = Player.AccessoryEffects();

                var key = keys[i];
                var skill = ActiveSkills[i];
                if (skill == null || !aPlayer.Equipped(skill) || !aPlayer.Active(skill))
                    continue;
                if (key.JustPressed)
                    skill.ActiveSkillJustPressed(Player, stunned);
                if (key.Current)
                    skill.ActiveSkillHeld(Player, stunned);
                if (key.JustReleased)
                    skill.ActiveSkillJustReleased(Player, stunned);
            }

            #region ignores stuns

            if (FargowiltasSouls.ActiveSkillMenuKey.JustPressed && Player.whoAmI == Main.myPlayer)
                CombinedUI.ToggleUI<ActiveSkillUI>();

            if (FargowiltasSouls.SoulToggleKey.JustPressed && Player.whoAmI == Main.myPlayer)
                CombinedUI.ToggleUI<SoulTogglerUI>();

            if (Mash)
            {
                Player.doubleTapCardinalTimer[0] = 0;
                Player.doubleTapCardinalTimer[1] = 0;
                Player.doubleTapCardinalTimer[2] = 0;
                Player.doubleTapCardinalTimer[3] = 0;

                float increment = 1;
                increment += FramesSinceLastMash / 7f;

                if (triggersSet.Up)
                {
                    if (!MashPressed[0])
                    {
                        MashCounter += increment;
                        FramesSinceLastMash = 0;
                    }
                    MashPressed[0] = true;
                }
                else
                    MashPressed[0] = false;

                if (triggersSet.Left)
                {
                    if (!MashPressed[1])
                    {
                        MashCounter += increment;
                        FramesSinceLastMash = 0;
                    }
                    MashPressed[1] = true;
                }
                else
                    MashPressed[1] = false;

                if (triggersSet.Right)
                {
                    if (!MashPressed[2])
                    {
                        MashCounter += increment;
                        FramesSinceLastMash = 0;
                    }
                    MashPressed[2] = true;
                }
                else
                    MashPressed[2] = false;

                if (triggersSet.Down)
                {
                    if (!MashPressed[3])
                    {
                        MashCounter += increment;
                        FramesSinceLastMash = 0;
                    }
                    MashPressed[3] = true;
                }
                else
                    MashPressed[3] = false;
                if (FramesSinceLastMash < 30)
                    FramesSinceLastMash++;
            }

            if (PrecisionSeal)
            {
                if (ClientConfig.Instance.PrecisionSealIsHold)
                    PrecisionSealNoDashNoJump = FargowiltasSouls.PrecisionSealKey.Current;
                else
                {
                    if (FargowiltasSouls.PrecisionSealKey.JustPressed)
                        PrecisionSealNoDashNoJump = !PrecisionSealNoDashNoJump;
                }
            }
            else
                PrecisionSealNoDashNoJump = false;

            if (PrecisionSealNoDashNoJump)
            {
                Player.doubleTapCardinalTimer[2] = 0;
                Player.doubleTapCardinalTimer[3] = 0;
            }

            #endregion

            if (stunned)
            {
                return;
            }

            #region blocked by stuns

            if (Player.HasEffect<FreezingLungsKeyEffect>())
            {
                Player.IncrementCooldownTowards<FreezingLungsKeyEffect>(-1, 0);
                if (Player.whoAmI == Main.myPlayer)
                    CooldownBarManager.Activate("FreezingLungsCooldown", FargoTexture.Content.Items.Accessories.Eternity.FreezingLungs.Asset.Value, Color.LightBlue,
                        () => Main.LocalPlayer.GetCooldown<FreezingLungsKeyEffect>() / (60f * 20), new(0, 2), true, activeFunction: Main.LocalPlayer.HasEffect<FreezingLungsKeyEffect>, animationFrames: 7);
            }

            #endregion
        }
    }
}
