using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class EnerGear : PetItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Pets", Name);

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<BiteSizeBaron>();
        public override int BuffType => ModContent.BuffType<BiteSizeBaronBuff>();

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 11));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;            
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}