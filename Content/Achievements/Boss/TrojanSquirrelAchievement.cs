using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using Terraria.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Boss
{
    public class TrojanSquirrelAchievement : ModAchievement
    {

        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "BossAchievements");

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
