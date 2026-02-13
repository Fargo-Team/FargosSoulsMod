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
        private static Asset<Texture2D> BaronHead;
        private static Asset<Texture2D> BaronEngine;
        private static Asset<Texture2D> Willbur;
        private static Asset<Texture2D> BaronThruster;
        private static Asset<Texture2D> BaronWings;
        private static Asset<Texture2D> BaronWingsBack;

        // Tuples are used to store Max Frames for parts of Baron's body.
        // Frame X uses Item 1 and Frame Y uses Item 2 here.

        #region Head Variables
        private Rectangle HeadFrame;
        private int HeadFrameX;
        private int HeadFrameY;
        private int HeadFrameType;
        private int HeadFrameCounter;
        private Tuple<int, int> HeadFrameMax = new(8, 10);
        #endregion

        #region Engine Variables
        private Rectangle EngineFrame;
        private int EngineFrameType;
        private int EngineFrameCounter;
        private Tuple<int, int> EngineFrameMax = new(0, 7);
        #endregion

        #region Thruster Variables
        private Rectangle ThrusterFrame;
        private int ThrusterFrameX;
        private int ThrusterFrameY;
        private int ThrusterFrameType;
        private int ThrusterFrameCounter;
        private Tuple<int, int> ThrustersFrameMax = new(7, 5);

        public class ThrusterAnimationID
        {
            public const int Still = 0;
            public const int Spinning = 1;
            public const int FastSpinning = 2;
        }
        #endregion

        #region Wing Variables
        private Rectangle WingFrame;
        private int WingFrameX;
        private int WingFrameY;
        private int WingFrameType;
        private int WingFrameCounter;
        private Tuple<int, int> WingFrameMax = new(9, 14);

        public class WingAnimationID
        {
            public const int Still = 0;
            public const int Spinning = 1;
            public const int FastSpinning = 2;

            public const int StillUp = 3;
            public const int SpinningUp = 4;
            public const int FastSpinningUp = 5;

            public const int StillDown = 6;
            public const int SpinningDown = 7;
            public const int FastSpinningDown = 8;

            public const int PhaseTransition = 9;
            public const int Thruster = 10;
        }
        #endregion

        #region Wing (Backside) Variables
        private Rectangle BackWingFrame;
        private int BackWingFrameX;
        private int BackWingFrameY;
        private int BackWingFrameType;
        private int BackWingFrameCounter;
        private Tuple<int, int> BackWingFrameMax = new(9, 7);
        #endregion

        #region Willbur Variables
        private Rectangle WillburFrame;
        private int WillburFrameX;
        private int WillburFrameY;
        private int WillburFrameType;
        private int WillburFrameCounter;
        private Tuple<int, int> WillburFrameMax = new(8, 9);

        public class WillburAnimationID
        {
            public const int Fin = 0;
            public const int PhaseTransition = 1;
            public const int Idle = 2;
            public const int Angry = 3;
            public const int Worried = 4;
            public const int Happy = 5;
            public const int LookBackAndForth = 6;
            public const int Stare = 7;
        }
        #endregion

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {   

            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 bodyPos = NPC.Center - screenPos;
            float rot = NPC.rotation; //+ (NPC.direction == 1 ? 0 : MathHelper.Pi);
            Color color = NPC.GetAlpha(drawColor);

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

            Vector2 engineOffset = -(new Vector2(29, 0) * NPC.direction) - new Vector2(0, 23);

            ThrusterFrame = new(78 * ThrusterFrameX, 70 * ThrusterFrameY, 78, 70);
            Vector2 thrusterOffset = engineOffset - (new Vector2(61, 0) * NPC.direction) + new Vector2(0, 31);

            //Thrusters
            spriteBatch.Draw(
                texture: BaronThruster.Value,
                position: bodyPos + thrusterOffset.RotatedBy(rot),
                sourceRectangle: ThrusterFrame,
                color: color,
                rotation: rot,
                origin: ThrusterFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            EngineFrame = new(0, 0, 128, 108);

            //Engine
            spriteBatch.Draw(
                texture: BaronEngine.Value,
                position: bodyPos + engineOffset.RotatedBy(rot),
                sourceRectangle: EngineFrame,
                color: color,
                rotation: rot,
                origin: EngineFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            //Body
            spriteBatch.Draw(          
                texture: bodytexture,
                position: bodyPos,
                sourceRectangle: NPC.frame,
                color: color,
                rotation: rot,
                origin: NPC.frame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            BackWingFrame = new(36 * BackWingFrameX, 64 * BackWingFrameY, 36, 64);
            Vector2 backWingOffset = -(new Vector2(-63, 0) * NPC.direction) - new Vector2(0, -9);

            //Back Wings
            spriteBatch.Draw(
                texture: BaronWingsBack.Value,
                position: bodyPos + backWingOffset.RotatedBy(rot),
                sourceRectangle: BackWingFrame,
                color: color,
                rotation: rot,
                origin: BackWingFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            WillburFrame = new(36 * WillburFrameX, 32 * WillburFrameY, 36, 32);
            Vector2 willburOffset = -(new Vector2(7,0) * NPC.direction) - new Vector2(0, 49);

            //Willbur
            spriteBatch.Draw(
                texture: Willbur.Value,
                position: bodyPos + willburOffset.RotatedBy(rot),
                sourceRectangle: WillburFrame,
                color: color,
                rotation: rot,
                origin: WillburFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            WingFrame = new(100 * WingFrameX, 68 * WingFrameY, 100, 68);
            Vector2 wingOffset = -(new Vector2(69, 0) * NPC.direction) + new Vector2(0, 25);

            //Wings
            spriteBatch.Draw(
                texture: BaronWings.Value,
                position: bodyPos + wingOffset.RotatedBy(rot),
                sourceRectangle: WingFrame,
                color: color,
                rotation: rot,
                origin: WingFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);
             
            HeadFrame = new(0, 0, 68, 112);
            Vector2 headOffset = (new Vector2(27, 0) * NPC.direction) - new Vector2(0, -7);

            //Head
            spriteBatch.Draw(
                texture: BaronHead.Value,
                position: bodyPos + headOffset.RotatedBy(rot),
                sourceRectangle: HeadFrame,
                color: color,
                rotation: rot,
                origin: HeadFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);
            return false;
        }

        public override void FindFrame(int frameHeight)
        {
            #region Thruster Animation
            switch (ThrusterFrameType)
            {
                case ThrusterAnimationID.Still:
                    {
                        ThrusterFrameX = ThrusterFrameY = 0;
                        ThrusterFrameCounter = 0;
                    }
                    break;
                case ThrusterAnimationID.Spinning:
                    {
                        ThrusterFrameX = 0;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameY <= 1)
                            ThrusterFrameY = 1;
                        if (ThrusterFrameCounter >= 7)
                        {
                            ThrusterFrameCounter = 0;
                            if (++ThrusterFrameY >= ThrustersFrameMax.Item2 - 1)
                                ThrusterFrameY = 1;
                        }
                    }
                    break;
                case ThrusterAnimationID.FastSpinning:
                    {
                        ThrusterFrameX = 1;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 7)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax.Item2 - 3)
                            ThrusterFrameY = 0;

                    }
                    break;

            }
            #endregion

            #region Front Wing Animation
            switch (WingFrameType)
            {
                case WingAnimationID.Still:
                    {
                        WingFrameX = WingFrameY = 0;
                        WingFrameCounter = 0;
                    }
                    break;
                case WingAnimationID.Spinning:
                    {
                        WingFrameX = 0;
                        ++WingFrameCounter;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            if (++WingFrameY >= WingFrameMax.Item2 - 10)
                                WingFrameY = 2;
                        }

                    }
                    break;
                case WingAnimationID.FastSpinning:
                    {
                        WingFrameX = 1;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax.Item2 - 12)
                            WingFrameY = 0;
                    }
                    break;

                case WingAnimationID.StillUp:
                    {

                        WingFrameX = 2;
                        WingFrameY = 0;
                        WingFrameCounter = 0;

                    }
                    break;

                case WingAnimationID.SpinningUp:
                    {
                        WingFrameX = 2;
                        ++WingFrameCounter;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            if (++WingFrameY >= WingFrameMax.Item2 - 10)
                                WingFrameY = 2;
                        }
                        //Main.NewText(WingFrameY);

                    }
                    break;
                case WingAnimationID.FastSpinningUp:
                    {
                        WingFrameX = 3;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax.Item2 - 12)
                            WingFrameY = 0;
                    }
                    break;

                case WingAnimationID.StillDown:
                    {

                        WingFrameX = 4;
                        WingFrameY = 0;
                        WingFrameCounter = 0;

                    }
                    break;

                case WingAnimationID.SpinningDown:
                    {
                        WingFrameX = 4;
                        ++WingFrameCounter;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            if (++WingFrameY >= WingFrameMax.Item2 - 10)
                                WingFrameY = 2;
                        }
                        //Main.NewText(WingFrameY);

                    }
                    break;
                case WingAnimationID.FastSpinningDown:
                    {
                        WingFrameX = 5;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax.Item2 - 12)
                            WingFrameY = 0;
                    }
                    break;
            }
            #endregion

            #region Back Wing Animation
            switch (BackWingFrameType)
            {
                case WingAnimationID.Still:
                    {
                        BackWingFrameX = BackWingFrameY = 0;
                        BackWingFrameCounter = 0;
                    }
                    break;
                case WingAnimationID.Spinning:
                    {
                        BackWingFrameX = 0;
                        ++BackWingFrameCounter;
                        if (BackWingFrameY <= 1)
                            BackWingFrameY = 1;
                        if (BackWingFrameCounter >= 7)
                        {
                            BackWingFrameCounter = 0;
                            if (++BackWingFrameY >= BackWingFrameMax.Item2 - 3)
                                BackWingFrameY = 1;
                        }
                    }
                    break;
                case WingAnimationID.FastSpinning:
                    {
                        BackWingFrameX = 1;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 7)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax.Item2 - 5)
                        {
                            BackWingFrameY = 0;
                        }
                    }
                    break;

                case WingAnimationID.StillUp:
                    {
                        BackWingFrameX = 2;
                        BackWingFrameY = 0;
                        BackWingFrameCounter = 0;
                    }
                    break;
                case WingAnimationID.SpinningUp:
                    {
                        BackWingFrameX = 2;
                        ++BackWingFrameCounter;
                        if (BackWingFrameY <= 1)
                            BackWingFrameY = 1;
                        if (BackWingFrameCounter >= 7)
                        {
                            BackWingFrameCounter = 0;
                            if (++BackWingFrameY >= BackWingFrameMax.Item2 - 3)
                                BackWingFrameY = 1;
                        }
                    }
                    break;
                case WingAnimationID.FastSpinningUp:
                    {
                        BackWingFrameX = 3;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 7)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax.Item2 - 5)
                        {
                            BackWingFrameY = 0;
                        }
                    }
                    break;

                case WingAnimationID.StillDown:
                    {
                        BackWingFrameX = 4;
                        BackWingFrameY = 0;
                        BackWingFrameCounter = 0;
                    }
                    break;
                case WingAnimationID.SpinningDown:
                    {
                        BackWingFrameX = 4;
                        ++BackWingFrameCounter;
                        if (BackWingFrameY <= 1)
                            BackWingFrameY = 1;
                        if (BackWingFrameCounter >= 7)
                        {
                            BackWingFrameCounter = 0;
                            if (++BackWingFrameY >= BackWingFrameMax.Item2 - 3)
                                BackWingFrameY = 1;
                        }
                    }
                    break;
                case WingAnimationID.FastSpinningDown:
                    {
                        BackWingFrameX = 5;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 7)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax.Item2 - 5)
                        {
                            BackWingFrameY = 0;
                        }
                    }
                    break;
            }
            #endregion

            #region Willbur Animation
            switch (WillburFrameType)
            {
                case WillburAnimationID.Fin:
                    {
                        WillburFrameX = WillburFrameY = 0;
                        WillburFrameCounter = 0;
                    }
                    break;
                case WillburAnimationID.PhaseTransition:
                    {
                        WillburFrameX = 1;
                        ++WillburFrameCounter;
                        Main.NewText(WillburFrameY);
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            if (++WillburFrameY >= WillburFrameMax.Item2 - 4)
                                WillburFrameY = WillburFrameMax.Item2 - 4;
                        }
                    }
                    break;
                case WillburAnimationID.Idle:
                    {
                        WillburFrameX = 2;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax.Item2 - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case WillburAnimationID.Angry:
                    {
                        WillburFrameX = 3;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax.Item2 - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case WillburAnimationID.Worried:
                    {
                        WillburFrameX = 4;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax.Item2 - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case WillburAnimationID.Happy:
                    {
                        WillburFrameX = 5;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax.Item2 - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case WillburAnimationID.LookBackAndForth:
                    {
                        WillburFrameX = 6;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax.Item2 - 3)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case WillburAnimationID.Stare:
                    {
                        WillburFrameX = 7;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax.Item2)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 12)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
            }
            #endregion
        }
        /*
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
        }*/
    }
}
