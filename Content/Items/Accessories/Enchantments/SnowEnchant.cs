using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class SnowEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public static readonly Color NameColor = new(37, 195, 242);
        public override Color nameColor => NameColor;

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 50000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<SnowEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            .AddRecipeGroup("FargowiltasSouls:AnySnowHood")
            .AddRecipeGroup("FargowiltasSouls:AnySnowCoat")
            .AddRecipeGroup("FargowiltasSouls:AnySnowPants")
            .AddIngredient(ItemID.FlinxFurCoat)
            .AddIngredient(ItemID.IceBlade)
            .AddIngredient(ItemID.FrostMinnow)

            .AddTile<EnchantedTreeSheet>()
            .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;

            //tooltip gives the maxxed charge dmg always
            int damage = SnowEffect.BaseDamage(Main.LocalPlayer);
            damage += (int)(damage * SnowEffect.MULT_CAP(Main.LocalPlayer)) / 2;
            return damage;
        }
    }
    public class SnowEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<SnowEnchant>();
        public static int BaseDamage(Player player, bool readingFromFrost = false) => FargoSoulsUtil.HighestDamageTypeScaling(player, player.ForceEffect<FrostEffect>() ? 66 : (player.HasEffect<FrostEffect>() || player.ForceEffect<SnowEffect>() || readingFromFrost) ? 40 : 10);
        public static int DamageFormula(Player player)
        {
            int damage = BaseDamage(player);
            float buildup = (float)player.FargoSouls().SnowEnchantBuildup / SNOW_CAP(player);
            damage += (int)(damage * buildup * MULT_CAP(player)) / 2;
            return damage;
        }
        public const int SNOW_DELAY = 60;
        public static int MULT_CAP(Player player) => player.HasEffect<NatureEffect>() ? 12 : 6;
        public static int SNOW_CAP(Player player) => SNOW_DELAY * MULT_CAP(player);
        public override void PostUpdateEquips(Player player)
        {
            if (Main.myPlayer != player.whoAmI)
                return;
            bool nature = player.HasEffect<NatureEffect>();
            bool frost = player.HasEffect<FrostEffect>();
            var modPlayer = player.FargoSouls();

            if (nature)
            {
                if (modPlayer.RainDRTimer > 0)
                    player.endurance += 0.1f;
                if (modPlayer.TerrariaSoul)
                {
                    if (modPlayer.WeaponUseTimer > 0)
                        modPlayer.AncientShadowCounter += 2f / 60;
                    if (!player.HasEffectEnchant<SnowEffect>())
                        return;
                }
            }

            if (!nature)
            {
                string ench = player.HasEffect<FrostEffect>() ? "FrostEnchant" : "SnowEnchant";
                CooldownBarManager.Activate("SnowEnchantCharge", ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/Items/Accessories/Enchantments/" + ench).Value, Color.Lerp(Color.Snow, Color.LightBlue, 0.5f),
                    () => (float)Main.LocalPlayer.FargoSouls().SnowEnchantBuildup / SNOW_CAP(player), default, true, 60 * 10, activeFunction: () => player.HasEffect<SnowEffect>());
            }
            else
            {
                CooldownBarManager.Activate("NatureSporeCharge", FargoTexture.Content.Items.Accessories.Forces.NatureForce.Asset.Value, Color.LimeGreen,
                    () => (float)Main.LocalPlayer.FargoSouls().SnowEnchantBuildup / SNOW_CAP(player), new Vector2(0,-5), true, 60 * 10, activeFunction: () => Main.LocalPlayer.HasEffect<NatureEffect>() && !Main.LocalPlayer.FargoSouls().TerrariaSoul, itemType: ModContent.ItemType<NatureForce>());
            }

            player.IncrementCooldown<SnowEffect>(1);
            if (player.GetCooldown<SnowEffect>() > SNOW_DELAY + 15)
            {
                float maxdistance = nature ? 320 : 120;
                NPC target = null;
                foreach (NPC n in Main.npc.Where(n => n.Alive() && n.CanBeChasedBy(player, false) && Collision.CanHit(player, n)))
                {
                    float distance = n.Hitbox.Distance(player.Center);
                    if (distance < maxdistance)
                    {
                        maxdistance = distance;
                        target = n;
                    }
                }
                if (target != null)
                {
                    if (modPlayer.SnowDelay == 0)
                        modPlayer.SnowDelay = 1; //tell it to start charging
                }

                Vector2 pos = target != null ? target.Center : player.Center;
                if (modPlayer.SnowDelay != 0)
                {
                    if (modPlayer.SnowDelay++ >= 20)
                    {
                        modPlayer.SnowDelay = 0;
                        player.SetCooldown<SnowEffect>(0);
                        float buildup = (float)modPlayer.SnowEnchantBuildup / SNOW_CAP(player);
                        int type = nature ? ModContent.ProjectileType<NatureSporeCloud>() : ModContent.ProjectileType<SnowEnchantMist>();
                        int dmg = nature ? NatureEffect.DamageFormula(player) : DamageFormula(player);
                        Projectile.NewProjectile(GetSource_EffectItem(player), pos, Vector2.Zero, type, DamageFormula(player), 2f, player.whoAmI, ai2: buildup);

                        modPlayer.SnowEnchantBuildup -= SNOW_CAP(player);
                        if (modPlayer.SnowEnchantBuildup < 0)
                            modPlayer.SnowEnchantBuildup = 0;
                    }
                    else
                    {
                        //the dust type here needs to be compatible with customdata
                        int type = nature ? DustID.TintableDustLighted : frost ? DustID.Frost : DustID.SilverFlame;
                        Dust d = Dust.NewDustPerfect(player.Center, type, Scale: 2f);
                        d.velocity = Main.rand.NextVector2Circular(1, 1);
                        d.velocity *= 5 * ((modPlayer.SnowEnchantBuildup / SNOW_CAP(player)) + 1);
                        d.noGravity = true;
                        d.customData = player; //this makes the vel relative to player pos so it doesnt just look like a trail
                        if (nature)
                        {
                            d.color = Color.Green;
                            d.alpha = 255;
                            d.velocity *= 2;
                        }
                    }
                }
                else
                {
                    modPlayer.SnowDelay = 0;
                    modPlayer.SnowEnchantBuildup++;
                    if (modPlayer.WeaponUseTimer <= 0)
                        modPlayer.SnowEnchantBuildup++;

                    if (modPlayer.SnowEnchantBuildup > SNOW_CAP(player))
                        modPlayer.SnowEnchantBuildup = SNOW_CAP(player);
                }
            }
        }
    }
}
