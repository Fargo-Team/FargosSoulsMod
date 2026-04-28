using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Achievements.Obtainment;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Gameplay
{
    public class ReviveAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "GameplayAchievements");

        public override int Index => 0;
        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Challenger);

            Condition = AddCondition("ReviveCondition");
        }

        public override Position GetDefaultPosition() => new Before("EYE_ON_YOU");
        public override IEnumerable<Position> GetModdedConstraints()
        {
            yield return new After(ModContent.GetInstance<EnchantmentAchievement>());
        }
    }

    public class ReviveAchievementPlayer : ModPlayer
    {
        public bool hasRevived = false;

        public override void PostUpdateMiscEffects()
        {
            Main.NewText(hasRevived);
            if (!Main.CurrentFrameFlags.AnyActiveBossNPC)
                hasRevived = false;
        }
        public override void UpdateDead()
        {
            hasRevived = false;
        }
    }
}
