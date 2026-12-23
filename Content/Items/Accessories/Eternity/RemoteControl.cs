
using System;
using System.Collections.Generic;
using System.Linq;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Accessories.DubiousCircuitry;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("GroundStick")]
    public class RemoteControl : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.RemoteControl.KEY;
        public override bool Eternity => true;

        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<RemoteLightningEffect>()];
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 4);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.Electrified] = true;
            player.buffImmune[ModContent.BuffType<LightningRodBuff>()] = true;
            player.AddEffect<RemoteControlDR>(Item);
            player.AddEffect<ProbeMinionEffect>(Item);
            player.AddEffect<RemoteLightningEffect>(Item);
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return RemoteLightningEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class RemoteControlDR : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<RemoteControl>();
        private static readonly int[] ElectricAttacks =
        [
            ModContent.ProjectileType<RainExplosion>(),
            ModContent.ProjectileType<RainLightning>(),
            ModContent.ProjectileType<RemoteLightning>(),
            ModContent.ProjectileType<RemoteLightningExplosion>()
        ];
        public static bool ElectricAttack(Projectile projectile, Player player)
        {
            if (!LightningCanHitPlayer(player, projectile))
                return false;

            if (ElectricAttacks.Contains(projectile.type))
                return true;
            return false;
        }
        public static bool LightningCanHitPlayer(Player player, Projectile projectile)
        {
            bool safe = player.creativeGodMode || PlayerLoader.CanBeHitByProjectile(player, projectile) == false || PlayerLoader.ImmuneTo(player, PlayerDeathReason.ByProjectile(player.whoAmI, projectile.identity), ImmunityCooldownID.WrongBugNet, false) == true;
            if (!safe && player.HasEffect<RemoteControlDR>() && (!player.HasBuff<SuperchargedBuff>() || player.HasEffect<InstallLightningEffect>()))
                return true;
            return false;
        }
        public override void ModifyHitByProjectile(Player player, Projectile projectile, ref Player.HurtModifiers modifiers)
        {
            float dr = 0;
            if (ElectricAttack(projectile, player) && player.whoAmI == Main.myPlayer)
                dr = 0.67f;
            modifiers.FinalDamage *= 1 - dr;
        }
        public override void OnHitByProjectile(Player player, Projectile proj, Player.HurtInfo hurtInfo)
        {
            if (ElectricAttack(proj, player) && player.whoAmI == Main.myPlayer)
            {
                int duration = 1200; // 20 seconds
                if (player.FargoSouls().DubiousCircuitry)
                {
                    if (!player.HasEffect<RemoteLightningEffect>())
                        duration = 600; // 10 seconds
                    //only give twins install if: lightning is from remote control and not dubious circuitry, player is not already super charged or lightning is from dubious circuitry
                    //allows you to use remote control with no downsides with dubious equiped, prevents the lightning explosion from immediately applying twins install anyway, prevents you from refreshing supercharged with dubious lightning without getting twins install
                    if (!(proj.type == ModContent.ProjectileType<RemoteLightning>() && proj.ai[2] == 0) && (!player.FargoSouls().Supercharged || (proj.type == ModContent.ProjectileType<RemoteLightning>() && proj.ai[2] == 1)))
                        player.AddBuff(ModContent.BuffType<TwinsInstallBuff>(), 600);
                }
                    
                player.AddBuff(ModContent.BuffType<SuperchargedBuff>(), duration);
                SoundEngine.PlaySound(SoundID.Thunder, player.Center);
                for (int i = 0; i < duration / 80; i++)
                {
                    Vector2 dir = Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) - player.velocity / 10;
                    Vector2 spd = Main.rand.NextVector2Circular(15, 15);
                    ElectricSpark.Spawn(player.Center + dir * 10, spd, Color.Teal, Main.rand.NextFloat(2f, 4f), 120);
                }
            }
        }
    }
    public class ProbeMinionEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DubiousHeader>();
        public override int ToggleItemType => ModContent.ItemType<RemoteControl>();
        public override bool MinionEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.HasEffect<ProbeMinionEffect>() && player.FargoSouls().Supercharged)
            {
                player.FargoSouls().Probes = true;
                const int damage = 20;
                const int max = 3;
                float rotation = 2f * (float)Math.PI / max;
                if (player.ownedProjectileCounts[ModContent.ProjectileType<RemoteProbe>()] < 3)
                {
                    for (int i = 0; i < max; i++)
                    {
                        Vector2 spawnPos = player.Center + new Vector2(60, 0f).RotatedBy(rotation * i);
                        FargoSoulsUtil.NewSummonProjectile(GetSource_EffectItem(player), spawnPos, Vector2.Zero, ModContent.ProjectileType<RemoteProbe>(), damage, 10f, player.whoAmI, rotation * i);
                    }
                }
            }
            else player.FargoSouls().Probes = false;
        }
    }
    public class RemoteLightningEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<RemoteControl>();
        public override bool ActiveSkill => Main.LocalPlayer.HasEffect<RemoteLightningEffect>();
        public static int BaseDamage(Player player) => (int)(FargoSoulsUtil.HighestDamageTypeScaling(player, 800));
        public override void PostUpdateEquips(Player player)
        {
            if (player.IncrementCooldownTowards<RemoteLightningEffect>(-1, 0))
                CooldownBarManager.Activate("RemoteCD", FargoTexture.Content.Items.Accessories.Eternity.RemoteControl.Asset.Value, Color.Lerp(Color.Gray, Color.DarkOliveGreen, 0.25f), () => Main.LocalPlayer.GetCooldown<RemoteLightningEffect>() / 720f, activeFunction: () => player.HasEffect<RemoteLightningEffect>());
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (player.GetCooldown<RemoteLightningEffect>() > 0 || stunned)
                return;
            if (Main.myPlayer == player.whoAmI)
            {
                Vector2 pos = new(Main.MouseWorld.ToTileCoordinates().X * 16 + 8, player.Center.Y - 575);
                float angle = MathHelper.Pi * 0.7f;
                Projectile.NewProjectile(GetSource_EffectItem(player), pos, Vector2.Zero, ModContent.ProjectileType<RemoteScanTelegraph>(), BaseDamage(player), 0f, Main.myPlayer, 0, angle, 1000);
            }
            player.SetCooldown<RemoteLightningEffect>(720);
        }
    }
}