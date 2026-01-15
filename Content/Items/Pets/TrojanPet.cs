using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class TrojanPet : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Pets", Name);

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.QueenBeePetItem);
            Item.shoot = ModContent.ProjectileType<MiniTrojanSquirrel>();
            Item.buffType = ModContent.BuffType<MiniTrojanSquirrelBuff>();
        }

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            base.UseStyle(player, heldItemFrame);

            if (player.whoAmI == Main.myPlayer && player.itemTime == 0)
            {
                player.AddBuff(Item.buffType, 3600);
            }
        }
    }
}
