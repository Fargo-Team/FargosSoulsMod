
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Gaia
{
    [AutoloadEquip(EquipType.Body, EquipType.Back)]
    public class GaiaPlate : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Gaia.GaiaPlate.KEY;

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            player.TryGetModPlayer<GaiaModPlayer>(out GaiaModPlayer gp);

            bool inOffense = gp.GaiaFrameX == 1;
            float t = inOffense ? 1 - (float)(gp.GaiaFrameY / 14f) : 0 + (float)(gp.GaiaFrameY / 14f);
            float interpolant = inOffense? Easing.InBack(t) : Easing.InOutElastic(t);

            if (methodName == "DrawPlayer_10_BackAcc")
            {
                Texture2D capeOffense = FargoTexture.Content.Items.Armor.Gaia.GaiaPlate_Back_Offense.Asset.Value;

                drawInfo.DrawDataCache.Add(drawData);
                drawInfo.DrawDataCache.Add(drawData with { texture = capeOffense, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White * interpolant, drawInfo.shadow) });
            }
            if (methodName == "DrawCompositeArmorPiece")
            {
                Texture2D bodyOffense = FargoTexture.Content.Items.Armor.Gaia.GaiaPlate_Body_Offense.Asset.Value;

                drawInfo.DrawDataCache.Add(drawData);
                drawInfo.DrawDataCache.Add(drawData with { texture = bodyOffense, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White * interpolant, drawInfo.shadow) });
            }
            return false;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            int slot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Back);
            ArmorIDs.Body.Sets.IncludedCapeBack[Item.bodySlot] = slot;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[Item.bodySlot] = slot;

            ArmorIDs.Body.Sets.showsShouldersWhileJumping[Item.bodySlot] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 6);
            Item.defense = 20;
        }
        public override void UpdateEquip(Player player)
        {
            DamageClass damageClass = player.ProcessDamageTypeFromHeldItem();
            player.GetDamage(damageClass) += 0.1f;
            player.GetCritChance(DamageClass.Generic) += 6;
            player.endurance += 0.04f;
            player.maxMinions += 2;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.BeetleHusk, 6)
            .AddIngredient(ItemID.ShroomiteBar, 8)
            .AddIngredient(ItemID.SpectreBar, 8)
            .AddIngredient(ItemID.SpookyWood, 150)
            .AddTile(TileID.LunarCraftingStation)

            .Register();
        }
    }
 
    public class ScarfBaseDrawLayer : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "GaiaPlate", EquipType.Body))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 headPosition = Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? 12 : 8, player.gravDir == 1 ? 20f : 24f) + (player.gravDir == 1 ? headPosition : -headPosition);
            Texture2D texture = FargoTexture.Content.Items.Armor.Gaia.GaiaPlate_Neck.Asset.Value;

            // :(((
            Vector2 neckPosition =
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) +
                (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) +
                drawInfo.drawPlayer.bodyPosition +
                new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2,
                drawInfo.drawPlayer.bodyFrame.Height / 2) +
                shoulderPosition;

            DrawData neck = new DrawData(texture, neckPosition, null, drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect)
            {
                shader = player.cBody
            };
            drawInfo.DrawDataCache.Add(neck);

            Texture2D offenseTexture = FargoTexture.Content.Items.Armor.Gaia.GaiaPlate_Neck_Offense.Asset.Value;
            player.TryGetModPlayer<GaiaModPlayer>(out GaiaModPlayer gp);

            bool inOffense = gp.GaiaFrameX == 1;
            float t = inOffense ? 1 - (float)(gp.GaiaFrameY / 14f) : 0 + (float)(gp.GaiaFrameY / 14f);
            float interpolant = inOffense ? Easing.InBack(t) : Easing.InOutElastic(t);

            drawInfo.DrawDataCache.Add(neck with { texture = offenseTexture, color = neck.color * interpolant, shader = player.cBody });
        }
    } 
}