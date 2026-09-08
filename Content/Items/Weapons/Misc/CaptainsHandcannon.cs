using Fargowiltas;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class CaptainsHandcannon : ModItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Pirates", "Captain_Cannon");
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
            base.SetStaticDefaults();
            
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 7;
            Item.useAnimation = 7;
            Item.UseSound = SoundID.Item11;
            Item.knockBack = 3;
            Item.damage = 20;
            Item.shootSpeed = 10;
            Item.DamageType = DamageClass.Ranged;
            Item.shoot = ProjectileID.Bullet;
            Item.useAmmo = AmmoID.Bullet;
            Item.autoReuse = true;
            Item.knockBack = 1;
            
            
            base.SetDefaults();
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            for (int i = 0; i < tooltips.Count; i++)
            {
                if (tooltips[i].Name == "Tooltip0")
                {
                    tooltips.Insert(i, new TooltipLine(FargowiltasSouls.Instance, "SaveAmmo",  Language.GetText("CommonItemTooltip.PercentChanceToSaveAmmo").Format(50)));
                    break;
                }
                //Main.NewText(tooltips[i].Name);
            }
            base.ModifyTooltips(tooltips);
        }
        public override bool ModifyItemDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, ref DrawData? coloredDrawData, ref DrawData? glowMaskDrawData)
        {
            drawData.effect = drawData.effect == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally ;
            return base.ModifyItemDraw(ref drawInfo, ref drawData, ref coloredDrawData, ref glowMaskDrawData);
        }
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Asset<Texture2D> t = TextureAssets.Item[Type];
            spriteBatch.Draw(t.Value, position, frame, drawColor, 0, origin, scale, SpriteEffects.FlipHorizontally, 1);
            return false;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Asset<Texture2D> t = TextureAssets.Item[Type];
            spriteBatch.Draw(t.Value, Item.Bottom - Main.screenPosition, null, alphaColor, rotation, new Microsoft.Xna.Framework.Vector2(t.Width()/2, t.Height()), scale, SpriteEffects.FlipHorizontally, 1);
            return false;
        }
        public override Vector2? HoldoutOffset()
        {
            
            return new Vector2(-3,0);
        }
        public override float UseAnimationMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 5 : 1;
        }
        public override float UseTimeMultiplier(Player player)
        {
            return player.altFunctionUse == 2 ? 5 : 1;
        }
        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return Main.rand.NextBool() && player.altFunctionUse != 2;
        }
        public override bool AltFunctionUse(Player player)
        {
            return player.HasAnyItem(ItemID.Cannonball, ItemID.ExplosiveBunny);
        }
        
        
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.FargoSouls().CaptainCannonballCounter--;
            if (player.altFunctionUse == 2)
            {
                player.FargoSouls().CaptainCannonballCounter = 0;
            }
                if (player.FargoSouls().CaptainCannonballCounter <= 0 && player.HasAnyItem(ItemID.Cannonball, ItemID.ExplosiveBunny))
            {
                int ammo = ItemID.Cannonball;
                if (player.HasItem(ItemID.ExplosiveBunny) && (player.FindItem(ItemID.ExplosiveBunny) < player.FindItem(ItemID.Cannonball) || player.FindItem(ItemID.Cannonball) < 0))
                {
                    ammo = ItemID.ExplosiveBunny;
                }
                Projectile.NewProjectile(new EntitySource_ItemUse_WithAmmo(player, Item, ammo), position, velocity*1.2f, ammo == ItemID.Cannonball ? ModContent.ProjectileType<Cannonball>() : ProjectileID.ExplosiveBunny, damage * 3, knockback * 5, player.whoAmI);
                for (int i = 0; i < 5; i++)
                {
                    SmokeParticle p = new(position, velocity.RotatedByRandom(MathHelper.ToRadians(20)) * Main.rand.NextFloat(0.5f, 1) + player.velocity, new Color(10,10,10), 30, 0.5f, 0.01f, 0);
                    p.Spawn();
                }
                player.FargoSouls().CaptainCannonballCounter = 20;
                if (Main.rand.NextBool())
                {
                    player.ConsumeItem(ammo);
                }
            }
            if (player.altFunctionUse == 2)
            {
                return false;
            }
            velocity = velocity.RotatedByRandom(MathHelper.ToRadians(15));
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            //player.itemRotation = velocity.ToRotation();
            //if (player.direction == -1)
            //{
            //    velocity.X *= -1;
            //    velocity.Y *= -1;
            //    player.itemRotation = velocity.ToRotation();
            //}
            return false;
        }
    }
}
