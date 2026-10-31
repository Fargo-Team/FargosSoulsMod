using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    public abstract class FlightMasteryWings : BaseSoul
    {
        public override float DrawScaleMultiplier => 1.25f;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new(1200, 14.5f);
        }
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
            if (equippedItem.wingSlot > -1 && incomingItem.wingSlot > -1)
                return false;
            return base.CanAccessoryBeEquippedWith(equippedItem, incomingItem, player);
        }
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {

            player.wingsLogic = ArmorIDs.Wing.LongTrailRainbowWings;
            ascentWhenFalling = 0.85f;
            if (player.HasEffect<FlightMasteryGravity>())
                ascentWhenFalling *= 1.5f;
            ascentWhenRising = 0.2f;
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

        public override bool WingUpdate(Player player, bool inUse)
        {
            if (inUse)
            {
                int frameCount = 8;
                player.FargoSouls().wingFrameX = 0;
                if (++player.wingFrameCounter >= 4)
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
                player.FargoSouls().wingFrameX = 1;
                player.wingFrameCounter = 0;
                player.wingFrame = 0;
                if (player.velocity.Y != 0)
                {
                    player.wingFrame = 1;
                }
            }
            return true;
        }

        public static void DrawWings(ref PlayerDrawSet drawInfo, ref DrawData drawData)
        {
            Texture2D wingTexture = drawData.texture;

            int frameCount = 8;

            Player player = drawInfo.drawPlayer;

            Vector2 drawPosition = drawData.position + new Vector2(0, -8) * player.Directions;

            if (Main.gameMenu || player.mount.Active)
                player.FargoSouls().wingFrameX = 1;

            Rectangle frame = new((wingTexture.Width / 2) * player.FargoSouls().wingFrameX, wingTexture.Height / frameCount * drawInfo.drawPlayer.wingFrame, wingTexture.Width / 2, wingTexture.Height / frameCount);
            DrawData data = new(wingTexture, drawPosition.Floor(), frame, Color.White * (1 - drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, frame.Size() * 0.5f, 1f, drawInfo.playerEffect)
            {
                shader = drawInfo.cWings
            };
            drawInfo.DrawDataCache.Add(data);
        }

        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            if (acceleration < 0.75f)
            {
                acceleration = 0.75f;
            }
        }
    }
}
