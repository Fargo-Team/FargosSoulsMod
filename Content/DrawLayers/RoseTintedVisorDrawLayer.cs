using FargowiltasSouls.Content.Items.Weapons.Challengers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.DrawLayers
{
    public class RoseTintedVisorDrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.HeldItem.type == ModContent.ItemType<RoseTintedVisor>() && !drawInfo.drawPlayer.dead;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.HeldItem);
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            Vector2 visorPos = player.RotatedRelativePoint(player.MountedCenter, true) + new Vector2(0, player.gravDir > 0 ? -22 : 16) - Main.screenPosition + player.headPosition + Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height] * player.gravDir;

            Texture2D visorTexture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/DrawLayers/RoseTintedVisorDrawLayer", AssetRequestMode.ImmediateLoad).Value;
            Rectangle visorRectangle = visorTexture.Bounds;

            SpriteEffects flip = player.direction == -player.gravDir ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            visorPos.Y += 7 * player.gravDir;
            visorPos.Y += player.gfxOffY;
            DrawData visor = new(visorTexture, visorPos.Floor(), visorRectangle, Lighting.GetColor(player.Top.ToTileCoordinates()), player.gravDir < 0 ? MathHelper.Pi : 0f, visorRectangle.Size() / 2, 1f, flip, 0);
            drawInfo.DrawDataCache.Add(visor);
        }
    }
}