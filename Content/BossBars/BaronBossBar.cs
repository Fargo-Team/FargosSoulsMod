using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.BossBars
{
    public class BaronBossBar : ModBossBar
    {
        public float interpolant = 0;
        public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams)
        {
            (Texture2D barTexture, Vector2 barCenter, _, _, Color iconColor, float life, float lifeMax, float shield, float shieldMax, float iconScale, bool showText, Vector2 textOffset) = drawParams;

            float lifeRatio = MathHelper.Clamp(life / lifeMax, 0, 1);

            int headTextureIndex = npc.GetBossHeadTextureIndex();
            if (headTextureIndex == -1)
                headTextureIndex = NPCID.Sets.BossHeadTextures[npc.type];

            Texture2D icon = TextureAssets.NpcHeadBoss[headTextureIndex].Value;
            drawParams.IconTexture = icon;
            drawParams.IconFrame = icon.Frame();

            if (!Main.gamePaused)
            {
                bool allowedStates = npc.ai[1] == (float)BanishedBaron.StateEnum.DeathAnimation ||
                    npc.ai[1] == (float)BanishedBaron.StateEnum.Phase2Transition ||
                    npc.ai[1] == (float)BanishedBaron.StateEnum.Opening;

                if (npc.ai[1] == (float)BanishedBaron.StateEnum.Opening)
                    interpolant = 0;

                if (allowedStates)
                    interpolant -= 0.04f;           
                else
                    interpolant += 0.04f;
            }
            interpolant = Math.Clamp(interpolant, 0, 1);

            #region vanilla bar drawing nonsense
            Point barSize = new(456, 22);
            Point topLeftOffset = new(32, 24);
            int frameCount = 6;

            Rectangle bgFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 3);
            Color bgColor = Color.White * 0.2f;

            int scale = (int)(barSize.X * lifeRatio);

            scale -= scale % 2;
            Rectangle barFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 1);
            barFrame.X += topLeftOffset.X;
            barFrame.Y += topLeftOffset.Y;
            barFrame.Width = 2;
            barFrame.Height = barSize.Y;

            Rectangle barTipFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 2);
            barTipFrame.X += topLeftOffset.X;
            barTipFrame.Y += topLeftOffset.Y;
            barTipFrame.Width = 2;
            barTipFrame.Height = barSize.Y;

            Rectangle barPosition = Utils.CenteredRectangle(barCenter, barSize.ToVector2());
            Vector2 barTopLeft = barPosition.TopLeft();
            Vector2 topLeft = barTopLeft - topLeftOffset.ToVector2();

            // Background.
            spriteBatch.Draw(barTexture, topLeft, bgFrame, bgColor * interpolant, 0f, Vector2.Zero, 1f, 0, 0f);

            // Bar.
            Vector2 stretchScale = new(scale / barFrame.Width, 1f);
            Main.spriteBatch.Draw(barTexture, barTopLeft, barFrame, Color.White * interpolant, 0f, Vector2.Zero, stretchScale, 0, 0f);
            Main.spriteBatch.Draw(barTexture, barTopLeft + new Vector2(-2, 0f), barTipFrame, Color.White * interpolant, 0f, Vector2.Zero, stretchScale, 0, 0f);

            // Frame.
            Rectangle frameFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 0);
            spriteBatch.Draw(barTexture, topLeft, frameFrame, Color.White * interpolant, 0f, Vector2.Zero, 1f, 0, 0f);

            // Icon.
            Vector2 iconOffset = new(4f, 20f);
            Vector2 iconSize = new(26f, 28f);
            Vector2 iconPosition = iconOffset + iconSize * 0.5f;
            spriteBatch.Draw(drawParams.IconTexture, topLeft + iconPosition, drawParams.IconFrame, iconColor * interpolant, 0f, drawParams.IconFrame.Size() / 2f, iconScale, 0, 0f);
            #endregion

            // Health text.
            if (BigProgressBarSystem.ShowText && showText)
            {
                DynamicSpriteFont font = FontAssets.ItemStack.Value;
                Vector2 center = barPosition.Center.ToVector2() + textOffset;
                center.Y += 1f;
                string text = "/";
                Vector2 textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X, center.Y, Color.White * interpolant, Color.Black * interpolant, textSize * 0.5f);
                text = ((int)life).ToString();
                textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X - 5f, center.Y, Color.White * interpolant, Color.Black * interpolant, textSize * new Vector2(1f, 0.5f));
                text = ((int)lifeMax).ToString();
                textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X + 5f, center.Y, Color.White * interpolant, Color.Black * interpolant, textSize * new Vector2(0f, 0.5f));
            }

            return false;
        }
    }
}
