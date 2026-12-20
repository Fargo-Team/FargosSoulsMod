using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.UI.EModeAdvisor;
using FargowiltasSouls.Core;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Misc
{
    public class EternityAdvisor : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Misc.EternityAdvisor.KEY;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 10));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = 1;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.value = Item.buyPrice(0, 0, 1);
        }

        public override bool CanUseItem(Player player) => ModeHandler.EternityMode;

        public override bool? UseItem(Player player)
        {
            if (player.ItemTimeIsZero && Main.myPlayer == player.whoAmI)
            {
                FargoUIManager.Toggle<EModeAdvisorUI>();

                if (FargoUIManager.IsOpen<EModeAdvisorUI>())
                    SoundEngine.PlaySound(SoundID.Meowmere, player.Center);
            }
            return true;
        }

        public override void AddRecipes()
        {
            if (ModContent.TryFind("FargowiltasMusic", "MainMenuMusicBox", out ModItem box))
            {
                Recipe.Create(box.Type)
                .AddIngredient(this)
                .AddIngredient(ItemID.MusicBox)
                .Register();
            }

        }
    }
}