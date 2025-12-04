using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ModPlayers;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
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
            return SnowEffect.DamageFormula(Main.LocalPlayer);
        }
    }
    public class SnowEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<SnowEnchant>();
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            //target.AddBuff(BuffID.Frostburn, 120);
        }
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, player.ForceEffect<FrostEffect>() ? 41 : player.HasEffect<FrostEffect>() || player.ForceEffect<SnowEffect>() ? 22 : 6);
        public static int DamageFormula(Player player)
        {
            int damage = BaseDamage(player);
            float buildup = (float)player.FargoSouls().SnowEnchantBuildup / SNOW_CAP;
            damage += (int)(damage * buildup * MULT_CAP);
            return damage;
        }
        public const int MULT_CAP = 8;
        public const int SNOW_DELAY = 70;
        public const int SNOW_CAP = SNOW_DELAY * MULT_CAP;
        public override void PostUpdateEquips(Player player)
        {
            if (Main.myPlayer != player.whoAmI)
                return;
            if (player.HasEffect<NatureSporeCloudEffect>())
                return;
            var modPlayer = player.FargoSouls();

            if (player.ownedProjectileCounts[ModContent.ProjectileType<SnowEnchantMist>()] <= 0)
            {
                modPlayer.SnowEnchantBuildup++;
                if (modPlayer.WeaponUseTimer <= 0)
                    modPlayer.SnowEnchantBuildup++;
            }

            if (modPlayer.SnowEnchantBuildup > SNOW_CAP)
                modPlayer.SnowEnchantBuildup = SNOW_CAP;

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("SnowEnchantCharge", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "SnowEnchant").Value, SnowEnchant.NameColor,
                    () => (float)Main.LocalPlayer.FargoSouls().SnowEnchantBuildup / SNOW_CAP, true, 60 * 10, activeFunction: () => player.HasEffect<SnowEffect>() && player.HasEffectEnchant<SnowEffect>());


            player.IncrementCooldown<SnowEffect>(1);
            if (player.GetCooldown<SnowEffect>() > SNOW_DELAY + 15)
            {
                float knockBack = 2f;
                float num = 180f;
                NPC npc = null;
                for (int i = 0; i < 200; i++)
                {
                    NPC npc2 = Main.npc[i];
                    if (npc2 != null && npc2.active && npc2.CanBeChasedBy(player, false) && Collision.CanHit(player, npc2))
                    {
                        float num2 = Vector2.Distance(npc2.Center, player.Center);
                        if (num2 < num)
                        {
                            num = num2;
                            npc = npc2;
                        }
                    }
                }
                if (npc != null)
                {
                    player.SetCooldown<SnowEffect>(0);

                    Vector2 spawnPos = npc.Center + npc.DirectionTo(player.Center) * 28;
                    spawnPos += Main.rand.NextVector2Circular(38, 38);
                    float buildup = (float)modPlayer.SnowEnchantBuildup / SNOW_CAP;

                    int damage = DamageFormula(player);

                    Projectile.NewProjectile(GetSource_EffectItem(player), spawnPos, Vector2.Zero, ModContent.ProjectileType<SnowEnchantMist>(), damage, knockBack, player.whoAmI, 0f, -1, ai2: buildup);

                    modPlayer.SnowEnchantBuildup -= SNOW_CAP / 2;
                    if (modPlayer.SnowEnchantBuildup < 0)
                        modPlayer.SnowEnchantBuildup = 0;
                }
            }
        }
        /*
        public static int BaseDamage(Player player) => (int)(player.FargoSouls().ForceEffect<FrostEnchant>() ? 100 : (player.HasEffect<FrostEffect>() ? 50 : 18) * player.ActualClassDamage(DamageClass.Magic));
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                FargoSoulsPlayer modPlayer = player.FargoSouls();
                int maxIcicles = player.HasEffect<FrostEffect>() ? 10 : 5;
                int type = ModContent.ProjectileType<FrostIcicle>();
                if (modPlayer.icicleCD <= 0 && modPlayer.IcicleCount < maxIcicles && player.ownedProjectileCounts[type] < maxIcicles)
                {
                    modPlayer.IcicleCount++;

                    //kill all current ones
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];

                        if (proj.active && proj.type == type && proj.owner == player.whoAmI)
                        {
                            proj.active = false;
                            proj.netUpdate = true;
                        }
                    }

                    //respawn in formation
                    for (int i = 0; i < modPlayer.IcicleCount; i++)
                    {
                        float radians = 360f / modPlayer.IcicleCount * i * (float)(Math.PI / 180);
                        FargoSoulsUtil.NewProjectileDirectSafe(GetSource_EffectItem(player), player.Center, Vector2.Zero, type, 0, 0f, player.whoAmI, 5, radians);
                    }

                    float dustScale = 1.5f;

                    if (modPlayer.IcicleCount % maxIcicles == 0)
                    {
                        dustScale = 3f;
                    }

                    //dust
                    for (int j = 0; j < 20; j++)
                    {
                        Vector2 vector6 = Vector2.UnitY * 5f;
                        vector6 = vector6.RotatedBy((j - (20 / 2 - 1)) * 6.28318548f / 20) + player.Center;
                        Vector2 vector7 = vector6 - player.Center;
                        int d = Dust.NewDust(vector6 + vector7, 0, 0, DustID.MagicMirror);
                        Main.dust[d].noGravity = true;
                        Main.dust[d].scale = dustScale;
                        Main.dust[d].velocity = vector7;

                        if (modPlayer.IcicleCount % maxIcicles == 0)
                        {
                            Main.dust[d].velocity *= 2;
                        }
                    }

                    modPlayer.icicleCD = 30;
                }

                if (modPlayer.icicleCD > 0)
                    modPlayer.icicleCD--;

                if (modPlayer.IcicleCount >= 1 && player.controlUseItem && player.HeldItem.IsWeapon() && player.HeldItem.createTile == -1 && player.HeldItem.createWall == -1 && player.HeldItem.ammo == AmmoID.None)
                {

                    int dmg = modPlayer.ForceEffect<FrostEnchant>() ? 100 : (player.HasEffect<FrostEffect>() ? 50 : 18);

                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];

                        if (proj.active && proj.type == type && proj.owner == player.whoAmI)
                        {
                            bool stayFrosty = player.HasEffect<FrostEffect>();
                            Vector2 vel = (Main.MouseWorld - proj.Center).SafeNormalize(-Vector2.UnitY);
                            vel *= stayFrosty ? 20f : 10f;
                            int attackType = stayFrosty ? ProjectileID.Blizzard : ProjectileID.SnowBallFriendly;
                            int p = Projectile.NewProjectile(GetSource_EffectItem(player), proj.Center, vel, attackType, (int)(dmg * player.ActualClassDamage(DamageClass.Magic)), 1f, player.whoAmI);
                            if (p != Main.maxProjectiles)
                            {
                                Main.projectile[p].DamageType = DamageClass.Magic;
                                Main.projectile[p].FargoSouls().CanSplit = false;
                                if (player.HasEffect<FrostEffect>() || player.ForceEffect<SnowEffect>())
                                    Main.projectile[p].FargoSouls().FrostFreeze = true;
                            }

                            proj.Kill();
                        }
                    }

                    modPlayer.IcicleCount = 0;
                    modPlayer.icicleCD = 120;
                }
            }
       
        }
         */
    }
}
