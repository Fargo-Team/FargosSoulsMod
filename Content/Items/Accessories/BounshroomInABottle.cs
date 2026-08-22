using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Waist)]
    public class BounshroomInABottle : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories", Name);

        public override void SetDefaults()
        {   
            Item.height = 30;
            Item.width = 22;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetJumpState<BounShroomInABottleJump>().Enable();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Bottle)
                .AddIngredient<Bounshroom>(25)
                .Register();
        }
    }
    public class BounShroomInABottleJump : ExtraJump
    {
        public override Position GetDefaultPosition() => AfterBottleJumps;

        public override IEnumerable<Position> GetModdedConstraints() //hover for explanation, leaving here if we want it later
        {
            foreach (var jump in ExtraJumpLoader.OrderedJumps)
            {
                if (jump.Type != Type)
                    yield return new After(jump);
            }
        }

        public override float GetDurationMultiplier(Player player) => 0.5f;
        public override void OnStarted(Player player, ref bool playSound)
        {
            int offsetY = player.height;
            if (player.gravDir == -1f)
                offsetY = 0;
            playSound = false;
            SoundEngine.PlaySound(FargosSoundRegistry.BigBounshroom, player.position);

            offsetY -= 8;
            for (int i = -1; i <= 1; i++)
            {
                new SmokeCloudParticle(player.position + new Vector2(i * 24, offsetY), Vector2.UnitY * 2.25f, Color.Blue, 80, 0.3f, 1f).Spawn();

                new SmokeCloudParticle(player.position + new Vector2(i * 24, offsetY), Vector2.UnitY * 2.25f, Color.Purple, 80, 0.15f, 1f).Spawn();
            }
            

        }
    }
}