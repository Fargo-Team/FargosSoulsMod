using Daybreak.Common.Features.Rarities;
using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.FinalUpgrades
{
    public class StyxGazer : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.StyxGazer.KEY;
        public bool flip;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            SoulsItemSets.BroadswordUsesBroadswordRework[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1700;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.shootSpeed = 16f;
            Item.knockBack = 14f;
            Item.width = 20;
            Item.height = 20;
            Item.rare = ModContent.RarityType<StyxGazerRarity>();
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<StyxScythe>();
            Item.value = Item.sellPrice(1);
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                Item.shoot = ModContent.ProjectileType<Projectiles.Weapons.FinalUpgrades.StyxGazer>();
                Item.useStyle = ItemUseStyleID.Shoot;
                Item.DamageType = DamageClass.Magic;
                Item.noUseGraphic = true;
                Item.noMelee = true;
                Item.mana = 200;
            }
            else
            {
                Item.shoot = ModContent.ProjectileType<StyxScythe>();
                Item.useStyle = ItemUseStyleID.Swing;
                Item.DamageType = DamageClass.Melee;
                Item.noUseGraphic = false;
                Item.noMelee = false;
                Item.mana = 0;
            }
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            flip = !flip;

            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed) //right click
            {
                velocity = velocity.RotatedBy(Math.PI / 2 * (flip ? 1 : -1));
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, (float)Math.PI / 120 * (flip ? -1 : 1));
            }
            else
            {
                const int max = 5;
                for (int i = 0; i < max; i++)
                {
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(2 * Math.PI / max * i), type,
                        damage, knockback, player.whoAmI, 0, (Main.MouseWorld - position).Length() * (flip ? 1 : -1));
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
            .AddIngredient<BrokenHilt>()
            .AddIngredient<AnabasisCell>()

            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }

    public class StyxGazerRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => Color.White;

        private static WrapperShaderData<ShaderEffect.UI.Text.Parameters> UITextPulse;
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            bool popup = drawContext.DrawKind == RarityDrawContext.Kind.PopupText;
            UITextPulse ??= ShaderEffect.UI.Text.CreatePulseDiagonal();
            UITextPulse.Parameters.mainColor = new Color(255, 170, 12).ToVector3();
            UITextPulse.Parameters.secondaryColor = new Color(210, 69, 203).ToVector3();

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