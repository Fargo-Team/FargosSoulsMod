using Fargowiltas;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Achievements.Gameplay;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Armor;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Styx
{
    [AutoloadEquip(EquipType.Head)]
    public class StyxCrown : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Styx.StyxCrown.KEY;

        public Asset<Texture2D> glowTexture;
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glowTexture.Value, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow) });
            return false;
        }

        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;

            if (!Main.dedServ)
                glowTexture = FargoTexture.Content.Items.Armor.Styx.StyxCrown_HeadGlow.Asset;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.value = Item.sellPrice(0, 20);
            Item.defense = 20;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.10f;
            player.GetCritChance(DamageClass.Generic) += 10;

            player.maxMinions += 3;
            player.maxTurrets += 1;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<StyxChestplate>() && legs.type == ModContent.ItemType<StyxLeggings>();
        }

        public const int maxTokens = 12;
        public const int maxMeter = 1500000;

        public const int meterThreshold = 1500000 / maxTokens; //based off mutant hp 7.7M
        public const int minimumChargeTime = 40 * 60;
        public const int minimumDPS = meterThreshold * maxTokens / minimumChargeTime * 60;

        public const int SuperAttackMaxWindow = 30;

        public const int HealPerToken = 12;

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = getSetBonusString();
            StyxSetBonus(player);
        }

        public static string getSetBonusString()
        {
            string key = Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.UP" : "Key.DOWN");
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Styx", key);
        }
        public static void StyxSetBonusKey(Player player)
        {
            player.TryGetModPlayer<StyxPlayer>(out StyxPlayer sp);
            if (sp.StyxSet && player.whoAmI == Main.myPlayer)
            {
                bool superAttack = sp.StyxAttackReadyTimer > 0;
                if (superAttack)
                {
                    Vector2 speed = Vector2.Normalize(Main.MouseWorld - player.Center);
                    bool flip = speed.X < 0;
                    speed = speed.RotatedBy(MathHelper.PiOver2 * (flip ? 1 : -1));
                    Projectile.NewProjectile(player.GetSource_Misc(""), player.Center, speed, ModContent.ProjectileType<StyxGazerArmor>(), 0, 14f, player.whoAmI, MathHelper.Pi / 120 * (flip ? -1 : 1));

                    player.controlUseItem = false; //this kills other heldprojs
                    player.releaseUseItem = true;
                    sp.StyxAttackReadyTimer = 0;
                    sp.StyxMeter = 0;

                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile p = Main.projectile[i];
                        if (p.Alive() && p.type == ModContent.ProjectileType<StyxToken>())
                            p.ai[2] = 1;

                    }

                    if (Main.myPlayer == player.whoAmI)
                    {
                        ModContent.GetInstance<SuperAttackAchievement>().Condition.Complete();
                    }
                }
                else
                {
                    int scythes = (int)((double)sp.StyxMeter / maxMeter * maxTokens);

                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile p = Main.projectile[i];
                        if (p.Alive() && p.type == ModContent.ProjectileType<StyxToken>())
                            p.ai[1] = 1;
                    }

                    if (scythes > 0)
                        sp.StyxMeter = 0;
                }
            }
        }
        public static void StyxSetBonus(Player player)
        {
            player.GetDamage(player.ProcessDamageTypeFromHeldItem()) += 0.20f;

            player.TryGetModPlayer<StyxPlayer>(out StyxPlayer sp);
            sp.StyxSet = true;
            sp.StyxCharge = true;

            if (player.whoAmI == Main.myPlayer)
            {
                CooldownBarManager.Activate("StyxCrownGraze", FargoTexture.Content.Items.Armor.Styx.StyxCrown.Asset.Value, Color.DarkOrange, () => (float)sp.StyxMeter / maxMeter, new(2, 5), true, 0, () => sp.StyxSet);

                if (sp.StyxMeter >= maxMeter)
                    sp.StyxAttackReadyTimer = SuperAttackMaxWindow;
            }
        }
        public static float StyxChargeMultiplier() => 1f;
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.SoulofSight, 15)
            .AddIngredient(ItemID.LunarBar, 5)
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }

    public class StyxPlayer : ModPlayer
    {
        public bool StyxCharge;
        public bool StyxSet;
        public int StyxMeter;
        public int StyxTimer;
        public int StyxAttackReadyTimer;
        public const int SuperAttackMaxWindow = 30;
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnHitEither(target, hit);
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => OnHitEither(target, hit);

        private void OnHitEither(NPC target, NPC.HitInfo hit)
        {
            if (StyxCharge)
            {
                StyxMeter += (int)(hit.Damage * StyxCrown.StyxChargeMultiplier());
                if (StyxTimer <= 0 && target.Hostile())
                    StyxTimer = 60;
            }
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            FargoSoulsPlayer fp = Player.FargoSouls();
            if (StyxCharge && !fp.ImmuneToDamage && Player.ownedProjectileCounts[ModContent.ProjectileType<StyxToken>()] > 0)
            {
                modifiers.ModifyHurtInfo += (ref Player.HurtInfo hurtInfo) =>
                {
                    if (hurtInfo.Damage < 10) return;

                    const int maxSacrifice = 4;
                    const double maxDR = 0.20;
                    int tokensToConsume = StyxMeter / StyxCrown.meterThreshold;
                    if (tokensToConsume > maxSacrifice)
                        tokensToConsume = maxSacrifice;

                    StyxMeter -= StyxCrown.meterThreshold * tokensToConsume;

                    // should not go below 1 due to math so no hacking here
                    if (fp.AnabasisCellItem != null)
                        hurtInfo.Damage = (int)(hurtInfo.Damage * (1.0f - (float)maxDR / maxSacrifice * tokensToConsume));
                };
            }
        }
        public override void PostUpdateEquips()
        {
            if ((FargoUtils.AnyBossAlive() && !Player.FargoSouls().BossAliveLastFrame) || !StyxCharge)
            {
                StyxMeter = 0;
                StyxTimer = 0;
            }
            if (StyxCharge)
            {
                Player.accDreamCatcher = true; //dps counter is on

                //even if you attack weaker enemies or with less dps, you'll eventually get a charge
                if (StyxTimer > 0 && --StyxTimer == 1) //yes, 1, to avoid a possible edge case of frame perfect attacks blocking this
                {
                    int dps = Player.getDPS();
                    if (dps != 0)
                    {
                        int diff = StyxCrown.minimumDPS - dps;
                        if (diff > 0)
                            StyxMeter += (int)(diff * StyxCrown.StyxChargeMultiplier() / 2f); //from testing: compared to 1.4.3, this was giving twice as much meter. thus we're halving it
                    }

                    //if (Player.getDPS() == 0) Main.NewText("bug! styx timer ran with 0 dps, show this to terry");
                }

                int scytheType = ModContent.ProjectileType<StyxToken>();
                int scytheCount = (int)((double)StyxMeter / StyxCrown.maxMeter * StyxCrown.maxTokens);
                if (Player.ownedProjectileCounts[scytheType] < scytheCount)
                {
                    if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[scytheType] < StyxCrown.maxTokens)
                    {
                        Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, scytheType, 0, 10f, Player.whoAmI, Player.ownedProjectileCounts[scytheType], -1f);
                        if (++Player.ownedProjectileCounts[scytheType] >= StyxCrown.maxTokens)
                        {
                            if (!Main.dedServ && StyxSet) // only play max charge sfx with armor
                                SoundEngine.PlaySound(FargosSoundRegistry.StyxCharge, Player.Center);
                        }
                    }
                }

                if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[scytheType] >= StyxCrown.maxTokens)
                {
                    StyxTimer = 0;
                }
            }
        }

        public override void UpdateDead()
        {
            StyxMeter = 0;
            StyxTimer = 0;
            StyxAttackReadyTimer = 0;
        }

        public override void ResetEffects()
        {
            StyxSet = false;
            StyxCharge = false;
            if (StyxAttackReadyTimer > 0)
                StyxAttackReadyTimer--;
        }
    }
}
