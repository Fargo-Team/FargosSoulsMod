using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    [AutoloadEquip(EquipType.Wings)]
    public class LifeForce : BaseForce
    {   
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<CactusEnchant>(),
                ModContent.ItemType<PumpkinEnchant>(),
                ModContent.ItemType<BeeEnchant>(),
                ModContent.ItemType<SpiderEnchant>(),
                ModContent.ItemType<TurtleEnchant>(),
                ModContent.ItemType<BeetleEnchant>()
            ];
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new Terraria.DataStructures.WingStats(1200, 14.5f);

            Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(6, 4, 7));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
            if (equippedItem.wingSlot > -1 && incomingItem.wingSlot > -1)
                return false;
            return base.CanAccessoryBeEquippedWith(equippedItem, incomingItem, player);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            SetActive(player);
            player.AddEffect<LifeForceEffect>(Item);
            modPlayer.LifeForceActive = true;
            // Cactus Enchant
            player.AddEffect<CactusEffect>(Item);
            // Pumpkin Enchant
            if (!player.HasEffect<LifeForceEffect>())
                player.AddEffect<PumpkinEffect>(Item);
            // Bee Enchant
            player.AddEffect<BeeEffect>(Item);
            player.strongBees = true;
            // Spider Enchant
            player.AddEffect<SpiderEffect>(Item);
            // Turtle Enchant
            player.AddEffect<TurtleEffect>(Item);
            // Beetle Enchant

            if (player.HasEffect<LifeForceEffect>())
                player.AddEffect<BeetleEffect>(Item);
            else
                BeetleEnchant.AddEffects(player, Item);

            //hover
            if (player.wingTime > 0 && player.controlDown && player.controlJump && !player.mount.Active)
            {
                player.position.Y -= player.velocity.Y;
                if (player.velocity.Y > 0.1f)
                    player.velocity.Y = 0.1f;
                else if (player.velocity.Y < -0.1f)
                    player.velocity.Y = -0.1f;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);
            recipe.AddTile<LuminiteOmniforgeTile>();
            recipe.Register();
        }
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {

            player.wingsLogic = ArmorIDs.Wing.LongTrailRainbowWings;
            ascentWhenFalling = 0.85f;
            ascentWhenRising = 0.175f;
            maxCanAscendMultiplier = 1f;
            maxAscentMultiplier = 3f;
            constantAscend = 0.135f;
            if (player.controlUp)
            {
                ascentWhenFalling *= 4f;
                ascentWhenRising *= 4f;
                constantAscend *= 4f;
            }
        }

        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            if (acceleration < 0.7f)
            {
                acceleration = 0.7f;
            }
        }

        public override bool WingUpdate(Player player, bool inUse)
        {
            if (inUse)
            {
                int frameCount = 11;
                if (++player.wingFrameCounter >= 3)
                {
                    player.wingFrameCounter = 0;
                    if (++player.wingFrame >= frameCount)
                    {
                        player.wingFrame = 0;
                    }

                }

            }
            else
            {
                player.wingFrameCounter = 0;
                player.wingFrame = 0;
                if (player.velocity.Y != 0)
                {
                    player.wingFrame = 1;
                }
            }
            return true;
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale + 0.1f, SpriteEffects.None, 0);
            return false;
        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Texture2D wingTexture = drawData.texture;
            Texture2D glow = FargoTexture.Content.Items.Accessories.Forces.LifeForce_WingsGlow.Asset.Value;

            int frameCount = 11;

            Player player = drawInfo.drawPlayer;

            Vector2 drawPosition = drawData.position + new Vector2(0, -8) * player.Directions;

            Rectangle frame = new(0, wingTexture.Height / frameCount * drawInfo.drawPlayer.wingFrame, wingTexture.Width, wingTexture.Height / frameCount);
            DrawData data = new(wingTexture, drawPosition.Floor(), frame, drawInfo.colorArmorBody, drawInfo.drawPlayer.bodyRotation, frame.Size() * 0.5f, 1f, drawInfo.playerEffect)
            {
                shader = drawInfo.cWings
            };
            drawInfo.DrawDataCache.Add(data);
            drawInfo.DrawDataCache.Add(data with { texture = glow, color = player.GetImmuneAlpha(Color.White, drawInfo.shadow) });
            return false;
        }
    }
    public class LifeForceEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<LifeForce>();
    }
}
