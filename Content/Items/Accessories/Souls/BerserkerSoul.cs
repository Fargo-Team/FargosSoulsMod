using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    [AutoloadEquip(EquipType.HandsOn, EquipType.HandsOff)]
    public class BerserkerSoul : BaseSoul
    {
        public override float DrawScaleMultiplier => 1.1f;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 15));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Texture2D glow = ModContent.Request<Texture2D>(equipTexture.Texture + "Glow", AssetRequestMode.ImmediateLoad).Value;
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glow, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow) });
            return false;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.22f;
            player.GetCritChance(DamageClass.Melee) += 10;

            player.AddEffect<MeleeSpeedEffect>(Item);

            player.FargoSouls().MeleeSoul = true;

            //gauntlet
            player.kbGlove = true;
            player.autoReuseGlove = true;
            player.meleeScaleGlove = true;

            player.counterWeight = 556 + Main.rand.Next(6);
            player.yoyoGlove = true;
            player.yoyoString = true;

        }

        public override void AddRecipes()
        {
            CreateRecipe()

            //.AddIngredient(ItemID.WarriorEmblem)
            .AddIngredient(ItemID.FireGauntlet)
            .AddIngredient(ItemID.YoyoBag)
            //prehm weps
            .AddRecipeGroup("FargowiltasSouls:BallOHurtOrTheRottedFork")
            .AddIngredient(ItemID.Trimarang)
            //.AddRecipeGroup("FargowiltasSouls:AnyPhaseblade")
            .AddIngredient(ItemID.HiveFive)
            .AddIngredient(ItemID.DarkLance)
            //hm weps
            //.AddIngredient(ItemID.DripplerFlail)
            .AddIngredient(ItemID.LightDisc)
            //.AddIngredient(ItemID.Keybrand)
            .AddIngredient(ItemID.TheEyeOfCthulhu)
            .AddRecipeGroup("FargowiltasSouls:ScourgeoftheCorruptorOrVampireKnives")
            .AddIngredient(ItemID.Flairon)

            //old recipe
            //.AddIngredient(ItemID.KOCannon)
            //.AddIngredient(ItemID.IceSickle)
            //.AddIngredient(ItemID.DripplerFlail)
            //.AddIngredient(ItemID.ScourgeoftheCorruptor)
            //.AddIngredient(ItemID.Kraken)
            //.AddIngredient(ItemID.Flairon)
            //.AddIngredient(ItemID.MonkStaffT3)
            //.AddIngredient(ItemID.NorthPole)
            //.AddIngredient(ItemID.Zenith)

            .AddTile<LuminiteOmniforgeTile>()
            .Register();

            //alt recipe with abom energy instead of weapons
            CreateRecipe()
            .AddIngredient(ItemID.FireGauntlet)
            .AddIngredient(ItemID.YoyoBag)
            .AddRecipeGroup("FargowiltasSouls:ScourgeoftheCorruptorOrVampireKnives")
            .AddIngredient<AbomEnergy>(10)
            .AddTile<LuminiteOmniforgeTile>()
            .Register();
        }
    }
    public class MeleeSpeedEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<UniverseHeader>();
        public override int ToggleItemType => ModContent.ItemType<BerserkerSoul>();
        public override void PostUpdateEquips(Player player)
        {
            player.GetAttackSpeed(DamageClass.Melee) += .2f;
        }
    }
}
