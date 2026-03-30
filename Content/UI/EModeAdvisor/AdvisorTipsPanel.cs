using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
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
        UIText text;
        int timerMax;
        float timer;

        public void Refresh()
        {
            tipText = orig_text;
            timerMax = orig_text.Length;
            pokeTimer = -1;
            timer = 0;
            text.SetText(tipText.Substring(0, 1));
        }

        public AdvisorTipsPanel(string tipText, bool unlocked)
        {
            this.unlocked = unlocked;
            string totalString = "    ";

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

            text = new UIText(this.tipText.Substring(0, 1))
            {
                TextColor = Color.White,
                IsWrapped = true,
                Width = new StyleDimension(0, 1f),
                Height = new StyleDimension(0, 1f),
                TextOriginX = 0.0f
            };
            Append(text);
        }

        public override void Update(GameTime gameTime)
        {
            if (pokeTimer > 0)
                pokeTimer--;
            if (pokeTimer == 0)
                Refresh();

            if (timer <= timerMax)
            {
                if (timer % 5 == 0)
                    SoundEngine.PlaySound(SoundID.MenuTick);
                text.SetText(tipText.Substring(0, (int)timer));
            }
            timer++;

            base.Update(gameTime);
        }

        private static Asset<Texture2D> PanelTexture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI", "AdvisorTipsPanel"));
        private static Asset<Texture2D> DeviHead = ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/Deviantt_Head");
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Rectangle panelFrame = PanelTexture.Frame();
            spriteBatch.Draw(PanelTexture.Value, GetDimensions().Position(), panelFrame, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            float rot = 0f;
            Rectangle frame = DeviHead.Frame();
            Vector2 pos = GetOuterDimensions().Position() + frame.Size() / 2;
            if (timer <= timerMax)
                pos.Y -= 3 * (timer % 10 / 10f);
            float scale = 1f;
            if (pokeTimer >= 110)
                scale *= MathHelper.Lerp(0.75f, 1f, (120f - pokeTimer) / 10f);
            spriteBatch.Draw(DeviHead.Value, pos, frame, Color.White, rot, frame.Size() / 2, scale, SpriteEffects.FlipHorizontally, 0f);

        }

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);

            Vector2 pos = GetOuterDimensions().Position() + DeviHead.Size() / 2;
            if (pos.Distance(Main.MouseScreen) <= 20) // poke devi
            {
                pokeTimer = 120;
                timer = 0;
                SoundEngine.PlaySound(new SoundStyle($"FargowiltasSouls/Assets/Sounds/SqueakyToy/squeak{Main.rand.Next(1, 7)}") with { Volume = 0.5f });
                tipText = "    " + Language.GetTextValue($"Mods.FargowiltasSouls.UI.EModeAdvisor.DeviPoke_{Main.rand.Next(0, 4)}");
                timerMax = tipText.Length;
                text.SetText(tipText.Substring(0, 1));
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
                text.SetText(tipText.Substring(0, 1));
                return;
            }
        }
    }
}
