using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ModPlayers;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class GuttedHeart : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += player.statLifeMax / 10;
            player.buffImmune[ModContent.BuffType<BloodthirstyBuff>()] = true;
            player.AddEffect<GuttedHeartEffect>(Item);
        }
    }
    public class GuttedHeartEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PureHeartHeader>();
        public override int ToggleItemType => ModContent.ItemType<GuttedHeart>();
        public static bool HasBarrier(Player player) => player.HasEffect<GuttedHeartEffect>() && !player.FargoSouls().noDodge && player.FargoSouls().GuttedHeartCD <= 0;
        public override void PostUpdateEquips(Player player)
        {
            Player Player = player;
            if (Player.whoAmI != Main.myPlayer)
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.noDodge)
                return;
            modPlayer.GuttedHeartCD--;

            if (!modPlayer.SoulofTheMaster)
            {
                Vector2 pos = player.Center + Main.rand.NextVector2Circular(16 * 18, 16 * 18);
                Point tilePos = LumUtils.FindGroundVertical(pos.ToTileCoordinates());
                if (WorldGen.SolidTile(tilePos) || WorldGen.SolidTile(new Point(tilePos.X, tilePos.Y - 1)))
                {
                    pos = tilePos.ToWorldCoordinates();
                    if (pos.Distance(player.Center) < 16 * 30)
                    {
                        modPlayer.GuttedHeartCD -= 1;
                    }
                }
            }

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("GuttedHeartCharge", FargoAssets.GetTexture2D("Content/Items/Accessories/Eternity", "GuttedHeart").Value, Color.Red,
                () => 1f - (float)Main.LocalPlayer.FargoSouls().GuttedHeartCD / (60 * 60f), activeFunction: player.HasEffect<GuttedHeartEffect>, displayAtFull: false);
        }
        public override void ModifyHitByProjectile(Player player, Projectile projectile, ref Player.HurtModifiers modifiers)
        {
            var modPlayer = player.FargoSouls();
            if (HasBarrier(player) && FargoSoulsUtil.CanDeleteProjectile(projectile))
            {
                projectile.timeLeft = 0;
                projectile.FargoSouls().canHurt = false; //so ml projs, etc. splash damage wont hurt

                int cd = 60 * 60;
                modPlayer.GuttedHeartCD = cd;
                modifiers.Null();
                modifiers.DisableSound();

                if (Main.myPlayer == player.whoAmI)
                    SoundEngine.PlaySound(SoundID.NPCDeath11, player.Center);

                for (int i = 0; i < 70; i++)
                {
                    Vector2 pos = player.Center + Main.rand.NextVector2Circular(30, 10);
                    Vector2 dif = pos - player.Center;
                    Dust.NewDust(pos, 0, 0, DustID.Blood, dif.X * Main.rand.NextFloat(0.05f, 0.1f), dif.Y * Main.rand.NextFloat(0.05f, 0.1f));
                }

                if (modPlayer.PureHeart && player.HasEffect<RottingHeartEaters>() && player.whoAmI == Main.myPlayer)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        int p = Projectile.NewProjectile(player.GetSource_EffectItem<RottingHeartEaters>(), player.Center, -player.velocity.RotatedByRandom(MathHelper.PiOver2 * 2f) + Main.rand.NextVector2Circular(1f, 1f), ProjectileID.TinyEater, (int)(35 * player.ActualClassDamage(DamageClass.Generic)), 1.75f, player.whoAmI);
                        if (p.IsWithinBounds(Main.maxProjectiles))
                        {
                            Main.projectile[p].DamageType = DamageClass.Default;
                        }
                    }
                }
            }
        }
    }
}