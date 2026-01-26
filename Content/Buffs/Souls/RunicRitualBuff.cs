using System;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    /*public class RunicRitualBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs", "PlaceholderBuff");
        public const float Radius = 360000f;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
        public static void ResetFields(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.RunicRitualManaGoal = 0;
            modPlayer.RunicRitualManaStored = 0;
            modPlayer.RunicRitualTime = 0;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            FargoSoulsPlayer modPlayer = player.FargoSouls();
            ref int goal = ref modPlayer.RunicRitualManaGoal;
            ref int stored = ref modPlayer.RunicRitualManaStored;
            ref int time = ref modPlayer.RunicRitualTime;

            if (time >= 0)
            {
                time++;
                // do cool visuals here?

                double? enemyCount = null;
                for (int i = 0; i < Main.maxNPCs; i++) // also do visuals for these
                {
                    NPC nPC = Main.npc[i];
                    if (nPC.active && !nPC.friendly && nPC.Hostile() && !nPC.SpawnedFromStatue && !NPCID.Sets.ActsLikeTownNPC[nPC.type] && !NPCID.Sets.CountsAsCritter[nPC.type] && FargoSoulsUtil.Distance(player.Hitbox, nPC.Hitbox, false) < Radius)
                    {
                        enemyCount ??= 0;
                        enemyCount++;
                        int dust = Dust.NewDust(nPC.Center, 0, 0, ModContent.DustType<RitualDust>(), Scale: 1.5f);
                        if (dust.IsWithinBounds(Main.maxDust))
                        {
                            Main.dust[dust].customData = player;
                            //Main.dust[dust].velocity = (player.Center - Main.dust[dust].position) / 8f;
                        }
                        if (enemyCount >= 10)
                            break;
                    }
                }
                if (enemyCount != null)
                {// eases this down for consecutive enemies
                    enemyCount *= (enemyCount + 4) / (enemyCount * 5);
                }
                int subtract = (int)Math.Ceiling(modPlayer.RunicRitualManaGoal / 60d);
                if (player.CheckMana((int)Math.Ceiling(subtract / (enemyCount ?? 1)), pay: true, blockQuickMana: true)) // Works with mana cost reduction
                {
                    stored += subtract;
                    player.manaRegenDelay = (int)player.maxRegenDelay;
                }
                else
                {
                    time = -1;
                }

                if (time >= 60)
                {
                    goal = 0;
                    time = -1;
                }
            }
        }
        public override bool ReApply(Player player, int time, int buffIndex)
        {
            bool value = base.ReApply(player, time, buffIndex);
            if (!value && player.whoAmI == Main.myPlayer) // Just in case
            {
                ResetFields(player);
            }
            return value;
        }
        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            if (modPlayer.RunicRitualTime == -1)
            {
                string number = (1 + modPlayer.RunicRitualManaStored * RunicCandleEffect.RunicRitualMultiplier).ToString();
                int index = number.IndexOf(".");
                if (index != -1 && number.Length - index > 2)
                {// Only show 2 decimals
                    number = number[..(index + 3)];
                }
                tip = Language.GetTextValue($"Mods.FargowiltasSouls.Buffs.RunicRitualBuff.ProgressiveDescription", number);
                rare = 10;
            }
            else
            {
                tip = Language.GetTextValue($"Mods.FargowiltasSouls.Buffs.RunicRitualBuff.Description");
                rare = 5;
            }
        }
        public override bool RightClick(int buffIndex)
        {
            bool value = base.RightClick(buffIndex);
            if (value && Main.netMode != NetmodeID.Server) // Just in case
            {
                ResetFields(Main.LocalPlayer);
            }
            return value;
        }
    }*/
}