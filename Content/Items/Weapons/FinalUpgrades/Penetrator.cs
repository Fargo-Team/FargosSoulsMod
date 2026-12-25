using System;
using Daybreak.Common.Features.Rarities;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Prefixes;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.FinalUpgrades
{
    [LegacyName("HentaiSpear")]
    public class Penetrator : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.Penetrator.KEY;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(3, 11));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

            PrefixLegacy.ItemSets.ItemsThatCanHaveLegendary2[Type] = true;
            //SpiritReforgedSets.IsSword[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1700;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 16;
            Item.useTime = 16;
            Item.shootSpeed = 6f;
            Item.knockBack = 7f;
            Item.width = 72;
            Item.height = 72;
            Item.rare = ModContent.RarityType<PenetratorRarity>();
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<Content.Projectiles.Weapons.FinalUpgrades.Penetrator>();
            Item.value = Item.sellPrice(1);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        int forceSwordTimer;

        public override bool CanUseItem(Player player)
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTurn = false;

            if (forceSwordTimer > 0)
            {
                Item.shoot = ModContent.ProjectileType<PenetratorSword>();
                Item.shootSpeed = 6f;

                Item.useAnimation = 16;
                Item.useTime = 16;

                Item.useStyle = ItemUseStyleID.Swing;
                Item.DamageType = DamageClass.Melee;
            }
            else if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                if (player.controlUp && player.controlDown)
                {
                    Item.shoot = ModContent.ProjectileType<PenetratorWand>();
                    Item.shootSpeed = 6f;
                    Item.useAnimation = 16;
                    Item.useTime = 16;
                }
                else if (player.controlUp && !player.controlDown)
                {
                    Item.shoot = ModContent.ProjectileType<PenetratorSpinBoundary>();
                    Item.shootSpeed = 1f;
                    Item.useAnimation = 16;
                    Item.useTime = 16;
                    Item.useTurn = true;
                }
                else if (player.controlDown && !player.controlUp)
                {
                    Item.shoot = ModContent.ProjectileType<PenetratorSpinBoundary>();
                    Item.shootSpeed = 1f;
                    Item.useAnimation = 16;
                    Item.useTime = 16;
                    Item.useTurn = true;
                }
                else
                {
                    Item.shoot = ModContent.ProjectileType<PenetratorThrown>();
                    Item.shootSpeed = 25f;
                    Item.useAnimation = 85;
                    Item.useTime = 85;
                }

                Item.DamageType = DamageClass.Ranged;
            }
            else
            {
                if (player.controlUp && !player.controlDown)
                {
                    Item.shoot = ModContent.ProjectileType<PenetratorSpin>();
                    Item.shootSpeed = 1f;
                    Item.useTurn = true;
                }
                else if (player.controlDown && !player.controlUp)
                {
                    if (player.velocity.Y == 0)
                        return false;
                    Item.shoot = ModContent.ProjectileType<PenetratorDive>();
                    Item.shootSpeed = 6f;
                }
                else if (player.controlDown && player.controlUp)
                {
                    Item.shoot = ModContent.ProjectileType<Content.Projectiles.Weapons.FinalUpgrades.Penetrator>();
                    Item.shootSpeed = 6f;
                }
                else
                {
                    Item.shoot = ModContent.ProjectileType<PenetratorSword>();
                    Item.shootSpeed = 6f;
                    Item.useStyle = ItemUseStyleID.Swing;
                }

                Item.useAnimation = 16;
                Item.useTime = 16;

                Item.DamageType = DamageClass.Melee;
            }

            return true;
        }

        public override void UpdateInventory(Player player)
        {
            if (forceSwordTimer > 0)
                forceSwordTimer -= 1;

            if (player.ownedProjectileCounts[ModContent.ProjectileType<PenetratorSword>()] > 0)
                forceSwordTimer = 3;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (forceSwordTimer > 0 || (player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed && !player.controlUp && !player.controlDown))
            {
                velocity = new Vector2(velocity.X < 0 ? 1 : -1, -1);
                velocity.Normalize();
                velocity *= PenetratorSword.MUTANT_SWORD_SPACING;
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -Math.Sign(velocity.X));
                return false;
            }
            else if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed) // Right-click
            {
                if (player.controlUp)
                {
                    if (player.controlDown) // Giga-beam
                        return player.ownedProjectileCounts[Item.shoot] < 1;

                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai2: 1);
                    return false;
                }

                return true;
            }

            if (player.ownedProjectileCounts[Item.shoot] < 1)
            {
                if (player.controlUp && !player.controlDown)
                    return true;

                if (player.ownedProjectileCounts[ModContent.ProjectileType<Dash>()] < 1 && player.ownedProjectileCounts[ModContent.ProjectileType<Dash2>()] < 1)
                {
                    float dashAI = 0;
                    float speedModifier = 2f;
                    int dashType = ModContent.ProjectileType<Dash>();

                    if (player.controlUp && player.controlDown) // Super-dash
                    {
                        dashAI = 1;
                        speedModifier = 2.5f;
                    }

                    Vector2 speed = velocity;

                    if (player.controlDown && !player.controlUp) //dive
                    {
                        dashAI = 2;
                        speed = new Vector2(Math.Sign(velocity.X) * 0.0001f, speed.Length());
                        dashType = ModContent.ProjectileType<Dash2>();
                    }

                    int p = Projectile.NewProjectile(source, position, Vector2.Normalize(speed) * speedModifier * Item.shootSpeed,
                        dashType, damage, knockback, player.whoAmI, speed.ToRotation(), dashAI);
                    if (p != Main.maxProjectiles)
                        Projectile.NewProjectile(source, position, speed, Item.shoot, damage, knockback, player.whoAmI, Main.projectile[p].identity, 1f);
                }
            }

            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EternalEnergy>(30)
                .AddIngredient<AbomEnergy>(30)
                .AddIngredient<DeviatingEnergy>(30)
                .AddIngredient<BrokenSpearhead>()
                .AddIngredient<MutantEye>()
                .AddTile<CrucibleCosmosSheet>()
                .Register();
        }
    }

    public class PenetratorRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => Color.White;


        private static WrapperShaderData<ShaderEffect.UI.Text.Parameters> UITextPulse;
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            bool popup = drawContext.DrawKind == RarityDrawContext.Kind.PopupText;
            UITextPulse ??= ShaderEffect.UI.Text.CreateAutoloadPass();
            UITextPulse.Parameters.mainColor = new Color(28, 222, 152).ToVector3();
            UITextPulse.Parameters.secondaryColor = new Color(168, 145, 228).ToVector3();

            RasterizerState rasterizerState = sb.GraphicsDevice.RasterizerState;
            Matrix matrix = popup ? Main.GameViewMatrix.TransformationMatrix : Main.UIScaleMatrix;
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, rasterizerState, UITextPulse.Shader, matrix);

            UITextPulse.Apply();
            Utils.DrawBorderStringFourWay(sb, font, text, position.X, position.Y, Color.White, Color.Black, origin, scale.X);

            sb.End();
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, rasterizerState, null, matrix);
        }
    }
}