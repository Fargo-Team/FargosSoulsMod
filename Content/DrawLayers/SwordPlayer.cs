using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.Reworks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.DrawLayers
{
    public class SwordDrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            return SwordRework.BroadswordRework(drawInfo.drawPlayer.HeldItem, drawInfo.drawPlayer) && drawInfo.drawPlayer.ItemAnimationActive;
        }
        public override Position GetDefaultPosition() => new Between(Terraria.DataStructures.PlayerDrawLayers.SolarShield, Terraria.DataStructures.PlayerDrawLayers.ArmOverItem);

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (drawInfo.shadow != 0)
                return;

            Item item = drawInfo.heldItem;
            Asset<Texture2D> t = TextureAssets.Item[item.type];

            FargoSoulsPlayer player = drawInfo.drawPlayer.FargoSouls();
            Vector2 position = drawInfo.drawPlayer.itemLocation - Main.screenPosition;

            int dir = drawInfo.drawPlayer.direction;
            int swingDir = player.swingDirection;

            SpriteEffects effects = SpriteEffects.None;
            float rotationAdd = 0;
            Vector2 origin = new(2, t.Height() - 2);
            if (dir == -1 && swingDir == 1 || swingDir == -1 && dir == 1)
            {
                effects = SpriteEffects.FlipHorizontally;
                origin = new Vector2(t.Width() - 2, t.Height() - 2);
            }
            if (swingDir == -1)
            {
                rotationAdd += MathHelper.ToRadians(90 * dir);
            }

            float rot = drawInfo.drawPlayer.itemRotation + rotationAdd;
            float scale = drawInfo.drawPlayer.GetAdjustedItemScale(item);
            Color color = item.GetAlpha(Lighting.GetColor(drawInfo.drawPlayer.itemLocation.ToTileCoordinates()));

            drawInfo.DrawDataCache.Add(new DrawData(t.Value, position, null, color, rot, origin, scale, effects, 0));
            if (item.color != Color.Transparent) // vanilla draws it twice like this yeah idk
                drawInfo.DrawDataCache.Add(new DrawData(t.Value, position, null, item.color, rot, origin, scale, effects, 0));

            if (item.glowMask >= 0)
            {
                Asset<Texture2D> g = TextureAssets.GlowMask[item.glowMask];
                color = new(250, 250, 250, item.alpha);
                drawInfo.DrawDataCache.Add(new DrawData(g.Value, position, null, color, rot, origin, scale, effects, 0));
            }

            if (item.ModItem != null && item.ModItem is SoulsItem && ModContent.RequestIfExists(item.ModItem.Texture + "_glow", out Asset<Texture2D> asset, AssetRequestMode.ImmediateLoad))
            {
                color = item.GetAlpha(Color.White);
                drawInfo.DrawDataCache.Add(new DrawData(asset.Value, position, null, color, rot, origin, scale, effects, 0));
            }
        }
    }
}
