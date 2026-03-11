using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [AutoloadEquip(EquipType.Shoes)]
    public class ZephyrBoots : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);

        public override void SetStaticDefaults()
        {
            FargoItemSets.DuplicatableItems[Type] = DupeType.MaterialsDupable;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 10);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            //terraspark
            player.accRunSpeed = 6.75f;
            player.rocketBoots = player.vanityRocketBoots = ArmorIDs.RocketBoots.TerrasparkBoots;
            player.moveSpeed += 0.08f;
            player.iceSkate = true;

            //lava wader
            player.waterWalk = true;
            player.fireWalk = true;
            player.lavaMax += 420;
            player.lavaRose = true;

            //fart balloon
            player.AddEffect<ZephyrJump>(Item);
            player.jumpBoost = true;
            player.noFallDmg = true;

            player.FargoSouls().ZephyrusBootEffects = true; //custom rocket/hermes visuals
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.TerrasparkBoots)
                .AddIngredient(ItemID.BalloonHorseshoeFart)
                .AddIngredient(ModContent.ItemType<EurusSock>())
                .AddIngredient(ModContent.ItemType<DeviatingEnergy>(), 10)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
    public class ZephyrJump : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DeviEnergyHeader>();
        public override int ToggleItemType => ModContent.ItemType<ZephyrBoots>();
        public override bool ExtraJumpEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                player.GetJumpState<ZephyrusJump>().Enable();
                if (player.GetJumpState(ExtraJump.FartInAJar).Active) //no downgrade stack
                    player.GetJumpState(ExtraJump.FartInAJar).Disable();

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncPlayer, number: player.whoAmI);
            }
        }
    }

    public class ZephyrusJump : ExtraJump
    {
        //should be identical to fart jump aside from visuals
        public override Position GetDefaultPosition() => new Before(FartInAJar);
        public override float GetDurationMultiplier(Player player) => 2f;
        public override void UpdateHorizontalSpeeds(Player player)
        {
            player.runAcceleration *= 3f;
            player.maxRunSpeed *= 1.75f;
        }

        public override void OnStarted(Player player, ref bool playSound)
        {
            int offsetY = player.gravDir == -1f ? -16 : player.height - 16;

            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustDirect(player.position + new Vector2(-34f, offsetY), 102, 32, ModContent.DustType<ZephyrusDust>(), -player.velocity.X * 0.5f, player.velocity.Y * 0.5f, 100, Scale: 1.5f);
                dust.velocity = dust.velocity * 0.5f - player.velocity * new Vector2(0.1f, 0.3f);
            }

            SpawnCloudPoof(player, player.Top + new Vector2(-16f, offsetY));
            SpawnCloudPoof(player, player.position + new Vector2(-36f, offsetY));
            SpawnCloudPoof(player, player.TopRight + new Vector2(4f, offsetY));
        }

        private static void SpawnCloudPoof(Player player, Vector2 position)
        {
            int type = Main.rand.NextFromList(11, 220, 435);
            type += Main.rand.Next(0, 3);

            Gore gore = Gore.NewGoreDirect(player.GetSource_FromThis(), position, -player.velocity, type);
            gore.velocity.X = gore.velocity.X * 0.1f - player.velocity.X * 0.1f;
            gore.velocity.Y = gore.velocity.Y * 0.1f - player.velocity.Y * 0.05f;
        }

        public override void ShowVisuals(Player player)
        {
            int num7 = player.gravDir == -1 ? player.height - 6 : player.height;

            Dust d = Dust.NewDustDirect(new Vector2(player.position.X - 4f, player.position.Y + (float)num7), player.width + 8, 4, ModContent.DustType<ZephyrusDust>(), (0f - player.velocity.X) * 0.5f, player.velocity.Y * 0.5f, 100, Scale: 1.5f);
            d.velocity.X = d.velocity.X * 0.5f - player.velocity.X * 0.1f;
            d.velocity.Y = d.velocity.Y * 0.5f - player.velocity.Y * 0.3f;
            d.velocity *= 0.5f;
        }
    }
}
