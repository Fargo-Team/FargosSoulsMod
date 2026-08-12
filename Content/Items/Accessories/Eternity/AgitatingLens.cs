using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class AgitatingLens : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<AgitatingLensInstall>()];


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[ModContent.BuffType<BerserkedBuff>()] = true;

            player.AddEffect<AgitatingLensInstall>(Item);
            player.AddEffect<LensDashBoost>(Item);
        }
    }
    public class AgitatingLensInstall : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<AgitatingLens>();

        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (!player.HasBuff(ModContent.BuffType<BerserkerInstallBuff>()) && !player.HasBuff(ModContent.BuffType<BerserkerInstallCDBuff>()))
            {
                SoundEngine.PlaySound(SoundID.Item119, player.Center);
                player.AddBuff(ModContent.BuffType<BerserkerInstallBuff>(), FargoSoulsUtil.SecondsToFrames(8f));
                player.FargoSouls().BerserkedFromAgitation = true;
                for (int i = 0; i < 60; i++)
                {
                    int index2 = Dust.NewDust(player.position, player.width, player.height, DustID.RedTorch, 0f, 0f, 0, default, 3f);
                    Main.dust[index2].noGravity = true;
                    Main.dust[index2].velocity *= 9;
                }
            }
        }
    }
    public class LensDashBoost : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupremeFairyHeader>();
        public override int ToggleItemType => ModContent.ItemType<AgitatingLens>();
    }
}
