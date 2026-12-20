
using FargowiltasSouls.Content.Achievements.Obtainment;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Gameplay
{
    public class ReviveAchievement : ModAchievement
    {
        public override string TextureName => FargoTexture.Content.Achievements.GameplayAchievements.KEY;

        public override int Index => 0;
        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Challenger);

            Condition = AddCondition("ReviveCondition");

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
            if (!ContentSamples.NpcsByNetId.TryGetValue(npcId, out NPC sample) || !sample.boss)
                return;

            if (player.TryGetModPlayer(out ReviveAchievementPlayer revivePlayer) && revivePlayer.hasRevived)
                Condition.Complete();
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
            if (!Main.CurrentFrameFlags.AnyActiveBossNPC)
                hasRevived = false;
        }
        public override void UpdateDead()
        {
            hasRevived = false;
        }
    }
}
