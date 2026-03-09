using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Achievements;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Accessories;
using FargowiltasSouls.Content.Projectiles.Armor;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Nekomi
{
    [AutoloadEquip(EquipType.Head)]
    public class SquirrelHelmet : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Squirrel", Name);
        public override void SetStaticDefaults()
        {            
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<SquirrelBreastplate>() && legs.type == ModContent.ItemType<SquirrelGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = getSetBonusString();
            SquirrelSetBonus(player, Item);
        }

        public static string getSetBonusString()
        {
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Squirrel");
        }

        public static void SquirrelSetBonus(Player player, Item item)
        {
            var modPlayer = player.FargoSouls();

            int maxJumpTime = 120;
            float jumpFrac = (float)modPlayer.SquirrelJumpTimer / maxJumpTime;
            if (player.velocity.Y == 0)
            {
                if (player.controlUp)
                {
                    if (modPlayer.SquirrelJumpTimer < maxJumpTime)
                        modPlayer.SquirrelJumpTimer++;
                    else
                        modPlayer.SquirrelJumpTimer = maxJumpTime;
                }
                else
                {
                    if (modPlayer.SquirrelJumpTimer > 0)
                        modPlayer.SquirrelJumpTimer -= 6;
                    else
                        modPlayer.SquirrelJumpTimer = 0;
                }
            }
            // value is depleted in LandingEffects
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("SquirrelJumpCharge", FargoAssets.GetTexture2D("Content/Items/Armor/Squirrel", "SquirrelGreaves").Value, Color.Brown,
                () => (float)Main.LocalPlayer.FargoSouls().SquirrelJumpTimer / maxJumpTime, activeFunction: () => player.velocity.Y == 0, displayAtFull: true);

            player.jumpSpeedBoost += jumpFrac * (!player.controlDown ? 3.5f : 1.5f);

            int runDirection = Math.Sign(player.velocity.X);
            int runDirectionMatching = runDirection * modPlayer.OldRunDirection;
            if (runDirection == -1 && !player.controlLeft)
                runDirectionMatching = -1;
            if (runDirection == 1 && !player.controlRight)
                runDirectionMatching = -1;
            modPlayer.OldRunDirection = runDirection;
            if (player.velocity.X != 0 && runDirectionMatching > 0)
            {
                modPlayer.SquirrelRunTimer++;
            }
            else
            {
                modPlayer.SquirrelRunTimer = 0;
            }
            if (modPlayer.SquirrelRunTimer == 60 * 3)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.Fizzle, player.Center);
                for (int i = 0; i < 4; i++)
                {
                    Particle p = new SparkParticle(player.Bottom, -player.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.3f) * Main.rand.NextFloat(1f, 2f), Color.OrangeRed, 0.5f, 60);
                    p.Spawn();
                }
            }
            if (modPlayer.SquirrelRunTimer >= 60 * 3)
            {
                player.moveSpeed += 0.5f;
            }
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LivingWoodPlanks>(20)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddTile(TileID.Anvils)

                .Register();
        }
    }
}