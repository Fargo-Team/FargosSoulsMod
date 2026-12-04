
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Armor;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Reworks;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.BrambleBattlemage
{
    [AutoloadEquip(EquipType.Head)]
    public class BrambleBattlemageHat : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.BrambleBattlemage.BrambleBattlemageHat.KEY;

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            Rectangle rect = new(0, player.headFrame.Y, 40, 60);

            int flip = drawInfo.playerEffect >= SpriteEffects.FlipVertically ? -1 : 1;
            float yOffset = Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height].Y * flip;
            drawInfo.DrawDataCache.Add(drawData with { position = drawData.position + new Vector2(0, yOffset), sourceRect = rect, origin = rect.Size() / 2f });
            return false;
        }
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
            if (item.IsWeapon(false) && player.FargoSouls().BrambleCooldown <= 0)
            {
                int manaCost = 20;
                if (player.CheckMana(item, manaCost, true, false))
                {
                    SoundEngine.PlaySound(SoundID.Grass, player.Center);
                    if (player.whoAmI == Main.myPlayer)
                    {
                        Vector2 dir = Vector2.Normalize(player.FargoSouls().GetLocalMousePosition() - player.Center);
                        float damage = 21;
                        damage *= player.ActualClassDamage(DamageClass.Magic);
                        Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center, dir * 30, ModContent.ProjectileType<BrambleSlash>(), (int)damage, item.knockBack / 2, Main.myPlayer);
                    }
                    player.manaRegenDelay = player.maxRegenDelay;
                    player.FargoSouls().BrambleCooldown += 60; // goes between 60 and -60 to allow overflow
                }
            }
        }
        public static void BrambleUseItem(Player player, Item item)
        {
            if (item.IsWeapon(false) && !item.CountsAsClass(DamageClass.Magic))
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
                    if (projectile.aiStyle == ProjAIStyleID.Spear && !SpearRework.Reworked(projectile.type)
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