using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Accessories.Forces.TimberForce;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class PalmWoodEnchant : BaseEnchant
    {
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<PalmwoodEffect>()];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(183, 141, 86);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 10000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<PalmwoodEffect>(Item);
            player.IncrementCooldownTowards<PalmwoodEffect>(-1, 0);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.PalmWoodHelmet)
                .AddIngredient(ItemID.PalmWoodBreastplate)
                .AddIngredient(ItemID.PalmWoodGreaves)
                .AddIngredient(ItemID.Coral)
                .AddRecipeGroup("FargowiltasSouls:CoconutOrBanana")
                .AddIngredient(ItemID.PalmWoodHammer)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Summon;
            tooltipColor = null;
            scaling = null;
            return (int)(PalmwoodEffect.BaseDamage(Main.LocalPlayer) * Main.LocalPlayer.ActualClassDamage(DamageClass.Summon));
        }
    }
    public class PalmwoodEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<PalmWoodEnchant>();
        public override bool ActiveSkill => Main.LocalPlayer.HasEffectEnchant<PalmwoodEffect>();
        public static int BaseDamage(Player player) => player.FargoSouls().ForceEffect<PalmWoodEnchant>() ? 140 : 18;
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            /*if (player.HasEffect<TimberEffect>() && player.HasEffect<BorealEffect>())
            {
                if (player.Distance(target.Center) > ShadewoodEffect.Range(player, true))
                    return;
                if (player.FargoSouls().PalmWoodForceCD <= 0 && Collision.CanHit(player.Center, 0, 0, target.Center, 0, 0))
                {
                    Vector2 velocity = Vector2.Normalize(target.Center - player.Center) * 18;

                    int damage = 1000;
                    //int damage = hitInfo.SourceDamage;
                    //damage = (int)MathHelper.Clamp(damage, 0, 8000);

                    Projectile.NewProjectile(GetSource_EffectItem(player), player.Center, velocity, ModContent.ProjectileType<PalmwoodShot>(), damage, 2, player.whoAmI);

                    player.FargoSouls().PalmWoodForceCD = 90;
                }
            }*/
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (!stunned && player.whoAmI == Main.myPlayer)
            {
                if (player.ownedProjectileCounts[ModContent.ProjectileType<PalmTreeSentry>()] <= 0 && player.ownedProjectileCounts[ModContent.ProjectileType<PalmwoodAcorn>()] <= 0)
                    player.SetCooldown<PalmwoodEffect>(0);

                if (player.GetCooldown<PalmwoodEffect>() <= 0)
                {
                    float speed = player.ForceEffect<PalmwoodEffect>() ? 15 : 10;
                    if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item1, player.Center);
                    Projectile.NewProjectile(player.GetSource_EffectItem<PalmwoodEffect>(), player.Center, speed * player.DirectionTo(Main.MouseWorld), ModContent.ProjectileType<PalmwoodAcorn>(), BaseDamage(player), 6, player.whoAmI, 20);
                    player.SetCooldown<PalmwoodEffect>(FargoSoulsUtil.SecondsToFrames(10));

                    CooldownBarManager.Activate("PalmTreeCD", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "PalmWoodEnchant").Value, new(183, 141, 86),
                    () => 1f - (float)player.GetCooldown<PalmwoodEffect>() / FargoSoulsUtil.SecondsToFrames(10), activeFunction: () => player.HasEffect<PalmwoodEffect>());
                }
            }
        }
    }
}
