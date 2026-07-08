using Fargowiltas;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Achievements.Gameplay;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Accessories;
using FargowiltasSouls.Content.Projectiles.Armor;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Nekomi
{
    [AutoloadEquip(EquipType.Head)]
    public class NekomiHood : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Nekomi", Name);
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 1, 50);
            Item.defense = 6;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.07f;
            player.maxMinions += 1;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<NekomiHoodie>() && legs.type == ModContent.ItemType<NekomiLeggings>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = getSetBonusString();
            NekomiSetBonus(player, Item);
        }

        public static string getSetBonusString()
        {
            string key = Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.UP" : "Key.DOWN");
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Nekomi", key);
        }

        public const int maxMeter = 3000;
        public const int meterThreshold = maxMeter / maxTokens;
        public const int maxTokens = 9;
        public const int SuperAttackMaxWindow = 30;

        public const int HealPerToken = 2;

        public static void NekomiSetBonusKey(Player player)
        {
            player.TryGetModPlayer<NekomiPlayer>(out NekomiPlayer np);
            if (np.NekomiSet && player.whoAmI == Main.myPlayer)
            {
                bool superAttack = np.NekomiAttackReadyTimer > 0;
                if (superAttack)
                {
                    int baseDamage = 450;
                    if (!Main.hardMode)
                        baseDamage /= 2;
                    FargoSoulsUtil.NewSummonProjectile(player.GetSource_Misc(""), player.Center, Vector2.Zero, ModContent.ProjectileType<NekomiDevi>(), baseDamage, 16f, player.whoAmI);
                    SoundEngine.PlaySound(SoundID.Item43, player.Center);
                    np.NekomiMeter = 0;
                    np.NekomiAttackReadyTimer = 0;

                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile p = Main.projectile[i];
                        if (p.Alive() && p.type == ModContent.ProjectileType<NekomiToken>())
                            p.ai[2] = 1;
                       
                    }

                    if (Main.myPlayer == player.whoAmI)
                    {
                        ModContent.GetInstance<SuperAttackAchievement>().Condition.Complete();
                    }
                }
                else
                {
                    int hearts = (int)((double)np.NekomiMeter / maxMeter * maxTokens);

                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {   
                        Projectile p = Main.projectile[i];
                        if (p.Alive() && p.type == ModContent.ProjectileType<NekomiToken>())
                            p.ai[1] = 1; 
                    }

                    if (hearts > 0)
                        np.NekomiMeter = 0;
                }
            }
        }
        public static void NekomiSetBonus(Player player, Item item)
        {
            player.GetDamage(DamageClass.Generic) += 0.07f;
            player.GetCritChance(DamageClass.Generic) += 7;
            player.maxMinions += 1;

            FargoSoulsPlayer fargoPlayer = player.FargoSouls();
            player.TryGetModPlayer<NekomiPlayer>(out NekomiPlayer np);
            fargoPlayer.Graze = true;
            np.NekomiSet = true;

            player.AddEffect<MasoGrazeRing>(item);
            if (fargoPlayer.Graze && player.whoAmI == Main.myPlayer && player.HasEffect<MasoGrazeRing>() && player.ownedProjectileCounts[ModContent.ProjectileType<GrazeRing>()] < 1)
                Projectile.NewProjectile(player.GetSource_Accessory(item), player.Center, Vector2.Zero, ModContent.ProjectileType<GrazeRing>(), 0, 0f, Main.myPlayer);

            //const int decayTime = 420;
            if (np.NekomiTimer > 0)
            {
                const int bonusSpeedPoint = 90;
                int increment = np.NekomiTimer / bonusSpeedPoint + 1;
                np.NekomiTimer -= increment;
                np.NekomiMeter += increment;

                if (np.NekomiMeter > maxMeter)
                    np.NekomiMeter = maxMeter;
            }

            if (player.whoAmI == Main.myPlayer)
            {
                CooldownBarManager.Activate("NekomiHoodGraze", FargoAssets.GetTexture2D("Content/Items/Armor/Nekomi", "NekomiHood").Value, Color.DeepPink, () => (float)np.NekomiMeter / maxMeter, true, 0, () => np.NekomiSet);

                if (np.NekomiMeter >= maxMeter)
                    np.NekomiAttackReadyTimer = FargoSoulsPlayer.SuperAttackMaxWindow;
            }
        }

        public static void OnGraze(Player player)//, int damage)
        {
            player.TryGetModPlayer<NekomiPlayer>(out NekomiPlayer np);
            if (np.NekomiSet)
                np.NekomiTimer = Math.Clamp(np.NekomiTimer + 60, 0, 420);        

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/Graze") { Volume = 0.5f }, Main.LocalPlayer.Center);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.Silk, 10)
            .AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 6)
            .AddIngredient(ItemID.PinkGel, 5)
            .AddIngredient<DeviatingEnergy>(5)
            .AddTile(TileID.Loom)

            .Register();
        }
    }

    public class NekomiPlayer : ModPlayer
    {
        public bool NekomiSet;

        public int NekomiTokens;
        public int NekomiMeter;
        public int NekomiTimer;
        public int NekomiHitCD;
        public int NekomiAttackReadyTimer;
        public override void UpdateDead()
        {
            NekomiMeter = 0;
            NekomiTimer = 0;
            NekomiTokens = 0;
            NekomiAttackReadyTimer = 0;
        }
        public override void ResetEffects()
        {
            NekomiSet = false;
            if (NekomiHitCD > 0)
                NekomiHitCD--;
            if (NekomiAttackReadyTimer > 0)
                NekomiAttackReadyTimer--;
        }
        public override void PostUpdateEquips()
        {
            FargoSoulsPlayer fsp = Main.LocalPlayer.FargoSouls();

            if (FargoUtils.AnyBossAlive() && !fsp.BossAliveLastFrame)
                NekomiMeter = 0;

            if (fsp.Graze && NekomiSet)
            {
                fsp.GrazeRadius *= fsp.DeviGraze ? 1.5f : 0.75f;
            }

            if (NekomiSet)
            {
                int heartType = ModContent.ProjectileType<NekomiToken>();
                //Main.NewText(NekomiMeter % NekomiHood.maxMeter);
                //Main.NewText(NekomiMeter);
                //Main.NewText(NekomiAttackReadyTimer);
                int heartCount = (int)((double)NekomiMeter / NekomiHood.maxMeter * NekomiHood.maxTokens);
                if (Player.ownedProjectileCounts[heartType] < heartCount)
                {
                    //NekomiTokens++;
                    if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[heartType] < NekomiHood.maxTokens)
                    {
                        Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, heartType, 0, 10f, Player.whoAmI, Player.ownedProjectileCounts[heartType], -1f);
                        if (++Player.ownedProjectileCounts[heartType] >= NekomiHood.maxTokens)
                        {
                            if (!Main.dedServ && NekomiSet) // only play max charge sfx with armor
                                SoundEngine.PlaySound(FargosSoundRegistry.NekomiCharge, Player.Center);
                        }
                    }
                }

                if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[heartType] >= NekomiHood.maxTokens)
                {
                    NekomiTimer = 0;
                    //NekomiAttackReadyTimer = NekomiHood.SuperAttackMaxWindow;
                }
            }
            else
            {
                NekomiMeter = 0;
                NekomiTimer = 0;
                NekomiTokens = 0;
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (NekomiSet && NekomiHitCD <= 0 && info.Damage > 10)
            {
                NekomiHitCD = 60;
                int meterLost = NekomiHood.meterThreshold;

                int heartsToConsume = NekomiMeter / NekomiHood.meterThreshold;
                if (heartsToConsume > 1)
                    heartsToConsume = 1;
                Player.AddBuff(BuffID.RapidHealing, LumUtils.SecondsToFrames(heartsToConsume) * 4);

                NekomiMeter -= meterLost;
                if (NekomiMeter < 0)
                    NekomiMeter = 0;
            }
        }
    }
}