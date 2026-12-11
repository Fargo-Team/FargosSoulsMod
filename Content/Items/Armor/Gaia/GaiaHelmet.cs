 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Gaia
{
    [AutoloadEquip(EquipType.Head)]
    public class GaiaHelmet : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Gaia.GaiaHelmet.KEY;

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            player.TryGetModPlayer<GaiaModPlayer>(out GaiaModPlayer gp);

            if (drawInfo.shadow == 0f) // only do animation logic on the normal player
            {
                if (gp.GaiaOffense)
                {
                    if (gp.GaiaFrameX != 1 && ++gp.GaiaFrameCounter >= 7)
                    {
                        gp.GaiaFrameCounter = 0;
                        if (++gp.GaiaFrameY > 10)
                        {
                            gp.GaiaFrameY = 0;
                            gp.GaiaFrameX = 1;
                            gp.GaiaFrameCounter = 0;
                        }
                    }
                }
                else
                {
                    if (gp.GaiaFrameX == 1)
                    {
                        if (++gp.GaiaFrameCounter >= 7)
                        {
                            gp.GaiaFrameCounter = 0;
                            if (++gp.GaiaFrameY > 10)
                            {
                                gp.GaiaFrameY = 0;
                                gp.GaiaFrameX = 0;
                                gp.GaiaFrameCounter = 0;
                            }
                        }
                    }
                }
            }

            int flip = drawInfo.playerEffect >= SpriteEffects.FlipVertically ? -1 : 1;
            Rectangle hatRect = new(50 * gp.GaiaFrameX, 36 * gp.GaiaFrameY, 50, 36);
            Vector2 origin = hatRect.Size() / 2f;

            float yOffset = Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height].Y * flip;
            Vector2 offset = new Vector2(1 * -player.direction, (flip == -1 ? 21.5f : -10.5f) + (int)yOffset);
            drawInfo.DrawDataCache.Add(drawData with { position = drawData.position + offset, sourceRect = hatRect, origin = origin });

            Texture2D glow = FargoTexture.Content.Items.Armor.Gaia.GaiaHelmet_Head_Glow.Asset.Value;
            drawInfo.DrawDataCache.Add(drawData with { texture = glow, position = drawData.position + offset, sourceRect = hatRect, color = drawInfo.drawPlayer.GetImmuneAlpha(Color.White, drawInfo.shadow), origin = origin });
            return false;
        }

        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 5);
            Item.defense = 15;
        }

        public override void UpdateEquip(Player player)
        {
            DamageClass damageClass = player.ProcessDamageTypeFromHeldItem();
            player.GetDamage(damageClass) += 0.1f;
            player.GetCritChance(DamageClass.Generic) += 6;
            player.statManaMax2 += 50;
            player.manaCost -= 0.1f;
            player.huntressAmmoCost90 = true;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<GaiaPlate>() && legs.type == ModContent.ItemType<GaiaGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = getSetBonusString();
            GaiaSetBonus(player);
        }

        public static string getSetBonusString()
        {
            string key = Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.UP" : "Key.DOWN");
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Gaia", key);
        }
        public static void GaiaSetBonusKey(Player player)
        {
            player.TryGetModPlayer<GaiaModPlayer>(out GaiaModPlayer gp);
            if (gp.GaiaSet && gp.GaiaFrameY == 0)
            {
                gp.GaiaOffense = !gp.GaiaOffense;

                if (gp.GaiaOffense)
                    SoundEngine.PlaySound(SoundID.Item4, player.Center);

                /*
                Vector2 baseVel = Vector2.UnitX.RotatedByRandom(2 * Math.PI);
                const int max = 36; //make some indicator dusts
                for (int i = 0; i < max; i++)
                {
                    Vector2 vector6 = baseVel * 6f;
                    vector6 = vector6.RotatedBy((i - (max / 2 - 1)) * 6.28318548f / max) + player.Center;
                    Vector2 vector7 = vector6 - player.Center;
                    int d = Dust.NewDust(vector6 + vector7, 0, 0, Main.rand.NextBool() ? 107 : 110, 0f, 0f, 0, default);
                    Main.dust[d].scale = 2.5f;
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity = vector7;
                }
                */
            }
        }
        public static void GaiaSetBonus(Player player)
        {
            player.TryGetModPlayer<GaiaModPlayer>(out GaiaModPlayer gp);
            gp.GaiaSet = true;

            if (gp.GaiaOffense)
            {
                DamageClass damageClass = player.ProcessDamageTypeFromHeldItem();
                player.GetDamage(damageClass) += 0.30f;
                player.GetCritChance(damageClass) += 15;
                player.GetArmorPenetration(DamageClass.Generic) += 20;
                player.statDefense -= 20;
                player.statLifeMax2 -= player.statLifeMax / 10;
                player.endurance -= 0.15f;
                Lighting.AddLight(player.Center, new Vector3(1, 0, 0));
                /*
                if (Main.rand.NextBool(3)) //visual dust
                {
                    int type = Main.rand.NextBool() ? 107 : 110;
                    int dust = Dust.NewDust(player.position, player.width, player.height, type, player.velocity.X * 0.4f, player.velocity.Y * 0.4f, 87, default, 1);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity.Y -= 1f;
                    Main.dust[dust].velocity *= 1.8f;
                    if (Main.rand.NextBool(4))
                    {
                        Main.dust[dust].noGravity = false;
                    }
                }
                */
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.BeetleHusk, 3)
            .AddIngredient(ItemID.ShroomiteBar, 6)
            .AddIngredient(ItemID.SpectreBar, 6)
            .AddIngredient(ItemID.SpookyWood, 100)
            .AddTile(TileID.LunarCraftingStation)

            .Register();
        }
    }

    public class GaiaModPlayer : ModPlayer
    {
        public bool GaiaSet;
        public bool GaiaOffense;

        public int GaiaFrameCounter;
        public int GaiaFrameY, GaiaFrameX;

        public override void ResetEffects()
        {
            GaiaSet = false;
        }

        public override void PostUpdateEquips()
        {
            if (!GaiaSet)
                GaiaOffense = false;
        }
    }
}
