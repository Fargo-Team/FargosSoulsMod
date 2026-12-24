using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    public class SlimeSlingingSlasher : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.SwarmDrops.SlimeSlingingSlasher.KEY;

        public override void SetStaticDefaults() => SpiritReforgedSets.IsSword[Type] = true;

        public override void SetDefaults()
        {
            Item.damage = 845;
            Item.DamageType = DamageClass.Melee;
            Item.width = 48;
            Item.height = 64;
            Item.useTime = 23;
            Item.useAnimation = 23;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 20);
            Item.rare = ModContent.RarityType<CosmosRarity>();
            //Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.scale = 1.5f;

            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.shoot = ModContent.ProjectileType<SlimeSlingingSlasherProj>();
            Item.shootSpeed = 1f;
        }

        public override void HoldItem(Player player) //fancy momentum swing, this should be generalized and applied to other swords imo
        {


        }
        public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers)
        {

        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {

        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<SlimeKingsSlasher>()
            .AddIngredient<EnergizerSlime>()
            .AddIngredient(ItemID.LunarBar, 10)

            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}
