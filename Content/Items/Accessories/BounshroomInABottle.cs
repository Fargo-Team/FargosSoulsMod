using System.Collections.Generic;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Waist)]
    public class BounshroomInABottle : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.BounshroomInABottle.KEY;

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
            player.GetJumpState<BounShroomInABottleJump2>().Enable();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Bottle)
                .AddIngredient<Bounshroom>(25)
                .Register();
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.sellPrice(0, 1, 0);
            return base.ReforgePrice(ref reforgePrice, ref canApplyDiscount);
        }
    }
    
    public class BounShroomInABottleJump : ExtraJump
    {
        public override Position GetDefaultPosition() => new After(SandstormInABottle);

        public override IEnumerable<Position> GetModdedConstraints() //hover for explanation, leaving here if we want it later
        {
            foreach (var jump in ExtraJumpLoader.OrderedJumps)
            {
                if (jump.Type != Type)
                    yield return new After(jump);
            }
        }

        public override float GetDurationMultiplier(Player player) => 0.75f;
        public override void UpdateHorizontalSpeeds(Player player)
        {
            player.runAcceleration *= 4f;
            player.maxRunSpeed *= 1f;
        }
        public override void OnStarted(Player player, ref bool playSound)
        {
            int offsetY = player.height;
            if (player.gravDir == -1f)
                offsetY = 0;
            playSound = false;

            SoundEngine.PlaySound(FargosSoundRegistry.BigBounshroom with { MaxInstances = 2}, player.Center);

            offsetY -= 8;
            for (int i = -1; i <= 1; i++)
            {
                Vector2 pos = player.Center + new Vector2(i * 24, offsetY);
                float speedMax = 0.25f;
                int side = Main.rand.NextBool() ? 1 : -1;
                var rotationSpeed = Main.rand.NextFloat(0.15f, speedMax) * side;
                CloudParticle.Spawn(pos, Vector2.UnitY * 0.5f + Main.rand.NextVector2Circular(0.4f, 0.4f), Color.Lerp(Color.Blue, Color.Violet, 0.4f), 80, 1f * Vector2.One, 0.1f, Main.rand.NextFloat(3.1415926f), Main.rand.NextFloat(0.7f, 1.3f) * rotationSpeed / 10f);
            }
        }

        public override void ShowVisuals(Player player)
        {
            int offsetY = player.gravDir == -1f ? 6 : player.height - 6;
            Vector2 pos = new(player.position.X, player.position.Y + offsetY);
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(pos, player.width, 12, ModContent.DustType<BounshroomDust>(), player.velocity.X * 0.3f, player.velocity.Y * 0.3f, 150, Scale: 1.7f);
                dust.fadeIn = 1f;
                dust.velocity *= i < 3 ? 0.1f : 0.6f;
                dust.velocity += player.velocity * ((i % 2 == 0) ? -0.8f : 0.8f);
                dust.noGravity = true;
            }
        }
    }

    public class BounShroomInABottleJump2 : BounShroomInABottleJump { }
}