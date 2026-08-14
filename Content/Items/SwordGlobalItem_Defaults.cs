using System;
using System.Collections.Generic;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items;

public class SwordGlobalItem_Defaults : ModSystem
{
    #region SwordSlashOptions & backend
    public struct SwordSlashOptions(bool shouldGlow, Color color, bool overrideShoot = false)
    {
        public bool Glow = shouldGlow;
        public Color? Color = color;
        public bool OverrideShoot = overrideShoot;
    }
    public static SwordSlashOptions[] AllCustomSlashes = [];
    public static void RegisterColorForSwords(Color color, List<int> itemIDs, bool glow = false)
    {
        foreach (int id in itemIDs)
        {
            AllCustomSlashes[id] = new(glow, color);
        }
    }
    #endregion

    public override void PostSetupContent()
    {
        AllCustomSlashes = new SwordSlashOptions[ItemLoader.ItemCount];

        RegisterColorForSwords(Color.Red, [ItemID.RedPhaseblade, ItemID.RedPhasesaber], true);
        RegisterColorForSwords(Color.Orange, [ItemID.OrangePhaseblade, ItemID.OrangePhasesaber], true);
        RegisterColorForSwords(Color.Yellow, [ItemID.YellowPhaseblade, ItemID.YellowPhasesaber], true);
        RegisterColorForSwords(Color.LimeGreen, [ItemID.GreenPhaseblade, ItemID.GreenPhasesaber], true);
        RegisterColorForSwords(Color.Blue, [ItemID.BluePhaseblade, ItemID.BluePhasesaber], true);
        RegisterColorForSwords(Color.Purple, [ItemID.PurplePhaseblade, ItemID.PurplePhasesaber], true);
        RegisterColorForSwords(Color.White, [ItemID.WhitePhaseblade, ItemID.WhitePhasesaber], true);

        // magic swords
        RegisterColorForSwords(new Color(69, 96, 233), [ItemID.EnchantedSword], true);
        RegisterColorForSwords(Color.Teal, [ItemID.IceBlade, ItemID.Frostbrand, ItemID.IceSickle], true);
        RegisterColorForSwords(Color.Magenta, [ItemID.Starfury, ItemID.StarWrath], true);
        RegisterColorForSwords(Color.Yellow, [ItemID.BeamSword], true);
        RegisterColorForSwords(Color.Purple, [ItemID.DD2SquireDemonSword], true); // brand of the inferno
        RegisterColorForSwords(Color.Yellow, [ItemID.ChristmasTreeSword], true);
        RegisterColorForSwords(Color.Red, [ItemID.DD2SquireBetsySword]); // flying dragon
        RegisterColorForSwords(Color.LightSkyBlue, [ItemID.InfluxWaver], true);
        RegisterColorForSwords(Color.Pink, [ItemID.Meowmere], true);

        RegisterColorForSwords(Color.DarkGoldenrod, [ItemID.Bladetongue], true);
        RegisterColorForSwords(Color.IndianRed, [ItemID.CandyCaneSword]);
        RegisterColorForSwords(Color.Purple, [ItemID.BeeKeeper]);
        RegisterColorForSwords(Color.Lerp(Color.CornflowerBlue, Color.White, 0.5f), [ItemID.Keybrand]);

        // nights edge line
        RegisterColorForSwords(Color.DarkGreen, [ItemID.BladeofGrass]);
        RegisterColorForSwords(Color.DarkMagenta, [ItemID.LightsBane], true);
        RegisterColorForSwords(Color.DarkRed, [ItemID.BloodButcherer]);
        RegisterColorForSwords(Color.DarkBlue, [ItemID.Muramasa], true);
        RegisterColorForSwords(Color.OrangeRed, [ItemID.FieryGreatsword], true);

        RegisterColorForSwords(Color.ForestGreen, [ItemID.ChlorophyteClaymore, ItemID.ChlorophyteSaber]);

        // modded items
        RegisterColorForSwords(Color.Tan, [ModContent.ItemType<TheBaronsTusk>()]);
        RegisterColorForSwords(Color.DarkBlue, [ModContent.ItemType<SlimeRain>()], true);
        RegisterColorForSwords(Color.Gold * 2, [ModContent.ItemType<StyxGazer>()], true);

        // misc
        RegisterColorForSwords(Color.ForestGreen, [ItemID.CactusSword]);
        RegisterColorForSwords(Color.Purple, [ItemID.TentacleSpike, ItemID.PurpleClubberfish]);
        RegisterColorForSwords(Color.Purple, [ItemID.DeathSickle], true);
        RegisterColorForSwords(new Color(233, 174, 78), [ItemID.AntlionClaw]); // mandible blade
        RegisterColorForSwords(new Color(178, 102, 124), [ItemID.HamBat]);
        RegisterColorForSwords(new Color(110, 102, 94), [ItemID.BatBat]);
        RegisterColorForSwords(Color.Green, [ItemID.Seedler], true);
        RegisterColorForSwords(new Color(151, 155, 100), [ItemID.ZombieArm]);
        RegisterColorForSwords(Color.DarkOliveGreen, [ItemID.Flymeal]);
    }

