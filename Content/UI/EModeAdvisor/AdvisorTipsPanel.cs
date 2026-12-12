using FargowiltasSouls.Content.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{
    public class AdvisorTipsPanel : UIPanel
    {
        int pokeTimer;
        bool unlocked;
        string orig_text;
        string tipText;
        UITextScroll text;
        int timerMax;
        float timer;
        int headVariant;

        public void Refresh()
        {
            tipText = orig_text;
            timerMax = orig_text.Length;
            pokeTimer = -1;
            timer = 0;
            text.SetText("");
        }

        public AdvisorTipsPanel(string tipText, bool unlocked, int headVariant = 0)
        {
            this.unlocked = unlocked;
            this.headVariant = headVariant;
            string totalString = "";

            if (!unlocked)
                totalString += Language.GetTextValue($"Mods.FargowiltasSouls.UI.EModeAdvisor.NotUnlockedDevi_{Main.rand.Next(0, 4)}");
            else if (tipText.Length == 0)
                totalString += Language.GetTextValue("Mods.FargowiltasSouls.UI.EModeAdvisor.NoDeviTip");
            else
                totalString += tipText;

            this.orig_text = totalString;
            this.tipText = totalString;
            timerMax = totalString.Length;
            timer = 0;
            pokeTimer = -1;

            OverrideSamplerState = SamplerState.PointWrap;
            SetPadding(8);
            GenerateGems();

            text = new UITextScroll(FontAssets.MouseText.Value, "", 0.75f)
            {
                Left = new StyleDimension(20, 0f),
                Width = new StyleDimension(-10, 1f),
                Height = new StyleDimension(0, 1f)
            };
            Append(text);
           
        }

        private void GenerateGems()
        {
            for (int i = 0; i < 4; i++)
            {
                AdvisorGem gem = new AdvisorGem(i);
                Width.Set(20, 0f);
                Height.Set(20, 0f);
                gem.Top = i >= 2 ? new StyleDimension(-6, 0) : new StyleDimension(6, 1);
                gem.Left = i == 1 || i == 2 ? new StyleDimension(6, 1) : new StyleDimension(-6, 0);
                Append(gem);
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (pokeTimer > 0)
                pokeTimer--;
            if (pokeTimer == 0)
                Refresh();

            if (timer <= timerMax + 1)
            {
                if (timer % 5 == 0)
                    SoundEngine.PlaySound(SoundID.MenuTick);
                int len = Math.Min((int)(timer), tipText.Length);
                text.SetText(tipText.Substring(0, len));
                text.SetProgress(0f);
            }
            if (timer == timerMax && pokeTimer < 0)
                SoundEngine.PlaySound(SoundID.MenuClose);
            timer += 2;

            base.Update(gameTime);
        }

        private static Asset<Texture2D> PanelTexture = FargoTexture.UI.Advisor.AdvisorTipsPanel.Asset;
        private Asset<Texture2D> Head => headVariant != 0 ? headVariant == 2 ? MutantHead : AbomHead : DeviHead;
        private static Asset<Texture2D> DeviHead = ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/DevianttNPC/Deviantt_Head");
        private static Asset<Texture2D> AbomHead = ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/Abominationn_Head");
        private static Asset<Texture2D> MutantHead = ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/MutantNPC/Mutant_Head");
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {

        }

        protected override void DrawChildren(SpriteBatch spriteBatch)
        {

            Rectangle panelFrame = PanelTexture.Frame();
            spriteBatch.Draw(PanelTexture.Value, GetDimensions().Position(), panelFrame, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            base.DrawChildren(spriteBatch);

            float rot = 0f;
            Rectangle frame = Head.Frame();
            Vector2 pos = GetOuterDimensions().Position() + frame.Size() / 2 - new Vector2(16, 0);
            if (timer <= timerMax)
                pos.Y -= 3 * (timer % 10 / 10f);
            float scale = 1f;
            if (pokeTimer >= 110)
                scale *= MathHelper.Lerp(0.75f, 1f, (120f - pokeTimer) / 10f);
            if (headVariant == 1)
                pos += new Vector2(20, 8);
            else if (headVariant == 2)
                pos += new Vector2(16, 8);
            spriteBatch.Draw(Head.Value, pos, frame, Color.White, rot, frame.Size() / 2, scale, SpriteEffects.FlipHorizontally, 0f);
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);

            Vector2 pos = GetOuterDimensions().Position() + Head.Size() / 2 - new Vector2(16, 0);
            if (pos.Distance(Main.MouseScreen) <= 20) // poke devi
            {
                pokeTimer = 120;
                
                if (headVariant == 0)
                {
                    timer = 0;
                    SoundEngine.PlaySound(new SoundStyle($"FargowiltasSouls/Assets/Sounds/SqueakyToy/squeak{Main.rand.Next(1, 7)}") with { Volume = 0.5f });
                    tipText = Language.GetTextValue($"Mods.FargowiltasSouls.UI.EModeAdvisor.DeviPoke_{Main.rand.Next(0, 4)}");
                    timerMax = tipText.Length;
                    text.SetText("");
                }
                else if (headVariant == 1)
                {
                    timer = 0;
                    SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.5f });
                    tipText = Language.GetTextValue($"Mods.FargowiltasSouls.UI.EModeAdvisor.AbomPoke");
                    timerMax = tipText.Length;
                    text.SetText("");
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.NPCHit57 with { Volume = 0.5f });
                    
                }
                
                return;
            }


            if (pokeTimer < 0 && timer < timerMax)
            {
                SoundEngine.PlaySound(SoundID.MenuClose);
                timer = timerMax;
            }
            else if (pokeTimer >= 0)
            {
                pokeTimer = -1;
                timer = 0;
                tipText = orig_text;
                timerMax = tipText.Length;
                text.SetText("");
                return;
            }
        }

        private class AdvisorGem : UIElement
        {
            private static Asset<Texture2D> gemTexture = FargoTexture.UI.Advisor.AdvisorGems.Asset;

            int type;
            int pos;
            internal AdvisorGem(int pos)
            {
                this.pos = pos;
                this.type = Main.rand.Next(0, 3);
                OverrideSamplerState = SamplerState.PointWrap;
            }

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                Rectangle frame = gemTexture.Frame(1, 3, 0, type);
                float rot = type == 2 ? -(pos + 2) * MathHelper.PiOver2 : 0f;
                spriteBatch.Draw(gemTexture.Value, GetDimensions().Center().Floor(), frame, Color.White, rot, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
            }
        }
    }
}
