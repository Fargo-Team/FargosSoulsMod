using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Content.UI.Elements;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class RoseTintedVisor : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 158;
            Item.mana = 22;
            Item.DamageType = DamageClass.Magic;
            Item.width = 20;
            Item.height = 20;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ItemRarityID.Pink;
            Item.shoot = ModContent.ProjectileType<RoseTintedVisorDeathray>();
            Item.shootSpeed = 3f;
            Item.channel = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.autoReuse = true;
        }
        int Charges = 0;
        public override void ModifyWeaponCrit(Player player, ref float crit)
        {
            crit = Charges * (100f / 6);
        }
        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (Charges >= 6)
            {
                mult *= 0;
                player.manaRegenDelay = player.maxRegenDelay;
            }
        }
        public override void HoldItem(Player player)
        {
            Vector2 pos = player.RotatedRelativePoint(player.MountedCenter, true) + new Vector2(8 * player.direction, player.gravDir * -10);
            Lighting.AddLight(pos + player.velocity, TorchID.Pink);

            if (player.itemAnimation > 0)
            {
                float armrot = MathHelper.Lerp(120, 180, MathHelper.Clamp((float)player.itemAnimation / player.itemAnimationMax, 0.75f, 1));
                if (Charges >= 6) armrot = 165;
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(armrot) * player.direction);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(200) * player.direction);
            }

            if (Charges == 6)
            {
                Particle p = new SmallSparkle(pos, Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(2, 5), Color.DeepPink, 1f, 10,
                    Main.rand.NextFloat(MathHelper.TwoPi), Main.rand.NextFloat(-MathHelper.Pi / 24, MathHelper.Pi / 24));
                p.Spawn();
            }
            if ((Main.mouseLeftRelease || player.dead) && Charges > 0 && player.whoAmI == Main.myPlayer)
            {
                for (int i = 0; i < Charges; i++)
                {
                    Vector2 vel = Vector2.Normalize(Main.MouseWorld - player.Center).RotatedByRandom(MathHelper.Pi / 32) * Item.shootSpeed;
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), pos with { X = player.MountedCenter.X }, vel, Item.shoot, (int)(player.ActualClassDamage(DamageClass.Magic) * Item.damage), Item.knockBack, player.whoAmI);
                    player.velocity -= vel * 0.8f;
                }
                if (Charges >= 6)
                {
                    SoundEngine.PlaySound(SoundID.Item68, player.Center);
                }
                player.reuseDelay = 20;
                Charges = 0;
            }
            if (Charges > 0 && player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("RoseTintedVisorCharge", FargoAssets.GetTexture2D("Content/Items/Weapons/Challengers", "RoseTintedVisor").Value, Color.Pink, () => (float)Charges / 6f, true, 60, () => Main.LocalPlayer.HeldItem == Item);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Charges < 6)
            {
                SoundEngine.PlaySound(SoundID.Item75 with { Pitch = -0.5f + (Charges / 6f) }, player.Center);
                Charges++;

                Vector2 pos = player.RotatedRelativePoint(player.MountedCenter, true) + new Vector2(-5 * player.direction, player.gravDir * -14);
                for (int i = 0; i < 4; i++)
                {
                    Dust d = Dust.NewDustPerfect(pos - player.velocity, DustID.AncientLight, -Vector2.UnitY * i * player.gravDir, newColor: Color.Pink, Scale: 2f - (i * 0.2f));
                    d.noGravity = true;
                    d.customData = player;
                }
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<BanishedBaronBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }
}