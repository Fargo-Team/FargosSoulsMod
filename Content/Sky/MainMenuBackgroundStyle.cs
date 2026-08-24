using FargowiltasSouls.Content.Sky.Mutant;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class MainMenuBackgroundStyle : ModSurfaceBackgroundStyle
    {
        private float intensity = 1f;
        private float lifeIntensity = 1f;
        private float specialColorLerp = 0f;
        private Color? specialColor = null;

        public override void ModifyFarFades(float[] fades, float transitionSpeed)
        {
            for (int i = 0; i < fades.Length; i++)
            {
                if (i == Slot)
                {
                    fades[i] += transitionSpeed;
                    if (fades[i] > 1f)
                    {
                        fades[i] = 1f;
                    }
                }
                else
                {
                    fades[i] -= transitionSpeed;
                    if (fades[i] < 0f)
                    {
                        fades[i] = 0f;
                    }
                }
            }
        }

        public int fadeIn = 0;
        private Color ColorToUse(ref float opacity)
        {
            Color color = new(51, 255, 191);
            opacity = intensity * 0.5f + lifeIntensity * 0.5f;
            opacity *= Math.Min(fadeIn / 60f, 1);

            if (specialColorLerp > 0 && specialColor != null)
            {
                color = Color.Lerp(color, (Color)specialColor, specialColorLerp);
                if (specialColor == Color.Black)
                    opacity = Math.Min(1f, opacity + Math.Min(intensity, lifeIntensity) * 0.5f);
            }

            return color;
        }

        public override bool PreDrawCloseBackground(SpriteBatch spriteBatch)
        {
            MutantSky.DrawMutantSky(true, intensity);

            return base.PreDrawCloseBackground(spriteBatch);
        }
    }
}