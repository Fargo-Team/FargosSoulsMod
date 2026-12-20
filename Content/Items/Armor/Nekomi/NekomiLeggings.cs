 
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Nekomi
{
    [AutoloadEquip(EquipType.Legs)]
    public class NekomiLeggings : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Nekomi.NekomiLeggings.KEY;

        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[Item.legSlot] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 1, 50);
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 7;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.Silk, 10)
            .AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 8)
            .AddIngredient(ItemID.PinkGel, 5)
            .AddIngredient<DeviatingEnergy>(5)
            .AddTile(TileID.Loom)

            .Register();
        }
    }

    public class NekomiTail : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new BeforeParent(Terraria.DataStructures.PlayerDrawLayers.Torso);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.legs != EquipLoader.GetEquipSlot(Mod, "NekomiLeggings", EquipType.Legs))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            player.TryGetModPlayer<NekomiTailPlayer>(out NekomiTailPlayer np);

            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -8 : 12, player.gravDir == -1 ? 16 : 8)
                + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoTexture.Content.Items.Armor.Nekomi.NekomiTail.Asset.Value;
            Rectangle rect = new((texture.Width / 4) * np.frame, (texture.Height / 2) * (player.velocity.X != 0 ? 0 : 1), texture.Width / 4, texture.Height / 2);

            float rotation = player.velocity.Y / 28f * player.direction;

            DoTailAnimation(player);

            DrawData tailItem = new DrawData(texture,
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition,
                new Rectangle?(rect),
                drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow),
                drawInfo.drawPlayer.bodyRotation + rotation,
                new Vector2(21, 41),
                1f,
                drawInfo.playerEffect) with
            { shader = player.cLegs };
            drawInfo.DrawDataCache.Add(tailItem);
        }

        void DoTailAnimation(Player player)
        {
            player.TryGetModPlayer<NekomiTailPlayer>(out NekomiTailPlayer np);
            if (!player.isDisplayDollOrInanimate)
            {
                if (!Main.gamePaused && ++np.frameCounter >= 5)
                {
                    np.frame++;
                    np.frameCounter = 0;
                    if (np.frame >= 4)
                    {
                        np.frame = 0;
                    }
                }
            }
            else
                np.frame = 0;
        }
    }

    public class NekomiTailPlayer : ModPlayer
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