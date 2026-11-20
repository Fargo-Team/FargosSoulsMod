using System.Collections.Generic;
using Fargowiltas;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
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
        public override string Texture => FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Captain_Cannon.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;            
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
            }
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
        public override Vector2? HoldoutOffset() => new Vector2(-3, 0);
        public override float UseAnimationMultiplier(Player player) => player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed ? 5 : 1;
        public override float UseTimeMultiplier(Player player) => player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed ? 5 : 1;
        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextBool() && player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed;
        public override bool AltFunctionUse(Player player) => player.HasAnyItem(ItemID.Cannonball, ItemID.ExplosiveBunny);
        public float RecoilTime;
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (RecoilTime >= 0)
                RecoilTime -= 0.05f;

            player.itemLocation -= new Vector2(MathHelper.Lerp(0, 12 * player.direction, RecoilTime), 0).RotatedBy(player.itemRotation);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 muzzleOffset = Vector2.Normalize(velocity) * 10f;
            if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
                position += muzzleOffset;

            float recoil = 0.1f;
            player.FargoSouls().CaptainCannonballCounter--;
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                player.FargoSouls().CaptainCannonballCounter = 0;
            }
            
            if (player.FargoSouls().CaptainCannonballCounter <= 0 && player.HasAnyItem(ItemID.Cannonball, ItemID.ExplosiveBunny))
            {
                int ammo = ItemID.Cannonball;
                if (player.HasItem(ItemID.ExplosiveBunny) && (player.FindItem(ItemID.ExplosiveBunny) < player.FindItem(ItemID.Cannonball) || player.FindItem(ItemID.Cannonball) < 0))
                    ammo = ItemID.ExplosiveBunny;
                Projectile.NewProjectile(new EntitySource_ItemUse_WithAmmo(player, Item, ammo), position, velocity * 1.2f, ammo == ItemID.Cannonball ? ModContent.ProjectileType<Cannonball>() : ProjectileID.ExplosiveBunny, damage * 3, knockback * 5, player.whoAmI);

                for (int i = 0; i < 5; i++)
                {
                    ParticleSpawnSettings p = new() { SpawnPosition = position, Velocity = velocity.RotatedByRandom(MathHelper.ToRadians(20)) * Main.rand.NextFloat(0.5f, 1) + player.velocity, DrawColor = new(70, 70, 70), Lifetime = 30, Scale = new(1f) };
                    SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.02f);
                }
                player.FargoSouls().CaptainCannonballCounter = 20;
                if (Main.rand.NextBool())
                    player.ConsumeItem(ammo);

                recoil = 0.6f;
            }
            if (player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                velocity = velocity.RotatedByRandom(MathHelper.ToRadians(15));
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
            RecoilTime = recoil;

            return false;
        }
    }
}
