using System;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Projectiles.Accessories;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class SparklingAdoration : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 11));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
           
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 3);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer fargoPlayer = player.FargoSouls();

            if (player.AddEffect<MasoGraze>(Item))
            {
                fargoPlayer.Graze = true;
                fargoPlayer.DeviGraze = true;
            }

            fargoPlayer.DevianttHeartItem = Item;
            //player.AddEffect<DevianttHearts>(Item);

            player.AddEffect<MasoGrazeRing>(Item);
            if (fargoPlayer.Graze && player.whoAmI == Main.myPlayer && player.HasEffect<MasoGrazeRing>() && player.ownedProjectileCounts[ModContent.ProjectileType<GrazeRing>()] < 1)
                Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<GrazeRing>(), 0, 0f, Main.myPlayer);
        }
        public static double GrazeCap(FargoSoulsPlayer fargoPlayer) => 0.25 + (fargoPlayer.DevianttHeartItem?.type != ModContent.ItemType<SparklingAdoration>() ? 0.25 * 0.2 : 0) + (fargoPlayer.MutantEyeItem != null ? 0.25 * 0.25 : 0);
        public static void OnGraze(Player player, FargoSoulsPlayer fargoPlayer, int damage)
        {
            bool burningDesire = fargoPlayer.BurningDesire;
            double grazeCap = GrazeCap(fargoPlayer);
            double grazeGain = burningDesire ? 0.02 : 0.01;

            fargoPlayer.DeviGrazeBonus += grazeGain;
            if (fargoPlayer.DeviGrazeBonus > grazeCap)
            {
                fargoPlayer.DeviGrazeBonus = grazeCap;
                if (burningDesire && fargoPlayer.StyxCharge)
                    fargoPlayer.StyxMeter += (int)(FargoSoulsUtil.HighestDamageTypeScaling(Main.LocalPlayer, damage) * 4 * StyxCrown.StyxChargeMultiplier(fargoPlayer.Player, StyxCrown.ChargeContext.Graze)); //as if gaining the damage, times SOU crit
            }
            player.SetCooldown<MasoGraze>(-1); //reset counter whenever successful graze

            if (fargoPlayer.Player.whoAmI == Main.myPlayer)
            {
                string sprite = burningDesire ? "BurningDesire" : "SparklingAdoration";
                int frames = burningDesire ? 26 : 11;
                Color color = burningDesire ? new(255, 35, 108) : Color.Pink;
                CooldownBarManager.Activate("SparklingAdorationGraze", FargoAssets.GetTexture2D("Content/Items/Accessories/Eternity", sprite).Value, color, () => (float)(fargoPlayer.DeviGrazeBonus / GrazeCap(fargoPlayer)), true, 0, () => fargoPlayer.DeviGraze, frames);
            }

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/Graze") { Volume = 0.5f }, Main.LocalPlayer.Center);
            }

            Vector2 baseVel = Vector2.UnitX.RotatedByRandom(2 * Math.PI);
            const int max = 64; //make some indicator dusts
            for (int i = 0; i < max; i++)
            {
                Vector2 vector6 = baseVel * 3f;
                vector6 = vector6.RotatedBy((i - (max / 2 - 1)) * MathHelper.TwoPi / max) + player.Center;
                Vector2 vector7 = vector6 - player.Center;
                //changes color when bonus is maxed
                Dust d = Dust.NewDustPerfect(player.Center, fargoPlayer.DeviGrazeBonus >= grazeCap ? 86 : 228, Scale: fargoPlayer.DeviGrazeBonus >= grazeCap ? 1f : 0.75f);
                d.noGravity = true;
                d.velocity = vector7;
            }
        }
    }
    /*public class DevianttHearts : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DeviEnergyHeader>();
        public override int ToggleItemType => ModContent.ItemType<SparklingAdoration>();
        public override bool ExtraAttackEffect => true;
    }*/
    public class MasoGraze : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DeviEnergyHeader>();
        public override int ToggleItemType => ModContent.ItemType<SparklingAdoration>();
        
    }
}