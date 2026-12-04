 
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Head)]
    public class SquirrelFurCap : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Squirrel.SquirrelFurCap.KEY;

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            Rectangle rect = new(0, player.headFrame.Y, 48, 56);
            int flip = drawInfo.playerEffect >= Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipVertically ? -1 : 1;
            float yOffset = Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height].Y * flip;

            float y = flip == -1 ? 7 : 4;
            Vector2 position = drawData.position + new Vector2(-4 * player.direction, yOffset + y);
            drawInfo.DrawDataCache.Add(drawData with { position = position, sourceRect = rect, origin = rect.Size() / 2f });
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 1;
        }

        public override void UpdateEquip(Player player)
        {
            player.whipRangeMultiplier += 0.1f;
        }

        public override void AddRecipes()
        {
            //TEMPORARY!!! remove when added to workshop
            CreateRecipe()
            .AddRecipeGroup("FargowiltasSouls:AnySquirrel", 5)
            .AddTile(TileID.Loom)
            .Register();
        }
    }
}