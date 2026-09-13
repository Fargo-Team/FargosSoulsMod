using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using Microsoft.Xna.Framework;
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
        public override string Texture => "Terraria/Images/Item_3457";
        public override void PickupEffect(BoosterPlayer boosterPlayer)
        {
            if (boosterPlayer.Player.FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<CosmoForce>()))
                boosterPlayer.Player.AddBuff(ModContent.BuffType<ApprenticeBuff>(), 5 * 60);

            if (boosterPlayer.Player.FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<LifeForce>()))
                boosterPlayer.Player.Heal(10);

            if (boosterPlayer.Player.FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<DeathForce>()))
                boosterPlayer.Player.AddBuff(ModContent.BuffType<ApprenticeBuff>(), 5 * 60);
        }
    }
}