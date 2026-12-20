using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace FargowiltasSouls.Assets.Effects.ScreenFilters
{
    public class FilterManager : ModSystem
    {
        void Register(string name)
        {
            Asset<Effect> shader = Mod.Assets.Request<Effect>("Assets/Effects/ScreenFilters/" + name);

            Filters.Scene["FargowiltasSouls:" + name] = new Filter(
                new ScreenShaderData(shader, "AutoloadPass"),
                EffectPriority.Medium
            );
        }
        public override void Load()
        {
            if (Main.dedServ)
                return;

            Register("Darkness");
            Register("Scream");
            Register("FinalSpark");
            Register("Invert");
            Register("LifelightColor");
            Register("Shockwave");
            Register("ShockwaveDistort");
            Register("BlackHoleDistortion");
        }
    }
}
