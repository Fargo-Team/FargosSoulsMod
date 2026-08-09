using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    [AutoloadEquip(EquipType.Back)]
    public class SnipersSoul : BaseSoul
    {
        public Asset<Texture2D> glowTexture;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 12));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            if (!Main.dedServ)
                glowTexture = FargoAssets.GetTexture2D("Content/Items/Accessories/Souls", Name + "_BackGlow");
        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glowTexture.Value, color = Color.White });
            return false;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            //reduce ammo consume
            player.FargoSouls().RangedSoul = true;
            player.GetDamage(DamageClass.Ranged) += 0.22f;
            player.GetCritChance(DamageClass.Ranged) += 10;
            player.GetArmorPenetration(DamageClass.Generic) += 5;

            //add new effects
            player.magicQuiver = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            //.AddIngredient(ItemID.RangerEmblem)
            .AddRecipeGroup("FargowiltasSouls:AnyQuiver")
            .AddRecipeGroup("FargowiltasSouls:AnySniperScope")
            .AddRecipeGroup("FargowiltasSouls:AnySharktoothNecklace")
            //prehm
            .AddIngredient(ItemID.Blowpipe)
            .AddIngredient(ItemID.Boomstick)
            .AddIngredient(ItemID.BeesKnees)
            //.AddIngredient(ItemID.HellwingBow)
            .AddIngredient(ItemID.PhoenixBlaster)
            //hm
            .AddIngredient(ItemID.DaedalusStormbow)
            .AddIngredient(ItemID.Megashark)
            .AddIngredient(ItemID.PiranhaGun)
            //.AddIngredient(ItemID.ElfMelter)
            .AddIngredient(ItemID.Tsunami)
            //.AddIngredient(ItemID.Xenopopper)

            //old recipe
            //.AddIngredient(ItemID.DartPistol)
            //.AddIngredient(ItemID.Megashark)
            //.AddIngredient(ItemID.PulseBow)
            //.AddIngredient(ItemID.NailGun)
            //.AddIngredient(ItemID.PiranhaGun)
            //.AddIngredient(ItemID.SniperRifle)
            //.AddIngredient(ItemID.Tsunami)
            //.AddIngredient(ItemID.StakeLauncher)
            //.AddIngredient(ItemID.ElfMelter)
            //.AddIngredient(ItemID.Xenopopper)
            //.AddIngredient(ItemID.Celeb2)

            .AddTile<LuminiteOmniforgeTile>()
            .Register();

            //alt recipe with abom energy instead of weapons
            CreateRecipe()
            .AddRecipeGroup("FargowiltasSouls:AnyQuiver")
            .AddRecipeGroup("FargowiltasSouls:AnySniperScope")
            .AddRecipeGroup("FargowiltasSouls:AnySharktoothNecklace")
            .AddIngredient(ItemID.PiranhaGun)
            .AddIngredient(ItemID.Tsunami)
            .AddIngredient<AbomEnergy>(10)
            .AddTile<LuminiteOmniforgeTile>()
            .Register();
        }
    }
}
