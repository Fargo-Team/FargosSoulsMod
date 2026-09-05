using Fargowiltas;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class PirateCanon : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", "PirateCanon");
        public override void SetDefaults()
        {
            
            Item.width = 16;
            Item.height = 16;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.knockBack = 3;
            Item.damage = 70;
            Item.shootSpeed = 16;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ModContent.ProjectileType<SilverCannonball>();
            Item.autoReuse = true;
            Item.knockBack = 5;
            Item.crit = 8;
            Item.mana = 20;
            base.SetDefaults();
        }
        public override bool ModifyItemDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, ref DrawData? coloredDrawData, ref DrawData? glowMaskDrawData)
        {
            Asset<Texture2D> t = FargoAssets.GetTexture2D("Content/Items/Weapons/Misc", "PirateCanonHeld");
            int frame = (int)MathF.Round(MathHelper.Lerp(0, 5, drawInfo.drawPlayer.FargoSouls().CanonAnimationTimer / 20f));
            Rectangle source = new(0, t.Height() / 6 * frame, t.Width(), t.Height() / 6);
            drawData.texture = t.Value;
            drawData.sourceRect = source;
            return base.ModifyItemDraw(ref drawInfo, ref drawData, ref coloredDrawData, ref glowMaskDrawData);
        }
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (player.FargoSouls().CanonAnimationTimer < 20)
            {
                player.FargoSouls().CanonAnimationTimer++;
            }
            base.UseStyle(player, heldItemFrame);
        }
        public override bool? UseItem(Player player)
        {
            if (player.FargoSouls().CanonAnimationTimer >= 20)
            {
                SoundEngine.PlaySound(SoundID.Item14, player.Center);
            }
                return base.UseItem(player);
        }
        public override Vector2? HoldoutOffset()
        {

            return null;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            bool pearlwood = player.HasEffect<PearlwoodEffect>() && player.GetCooldown<PearlwoodEffect>() > 0 && Main.rand.NextFloat(0, 100) < player.GetWeaponCrit(Item);
            bool pearlwood2 = player.ForceEffect<PearlwoodEffect>() && player.GetCooldown<PearlwoodEffect>() > 0 && Main.rand.NextFloat(0, 100) < player.GetWeaponCrit(Item);
            if (Main.rand.NextFloat(0,100) < player.GetWeaponCrit(Item) || pearlwood || pearlwood2)
            {
                damage = (int)(damage* 1.2f);
                type = ModContent.ProjectileType<GoldCannonball>();
            }
            //type = ModContent.ProjectileType<GoldCannonball>();
            base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.FargoSouls().CanonAnimationTimer < 20) return false;

            for (int i = 0; i < 10; i++)
            {
                Vector2 vel = velocity.RotatedByRandom(MathHelper.ToRadians(25)) * Main.rand.NextFloat(0.1f, 0.3f) + player.velocity*0.6f;
                Dust.NewDustDirect(position, 1, 1, type == ModContent.ProjectileType<SilverCannonball>() ? DustID.SilverCoin : DustID.GoldCoin).velocity = vel;
            }
            for (int j = 0; j < 5; j++)
            {
                SmokeCloudParticle p = new(position, velocity.RotatedByRandom(MathHelper.ToRadians(20)) * Main.rand.NextFloat(0.5f, 1) + player.velocity, type == ModContent.ProjectileType<SilverCannonball>() ? Color.Silver : Color.Gold, 30, 0.1f, 1f);
                p.Spawn();
            }
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
    }
}
