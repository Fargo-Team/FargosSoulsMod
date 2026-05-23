using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Boss
{
    public class MutantAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "BossAchievements");

        public override int Index => 10;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Slayer);

            AddNPCKilledCondition("MutantKillCondition", ModContent.NPCType<MutantBoss>());
        }

        public override Position GetDefaultPosition() => new After("CHAMPION_OF_TERRARIA");
        public override Position GetAdvisorPosition() => new After("CHAMPION_OF_TERRARIA");

        public override IEnumerable<Position> GetModdedConstraints()
        {
            yield return new After(ModContent.GetInstance<AbominationnAchievement>());
        }
    }
}
