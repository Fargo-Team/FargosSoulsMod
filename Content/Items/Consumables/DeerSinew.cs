using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Systems;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Consumables
{
    public class DeerSinew : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Consumables", Name);

        public override bool Eternity => true;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.maxStack = Item.CommonMaxStack;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.consumable = true;
            Item.UseSound = SoundID.Item2;
            Item.value = Item.sellPrice(0, 3);
        }

        public override bool CanUseItem(Player player)
        {
            return !player.FargoSouls().DeerSinew;
        }

        public override bool? UseItem(Player player)
        {
            if (player.itemAnimation > 0 && player.itemTime == 0)
            {
                player.FargoSouls().DeerSinew = true;
            }
            return true;
        }
    }
    public class DeerSinewEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DeviEnergyHeader>();
        public override int ToggleItemType => ModContent.ItemType<DeerSinew>();
        
        public override void PostUpdateEquips(Player player)
        {
            
        }
        public static void AddDash(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.HasDash || player.mount.Active)
                return;

            modPlayer.HasDash = true;
            modPlayer.FargoDash = DashManager.DashType.DeerSinew;
            modPlayer.DeerSinewNerf = true;
            player.AddBuff(ModContent.BuffType<DeerSinewBuff>(), 2);

            if (modPlayer.IsDashingTimer > 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.IceTorch, Scale: 1.25f);
                    d.noGravity = true;
                    d.velocity.Y = (player.Center.Y - d.position.Y) / Main.rand.Next(12, 14);
                    d.velocity.X = -player.velocity.X / 3;
                }
            }
        }
    }
}