    public static void NewShootLogic(out bool shoot, Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (SwordGlobalItem.BroadswordRework(item, player))
        {
            shoot = false;
            switch (item.type)
            {
                case ItemID.LightsBane:
                    {
                        Vector2 vector54 = new Vector2(player.direction, player.gravDir * 4f).SafeNormalize(Vector2.UnitY).RotatedBy(player.FargoSouls().useRotation + (Main.rand.NextFloatDirection() * 0.5f));
                        Vector2 searchCenter = player.MountedCenter + new Vector2(70, -20 * player.direction).RotatedBy(player.FargoSouls().useRotation) + vector54 * -10f;
                        NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(searchCenter, 50f));
                        if (target != null && target.Alive())
                            searchCenter = target.Center + Main.rand.NextVector2Circular(target.width / 2, target.height / 2);
                        else searchCenter += Main.rand.NextVector2Circular(20f, 20f);

                        float ai8 = 1f;
                        if (Main.rand.Next(100) < player.ActualClassCrit(DamageClass.Melee))
                        {
                            ai8 = 2f;
                            damage *= 2;
                        }

                        Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, item.useAmmo), searchCenter, vector54 * 0.001f, type, (int)(damage * 0.5f), knockback, player.whoAmI, ai8);
                        NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI);
                        break;
                    }

                case ItemID.BladeofGrass:
                    {
                        Vector2 vector55 = player.MountedCenter + new Vector2(70f, -40f).RotatedBy(player.FargoSouls().useRotation + MathHelper.ToRadians(player.FargoSouls().useDirection == 1 ? 15 : 30)) * player.gravDir;
                        NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(vector55, 150f));
                        if (target != null && target.Alive())
                            vector55 = Main.rand.NextVector2FromRectangle(target.Hitbox);
                        else vector55 += Main.rand.NextVector2Circular(20f, 20f);

                        Vector2 vector56 = player.Center + new Vector2(Main.rand.NextFloatDirection() * player.width / 2f, player.height / 2) * player.gravDir;
                        Vector2 v6 = vector55 - vector56;
                        float num175 = (MathHelper.Pi + MathHelper.TwoPi * Main.rand.NextFloat() * 1.5f) * (-player.direction * player.gravDir);
                        int num176 = 60;
                        float num177 = num175 / (float)num176;
                        float num178 = 16f;
                        float num179 = v6.Length();
                        if (Math.Abs(num177) >= 0.17f)
                            num177 *= 0.7f;

                        Vector2 vector57 = Vector2.UnitX * num178;
                        Vector2 v7 = vector57;
                        int num180 = 0;
                        while (v7.Length() < num179 && num180 < num176)
                        {
                            num180++;
                            v7 += vector57;
                            vector57 = vector57.RotatedBy(num177);
                        }

                        float num181 = v7.ToRotation();
                        Vector2 spinningpoint2 = v6.SafeNormalize(Vector2.UnitY).RotatedBy(0f - num181 - num177) * num178;
                        if (num180 == num176)
                            spinningpoint2 = new Vector2(1, 0f).RotatedBy(player.FargoSouls().useRotation) * num178;

                        if (target == null || !target.Alive())
                        {
                            vector56.Y -= player.gravDir * 24f;
                            spinningpoint2 = spinningpoint2.RotatedBy(player.direction * player.gravDir * MathHelper.TwoPi * 0.14f);
                        }

                        Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, item.useAmmo), vector56, spinningpoint2, type, (int)(damage * 0.25f), knockback, player.whoAmI, num177, num180);
                        break;
                    }

                case ItemID.DD2SquireBetsySword:
                    {
                        velocity = velocity.Length() * player.DirectionTo(Main.MouseWorld);
                        position = player.RotatedRelativePoint(player.MountedCenter) + velocity;
                        Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, item.useAmmo), position, velocity, type, damage, knockback, player.whoAmI);
                        break;
                    }

                default: shoot = true; break;
            }
        }
        else shoot = true;
    }
}
