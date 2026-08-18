using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.UI.Elements;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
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
            Item.rare = ItemRarityID.Blue;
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

            int maxJumpTime = 100;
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
                        modPlayer.SquirrelJumpTimer -= 2;
                    else
                        modPlayer.SquirrelJumpTimer = 0;
                }

                if (player.controlJump && player.releaseJump)
                {
                    if (jumpFrac > 0.5f)
                    {
                        int amt = 8;
                        SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanJump") with { Variants = [1, 2], Pitch = 0.25f, Volume = 0.5f }, player.Bottom);
                        for (int i = 0; i < amt; i++)
                        {
                            int side = i % 2 == 0 ? 1 : -1;
                            float speed = Main.rand.NextFloat(4, 12);
                            Vector2 vel = (Vector2.UnitX * side * speed).RotatedByRandom(MathHelper.Pi / 11);
                            Vector2 pos = player.Bottom;
                            Particle p = new SmokeParticle(pos, vel, Color.WhiteSmoke, 90, 0.75f, 0.02f, Main.rand.NextFloat(MathF.Tau));
                            p.Spawn();
                        }
                    }
                }
            }
            else
            {
                if (player.controlUp)
                {
                    if (modPlayer.SquirrelJumpTimer > 0)
                        modPlayer.SquirrelJumpTimer -= 1;
                    else
                        modPlayer.SquirrelJumpTimer = 0;
                }
                else
                {
                    if (modPlayer.SquirrelJumpTimer > 0)
                        modPlayer.SquirrelJumpTimer -= 2;
                    else
                        modPlayer.SquirrelJumpTimer = 0;
                }
            }
            // value is depleted in LandingEffects
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("SquirrelJumpCharge", FargoAssets.GetTexture2D("Content/Items/Armor/Squirrel", "SquirrelGreaves").Value, Color.Brown,
                () => (float)Main.LocalPlayer.FargoSouls().SquirrelJumpTimer / maxJumpTime, activeFunction: () => true, displayAtFull: true);

            player.jumpSpeedBoost += jumpFrac * (!player.controlDown ? 5f : 2.5f);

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
                float mult = 1.4f;
                player.maxRunSpeed *= mult;
                player.accRunSpeed *= mult;
                player.runAcceleration *= mult;
                player.runSlowdown *= mult;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Planks>(20)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddTile(TileID.Anvils)

                .Register();
        }
    }
}