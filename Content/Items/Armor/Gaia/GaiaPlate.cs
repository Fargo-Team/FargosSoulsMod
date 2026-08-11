using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Verlet;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using rail;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Gaia
{
    [AutoloadEquip(EquipType.Body, EquipType.Back)]
    public class GaiaPlate : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Gaia", Name);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            int slot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Back);
            ArmorIDs.Body.Sets.IncludedCapeBack[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = slot;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = slot;
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 6);
            Item.defense = 20;
        }
        public override void UpdateEquip(Player player)
        {
            DamageClass damageClass = player.ProcessDamageTypeFromHeldItem();
            player.GetDamage(damageClass) += 0.1f;
            player.GetCritChance(DamageClass.Generic) += 6;
            player.endurance += 0.04f;
            player.maxMinions += 2;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.BeetleHusk, 6)
            .AddIngredient(ItemID.ShroomiteBar, 9)
            .AddIngredient(ItemID.SpectreBar, 9)
            .AddIngredient(ItemID.SpookyWood, 150)
            .AddTile(TileID.LunarCraftingStation)

            .Register();
        }
    }

    public class ScarfBaseDrawLayer : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "GaiaPlate", EquipType.Body))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 headPosition = Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? 12 : 8, player.gravDir == 1 ? 20 : 24) + (player.gravDir == 1? headPosition : -headPosition);
            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Gaia", "GaiaArmor_Neck").Value;

            DrawData shoulderitem = new DrawData(texture, new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition, null, drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }
    /*
    public class ScarfDrawLayer : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "GaiaPlate", EquipType.Body))
                return false;

            return true;
        }

        public List<VerletSegment> VerletChain;
        public const int chainLength = 10;
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            //VerletChain = null;
            if (VerletChain == null || VerletChain.Count != chainLength)
            {
                VerletChain = new List<VerletSegment>(chainLength);
                for (int i = 0; i < chainLength; i++)
                {
                    VerletSegment segment = new(player.Center + Vector2.UnitY * (i / 3));

                    VerletChain.Add(segment);
                }

                VerletChain[0].Locked = true;
                VerletChain[VerletChain.Count - 1].Locked = true;
            }
            VerletSegment first = VerletChain[0];
            VerletSegment last = VerletChain[VerletChain.Count - 1];
            first.oldPosition = VerletChain[0].Position;
            first.Position = player.Center - new Vector2(12 * player.direction, 8);
            last.oldPosition = last.Position;

            float windSpeedFactor = Main.windSpeedCurrent * 20;
            Vector2 origin = player.Center - new Vector2(70 * player.direction, (float)Math.Sin(Main.GlobalTimeWrappedHourly * windSpeedFactor) * 4);
            origin.X += windSpeedFactor * Main.cursorScale;
            origin -= player.velocity * 2;

            if (!Main.gamePaused)
                last.Position = Vector2.Lerp(last.Position, origin, 0.15f);
            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Gaia", "GaiaArmor_ScarfPieces").Value;
            Color color = drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);

            VerletChain = VerletSegment.VerletSimulation(VerletChain, 0, 5);

            if (VerletChain != null)
                for (int i = 0; i < VerletChain.Count; i++)
                {
                    VerletSegment segment = VerletChain[i];
                    Vector2 position = VerletChain[i].Position;

                    position.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2 + i) * 1.5f;

                    Rectangle rect = new(0, 0, 8, 8);
                    if (i > 4)
                        rect.X = 8;
                    if (i > 8)
                    {
                        position.X += 4 * player.direction;
                        rect.X = 16;
                    }

                    if (i % 2 == 0)
                        position.Y += 4;

                    float rotation;
                    float sizeFactor;
                    if (i == 0)
                    {
                        rotation = segment.Position.AngleFrom(VerletChain[i + 1].Position);
                        sizeFactor = position.Distance(VerletChain[i + 1].Position) / 6;
                    }
                    else
                    {
                        rotation = segment.Position.AngleFrom(VerletChain[i - 1].Position);
                        sizeFactor = position.Distance(VerletChain[i - 1].Position) / 6;
                    }

                    DrawData scarfPiece = new DrawData(texture, position - Main.screenPosition, rect, color, rotation + MathHelper.PiOver2, new Vector2(8 / 2, 0), new Vector2(1, 1), SpriteEffects.None, 0);
                    scarfPiece.shader = drawInfo.cBody;
                    drawInfo.DrawDataCache.Add(scarfPiece);
                }
        }
    }
    */
}