using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Consumables
{
    public class OrdinaryCarrot : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Consumables", Name);
        public override bool Eternity => true;

        public override void SetStaticDefaults()
        {
            DrawAnimationVertical drawAnim = new(1, 3);
            drawAnim.NotActuallyAnimating = true;

            Main.RegisterItemAnimation(Type, drawAnim);

            ItemID.Sets.FoodParticleColors[Type] = [
                Color.Orange,
                Color.DarkOrange,
                Color.Green
                ];
            Item.ResearchUnlockCount = 20;
            ItemID.Sets.IsFood[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToFood(30, 52, BuffID.NightOwl, 10800);
            Item.rare = ModContent.RarityType<EternityRarity>();
        }
        public override bool CanUseItem(Player player)
        {
            if (player.FargoSouls().OrdinaryCarrot)
            {
                return false;
            }
            else return base.CanUseItem(player);
        }
        public override bool? UseItem(Player player)
        {
            if (player.itemAnimation > 0 && player.itemTime == 0)
            {
                player.AddBuff(BuffID.WellFed3, 10800);
                player.FargoSouls().OrdinaryCarrot = true;
            }
            return true;
        }
    }
    public class MasoCarrotEffect : AccessoryEffect
    {
        public override bool DefaultToggle => false;
        public override Header ToggleHeader => Header.GetHeader<DeviEnergyHeader>();
        public override int ToggleItemType => ModContent.ItemType<OrdinaryCarrot>();
    }
}