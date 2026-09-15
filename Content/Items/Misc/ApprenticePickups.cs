using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Misc
{
    public class ApprenticeBooster : Booster
    {
        public override string Texture => FargoTexture.Content.Items.Misc.ApprenticeBooster.KEY;

        public override int Frames => 4;

        public override void GrabRange(Player player, ref int grabRange)
        {
            grabRange = (int)(grabRange * 0.4f);
        }

        public override void PickupEffect(BoosterPlayer boosterPlayer)
        {
            boosterPlayer.Player.Heal(3);
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            rotation = 0.0f;
            return base.PreDrawInWorld(spriteBatch, lightColor, alphaColor, ref rotation, ref scale, whoAmI);
        }



    }
}