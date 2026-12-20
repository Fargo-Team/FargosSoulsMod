using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eternal
{
    [AutoloadEquip(EquipType.Body)]
    [LegacyName("MutantBody")]
    public class EternalCore : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Eternal.EternalCore.KEY;

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Texture2D glow = FargoTexture.Content.Items.Armor.Eternal.EternalCore_BodyGlow.Asset.Value;
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glow, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow) });
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = Item.sellPrice(0, 70);
            Item.defense = 70;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.70f;
            player.GetCritChance(DamageClass.Generic) += 30;

            player.statLifeMax2 += 200;
            player.statManaMax2 += 200;

            player.endurance += 0.3f;

            player.lifeRegen += 7;
            player.lifeRegenCount += 7;
            player.lifeRegenTime += 7;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<NekomiHoodie>()
            .AddIngredient<GaiaPlate>()
            .AddIngredient<StyxChestplate>()
            .AddIngredient<EternalEnergy>(16)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }
}