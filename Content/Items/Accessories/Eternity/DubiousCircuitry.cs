using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Accessories.DubiousCircuitry;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class DubiousCircuitry : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<InstallLightningEffect>()];

        public override void SetStaticDefaults()
        {
            FargoItemSets.DuplicatableItems[Type] = DupeType.Dupable;
        }


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<ZenithRarity>();
            Item.value = Item.sellPrice(0, 5);
            //Item.defense = 8;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.CursedInferno] = true;
            player.buffImmune[BuffID.Ichor] = true;
            player.buffImmune[BuffID.Electrified] = true;
            player.buffImmune[ModContent.BuffType<DefenselessBuff>()] = true;
            player.buffImmune[ModContent.BuffType<LightningRodBuff>()] = true;
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            modPlayer.DubiousCircuitry = modPlayer.DubiousCircuitryBuffer = true;
            player.AddEffect<InstallLightningEffect>(Item);
            player.AddEffect<FusedLensStats>(Item);

            //player.AddEffect<ProbeMinionEffect>(Item);
            player.AddEffect<RemoteControlDR>(Item);

            player.AddEffect<ReinforcedStats>(Item);
            //player.endurance += 0.04f;
            player.noKnockback = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient<FusedLens>()
            .AddIngredient<RemoteControl>()
            .AddIngredient<ReinforcedPlating>()
            .AddIngredient(ItemID.HallowedBar, 10)
            .AddIngredient(ItemID.SoulofFright, 5)
            .AddIngredient(ItemID.SoulofMight, 5)
            .AddIngredient(ItemID.SoulofSight, 5)
            .AddIngredient<DeviatingEnergy>(10)

            .AddTile(TileID.MythrilAnvil)

            .Register();
        }

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return InstallLightningEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class InstallLightningEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DubiousHeader>();
        public override int ToggleItemType => ModContent.ItemType<RemoteControl>();
        public override bool ActiveSkill => Main.LocalPlayer.HasEffect<InstallLightningEffect>();
        public static int BaseDamage(Player player) => (int)(FargoSoulsUtil.HighestDamageTypeScaling(player, 400));
        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<RemoteLightningEffect>(-1, 0);
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (player.GetCooldown<RemoteLightningEffect>() > 0 || stunned)
                return;
            if (Main.myPlayer == player.whoAmI && FargoSoulsUtil.HostCheck)
            {
                Vector2 pos = new(Main.MouseWorld.ToTileCoordinates().X * 16 + 8, player.Center.Y - 575);
                float angle = MathHelper.Pi * 0.7f;
                Projectile.NewProjectile(GetSource_EffectItem(player), pos, Vector2.Zero, ModContent.ProjectileType<RemoteScanTelegraph>(), BaseDamage(player), 0f, Main.myPlayer, 0, angle, 1000);
            }
            player.SetCooldown<RemoteLightningEffect>(720 / 2);
            CooldownBarManager.Activate("RemoteCD", FargoAssets.GetTexture2D("Content/Items/Accessories/Eternity", "RemoteControl").Value, Color.Lerp(Color.Gray, Color.DarkOliveGreen, 0.25f), () => Main.LocalPlayer.GetCooldown<RemoteLightningEffect>() / (720f / 2), activeFunction: null);
        }
    }
}