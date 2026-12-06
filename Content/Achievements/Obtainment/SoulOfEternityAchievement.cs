using FargowiltasSouls.Content.Items.Accessories.Souls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Content.Achievements.Obtainment
{
    public class SoulOfEternityAchievement : ModAchievement
    {
        public override string TextureName => FargoTexture.Content.Achievements.SoulOfEternityAchievement.KEY;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);

            AddItemCraftCondition(ModContent.ItemType<EternitySoul>());
        }

        public override void Load()
        {
            On_InGamePopups.AchievementUnlockedPopup.Update += DoPopupFrameIncrementing;
            On_InGamePopups.AchievementUnlockedPopup.DrawInGame += OverrideAchievementPopupFraming;
            On_UIAchievementListItem.UpdateIconFrame += EternitySoulAchievementDrawing;
        }

        private void DoPopupFrameIncrementing(On_InGamePopups.AchievementUnlockedPopup.orig_Update orig, InGamePopups.AchievementUnlockedPopup self)
        {   
            if (self._theAchievement.ModAchievement is not SoulOfEternityAchievement)
            {
                orig(self);
                return;
            }

            orig(self);

            if (Main.hasFocus)
            {
                if (popupFrameCounter++ >= 4)
                {
                    popupFrameCounter = 0;
                    popupFrame++;
                }
            }
            if (popupFrame >= 10)
                popupFrame = 0;
        }

        public int popupFrame, popupFrameCounter;
        private void OverrideAchievementPopupFraming(On_InGamePopups.AchievementUnlockedPopup.orig_DrawInGame orig, InGamePopups.AchievementUnlockedPopup self, Microsoft.Xna.Framework.Graphics.SpriteBatch sb, Vector2 bottomAnchorPosition)
        {
            if (self._theAchievement.ModAchievement is not SoulOfEternityAchievement)
            {
                orig(self, sb, bottomAnchorPosition);
                return;
            }

            orig(self, sb, bottomAnchorPosition);

            self._achievementIconFrame = new(0, 88 * popupFrame, 88, 88);
            self._achievementBorderTexture = FargoTexture.Content.Projectiles.Empty.Asset;
        }

        public int frameCounter, frame;
        private void EternitySoulAchievementDrawing(On_UIAchievementListItem.orig_UpdateIconFrame orig, UIAchievementListItem self)
        {
            if (self._achievement.ModAchievement is not SoulOfEternityAchievement)
            {
                orig(self);
                return;
            }

            if (Achievement.IsCompleted)
            {   
                if (Main.hasFocus)
                {
                    if (frameCounter++ >= 4)
                    {
                        frameCounter = 0;
                        frame++;
                    }
                }
                if (frame >= 10)
                    frame = 0;

                self._iconFrame = new(0, 88 * frame, 88, 88);
                self._achievementIcon?.Left.Set(-6, 0);
                self._achievementIcon?.Top.Set(-2, 0);
                self._achievementIconBorders?.ImageScale = 0;
                self._achievementIcon?.SetFrame(self._iconFrame);
            }
            else
            {
                self._iconFrame = new(88, 0, 88, 88);
                self._achievementIcon?.Left.Set(-6, 0);
                self._achievementIcon?.Top.Set(-2, 0);
                self._achievementIconBorders?.ImageScale = 1;
                self._achievementIcon?.SetFrame(self._iconFrame);
            }
        }
    }
}
