using Daybreak.Common.Mathematics;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.BossBars
{
    public class TrojanSquirrelBossBar : ModBossBar
    {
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
            spriteBatch.Draw(barTexture, topLeft, bgFrame, bgColor, 0f, Vector2.Zero, 1f, 0, 0f);

            // Bar.
            Vector2 stretchScale = new(scale / barFrame.Width, 1f);
            Main.spriteBatch.Draw(barTexture, barTopLeft, barFrame, Color.White, 0f, Vector2.Zero, stretchScale, 0, 0f);
            Main.spriteBatch.Draw(barTexture, barTopLeft + new Vector2(-2, 0f), barTipFrame, Color.White, 0f, Vector2.Zero, stretchScale, 0, 0f);

            // Frame.
            Rectangle frameFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 0);
            spriteBatch.Draw(barTexture, topLeft, frameFrame, Color.White, 0f, Vector2.Zero, 1f, 0, 0f);

            // Icon.
            Vector2 iconOffset = new(9f, 16f);
            Vector2 iconSize = new(drawParams.IconTexture.Width, drawParams.IconTexture.Height);
            Vector2 iconPosition = iconOffset + iconSize * 0.5f;
            spriteBatch.Draw(drawParams.IconTexture, topLeft + iconPosition, drawParams.IconFrame, iconColor, 0f, drawParams.IconFrame.Size() / 2f, iconScale, 0, 0f);
            #endregion

            // Health text.
            if (BigProgressBarSystem.ShowText && showText)
            {
                DynamicSpriteFont font = FontAssets.ItemStack.Value;
                Vector2 center = barPosition.Center.ToVector2() + textOffset;
                center.Y += 1f;
                string text = "/";
                Vector2 textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X, center.Y, Color.White, Color.Black, textSize * 0.5f);
                text = ((int)life).ToString();
                textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X - 5f, center.Y, Color.White, Color.Black, textSize * new Vector2(1f, 0.5f));
                text = ((int)lifeMax).ToString();
                textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X + 5f, center.Y, Color.White, Color.Black, textSize * new Vector2(0f, 0.5f));
            }

            return false;
        }
        public override bool? ModifyInfo(ref BigProgressBarInfo info, ref float life, ref float lifeMax, ref float shield, ref float shieldMax)/* tModPorter Note: life and shield current and max values are now separate to allow for hp/shield number text draw */
        {
            NPC npc = FargoSoulsUtil.NPCExists(info.npcIndexToAimAt);

            if (npc == null || !npc.active)
                return false;

            if (npc.ModNPC is TrojanSquirrel trojanSquirrel)
            {
                float lifeSegments = 0;
                if (trojanSquirrel.head != null)
                    lifeSegments += trojanSquirrel.head.life;
                if (trojanSquirrel.arms != null)
                    lifeSegments += trojanSquirrel.arms.life;
                life = npc.life + lifeSegments;
                lifeMax = npc.lifeMax + trojanSquirrel.lifeMaxHead + trojanSquirrel.lifeMaxArms;
            }

            return true;
        }
    }
}
