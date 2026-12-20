using System;
using System.Linq;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Armor;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Systems;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class JungleEnchant : BaseEnchant
    {
        public override Color nameColor => new(113, 151, 31);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 50000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<JungleHerbEffect>(Item);
            player.AddEffect<JungleDashEffect>(Item);
            player.AddEffect<JungleSporesEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

                .AddIngredient(ItemID.JungleHat)
                .AddIngredient(ItemID.JungleShirt)
                .AddIngredient(ItemID.JunglePants)
                .AddIngredient(ItemID.ThornChakram)
                .AddIngredient(ItemID.IvyWhip)
                .AddRecipeGroup("FargowiltasSouls:AnyStaffofRegrowth")
                //.AddIngredient(ItemID.Buggy);
                //panda pet

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
    public class JungleDashEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();

        public static void AddDash(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.HasDash)
                return;
            modPlayer.FargoDash = DashManager.DashType.Jungle;
        }
        public static void JungleDash(Player player, int direction)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool force = player.ForceEffect<JungleDashEffect>();
            float dashSpeed;
            if (!modPlayer.ChlorophyteEnchantActive)
                dashSpeed = force ? 15f : 9f;
            else dashSpeed = force ? 20f : 12f;
            player.velocity.X = dashSpeed * direction;
            if (modPlayer.IsDashingTimer < 10)
                modPlayer.IsDashingTimer = 10;
            player.dashDelay = 60;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI);
        }
    }
    public class JungleSporesEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();
        public static void JungleAttack(Player player)
        {
            var modPlayer = player.FargoSouls();
            if ((modPlayer.ChlorophyteEnchantActive || player.ForceEffect<JungleDashEffect>()) && player.HasEffectEnchant<JungleDashEffect>())
            {
                if (Main.rand.NextBool(4))
                {
                    Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.JungleSpore, Alpha: 100, Scale: 1.5f);
                    d.noLight = true;
                    d.noGravity = true;
                    d.velocity -= player.velocity;
                }
            }

            if (!(player.whoAmI == Main.myPlayer && player.timeSinceLastDashStarted == 1))
                return;

            if (player.HasEffect<NatureEffect>())
            {
                modPlayer.SnowEnchantBuildup += 10;
            }
            if (!player.HasEffectEnchant<JungleSporesEffect>())
                return;

            //wave visual
            Projectile.NewProjectileDirect(player.GetSource_EffectItem<JungleSporesEffect>(), player.Center, new(-player.velocity.X / 2f, 0), ModContent.ProjectileType<BrambleSlash>(), 0, 0, player.whoAmI, ai2: 10f)?.Opacity = 0.8f;

            if (!modPlayer.ChlorophyteEnchantActive) // jungle
            {
                foreach (NPC target in Main.npc.Where(target => target.Alive() && target.Hostile() && !target.buffImmune[ModContent.BuffType<NaturePoison>()]))
                {
                    float range = player.ForceEffect<JungleDashEffect>() ? 500f : 200f;
                    if (!Collision.CanHitLine(player.Center, 1, 1, target.Center, 1, 1))
                        range /= 5;
                    if (target.Distance(player.Center) < range)
                    {
                        SoundEngine.PlaySound(SoundID.Grass, target.Center);
                        SoundEngine.PlaySound(SoundID.Item43 with { Pitch = 0.5f, MaxInstances = 1 }, target.Center);
                        target.AddBuff(ModContent.BuffType<NaturePoison>(), 600);

                        int wizdmg = player.ForceEffect<JungleDashEffect>() ? 24 : 0;
                        if (modPlayer.FargoDash != DashManager.DashType.Jungle) //additional incentive to use a different dash
                            target.FargoSouls().NaturePoisonDamage = (int)Math.Round(Math.Min(Math.Abs(player.velocity.X / 2f), 24f)) + wizdmg;
                        else target.FargoSouls().NaturePoisonDamage = wizdmg;
                        target.netUpdate = true;

                        for (int i = 0; i < 12; i++)
                        {
                            Gore l = Gore.NewGoreDirect(player.GetSource_EffectItem<JungleSporesEffect>(), Main.rand.NextVector2FromRectangle(target.Hitbox), new(400, 0), GoreID.TreeLeaf_Jungle);
                            l.alpha = 100;
                            l.timeLeft = 1;

                            Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.JungleSpore, Alpha: 100, Scale: 2f);
                            d.noGravity = true;
                            d.velocity *= 2f;
                        }
                    }
                }
            }
            else // chloro
            {
                float range = 500f;
                foreach (NPC target in Main.npc.Where(target => target.Alive() && target.Hostile() && target.Distance(player.Center) < range))
                {
                    SoundEngine.PlaySound(SoundID.Grass, target.Center);
                    SoundEngine.PlaySound(SoundID.Item43 with { Pitch = 0.5f, MaxInstances = 1 }, target.Center);
                    target.AddBuff(ModContent.BuffType<ChlorophyteSpored>(), 600);

                    int wizdmg = player.ForceEffect<JungleDashEffect>() ? 120 : 0;
                    if (modPlayer.FargoDash != DashManager.DashType.Jungle) //additional incentive to use a different dash
                        target.FargoSouls().NaturePoisonDamage = (int)Math.Round(Math.Min(Math.Abs(player.velocity.X * 2f), 96f)) + wizdmg;
                    else target.FargoSouls().NaturePoisonDamage = wizdmg;
                    target.netUpdate = true;

                    for (int i = 0; i < 12; i++)
                    {
                        Gore l = Gore.NewGoreDirect(player.GetSource_EffectItem<JungleSporesEffect>(), Main.rand.NextVector2FromRectangle(target.Hitbox), new(400, 0), GoreID.TreeLeaf_Jungle);
                        l.alpha = 100;

                        Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.JungleSpore, Alpha: 100, Scale: 2f);
                        d.noGravity = true;
                        d.velocity *= 2f;
                    }
                }
            }
        }
    }
    public class JungleHerbEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();
    }
}
