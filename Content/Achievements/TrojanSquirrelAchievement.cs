using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements
{
    public class TrojanSquirrelAchievement : ModAchievement
    {

        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "SoulsAchievements");

        public override int Index => 2;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Slayer);

            AddNPCKilledCondition("TrojanSquirrelKillCondition", ModContent.NPCType<TrojanSquirrel>());
        }

        public override Position GetDefaultPosition() => new Before("EYE_ON_YOU");

        public override Position GetAdvisorPosition() => new Before("EYE_ON_YOU");
    }
}
