/*
using FargowiltasSouls.Content.Items.Accessories.Souls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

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
            On_UIAchievementListItem.UpdateIconFrame += On_UIAchievementListItem_UpdateIconFrame;
        }

        public int frameCounter, frame;
        private void On_UIAchievementListItem_UpdateIconFrame(On_UIAchievementListItem.orig_UpdateIconFrame orig, UIAchievementListItem self)
        {
            if (Achievement.Name != "FargowiltasSouls/SoulOfEternityAchievement" || self._achievement != Achievement)
            {
                orig(self);
                return;
            }

            
            if (Achievement.IsCompleted)
            {   
                if (Main.hasFocus)
                {
                    if (frameCounter++ >= 7)
                    {
                        frameCounter = 0;
                        if (frame++ >= 5)
                            frame = 0;
                    }
                }
                self._iconFrame = new(0, 64 * frame, 64, 64);
                if (self._achievementIcon != null)
                    self._achievementIcon.SetFrame(self._iconFrame);
            }
            else
                self._iconFrame = self._iconFrameLocked;

            //Main.NewText(frame);
            //orig(self);
        }
    }
}
*/