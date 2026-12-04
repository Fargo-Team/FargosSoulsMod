
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class VagrantCurse : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.VagrantCurse.KEY;

        public int maxFrames = 4;
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            return false;
        }

        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.HidesBottomSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
            ArmorIDs.Legs.Sets.OverridesLegs[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 40);
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.05f;
            player.AddBuff(BuffID.ManaRegeneration, 2);
        }
    }

    public class VagrantCurseLayer : PlayerDrawLayer
    {
        public int maxFrames = 4;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.Leggings);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.legs != EquipLoader.GetEquipSlot(Mod, "VagrantCurse", EquipType.Legs))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            player.TryGetModPlayer<VagrantCursePlayer>(out VagrantCursePlayer vp);

            Vector2 Position = drawInfo.legsOffset +
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) +
                (float)(drawInfo.drawPlayer.width / 2)),
                (int)(drawInfo.Position.Y - Main.screenPosition.Y +
                (float)drawInfo.drawPlayer.height -
                (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) +
                drawInfo.drawPlayer.legPosition +
                drawInfo.legVect +
                new Vector2(player.direction == -1 ? 0 : 0, player.gravDir == 1 ? -16 : -12)
                + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * player.gravDir;

            DoAnimation(player);

            Texture2D texture = FargoTexture.Content.Items.Armor.VagrantCurse_Legs.Asset.Value;
            Texture2D glow = FargoTexture.Content.Items.Armor.VagrantCurse_Legs_Glow.Asset.Value;

            Rectangle textureFrame = new(0, (texture.Height / maxFrames) * vp.frame, texture.Width, texture.Height / maxFrames);

            DrawData item = new(texture, Position, textureFrame, drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorLegs, drawInfo.shadow), drawInfo.drawPlayer.legRotation, textureFrame.Size() / 2f, 1f, drawInfo.playerEffect);
            item.shader = drawInfo.cLegs;
            drawInfo.DrawDataCache.Add(item);
            drawInfo.DrawDataCache.Add(item with { texture = glow, color = drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow)});
        }
        void DoAnimation(Player player)
        {
            player.TryGetModPlayer<VagrantCursePlayer>(out VagrantCursePlayer vp);
            if (!player.isDisplayDollOrInanimate)
            {
                if (!Main.gamePaused && ++vp.frameCounter >= 5)
                {
                    vp.frame++;
                    vp.frameCounter = 0;
                    if (vp.frame >= 4)
                    {
                        vp.frame = 0;
                    }
                }
            }
            else
                vp.frame = 0;
        }
    }

    public class VagrantCursePlayer : ModPlayer
    {
        public int frame;
        public int frameCounter;

        public override void UpdateDead()
        {
            frame = 0;
            frameCounter = 0;
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (Player.legs == EquipLoader.GetEquipSlot(Mod, "VagrantCurse", EquipType.Legs) && !drawInfo.headOnlyRender)
            {
                drawInfo.bodyVect += new Vector2(0, 4) * Player.gravDir;
                Player.headPosition += new Vector2(0, -4) * Player.gravDir;
            }
        }
    }
}