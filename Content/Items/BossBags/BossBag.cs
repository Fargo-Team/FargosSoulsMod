 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace FargowiltasSouls.Content.Items.BossBags
{
    public abstract class BossBag : SoulsItem
    {
        public override string Texture => "FargowiltasSouls/Assets/Textures/Content/Items/BossBags/" + Name;
        protected abstract bool IsPreHMBag { get; }

        public sealed override void SetStaticDefaults()
        {

            ItemID.Sets.BossBag[Item.type] = true;
            if (IsPreHMBag)
                ItemID.Sets.PreHardmodeLikeBossBag[Item.type] = true;

            Item.ResearchUnlockCount = 3;
        }

        public sealed override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Purple;
            Item.expert = true;
        }

        public sealed override bool CanRightClick() => true;
    }
}