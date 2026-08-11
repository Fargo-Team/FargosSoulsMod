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
    [AutoloadEquip(EquipType.Face)]

    public class ArchWizardsSoul : BaseSoul
    {
        public Asset<Texture2D> glowTexture;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 48));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ArmorIDs.Face.Sets.DrawInFaceFlowerLayer[Item.faceSlot] = true;

            if (!Main.dedServ)
                glowTexture = FargoAssets.GetTexture2D("Content/Items/Accessories/Souls", Name + "_FaceGlow");

        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glowTexture.Value, color = Color.White });
            return false;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().MagicSoul = true;
            player.GetDamage(DamageClass.Magic) += .22f;
            player.GetCritChance(DamageClass.Magic) += 10;
            player.statManaMax2 += 100;
            player.manaCost -= 0.2f;
            //accessorys
            player.manaFlower = true;
            //add mana cloak
            player.manaMagnet = true;
            player.magicCuffs = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            //.AddIngredient(ItemID.SorcererEmblem)
            .AddIngredient(ItemID.CelestialEmblem)
            .AddRecipeGroup("FargowiltasSouls:AnyMagicCuffs")
            .AddRecipeGroup("FargowiltasSouls:AnyManaFlower")
            //prehm weps
            .AddRecipeGroup("FargowiltasSouls:AnyGemStaff")
            .AddRecipeGroup("FargowiltasSouls:VilethornOrCrimsonRod")
            .AddIngredient(ItemID.WeatherPain)
            //.AddIngredient(ItemID.AquaScepter)
            .AddIngredient(ItemID.DemonScythe)
            //hm weps
            //.AddIngredient(ItemID.SharpTears) //Blood Thorn
            .AddIngredient(ItemID.MeteorStaff)
            .AddIngredient(ItemID.VenomStaff)
            .AddIngredient(ItemID.RainbowGun)
            .AddIngredient(ItemID.FairyQueenMagicItem) // Nightglow
            //.AddIngredient(ItemID.LaserMachinegun)


            //old recipe
            //.AddIngredient(ItemID.MedusaHead)
            //.AddIngredient(ItemID.SharpTears)
            //.AddIngredient(ItemID.MagnetSphere)
            //.AddIngredient(ItemID.RainbowGun)
            //.AddIngredient(ItemID.ApprenticeStaffT3)
            //.AddIngredient(ItemID.SparkleGuitar)
            //.AddIngredient(ItemID.RazorbladeTyphoon)
            ////.AddIngredient(ItemID.BlizzardStaff);
            //.AddIngredient(ItemID.LaserMachinegun)
            //.AddIngredient(ItemID.LastPrism)

            .AddTile<LuminiteOmniforgeTile>()
            .Register();

            //alt recipe with abom energy instead of weapons
            CreateRecipe()
            .AddIngredient(ItemID.CelestialEmblem)
            .AddRecipeGroup("FargowiltasSouls:AnyMagicCuffs")
            .AddRecipeGroup("FargowiltasSouls:AnyManaFlower")
            .AddIngredient(ItemID.RainbowGun)
            .AddIngredient(ItemID.FairyQueenMagicItem) // Nightglow
            .AddIngredient<AbomEnergy>(10)
            .AddTile<LuminiteOmniforgeTile>()
            .Register();
        }
    }
}
