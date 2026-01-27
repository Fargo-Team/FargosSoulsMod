using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Accessories;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class AbominableWand : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;

        public override int NumFrames => 30;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 30));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;    
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.value = Item.sellPrice(0, 75);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[ModContent.BuffType<Buffs.Boss.AbomFangBuff>()] = true;
            player.buffImmune[ModContent.BuffType<Buffs.Boss.AbomPresenceBuff>()] = true;

            player.FargoSouls().AbomWandItem = Item;
            player.AddEffect<AbomWandCrit>(Item);
        }
    }
    public class AbomWandCrit : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<DeviEnergyHeader>();
        public override int ToggleItemType => ModContent.ItemType<AbominableWand>();
        public override bool ExtraAttackEffect => true;
        public override bool MinionEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<AbomWandCrit>(-1, 0);
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            Player Player = player;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (hitInfo.Crit && player.GetCooldown<AbomWandCrit>() <= 0 && (projectile == null || projectile.type != ModContent.ProjectileType<AbomScytheFriendly>()))
            {
                player.SetCooldown<AbomWandCrit>(360);

                float screenX = Main.screenPosition.X;
                if (Player.direction < 0)
                    screenX += Main.screenWidth;
                float screenY = Main.screenPosition.Y;
                screenY += Main.rand.Next(Main.screenHeight);
                Vector2 spawn = new(screenX, screenY);
                Vector2 vel = target.Center - spawn;
                vel.Normalize();
                vel *= 27f;

                int dam = 300;
                if (modPlayer.MutantEyeItem != null)
                    dam *= 3;

                if (projectile != null && FargoSoulsUtil.IsSummonDamage(projectile))
                {
                    int p = FargoSoulsUtil.NewSummonProjectile(Player.GetSource_EffectItem<AbomWandCrit>(), spawn, vel, ModContent.ProjectileType<SpectralAbominationn>(), dam, 10f, Player.whoAmI, target.whoAmI);
                    if (p != Main.maxProjectiles)
                        Main.projectile[p].DamageType = DamageClass.Summon;
                }
                else
                {
                    dam = (int)(dam * Player.ActualClassDamage(damageClass));

                    int p = Projectile.NewProjectile(Player.GetSource_EffectItem<AbomWandCrit>(), spawn, vel, ModContent.ProjectileType<SpectralAbominationn>(), dam, 10f, Player.whoAmI, target.whoAmI);
                    if (p != Main.maxProjectiles)
                        Main.projectile[p].DamageType = damageClass;
                }
            }
        }
    }
}