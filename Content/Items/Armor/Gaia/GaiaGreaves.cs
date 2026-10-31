using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Gaia
{
    [AutoloadEquip(EquipType.Legs)]
    public class GaiaGreaves : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Gaia.GaiaGreaves.KEY;

        public Asset<Texture2D> glowTexture;
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            player.TryGetModPlayer<GaiaModPlayer>(out GaiaModPlayer gp);
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glowTexture.Value, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow) });

            Texture2D offenseGlow = FargoTexture.Content.Items.Armor.Gaia.GaiaGreaves_Legs_Offense.Asset.Value;

            bool inOffense = gp.GaiaFrameX == 1;
            float t = inOffense ? 1 - (float)(gp.GaiaFrameY / 14f) : 0 + (float)(gp.GaiaFrameY / 14f);
            float interpolant = inOffense ? Easing.InBack(t) : Easing.InOutElastic(t);

            drawInfo.DrawDataCache.Add(drawData with { texture = offenseGlow, color = Color.White * interpolant });
            return false;
        }

        public override void SetStaticDefaults()
        {
            if (!Main.dedServ)
                glowTexture = FargoTexture.Content.Items.Armor.Gaia.GaiaGreaves_LegsGlow.Asset;

            ArmorIDs.Legs.Sets.HidesBottomSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 5);
            Item.defense = 15;
        }

        public override void UpdateEquip(Player player)
        {
            DamageClass damageClass = player.ProcessDamageTypeFromHeldItem();
            player.GetDamage(damageClass) += 0.1f;
            player.GetCritChance(DamageClass.Generic) += 6;
            player.moveSpeed += 0.15f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.BeetleHusk, 3)
            .AddIngredient(ItemID.ShroomiteBar, 6)
            .AddIngredient(ItemID.SpectreBar, 6)
            .AddIngredient(ItemID.SpookyWood, 100)
            .AddTile(TileID.LunarCraftingStation)

            .Register();
        }
    }
}
