using FargowiltasSouls.Assets.Textures;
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

namespace FargowiltasSouls.Content.Achievements
{
    public class MasochistCompletionAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "SoulsAchievements");

        public override int Index => 8;

        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Challenger);
            Condition = AddCondition("MasochistCompletionCondition");

            AchievementsHelper.OnNPCKilled += NPCKilledListener;
        }

        public override void Unload()
        {
            AchievementsHelper.OnNPCKilled -= NPCKilledListener;
        }

        private void NPCKilledListener(Player player, short npcId)
        {
            if (player.whoAmI != Main.myPlayer)
                return;

            if (!WorldSavingSystem.MasochistModeReal)
                return;
            

            if (npcId == ModContent.NPCType<MutantBoss>())
            {
                Condition.Complete();
            }            
        }
    }
}
