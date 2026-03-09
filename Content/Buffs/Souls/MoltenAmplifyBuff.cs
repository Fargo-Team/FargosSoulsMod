using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class MoltenAmplifyBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs", "PlaceholderDebuff");

        public override void SetStaticDefaults()
        {

            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().MoltenAmplify = true;

            foreach (var player in Main.ActivePlayers)
            {
                if (player.HasEffect<MoltenEffect>() && !player.FargoSouls().MoltenAmplified)
                {
                    player.FargoSouls().MoltenAmplified = true;
                    float modifier = 0.15f;
                    if (!player.HasEffectEnchant<MoltenEffect>())
                        modifier = 0.2f;
                    else if (player.ForceEffect<MoltenEffect>())
                        modifier = 0.25f;
                    player.GetDamage(DamageClass.Generic) += modifier;
                }
            }
        }
    }
}