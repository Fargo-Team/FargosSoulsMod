using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Rarities;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Materials
{
    public class EternalEnergy : SoulsItem, IFloatingLootItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Materials", Name);
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 6));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.ItemNoGravity[Item.type] = true;
            Item.ResearchUnlockCount = 30;

            FargoItemSets.DuplicatableItems[Type] = DupeType.NotDupableFromDupable;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ModContent.RarityType<EternitySoulRarity>();

        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}