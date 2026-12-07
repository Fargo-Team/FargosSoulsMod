using Daybreak.Common.Features.Rarities;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.DevianttNPC.Vanity;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.FinalUpgrades
{
    public class SparklingLove : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1700;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 27;
            Item.useTime = 27;
            Item.shootSpeed = 16f;
            Item.knockBack = 14f;
            Item.width = 122;
            Item.height = 118;
            Item.rare = ModContent.RarityType<SparklingLoveRarity>();
            Item.UseSound = FargosSoundRegistry.ThrowShort with { MaxInstances = -1, Pitch = 0.5f, Volume = 0.7f };
            Item.shoot = ModContent.ProjectileType<Content.Projectiles.Weapons.FinalUpgrades.SparklingLove>();
            Item.value = Item.sellPrice(1);
            Item.noMelee = true; //no melee hitbox
            Item.noUseGraphic = true; //dont draw Item
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                Item.shoot = ModContent.ProjectileType<SparklingDevi>();
                Item.UseSound = FargosSoundRegistry.DeviWyvernOrb with { MaxInstances = -1, Pitch = 0.5f, Volume = 0.7f };
                Item.useStyle = ItemUseStyleID.Swing;
                Item.DamageType = DamageClass.Summon;
                Item.noUseGraphic = false;
                Item.noMelee = false;
                Item.useAnimation = 66;
                Item.useTime = 66;
                Item.mana = 100;
            }
            else
            {
                Item.shoot = ModContent.ProjectileType<Content.Projectiles.Weapons.FinalUpgrades.SparklingLove>();
                Item.UseSound = FargosSoundRegistry.ThrowShort with { MaxInstances = -1, Pitch = 0.5f, Volume = 0.7f };
                Item.useStyle = ItemUseStyleID.Swing;
                Item.DamageType = DamageClass.Melee;
                Item.noUseGraphic = true;
                Item.noMelee = true;
                Item.useAnimation = 27;
                Item.useTime = 27;
                Item.mana = 0;

                if (player.ownedProjectileCounts[Item.shoot] > 0)
                    return false;
            }
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                FargoSoulsUtil.NewSummonProjectile(source, position, velocity, type, Item.damage, knockback, player.whoAmI);
                return false;
            }

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        //fuckass sprite is too wide for swing usestyle
        public override bool ModifyItemDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, ref DrawData? coloredDrawData, ref DrawData? glowMaskDrawData)
        {
            Player player = drawInfo.drawPlayer;
            int dir = ((float)player.itemAnimation / (float)player.itemAnimationMax < 2 / 3f ? 1 : -1) * player.direction;
            drawData.position -= new Vector2(drawData.texture.Width / 4 * dir, 0);
            return base.ModifyItemDraw(ref drawInfo, ref drawData, ref coloredDrawData, ref glowMaskDrawData);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            //.AddIngredient(ModContent.Find<ModItem>("Fargowiltas", "EnergizerMoon"));
            .AddIngredient<EternalEnergy>(30)
            .AddIngredient<AbomEnergy>(30)
            .AddIngredient<DeviatingEnergy>(30)
            .AddIngredient<MatthewVanity>()
            .AddIngredient<BurningDesire>()

            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }

    public class SparklingLoveRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => Color.White;


        private static WrapperShaderData<ShaderEffect.UI.Text.Parameters> UITextPulse;
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            bool popup = drawContext.DrawKind == RarityDrawContext.Kind.PopupText;
            UITextPulse ??= ShaderEffect.UI.Text.CreatePulseCircle();
            UITextPulse.Parameters.mainColor = new Color(255, 48, 154).ToVector3();
            UITextPulse.Parameters.secondaryColor = new Color(255, 169, 240).ToVector3();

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