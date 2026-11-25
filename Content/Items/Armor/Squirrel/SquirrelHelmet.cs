using FargowiltasSouls.Assets.Sounds;
 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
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
        public override string Texture => FargoTexture.Content.Items.Armor.Squirrel.SquirrelHelmet.KEY;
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
            Item.defense = 2;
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
            player.TryGetModPlayer<SquirrelTechPlayer>(out SquirrelTechPlayer sp);
            sp.SquirrelTechSet = true;

            int maxJumpTime = 100;
            float jumpFrac = (float)sp.SquirrelJumpTimer / maxJumpTime;
            if (player.velocity.Y == 0)
            {
                if (sp.SquirrelJumpTimer < maxJumpTime)
                    sp.SquirrelJumpTimer++;
                else
                    sp.SquirrelJumpTimer = maxJumpTime;

                if (player.controlJump && player.releaseJump)
                {
                    if (jumpFrac > 0.5f)
                    {
                        int amt = 8;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanJump") with { Variants = [1, 2], Pitch = 0.25f, Volume = 0.5f }, player.Bottom);
                        for (int i = 0; i < amt; i++)
                        {
                            int side = i % 2 == 0 ? 1 : -1;
                            float speed = Main.rand.NextFloat(4, 12);
                            Vector2 vel = (Vector2.UnitX * side * speed).RotatedByRandom(MathHelper.Pi / 11);
                            Vector2 pos = player.Bottom;
                            Particle p = new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 90, 0.4f, 0.98f);
                            p.Spawn();
                        }
                    }
                }
            }
            else
            {
                if (player.controlUp)
                {
                    if (sp.SquirrelJumpTimer > 0)
                        sp.SquirrelJumpTimer -= 1;
                    else
                        sp.SquirrelJumpTimer = 0;
                }
                else
                {
                    if (sp.SquirrelJumpTimer > 0)
                        sp.SquirrelJumpTimer -= 2;
                    else
                        sp.SquirrelJumpTimer = 0;
                }
            }
            // value is depleted in LandingEffects
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("SquirrelJumpCharge", FargoTexture.Content.Items.Armor.Squirrel.SquirrelGreaves.Asset.Value, Color.Brown,
                () => (float)sp.SquirrelJumpTimer / maxJumpTime, new(1, 4), activeFunction: () => sp.SquirrelTechSet, displayAtFull: true);

            player.jumpSpeedBoost += jumpFrac * (!player.controlDown ? 5f : 2.5f);

            int runDirection = Math.Sign(player.velocity.X);
            int runDirectionMatching = runDirection * sp.OldRunDirection;
            if (runDirection == -1 && !player.controlLeft)
                runDirectionMatching = -1;
            if (runDirection == 1 && !player.controlRight)
                runDirectionMatching = -1;
            sp.OldRunDirection = runDirection;
            if (player.velocity.X != 0 && runDirectionMatching > 0)
            {
                sp.SquirrelRunTimer++;
            }
            else
            {
                sp.SquirrelRunTimer = 0;
            }
            if (sp.SquirrelRunTimer == 60 * 3)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.Fizzle with { Volume = 0.4f }, player.Center);
                for (int i = 0; i < 4; i++)
                {
                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = player.Bottom,
                        Velocity = -player.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.3f) * Main.rand.NextFloat(1f, 2f),
                        DrawColor = Color.OrangeRed,
                        Scale = new(0.5f),
                        Lifetime = 60
                    });
                }
            }
            if (sp.SquirrelRunTimer >= 60 * 3)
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
                .AddIngredient<Planks>(10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddTile(TileID.Anvils)

                .Register();
        }
    }

    public class SquirrelTechPlayer : ModPlayer
    {
        public int SquirrelRunTimer;
        public int SquirrelJumpTimer;
        public bool SquirrelTechSet;

        public int OldRunDirection;

        public override void UpdateDead()
        {
            SquirrelRunTimer = 0;
            SquirrelJumpTimer = 0;
        }

        public override void ResetEffects()
        {
            SquirrelTechSet = false;
        }
    }
}