 
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil.Cil;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Body)]
    public class SquirrelBreastplate : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Squirrel.SquirrelBreastplate.KEY;

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 3;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Planks>(20)
            .AddRecipeGroup(RecipeGroupID.IronBar, 7)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }

    public class SquirrelTail : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new BeforeParent(Terraria.DataStructures.PlayerDrawLayers.Torso);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "SquirrelBreastplate", EquipType.Body))
                return false;

            //only one tail can exist at a time
            if (player.legs == EquipLoader.GetEquipSlot(Mod, "NekomiLeggings", EquipType.Legs))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            player.TryGetModPlayer<SquirrelTailPlayer>(out SquirrelTailPlayer sp);

            Vector2 shoulderPosition = new Vector2(-1 * player.direction, player.gravDir == -1 ? 0 : -4) + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoTexture.Content.Items.Armor.Squirrel.SquirrelTail.Asset.Value;
            Rectangle rect = new(0, texture.Height / 4 * sp.frame, texture.Width, texture.Height / 4);

            if (player.legs == EquipLoader.GetEquipSlot(Mod, "SquirrelGreaves", EquipType.Legs))
                shoulderPosition.Y += -2 * player.gravDir;

            DoTailAnimation(player);

            DrawData tailItem = new DrawData(texture,
                (new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition).Floor(),
                rect,
                drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow),
                drawInfo.drawPlayer.bodyRotation,
                rect.Size() / 2f,
                1f,
                drawInfo.playerEffect) with
            { shader = drawInfo.cBody};
            drawInfo.DrawDataCache.Add(tailItem);
        }

        void DoTailAnimation(Player player)
        {
            player.TryGetModPlayer<SquirrelTailPlayer>(out SquirrelTailPlayer stp);
            if (!player.isDisplayDollOrInanimate && (player.velocity != Vector2.Zero && player.velocity.Y == 0))
            {
                if (!Main.gamePaused && ++stp.frameCounter >= 5)
                {
                    stp.frame++;
                    stp.frameCounter = 0;
                    if (stp.frame >= 4)
                    {
                        stp.frame = 0;
                    }
                }
            }
            else stp.frame = 0;
        }
    }

    public class SquirrelTailPlayer : ModPlayer
    {
        public int frame;
        public int frameCounter;

        public override void UpdateDead()
        {
            frame = 0;
            frameCounter = 0;
        }
    }
}