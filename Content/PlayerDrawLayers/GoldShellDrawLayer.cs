using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.PlayerDrawLayers
{
    public class GoldShellDrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.HasEffect<GoldKeyEffect>() && !drawInfo.drawPlayer.dead;
        public override Position GetDefaultPosition() => new Between();

        public int Frame;
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 pos = player.RotatedRelativePoint(player.MountedCenter, true) - Main.screenPosition + Vector2.UnitY * player.gfxOffY;
            pos.Y -= 3; //??

            bool shelled = player.FargoSouls().GoldShell;
            int animTimer = (int)player.GetCooldown<GoldKeyEffect>();

            Texture2D shell;
            Rectangle rect;
            int frame;
            if (shelled && animTimer < 40) //forming anim
            {
                frame = (int)MathHelper.Lerp(0, 10, animTimer / 40f);
                shell = ModContent.Request<Texture2D>("FargowiltasSouls/Content/PlayerDrawLayers/GoldShellForming", AssetRequestMode.ImmediateLoad).Value;
                rect = shell.Frame(verticalFrames: 10, frameY: frame);

                pos += new Vector2(1, -1); //why are you offset
            }
            else if (!shelled && animTimer > 0) //disappearing anim
            {
                frame = (int)MathHelper.Lerp(9, 0, animTimer / 40f);
                shell = ModContent.Request<Texture2D>("FargowiltasSouls/Content/PlayerDrawLayers/GoldShellVanish", AssetRequestMode.ImmediateLoad).Value;
                rect = shell.Frame(verticalFrames: 9, frameY: frame);
            }
            else
            {
                shell = ModContent.Request<Texture2D>("FargowiltasSouls/Content/PlayerDrawLayers/GoldShell", AssetRequestMode.ImmediateLoad).Value;
                rect = shell.Bounds;
            }

            if (animTimer != 0)
            {
                DrawData draw = new(shell, pos.Floor(), rect, Lighting.GetColor(player.Top.ToTileCoordinates()), player.gravDir < 0 ? MathHelper.Pi : 0f, rect.Size() / 2, 1f, SpriteEffects.None);
                drawInfo.DrawDataCache.Add(draw);
            }
        }
    }
}