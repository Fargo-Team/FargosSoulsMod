using FargowiltasSouls.Assets.Textures;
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
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Misc", Name);

        public override int Frames => 4;

        public override void PickupEffect(BoosterPlayer boosterPlayer)
        {
            if (boosterPlayer.Player.FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<CosmoForce>()))
                boosterPlayer.Player.AddBuff(ModContent.BuffType<ApprenticeBuff>(), 90);

            if (boosterPlayer.Player.FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<LifeForce>()))
                boosterPlayer.Player.Heal(3);
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            rotation = 0.0f;
            return base.PreDrawInWorld(spriteBatch, lightColor, alphaColor, ref rotation, ref scale, whoAmI);
        }



    }
}