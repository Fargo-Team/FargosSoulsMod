using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.PlayerDrawLayers
{
    #region EridanusArmor

    public class EridanusShoulderBack : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new Between(Terraria.DataStructures.PlayerDrawLayers.Head, Terraria.DataStructures.PlayerDrawLayers.Shield);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "EridanusBattleplate", EquipType.Body))
                return false;

            if (player.head != EquipLoader.GetEquipSlot(Mod, "EridanusHat", EquipType.Head))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -6 : 8, player.gravDir == -1 ? 22 : 6) + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Eridanus", "EridanusBattleplateShouldersBack").Value;
            DrawData shoulderitem = new DrawData(texture, new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition, null, drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }
    public class EridanusShoulderFront : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public override Position GetDefaultPosition() => new Between(Terraria.DataStructures.PlayerDrawLayers.Head, Terraria.DataStructures.PlayerDrawLayers.ArmOverItem);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "EridanusBattleplate", EquipType.Body))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -6 : 8, player.gravDir == -1 ? 22 : 6) + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Eridanus", "EridanusBattleplateShouldersFront").Value;

            DrawData shoulderitem = new DrawData(texture, new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition, null, drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), drawInfo.drawPlayer.bodyRotation, drawInfo.bodyVect, 1f, drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }
    #endregion

    #region Squirrel Armor
    public class SquirrelTail : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new BeforeParent(Terraria.DataStructures.PlayerDrawLayers.Torso);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.body != EquipLoader.GetEquipSlot(Mod, "SquirrelBreastplate", EquipType.Body))
                return false;

            //only one tail can exist at a time
            if (player.legs == EquipLoader.GetEquipSlot(Mod, "NekomiLeggings", EquipType.Legs))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            FargoSoulsPlayer fargoplayer = drawInfo.drawPlayer.FargoSouls();

            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -2 : 2, player.gravDir == -1 ? 0 : -4) + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Squirrel", "SquirrelTail").Value;
            Rectangle rect = new(0, texture.Height / 4 * fargoplayer.ArmorTailFrame, texture.Width, texture.Height / 4);

            if (player.legs == EquipLoader.GetEquipSlot(Mod, "SquirrelGreaves", EquipType.Legs))
                shoulderPosition.Y += -2 * player.gravDir;

            if (!player.isDisplayDollOrInanimate && (player.velocity != Vector2.Zero || !player.ItemTimeIsZero))
            {
                if (!Main.gamePaused && ++fargoplayer.ArmorTailFrameCounter >= 5)
                {
                    fargoplayer.ArmorTailFrame++;
                    fargoplayer.ArmorTailFrameCounter = 0;
                    if (fargoplayer.ArmorTailFrame >= 4)
                    {
                        fargoplayer.ArmorTailFrame = 0;
                    }
                }
            }
            else fargoplayer.ArmorTailFrame = 0;

            DrawData shoulderitem = new DrawData(texture,
                (new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition).Floor(),
                new Rectangle?(rect),
                drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow),
                drawInfo.drawPlayer.bodyRotation,
                (rect.Size() / 2),
                1f,
                drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }
    #endregion

    #region Bramble Battlemage Armor
    public class BrambleHat : PlayerDrawLayer
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;

        public int maxFrames = 20;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.head != EquipLoader.GetEquipSlot(Mod, "BrambleBattlemageHat", EquipType.Head))
                return false;

            return true;
        }

        public override bool IsHeadLayer => true;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;

            Rectangle bodyFrame = drawInfo.drawPlayer.bodyFrame;

            Vector2 Position = drawInfo.helmetOffset +
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) +
                (float)(drawInfo.drawPlayer.width / 2)),
                (int)(drawInfo.Position.Y - Main.screenPosition.Y +
                (float)drawInfo.drawPlayer.height -
                (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) +
                drawInfo.drawPlayer.headPosition +
                drawInfo.headVect +
                new Vector2(drawPlayer.direction == -1 ? 2 : -2, drawPlayer.gravDir == 1 ? 2 : 10) +
                Main.OffsetsPlayerHeadgear[drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height] * drawPlayer.gravDir;

            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/BrambleBattlemage", "BrambleBattlemageHat_HeadReal").Value;

            int frame = drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height;
            Rectangle textureFrame = new(0, (texture.Height / maxFrames) * frame, texture.Width, texture.Height / maxFrames);

            DrawData item = new(texture, Position.Floor(), textureFrame, drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorHead, drawInfo.shadow), drawInfo.drawPlayer.headRotation, textureFrame.Size() / 2f, 1f, drawInfo.playerEffect);
            item.shader = drawInfo.cHead;
            drawInfo.DrawDataCache.Add(item);
            return;
        }
    }
    #endregion

    #region Vagrant Curse
    public class VagrantCurse : PlayerDrawLayer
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
            FargoSoulsPlayer fargoplayer = drawInfo.drawPlayer.FargoSouls();

            Rectangle bodyFrame = drawInfo.drawPlayer.bodyFrame;

            Vector2 Position = drawInfo.legsOffset +
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) +
                (float)(drawInfo.drawPlayer.width / 2)),
                (int)(drawInfo.Position.Y - Main.screenPosition.Y +
                (float)drawInfo.drawPlayer.height -
                (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) +
                drawInfo.drawPlayer.legPosition +
                drawInfo.legVect +
                new Vector2(player.direction == -1 ? 0 : 0, player.gravDir == 1 ? -12 : -16)
                + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * player.gravDir;

            if (!player.isDisplayDollOrInanimate)
            {
                if (++fargoplayer.ArmorTailFrameCounter >= 5)
                {
                    fargoplayer.ArmorTailFrame++;
                    fargoplayer.ArmorTailFrameCounter = 0;
                    if (fargoplayer.ArmorTailFrame >= 4)
                    {
                        fargoplayer.ArmorTailFrame = 0;
                    }
                }
            }
            else
                fargoplayer.ArmorTailFrame = 0;

            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor", "VagrantCurse_LegsReal").Value;

            int frame = fargoplayer.ArmorTailFrame;
            Rectangle textureFrame = new(0, (texture.Height / maxFrames) * frame, texture.Width, texture.Height / maxFrames);

            DrawData item = new(texture, Position, textureFrame, drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorLegs, drawInfo.shadow), drawInfo.drawPlayer.legRotation, textureFrame.Size() / 2f, 1f, drawInfo.playerEffect);
            item.shader = drawInfo.cLegs;
            drawInfo.DrawDataCache.Add(item);
            return;
        }
    }
    #endregion

    #region Squirrel Skin Cap
    public class SquirrelCap : PlayerDrawLayer
    {
        public int maxFrames = 20;
        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.head != EquipLoader.GetEquipSlot(Mod, "SquirrelSkinCap", EquipType.Head))
                return false;

            return true;
        }

        public override bool IsHeadLayer => true;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;

            Rectangle bodyFrame = drawInfo.drawPlayer.bodyFrame;

            Vector2 Position = drawInfo.helmetOffset +
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) +
                (float)(drawInfo.drawPlayer.width / 2)),
                (int)(drawInfo.Position.Y - Main.screenPosition.Y +
                (float)drawInfo.drawPlayer.height -
                (float)drawInfo.drawPlayer.bodyFrame.Height + 6f)) +
                drawInfo.drawPlayer.headPosition +
                drawInfo.headVect +
                new Vector2(drawPlayer.direction == -1 ? 4 : -4, 4);

            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Squirrel", "SquirrelSkinCap_HeadReal").Value;

            int frame = drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height;
            Rectangle textureFrame = new(0, (texture.Height / maxFrames) * frame, texture.Width, texture.Height / maxFrames);

            DrawData item = new(texture, Position.Floor(), textureFrame, drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorHead, drawInfo.shadow), drawInfo.drawPlayer.headRotation, textureFrame.Size() / 2f, 1f, drawInfo.playerEffect);
            item.shader = drawInfo.cHead;
            drawInfo.DrawDataCache.Add(item);
            return;
        }
    }
    #endregion

    #region Nekomi Armor
    public class NekomiTail : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new BeforeParent(Terraria.DataStructures.PlayerDrawLayers.Torso);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0)
                return false;

            if (player.legs != EquipLoader.GetEquipSlot(Mod, "NekomiLeggings", EquipType.Legs))
                return false;

            return true;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;

            FargoSoulsPlayer fargoplayer = drawInfo.drawPlayer.FargoSouls();

            Vector2 shoulderPosition = new Vector2(player.direction == 1 ? -8 : 12, player.gravDir == -1 ? 16 : 8)
                + Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height];
            Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Armor/Nekomi", "NekomiTail").Value;
            Rectangle rect = new((texture.Width / 4) * fargoplayer.ArmorTailFrame, (texture.Height / 2) * (player.velocity.X != 0 ? 0 : 1), texture.Width / 4, texture.Height / 2);

            float rotation = player.velocity.Y / 28f * player.direction;

            if (!player.isDisplayDollOrInanimate)
            {
                if (!Main.gamePaused && ++fargoplayer.ArmorTailFrameCounter >= 5)
                {
                    fargoplayer.ArmorTailFrame++;
                    fargoplayer.ArmorTailFrameCounter = 0;
                    if (fargoplayer.ArmorTailFrame >= 4)
                    {
                        fargoplayer.ArmorTailFrame = 0;
                    }
                }
            }
            else
                fargoplayer.ArmorTailFrame = 0;

            DrawData shoulderitem = new DrawData(texture,
                new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2) + shoulderPosition,
                new Rectangle?(rect),
                drawInfo.drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow),
                drawInfo.drawPlayer.bodyRotation + rotation,
                new Vector2(21, 41),
                1f,
                drawInfo.playerEffect);
            shoulderitem.shader = drawInfo.cBody;
            drawInfo.DrawDataCache.Add(shoulderitem);
        }
    }
    #endregion

    #region Eternal Armor
    public class EternalArmorDrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) =>
            drawInfo.drawPlayer.active
            && !drawInfo.drawPlayer.dead
            && !drawInfo.drawPlayer.ghost
            && drawInfo.shadow == 0
            && drawInfo.drawPlayer.FargoSouls().MutantSetBonusItem != null;

        public override Position GetDefaultPosition() => new Between();

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (drawInfo.shadow != 0f)
            {
                return;
            }

            Player drawPlayer = drawInfo.drawPlayer;
            FargoSoulsPlayer modPlayer = drawPlayer.FargoSouls();

            if (modPlayer.MutantSetBonusItem != null)
            {
                if (modPlayer.frameCounter % 4 == 0 && !Main.gamePaused)
                {
                    if (++modPlayer.frameMutantAura >= 19)
                        modPlayer.frameMutantAura = 0;
                }

                Texture2D texture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/MutantBoss/MutantAura", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                int frameSize = texture.Height / 19;
                int drawX = (int)(drawPlayer.MountedCenter.X - Main.screenPosition.X);
                int drawY = (int)(drawPlayer.MountedCenter.Y - Main.screenPosition.Y - 16 * drawPlayer.gravDir);
                DrawData data = new(texture, new Vector2(drawX, drawY), new Rectangle(0, frameSize * modPlayer.frameMutantAura, texture.Width, frameSize), drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), drawPlayer.gravDir < 0 ? MathHelper.Pi : 0, new Vector2(texture.Width / 2f, frameSize / 2f), 1f, drawPlayer.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
                drawInfo.DrawDataCache.Add(data);
            }
        }
    }
    #endregion
}
