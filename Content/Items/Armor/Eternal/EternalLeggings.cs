using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eternal
{
    [AutoloadEquip(EquipType.Legs)]
    [LegacyName("MutantPants")]
    public class EternalLeggings : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Eternal.EternalLeggings.KEY;

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Texture2D glow = FargoTexture.Content.Items.Armor.Eternal.EternalLeggings_LegsGlow.Asset.Value;
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glow, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow) });
            return false;
        }


        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = Item.sellPrice(0, 50);
            Item.defense = 50;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.50f;
            player.GetCritChance(DamageClass.Generic) += 20;

            player.moveSpeed += 0.4f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.4f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<NekomiLeggings>()
            .AddIngredient<GaiaGreaves>()
            .AddIngredient<StyxLeggings>()
            .AddIngredient<EternalEnergy>(12)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }
}