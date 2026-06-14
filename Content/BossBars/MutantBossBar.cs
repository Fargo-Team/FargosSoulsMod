using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using System.Reflection.Metadata.Ecma335;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.BossBars
{
    public class MutantBossBar : ModBossBar
    {
        private int bossHeadIndex = -1;
        public override Asset<Texture2D> GetIconTexture(ref Microsoft.Xna.Framework.Rectangle? iconFrame)
        {
            if (bossHeadIndex != -1)
            {
                return TextureAssets.NpcHeadBoss[bossHeadIndex];
            }
            return null;
        }
        public float interpolant = 1;
        public float textInterpolant = 1;
        public float surviveInterpolant;
        public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams)
        {
            //drawParams.BarColor = drawParams.IconColor *= interpolant;
            (Texture2D barTexture, Vector2 barCenter, _, _, Color iconColor, float life, float lifeMax, float shield, float shieldMax, float iconScale, bool showText, Vector2 textOffset) = drawParams;

            float lifeRatio = LumUtils.Saturate(life / lifeMax);

            int headTextureIndex = NPCID.Sets.BossHeadTextures[npc.type];
            if (headTextureIndex == -1)
            {
                NPCLoader.BossHeadSlot(npc, ref headTextureIndex);
                if (headTextureIndex == -1)
                    return false;
            }

            bool drawSecondHealthbar = npc.ai[0] <= 10; //todo: some sort of "second" healthbar effect for phase 1?

            bool desperation = npc.ai[0] <= -1 && npc.ai[0] >= -7;

            Texture2D iconTexture = TextureAssets.NpcHeadBoss[headTextureIndex].Value;
            Rectangle iconFrame = iconTexture.Frame();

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



            int shieldScale = (int)(barSize.X * ((life * 0.6666667) / (lifeMax * 0.6666667)));
            shieldScale -= shieldScale % 2;

            Rectangle barShieldFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 5);
            barShieldFrame.X += topLeftOffset.X;
            barShieldFrame.Y += topLeftOffset.Y;
            barShieldFrame.Width = 2;
            barShieldFrame.Height = barSize.Y;

            Rectangle tipShieldFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 4);
            tipShieldFrame.X += topLeftOffset.X;
            tipShieldFrame.Y += topLeftOffset.Y;
            tipShieldFrame.Width = 2;
            tipShieldFrame.Height = barSize.Y;

            Rectangle barPosition = Utils.CenteredRectangle(barCenter, barSize.ToVector2());
            Vector2 barTopLeft = barPosition.TopLeft();
            Vector2 topLeft = barTopLeft - topLeftOffset.ToVector2();

            // Background.
            spriteBatch.Draw(barTexture, topLeft, bgFrame, bgColor * interpolant, 0f, Vector2.Zero, 1f, 0, 0f);

            // Bar.
            Vector2 stretchScale = new(scale / barFrame.Width, 1f);
            Main.spriteBatch.Draw(barTexture, barTopLeft, barFrame, Color.White * interpolant, 0f, Vector2.Zero, stretchScale, 0, 0f);
            Main.spriteBatch.Draw(barTexture, barTopLeft + new Vector2(- 2, 0f), barTipFrame, Color.White * interpolant, 0f, Vector2.Zero, stretchScale, 0, 0f);

            // Bar itself (shield).
            if (false)
            {
                Vector2 shieldStretchScale = new(shieldScale / barFrame.Width, 1f);
                spriteBatch.Draw(barTexture, barTopLeft, barShieldFrame, Color.White * interpolant, 0f, Vector2.Zero, shieldStretchScale, 0, 0f);
                spriteBatch.Draw(barTexture, barTopLeft + new Vector2(shieldScale - 2, 0f), tipShieldFrame, Color.White * interpolant, 0f, Vector2.Zero, 1f, 0, 0f);
            }

            // Frame.
            Rectangle frameFrame = barTexture.Frame(verticalFrames: frameCount, frameY: 0);
            spriteBatch.Draw(barTexture, topLeft, frameFrame, Color.White * interpolant, 0f, Vector2.Zero, 1f, 0, 0f);

            // Icon.
            Vector2 iconOffset = new(4f, 20f);
            Vector2 iconSize = new(26f, 28f);
            Vector2 iconPosition = iconOffset + iconSize * 0.5f;
            spriteBatch.Draw(iconTexture, topLeft + iconPosition, iconFrame, iconColor * interpolant, 0f, iconFrame.Size() / 2f, iconScale, 0, 0f);

            // desperation
            if (desperation)
            {   
                if (npc.ai[0] < -1)
                {
                    surviveInterpolant += npc.ai[0] <= -6 ? -0.04f : 0.04f;
                    surviveInterpolant = Math.Clamp(surviveInterpolant, 0, 1);
                }

                DynamicSpriteFont font = FontAssets.ItemStack.Value;
                Vector2 center = barPosition.Center.ToVector2() + drawParams.TextOffset;
                center.Y += 1f;
                string text = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.MutantBoss.SurviveText");
                Vector2 textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X, center.Y, Color.White * surviveInterpolant, Color.Black * surviveInterpolant, textSize * 0.5f);
            }
            else
                surviveInterpolant = 0;

            // Health text.
            if (BigProgressBarSystem.ShowText && showText)
            {
                DynamicSpriteFont font = FontAssets.ItemStack.Value;
                Vector2 center = barPosition.Center.ToVector2() + textOffset;
                center.Y += 1f;
                string text = "/";
                Vector2 textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X, center.Y, Color.White * textInterpolant, Color.Black * textInterpolant, textSize * 0.5f);
                text = ((int)(desperation? lifeMax : life)).ToString();
                textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X - 5f, center.Y, Color.White * textInterpolant, Color.Black * textInterpolant, textSize * new Vector2(1f, 0.5f));
                text = ((int)lifeMax).ToString();
                textSize = font.MeasureString(text);
                Utils.DrawBorderStringFourWay(spriteBatch, font, text, center.X + 5f, center.Y, Color.White * textInterpolant, Color.Black * textInterpolant, textSize * new Vector2(0f, 0.5f));
            }

            //reduce bar opacity during phase transition
            interpolant = Math.Clamp(interpolant, 0, 1);
            textInterpolant = Math.Clamp(textInterpolant, 0, 1);
            if (npc.ai[0] == 10 || npc.ai[0] <= -6)
            {
                //drawParams.ShowText = false;
                interpolant -= 0.04f;
                textInterpolant -= 0.04f;
            }
            else
            {   
                // undo the opacity change
                interpolant += 0.04f;
                textInterpolant += desperation ? -0.04f : 0.04f;
            }

            return false;
        }

        public override bool? ModifyInfo(ref BigProgressBarInfo info, ref float life, ref float lifeMax, ref float shield, ref float shieldMax)
        {
            NPC npc = Main.npc[info.npcIndexToAimAt];
            if (npc.townNPC || !npc.active)
                return false;

            life = npc.life;
            lifeMax = npc.lifeMax;


            bossHeadIndex = npc.GetBossHeadTextureIndex();
            return true;
        }
    }
}
