using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eridanus
{
    [AutoloadEquip(EquipType.Body)]
    public class EridanusBattleplate : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Eridanus.EridanusBattleplate.KEY;


        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EridanusRarity>();
            Item.value = Item.sellPrice(0, 20);
            Item.defense = 30;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.05f;
            player.GetCritChance(DamageClass.Generic) += 10;
            player.endurance += 0.04f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Eridanium>(5)
            .AddIngredient(ItemID.FragmentSolar, 5)
            .AddIngredient(ItemID.FragmentVortex, 5)
            .AddIngredient(ItemID.FragmentNebula, 5)
            .AddIngredient(ItemID.FragmentStardust, 5)
            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }

    public class EridanusShoulderBack : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new Between(PlayerDrawLayers.NeckAcc, PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "EridanusBattleplate", EquipType.Body))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -6 : 8, player.gravDir == -1 ? 22 : 6) + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoTexture.Content.Items.Armor.Eridanus.EridanusBattleplateShouldersBack.Asset.Value;
            DrawData shoulderitem = new DrawData(texture, new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition, null, drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }

    public class EridanusShoulderFront : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new Between(Terraria.DataStructures.PlayerDrawLayers.Head, Terraria.DataStructures.PlayerDrawLayers.ArmOverItem);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "EridanusBattleplate", EquipType.Body))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -6 : 8, player.gravDir == -1 ? 22 : 6) + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoTexture.Content.Items.Armor.Eridanus.EridanusBattleplateShouldersFront.Asset.Value;

            DrawData shoulderitem = new DrawData(texture, new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition, null, drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }
}