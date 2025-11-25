using System;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Accessories.Forces.TimberForce;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class ShadewoodEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(88, 104, 118);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 10000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<ShadewoodEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ShadewoodHelmet)
                .AddIngredient(ItemID.ShadewoodBreastplate)
                .AddIngredient(ItemID.ShadewoodGreaves)
                .AddIngredient(ItemID.ViciousMushroom)
                .AddRecipeGroup("FargowiltasSouls:RambutanOrBloodOrange")
                .AddIngredient(ItemID.Deathweed)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            scaling = (int)((player.HeldItem.damage + player.FindAmmo([player.HeldItem.useAmmo]).damage) * player.ActualClassDamage(player.HeldItem.DamageType));
            if (scaling < 0)
                scaling = 0;
            damageClass = DamageClass.Melee;
            tooltipColor = null;

            if (scaling < (player.ForceEffect<ShadewoodEffect>() ? 60 : 30))
            {
                scaling = null;
                return (player.ForceEffect<ShadewoodEffect>() ? 60 : 30);
            }
            scaling = (int)ShadewoodEffect.GetScaledDamage(player, (float)scaling);
            return 150;
        }
    }
    public class ShadewoodEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<TimberHeader>();
        public override int ToggleItemType => ModContent.ItemType<ShadewoodEnchant>();
        public static int Range(Player player, bool forceEffect) => (int)((forceEffect ? 400f : 200f) * (1f + player.FargoSouls().AuraSizeBonus));
        public static int MaxCharge = 180;
        public static bool MadeSound;
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (player.whoAmI != Main.myPlayer)
                return;
            bool forceEffect = modPlayer.ForceEffect<ShadewoodEnchant>();
            int dist = Range(player, forceEffect);
            float count = 1;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.Alive() && npc.Hostile())
                {
                    Vector2 npcComparePoint = FargoSoulsUtil.ClosestPointInHitbox(npc, player.Center);
                    if (modPlayer.ShadewoodCharge >= 0 && player.Distance(npcComparePoint) < dist && (forceEffect || Collision.CanHitLine(player.Center, 0, 0, npcComparePoint, 0, 0)))
                    {
                        count++;
                        if (count < 10)
                        {
                            modPlayer.ShadewoodCharge += 2f / (count);
                            if (Main.rand.NextBool(count) && modPlayer.ShadewoodCharge < MaxCharge)
                            {
                                int d = Dust.NewDust(npc.position, npc.width, npc.height, ModContent.DustType<ShadewoodDust>(), Scale: 1.5f);
                                Main.dust[d].customData = player;
                            }
                        }
                    }
                }
            }

            if (modPlayer.ShadewoodCharge < 0) //this is for a short cd period while the blood gut is out
                modPlayer.ShadewoodCharge++;
            if (modPlayer.ShadewoodCharge >= MaxCharge)
            {
                modPlayer.ShadewoodCharge = MaxCharge;
                if (!MadeSound && !Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Zombie25, player.Center);
                    MadeSound = true;
                }
                if (Main.rand.NextBool(2))
                {
                    int d = Dust.NewDust(player.position, player.width, player.height, ModContent.DustType<ShadewoodDust>(), Scale: 1f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 0.5f;
                    Main.dust[d].velocity.Y -= 5;
                }
            }
            else MadeSound = false;

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("ShadewoodEnchantBuildup", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "ShadewoodEnchant").Value, Color.DarkRed,
                    () => (int)(Main.LocalPlayer.FargoSouls().ShadewoodCharge) / (float)MaxCharge, true, activeFunction: player.HasEffect<ShadewoodEffect>);
            if (!MoltenAuraProj.CombinedAura(player))
            {
                int visualProj = ModContent.ProjectileType<ShadewoodAuraProj>();
                if (player.ownedProjectileCounts[visualProj] <= 0)
                {
                    Projectile.NewProjectile(GetSource_EffectItem(player), player.Center, Vector2.Zero, visualProj, 0, 0, Main.myPlayer);
                }
            }

        }
        public static float GetScaledDamage(Player player, float sourceDamage)
        {
            bool force = player.ForceEffect<ShadewoodEffect>();
            float dmg = sourceDamage * 1.5f;
            float softcapMult = force ? 2.5f : 1f;
            if (dmg > 50f * softcapMult)
                dmg = ((100f * softcapMult) + dmg) / 3f;
            if (dmg < (force ? 60 : 30))
                dmg = force ? 60 : 30;
            return dmg;
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            ShadewoodProc(player, target, projectile, baseDamage);
        }
        public static void ShadewoodProc(Player player, NPC target, Projectile projectile, int baseDamage)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool forceEffect = modPlayer.ForceEffect<ShadewoodEnchant>();
            if (modPlayer.ShadewoodCharge >= MaxCharge && (projectile == null || projectile.type != ModContent.ProjectileType<SuperBlood>()) && player.whoAmI == Main.myPlayer)
            {
                modPlayer.ShadewoodCharge = -60;

                Vector2 rot = player.DirectionTo(target.Center);
                if (projectile != null && projectile.oldVelocity.Length() > 0)
                    rot = projectile.oldVelocity.ToRotation().ToRotationVector2(); //oldvelocity used to compensate for projs that change vel on hit

                float dmg = GetScaledDamage(player, baseDamage);
                Projectile.NewProjectile(player.GetSource_EffectItem<ShadewoodEffect>(), target.Center, rot, ModContent.ProjectileType<SuperBloodCut>(), (int)dmg, 0f, Main.myPlayer, target.whoAmI, forceEffect ? 1 : 0);

                if (forceEffect)
                {
                    target.AddBuff(BuffID.Ichor, 120);
                }
            }
        }
    }
}
