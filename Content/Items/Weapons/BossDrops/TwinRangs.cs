
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class TwinRangs : SoulsItem
    {

        #region Balancing

        public static class RetirangData
        {
            public static int ID => ModContent.ProjectileType<Retirang>();
            public static int BaseDamage => 28;
            public static float ThrowVelocity => 30;
            public static int ReturnTime => 60;
            public static int UseTime => 35;
            public static float Knockback => 3;
            public static int ImmunityFrames => 60;
            public static int Lifetime => 600;
            public static int OrbitingRangCount => 5;
            public static int OrbitTime => SpazmarangData.UseTime * OrbitingRangCount;
            public static int OrbitDistance => 60;
            public static float LaserDamageMult => 0.5f;
            public static int LaserFirerate => 60;
            public static float MultihitPenalty => 0.1f;

        };
        public static class SpazmarangData
        {
            public static int ID => ModContent.ProjectileType<Spazmarang>();
            public static int BaseDamage => 127;
            public static float ThrowVelocity => 48;
            public static int ReturnTime => 50;
            public static int UseTime => 45;
            public static float Knockback => 3;
            public static int ImmunityFrames => -1;
            public static int Lifetime => 120;
            public static float DashDamageMult => 1.5f;
            public static float DashVelocityMult => 1f;
            public static int DashHitstopFrames => 2;
            public static int CusedInfernoDuration => 300;
            public static float MultihitPenalty => 0.1f;

        };

        #endregion

        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.TwinRangs.KEY;
        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        public override bool AltFunctionUse(Player player) => true;
        public override void SetDefaults()
        {
            Item.damage = RetirangData.BaseDamage;
            Item.DamageType = DamageClass.Melee;
            Item.width = 30;
            Item.height = 30;
            Item.useTime = RetirangData.UseTime;
            Item.useAnimation = RetirangData.UseTime;
            Item.noUseGraphic = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = RetirangData.Knockback;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ItemRarityID.Pink;
            Item.shootSpeed = RetirangData.ThrowVelocity;
            Item.shoot = RetirangData.ID;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(RetirangData.OrbitingRangCount);
        public override bool CanUseItem(Player player)
        {
            Item.useTime = Item.useAnimation = player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed ? RetirangData.UseTime : SpazmarangData.UseTime;
            return true;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                knockback *= SpazmarangData.Knockback / RetirangData.Knockback;
                damage = (int)(damage * SpazmarangData.BaseDamage / (float)RetirangData.BaseDamage);
                type = SpazmarangData.ID;
                velocity *= SpazmarangData.ThrowVelocity / RetirangData.ThrowVelocity;
            }
        }
    }
}