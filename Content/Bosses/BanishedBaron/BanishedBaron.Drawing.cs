using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public partial class BanishedBaron : ModNPC
    {
        public static Asset<Texture2D> BaronHead;
        public static Asset<Texture2D> BaronEngine;
        public static Asset<Texture2D> Willbur;
        public static Asset<Texture2D> BaronThrusters;
        public static Asset<Texture2D> BaronWings;

        public Rectangle HeadFrame;
        public int HeadFrameType;
        public int HeadFrameCounter;
        public const int HeadFrameMax = 10;

        public Rectangle EngineFrame;
        public int EngineFrameType;
        public int EngineFrameCounter;
        public const int EngineFrameMax = 7;

        public Rectangle ThrustersFrame;
        public int ThrustersFrameType;
        public int ThrustersFrameCounter;
        public const int ThrustersFrameMax = 5;

        public Rectangle WingFrame;
        public int WingFrameType;
        public int WingFrameCounter;
        public const int WingFrameMax = 10;

        public Rectangle WillburFrame;
        public int WillburFrameType;
        public int WillburFrameCounter;
        public const int WillburFrameMax = 9;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 bodyPos = NPC.Center - screenPos;
            float rot = NPC.rotation; //+ (NPC.direction == 1 ? 0 : MathHelper.Pi);
            if (NPC.aiStyle != -1 && NPC.ai[0] != 7)
            {
                Vector2 dir = NPC.DirectionTo(player.Center);
                NPC.direction = Math.Sign(dir.X);
                rot = dir.ToRotation() + (NPC.direction == 1 ? 0 : MathHelper.Pi);
            }

            SpriteEffects flip = NPC.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;


            /*for (int i = 0; i < Math.Min(Trail, NPCID.Sets.TrailCacheLength[NPC.type]); i++) //math.min to safeguard against uncached trail
            {
                float oldrot = NPC.oldRot[i] + (NPC.direction == 1 ? 0 : MathHelper.Pi);
                Vector2 value4 = NPC.oldPos[i];
                int oldFrame = Frame;
                Rectangle oldRectangle = new(0, oldFrame * bodytexture.Height / Main.npcFrameCount[NPC.type], bodytexture.Width, bodytexture.Height / Main.npcFrameCount[NPC.type]);
                DrawData oldGlow = new(bodytexture, value4 + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(oldRectangle), NPC.GetAlpha(drawColor) * (0.5f / i), oldrot, new Vector2(bodytexture.Width / 2, bodytexture.Height / 2 / Main.npcFrameCount[NPC.type]), NPC.scale, flip, 0);
                GameShaders.Misc["LCWingShader"].UseColor(Color.Blue).UseSecondaryColor(Color.Black);
                GameShaders.Misc["LCWingShader"].Apply(oldGlow);
                oldGlow.Draw(spriteBatch);
            }*/

            Vector2 EnginePos = bodyPos - (new Vector2(29, 0) * NPC.direction) - new Vector2(0, 24);

            ThrustersFrame = new(0, 0, 78, 70);
            Vector2 ThrustersPos = EnginePos - (new Vector2(61, 0) * NPC.direction) + new Vector2(0, 31);

            //Thrusters
            spriteBatch.Draw(
                texture: BaronThrusters.Value,
                position: ThrustersPos,
                sourceRectangle: ThrustersFrame,
                color: NPC.GetAlpha(drawColor),
                rotation: rot,
                origin: ThrustersFrame.Size() * 0.5f,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            EngineFrame = new(0, 0, 128, 108);

            //Engine
            spriteBatch.Draw(
                texture: BaronEngine.Value,
                position: EnginePos,
                sourceRectangle: EngineFrame,
                color: NPC.GetAlpha(drawColor),
                rotation: rot,
                origin: EngineFrame.Size() * 0.5f,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            //Body
            spriteBatch.Draw(          
                texture: bodytexture,
                position: bodyPos,
                sourceRectangle: NPC.frame,
                color: NPC.GetAlpha(drawColor),
                rotation: rot,
                origin: NPC.frame.Size() * 0.5f,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            WillburFrame = new(0, 0, 36, 32);
            Vector2 WillburPos = bodyPos - (new Vector2(7,0) * NPC.direction) - new Vector2(0, 49);

            //Willbur
            spriteBatch.Draw(
                texture: Willbur.Value,
                position: WillburPos,
                sourceRectangle: WillburFrame,
                color: NPC.GetAlpha(drawColor),
                rotation: rot,
                origin: WillburFrame.Size() * 0.5f,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            WingFrame = new(0, 0, 82, 64);
            Vector2 WingPos = bodyPos - (new Vector2(60, 0) * NPC.direction) + new Vector2(0, 21);

            //Wings
            spriteBatch.Draw(
                texture: BaronWings.Value,
                position: WingPos,
                sourceRectangle: WingFrame,
                color: NPC.GetAlpha(drawColor),
                rotation: rot,
                origin: WingFrame.Size() * 0.5f,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);
             
            HeadFrame = new(0, 0, 68, 112);
            Vector2 HeadPos = bodyPos + (new Vector2(26, 0) * NPC.direction) - new Vector2(0, -7);

            //Head
            spriteBatch.Draw(
                texture: BaronHead.Value,
                position: HeadPos,
                sourceRectangle: HeadFrame,
                color: NPC.GetAlpha(drawColor),
                rotation: rot,
                origin: HeadFrame.Size() * 0.5f,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);
            return false;
        }

        float AnimationSpeed = 1f;
        public override void FindFrame(int frameHeight)
        {
            //FRAMES OF ANIMATIONS:
            //P1 Normal fly loop: 0-5 (Anim 0)
            //P1 Open mouth: 6-7 (Anim 1)
            //Unused: 8-10
            //P2 Normal fly loop: 11-16 (Anim 0)
            //P2 Open mouth: 17-18 (Anim 1)

            double fpf = 60 / (10 * AnimationSpeed); //  60/fps
            int StartFrame = 0;
            int EndFrame = 5;
            switch (Phase)
            {
                case 1:
                    switch (Anim)
                    {
                        case 0:
                            //no change required, default values
                            break;
                        case 1:
                            StartFrame = 6;
                            EndFrame = 7;
                            break;
                    }
                    break;
                case 2:
                    switch (Anim)
                    {
                        case 0:
                            StartFrame = 11;
                            EndFrame = 16;
                            break;
                        case 1:
                            StartFrame = 17;
                            EndFrame = 18;
                            break;
                    }
                    break;
            }
            NPC.spriteDirection = NPC.direction;
            if (++NPC.frameCounter >= fpf)
            {
                if (++Frame > EndFrame || Frame < StartFrame)
                {
                    Frame = StartFrame;
                }
                NPC.frameCounter = 0;
            }
            NPC.frame.Y = frameHeight * 0;

            if (Anim == 3) //phase transition
            {
                NPC.frame.Y = frameHeight * 9;
            }
        }
    }
}
