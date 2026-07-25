using System;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.BrambleBattlemage
{
    [AutoloadEquip(EquipType.Head)]
    public class BrambleBattlemageHat : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/BrambleBattlemage", Name);
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.statManaMax2 += 20;
            player.GetDamage(DamageClass.Magic) += 0.06f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<BrambleBattlemageRobe>() && legs.type == ModContent.ItemType<BrambleBattlemageLeggings>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = getSetBonusString();
            BrambleSetBonus(player, Item);
        }

        public static string getSetBonusString()
        {
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.BrambleBattlemage");
        }

        public static void BrambleSetBonus(Player player, Item item)
        {
            var modPlayer = player.FargoSouls();
            modPlayer.BrambleArmor = true;

            // use something like this for sword mana
            /*
            if (item2.mana > 0)
            {
                if (player.CheckMana(item2.mana / 2, true, false))
                {
                    player.manaRegenDelay = 300;
                }
            }
             */
        }

        public static float BrambleManaRegen(Player player)
        {
            float brambleMultMax = 0.75f;
            float brambleMult = 0.25f;
            float range = 600;
            var enemyIndex = FargoSoulsUtil.FindClosestHostileNPC(player.Center, range, true, true);
            if (enemyIndex.IsWithinBounds(Main.maxNPCs) && Main.npc[enemyIndex] is NPC npc && npc.Alive())
            {
                brambleMult = MathHelper.Lerp(brambleMultMax, brambleMult, MathF.Pow(player.DistanceSQ(npc.Center) / (range * range), 0.5f));
            }

            if (player.manaRegenDelay > 0)
                player.manaRegenDelay += brambleMult;
            return brambleMult;
        }

        public static void BrambleSwordSwing(Player player, Item item)
        {
            if (item.IsWeapon(false) && item.DamageType.CountsAsClass(DamageClass.Melee) && item.useStyle == ItemUseStyleID.Swing)
            {
                int useTime = item.useTime;
                // some items such as katana have massive useTime (katana 100) but low useAnimation (katana 19), but still swing normally, because redigit is just like that
                // clockwork assault rifle effect happens when useAnimation > useTime; nothing happens when useTime < useAnimation afaik except for consuming way too much mana here without this clause
                if (item.useAnimation < item.useTime)
                    useTime = item.useAnimation;
                int manaCost = (int)Math.Ceiling(50f * useTime / 60f);
                float reduce = 1f;
                float mult = 1f;
                CombinedHooks.ModifyManaCost(player, item, ref reduce, ref mult);
                manaCost = (int)(manaCost * reduce * mult);
                if (player.CheckMana(item, manaCost, true, false))
                {
                    if (player.whoAmI == Main.myPlayer)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 dir = Vector2.Normalize(player.FargoSouls().GetLocalMousePosition() - player.Center).RotatedByRandom(MathHelper.PiOver2 * 0.3f);
                            float damage = item.damage * 2f / 3f;
                            damage *= player.ActualClassDamage(DamageClass.Magic) / player.ActualClassDamage(DamageClass.Melee);
                            Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center, dir * Main.rand.NextFloat(18, 22), ModContent.ProjectileType<BrambleLeaf>(), (int)damage, item.knockBack / 2, Main.myPlayer);
                        }
                    }
                    player.manaRegenDelay = player.maxRegenDelay;
                }
            }
        }
        public static void BrambleUseItem(Player player, Item item)
        {
            if (item.IsWeapon(false) && item.DamageType.CountsAsClass(DamageClass.Melee) && item.useStyle == ItemUseStyleID.Swing)
            {
                if (player.itemAnimation > 0)
                    player.manaRegenDelay = player.maxRegenDelay;
            }
        }

        public static void BrambleOnHit(Player player, Item item, Projectile projectile, DamageClass damageClass)
        {
            if (!damageClass.CountsAsClass(DamageClass.Melee))
                return;

            if (projectile != null && !(player.heldProj == projectile.whoAmI || projectile.aiStyle == ProjAIStyleID.NightsEdge))
                return;

            float useSpeed = 0;
            if (item != null)
            {
                // some items such as katana have massive useTime (katana 100) but low useAnimation (katana 19), but still swing normally, because redigit is just like that
                // clockwork assault rifle effect happens when useAnimation > useTime; nothing happens when useTime < useAnimation afaik except for consuming way too much mana here without this clause
                // clockwork assault rifle behavior only affects projectile spawns for broadswords, so useanimation is preferred
                useSpeed = item.useAnimation;
            }

            else if (projectile != null && player.HeldItem != null)
            {
                useSpeed = player.HeldItem.useTime;
                if (projectile.usesIDStaticNPCImmunity && projectile.idStaticNPCHitCooldown > 0 && projectile.idStaticNPCHitCooldown < useSpeed)
                    useSpeed = projectile.idStaticNPCHitCooldown;
                if (projectile.usesLocalNPCImmunity && projectile.localNPCHitCooldown > 0 && projectile.localNPCHitCooldown < useSpeed)
                    useSpeed = projectile.localNPCHitCooldown;

                //things that need to be dictated by global iframes instead of anything else to prevent absurd mana gain
                if (!projectile.usesIDStaticNPCImmunity && !projectile.usesLocalNPCImmunity)
                {
                    //default global is 10f but exceptions are hardcoded as shit
                    switch (projectile.type)
                    {
                        case ProjectileID.Arkhalis:
                        case ProjectileID.Terragrim:
                            useSpeed = 5; break;

                        case ProjectileID.PiercingStarlight:
                            useSpeed = 4; break;

                        default: break;
                    }

                    //non-reworked spears or other melee held styles that need to be dictated by global iframes
                    if (projectile.aiStyle == ProjAIStyleID.Spear && (!SpearRework.ReworkedSpears.Contains(projectile.type) || !WorldSavingSystem.EternityMode || !SoulConfig.Instance.WeaponReworks)
                        || projectile.aiStyle == ProjAIStyleID.Drill || projectile.aiStyle == ProjAIStyleID.Yoyo)
                        useSpeed = Math.Min(10f, useSpeed);
                }
            }

            float gen = 100f * useSpeed / 60f;
            player.statMana += (int)gen;
            if (Main.myPlayer == player.whoAmI)
                player.ManaEffect((int)gen);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Planks>(20)
                .AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 10)
                .AddIngredient(ItemID.Silk, 10)
                .AddTile(TileID.Anvils)

                .Register();
        }
    }
}