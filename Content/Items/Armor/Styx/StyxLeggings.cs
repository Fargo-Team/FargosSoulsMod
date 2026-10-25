using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Styx
{
    [AutoloadEquip(EquipType.Legs)]
    public class StyxLeggings : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Styx.StyxLeggings.KEY;

        public Asset<Texture2D> glowTexture;
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glowTexture.Value, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow) });
            return false;
        }

        public override void SetStaticDefaults()
        {
            if (!Main.dedServ)
                glowTexture = FargoTexture.Content.Items.Armor.Styx.StyxLeggings_LeggingsGlow.Asset;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.value = Item.sellPrice(0, 20);
            Item.defense = 20;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.10f;
            player.GetCritChance(DamageClass.Generic) += 10;
            player.moveSpeed += 0.2f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.SoulofFright, 15)
            .AddIngredient(ItemID.LunarBar, 5)
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }
}