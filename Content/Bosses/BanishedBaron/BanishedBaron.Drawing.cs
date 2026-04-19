using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public partial class BanishedBaron : ModNPC
    {
        private static Asset<Texture2D> BaronHead;
        private static Asset<Texture2D> BaronHead_Glow;
        private static Asset<Texture2D> BaronHead_Glow2;
        private static Asset<Texture2D> BaronEngine;
        private static Asset<Texture2D> BaronEngine_Glow;
        private static Asset<Texture2D> Willbur;
        private static Asset<Texture2D> BaronThruster;
        private static Asset<Texture2D> BaronThruster_Glow;
        private static Asset<Texture2D> BaronWings;
        private static Asset<Texture2D> BaronWings_Glow;
        private static Asset<Texture2D> BaronWingsBack;
        private static Asset<Texture2D> BaronWingsBack_Glow;

        #region Head Variables
        private Rectangle HeadFrame;
        private int HeadFrameX;
        private int HeadFrameY;
        private int HeadFrameType;
        private int HeadFrameCounter;
        private const int HeadFrameMax = 10;

        public enum HeadAnimationID
        {
            Still = 0,
            LaserPrep = 1,
            LaserLoop = 2,

            Nuke = 3,
            Mines = 4,
            ClosingMouth = 5,
            Roar = 6,
            Inactive = 7,
            OpeningMouth = 8
        }
        #endregion

        #region Engine Variables
        private Rectangle EngineFrame;
        private int EngineFrameX;
        private int EngineFrameY;
        private int EngineFrameType;
        private int EngineFrameCounter;
        private const int EngineFrameMax = 7;
        private float EngineInterpolant;

        public enum EngineAnimationID
        {
            Still = 0,
            MissingPlate = 1,
            PhaseTransition = 2,
            ThrusterLoop = 3,
            FastThrusterLoop = 4,
            InactiveThrusters = 5,
            DownThrusters = 6,
            UpThrusters = 7
        }
        #endregion

        #region Thruster Variables
        private Rectangle ThrusterFrame;
        private int ThrusterFrameX;
        private int ThrusterFrameY;
        private int ThrusterFrameType;
        private int ThrusterFrameCounter;
        private const int ThrustersFrameMax = 5;

        public enum ThrusterAnimationID
        {
            Still = 0,
            Spinning = 1,
            FastSpinning = 2,

            PhaseTransition = 3,
            InactiveThruster = 4,
            ThrusterLoop = 5,
            FastThrusterLoop = 6,

            DownThrusterTransition = 7,
            DownThrusterLoop = 8,
        }
        #endregion

        #region Wing Variables
        private Rectangle WingFrame;
        private int WingFrameX;
        private int WingFrameY;
        private int WingFrameType;
        private int WingFrameCounter;
        private const int WingFrameMax = 14;

        public enum WingAnimationID
        {
            Still = 0,
            Spinning = 1,
            FastSpinning = 2,

            StillUp = 3,
            SpinningUp = 4,
            FastSpinningUp = 5,

            StillDown = 6,
            SpinningDown = 7,
            FastSpinningDown = 8,

            PhaseTransition = 9,
            InactiveThruster = 10,
            ThrusterLoop = 11,
            FastThrusterLoop = 12
        }
        #endregion

        #region Wing (Backside) Variables
        private Rectangle BackWingFrame;
        private int BackWingFrameX;
        private int BackWingFrameY;
        private int BackWingFrameCounter;
        private const int BackWingFrameMax = 7;
        #endregion

        #region Willbur Variables
        private Rectangle WillburFrame;
        private int WillburFrameX;
        private int WillburFrameY;
        private int WillburFrameType;
        private int WillburFrameCounter;
        private const int WillburFrameMax = 9;

        public enum WillburAnimationID
        {
            Fin = 0,
            PhaseTransition = 1,
            Idle = 2,
            Angry = 3,
            Worried = 4,
            Happy = 5,
            LookBackAndForth = 6,
            Stare = 7,
            Shock = 8
        }
        #endregion

        public float shakeStrength = 0;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {   

            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 bodyPos = NPC.Center - screenPos;
            bool hitByLightning = State == (int)StateEnum.DeathAnimation && Timer >= 120;
            if (ShakeDuration > 0)
            {
                shakeStrength += 0.15f;
                if (shakeStrength > (hitByLightning? 3 : 1))
                    shakeStrength = hitByLightning ? 3 : 1;
            }
            else
            {
                shakeStrength -= 0.2f;
                if (shakeStrength < 0)
                    shakeStrength = 0;
            }
            if (shakeStrength > 0)
                bodyPos += Main.rand.NextVector2Circular(5, 5) * shakeStrength;

            float rot = NPC.rotation; //+ (NPC.direction == 1 ? 0 : MathHelper.Pi);
            if (NPC.direction == -1)
                rot += MathHelper.Pi;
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

            Vector2 EnginePosP1 = -(new Vector2(29, 0) * NPC.direction) - new Vector2(0, 23);
            Vector2 EnginePosP2 = -(new Vector2(71, 0) * NPC.direction) - new Vector2(0, 27);
            Vector2 engineOffset = Vector2.Lerp(EnginePosP1, EnginePosP2, EngineInterpolant);

            ThrusterFrame = new(78 * ThrusterFrameX, 70 * ThrusterFrameY, 78, 70);
            Vector2 thrusterOffset = engineOffset - (new Vector2(61, 0) * NPC.direction) + new Vector2(0, 31);

            if (hitByLightning)
                color = new Color(15, 15, 15);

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

            
            spriteBatch.Draw(
                texture: BaronThruster_Glow.Value,
                position: bodyPos + thrusterOffset.RotatedBy(rot),
                sourceRectangle: ThrusterFrame,
                color: ThrusterFrameType == (int)ThrusterAnimationID.Spinning? Color.White * 0.5f : Color.White,
                rotation: rot,
                origin: ThrusterFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            EngineFrame = new(128 * EngineFrameX, 108 * EngineFrameY, 128, 108);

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

            spriteBatch.Draw(
                texture: BaronEngine_Glow.Value,
                position: bodyPos + engineOffset.RotatedBy(rot),
                sourceRectangle: EngineFrame,
                color: Color.White,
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

            float WingGlowMaskOpacity = 1;
            if (WingFrameType is (int)WingAnimationID.Spinning or (int)WingAnimationID.SpinningDown or (int)WingAnimationID.SpinningUp)
                WingGlowMaskOpacity = 0.5f;

            if (hitByLightning)
                WingGlowMaskOpacity = 0;

            spriteBatch.Draw(
                texture: BaronWingsBack_Glow.Value,
                position: bodyPos + backWingOffset.RotatedBy(rot),
                sourceRectangle: BackWingFrame,
                color: Color.White * WingGlowMaskOpacity,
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
                color: hitByLightning? Color.White : color,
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

            spriteBatch.Draw(
                texture: BaronWings_Glow.Value,
                position: bodyPos + wingOffset.RotatedBy(rot),
                sourceRectangle: WingFrame,
                color: Color.White * WingGlowMaskOpacity,
                rotation: rot,
                origin: WingFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

            HeadFrame = new(92 * HeadFrameX, 112 * HeadFrameY, 92, 112);
            Vector2 headOffset = (new Vector2(15, 0) * NPC.direction) - new Vector2(0, -7);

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

            if (!hitByLightning)
            {
                spriteBatch.Draw(
                texture: BaronHead_Glow.Value,
                position: bodyPos + headOffset.RotatedBy(rot),
                sourceRectangle: HeadFrame,
                color: Color.White,
                rotation: rot,
                origin: HeadFrame.Size() / 2,
                scale: NPC.scale,
                effects: flip,
                layerDepth: 0f);

                spriteBatch.Draw(
                    texture: BaronHead_Glow2.Value,
                    position: bodyPos + headOffset.RotatedBy(rot),
                    sourceRectangle: HeadFrame,
                    color: Color.White * 0.3f,
                    rotation: rot,
                    origin: HeadFrame.Size() / 2,
                    scale: NPC.scale,
                    effects: flip,
                    layerDepth: 0f);
            }

            if (State == (int)StateEnum.P2LaserSweep && AI3 > 0) // laser telegraph
            {
                float opacity = AI3;
                float dir = NPC.rotation;
                Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                Main.EntitySpriteDraw(line.Value, bodyPos + NPC.rotation.ToRotationVector2() * NPC.width * 0.45f, null, Color.Pink * opacity, dir, new Vector2(0, line.Height() * 0.5f), new Vector2(0.08f, NPC.scale * 6), SpriteEffects.None);
            }
            return false;
        }

        int blinkAmount;
        public override void FindFrame(int frameHeight)
        {   
            // Body Animation.
            if (Phase == 2)
            {
                NPC.frameCounter++;
                if (NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y >= frameHeight * Main.npcFrameCount[Type])
                        NPC.frame.Y = frameHeight * (Main.npcFrameCount[Type] - 1);
                }
            }

            #region Thruster Animation
            switch (ThrusterFrameType)
            {
                case (int)ThrusterAnimationID.Still:
                    {
                        ThrusterFrameX = ThrusterFrameY = 0;
                        ThrusterFrameCounter = 0;
                    }
                    break;
                case (int)ThrusterAnimationID.Spinning:
                    {
                        ThrusterFrameX = 0;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameY <= 1)
                            ThrusterFrameY = 1;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax - 1)
                            ThrusterFrameY = 1;
                    }
                    break;
                case (int)ThrusterAnimationID.FastSpinning:
                    {
                        ThrusterFrameX = 1;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax - 3)
                            ThrusterFrameY = 0;

                    }
                    break;

                case (int)ThrusterAnimationID.PhaseTransition:
                    {
                        ThrusterFrameX = 2;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax)
                            ThrusterFrameY = ThrustersFrameMax - 1;
                    }
                    break;

                case (int)ThrusterAnimationID.InactiveThruster:
                    {
                        ThrusterFrameX = 3;
                        ThrusterFrameY = 0;
                        ThrusterFrameCounter = 0;
                    }
                    break;

                case (int)ThrusterAnimationID.ThrusterLoop:
                    {
                        ThrusterFrameX = 3;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax - 1)
                            ThrusterFrameY = 1;
                    }
                    break;

                case (int)ThrusterAnimationID.FastThrusterLoop:
                    {
                        ThrusterFrameX = 4;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax - 3)
                            ThrusterFrameY = 0;
                    }
                    break;

                case (int)ThrusterAnimationID.DownThrusterTransition:
                    {
                       
                        if (ThrusterFrameX != 5)
                        {
                            ThrusterFrameX = 5;
                            ThrusterFrameY = 0;
                        }
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax - 3)
                            ThrusterFrameY = ThrustersFrameMax - 4;
                    }
                    break;

                case (int)ThrusterAnimationID.DownThrusterLoop:
                    {
                        ThrusterFrameX = 6;
                        ++ThrusterFrameCounter;
                        if (ThrusterFrameCounter >= 5)
                        {
                            ThrusterFrameCounter = 0;
                            ThrusterFrameY++;
                        }
                        if (ThrusterFrameY >= ThrustersFrameMax - 3)
                            ThrusterFrameY = 0;
                    }
                    break;


            }
            #endregion

            #region Front Wing Animation
            switch (WingFrameType)
            {
                case (int)WingAnimationID.Still:
                    {
                        WingFrameX = WingFrameY = 0;
                        WingFrameCounter = 0;
                    }
                    break;
                case (int)WingAnimationID.Spinning:
                    {
                        WingFrameX = 0;
                        ++WingFrameCounter;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 10)
                            WingFrameY = 1;

                    }
                    break;
                case (int)WingAnimationID.FastSpinning:
                    {
                        WingFrameX = 1;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 12)
                            WingFrameY = 0;
                    }
                    break;

                case (int)WingAnimationID.StillUp:
                    {

                        WingFrameX = 2;
                        WingFrameY = 0;
                        WingFrameCounter = 0;

                    }
                    break;

                case (int)WingAnimationID.SpinningUp:
                    {
                        WingFrameX = 2;
                        ++WingFrameCounter;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 10)
                            WingFrameY = 1;

                    }
                    break;
                case (int)WingAnimationID.FastSpinningUp:
                    {
                        WingFrameX = 3;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 12)
                            WingFrameY = 0;
                    }
                    break;

                case (int)WingAnimationID.StillDown:
                    {

                        WingFrameX = 4;
                        WingFrameY = 0;
                        WingFrameCounter = 0;

                    }
                    break;

                case (int)WingAnimationID.SpinningDown:
                    {
                        WingFrameX = 4;
                        ++WingFrameCounter;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 10)
                            WingFrameY = 1;

                    }
                    break;
                case (int)WingAnimationID.FastSpinningDown:
                    {
                        WingFrameX = 5;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 12)
                            WingFrameY = 0;
                    }
                    break;

                case (int)WingAnimationID.PhaseTransition:
                    {                           
                        if (WingFrameX != 6 && WingFrameX != 7)
                        {
                            WingFrameX = 6;
                            WingFrameY = 0;
                        }

                        ++WingFrameCounter;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            ++WingFrameY;
                            if (WingFrameY >= WingFrameMax && WingFrameX == 6)
                            {
                                WingFrameY = 0;
                                WingFrameX = 7;
                            }
                            if (WingFrameY >= WingFrameMax - 12 && WingFrameX == 7)
                                WingFrameY = WingFrameMax - 13;
                        }
                    }
                    break;

                case (int)WingAnimationID.InactiveThruster:
                    {
                        WingFrameX = 7;
                        WingFrameY = 1;
                        WingFrameCounter = 0;
                    }
                    break;

                case (int)WingAnimationID.ThrusterLoop:
                    {
                        WingFrameX = 7;
                        if (WingFrameY <= 1)
                            WingFrameY = 2;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 7)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 9)
                            WingFrameY = 2;
                    }
                    break;
                case (int)WingAnimationID.FastThrusterLoop:
                    {
                        WingFrameX = 8;
                        ++WingFrameCounter;
                        if (WingFrameCounter >= 5)
                        {
                            WingFrameCounter = 0;
                            WingFrameY++;
                        }
                        if (WingFrameY >= WingFrameMax - 12) 
                            WingFrameY = 0;
                    }
                    break;
            }
            #endregion

            #region Back Wing Animation
            switch (WingFrameType)
            {
                case (int)WingAnimationID.Still:
                    {
                        BackWingFrameX = BackWingFrameY = 0;
                        BackWingFrameCounter = 0;
                    }
                    break;
                case (int)WingAnimationID.Spinning:
                    {
                        BackWingFrameX = 0;
                        ++BackWingFrameCounter;
                        if (BackWingFrameY <= 1)
                            BackWingFrameY = 1;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;

                        }
                        if (BackWingFrameY >= BackWingFrameMax - 3)
                            BackWingFrameY = 1;
                    }
                    break;
                case (int)WingAnimationID.FastSpinning:
                    {
                        BackWingFrameX = 1;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 5)
                            BackWingFrameY = 0;
                        
                    }
                    break;

                case (int)WingAnimationID.StillUp:
                    {
                        BackWingFrameX = 2;
                        BackWingFrameY = 0;
                        BackWingFrameCounter = 0;
                    }
                    break;
                case (int)WingAnimationID.SpinningUp:
                    {
                        BackWingFrameX = 2;
                        ++BackWingFrameCounter;
                        if (BackWingFrameY <= 1)
                            BackWingFrameY = 1;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 3)
                            BackWingFrameY = 1;
                    }
                    break;
                case (int)WingAnimationID.FastSpinningUp:
                    {
                        BackWingFrameX = 3;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 5)
                            BackWingFrameY = 0;
                        
                    }
                    break;

                case (int)WingAnimationID.StillDown:
                    {
                        BackWingFrameX = 4;
                        BackWingFrameY = 0;
                        BackWingFrameCounter = 0;
                    }
                    break;
                case (int)WingAnimationID.SpinningDown:
                    {
                        BackWingFrameX = 4;
                        ++BackWingFrameCounter;
                        if (BackWingFrameY <= 1)
                            BackWingFrameY = 1;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 3)
                            BackWingFrameY = 1;
                    }
                    break;
                case (int)WingAnimationID.FastSpinningDown:
                    {
                        BackWingFrameX = 5;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 5)
                            BackWingFrameY = 0;
                        
                    }
                    break;

                case (int)WingAnimationID.PhaseTransition:
                    {
                        if (BackWingFrameX != 6 && BackWingFrameX != 7)
                        {
                            BackWingFrameX = 6;
                            BackWingFrameY = 0;
                        }
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                            if (BackWingFrameY >= BackWingFrameMax && BackWingFrameX == 6)
                            {
                                BackWingFrameX = 7;
                                BackWingFrameY = 0;                            
                            }

                            if (BackWingFrameY >= BackWingFrameMax - 5 && BackWingFrameX == 7)
                                BackWingFrameY = BackWingFrameMax - 6;

                        }
                    }
                    break;

                case (int)WingAnimationID.InactiveThruster:
                    {
                        BackWingFrameX = 7;
                        BackWingFrameY = 1;
                        BackWingFrameCounter = 0;
                    }
                    break;

                case (int)WingAnimationID.ThrusterLoop:
                    {
                        if (BackWingFrameX != 7)
                        {
                            BackWingFrameX = 7;
                            BackWingFrameY = 2;
                        }
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 2)
                            BackWingFrameY = BackWingFrameMax - 5;
                    }
                    break;

                case (int)WingAnimationID.FastThrusterLoop:
                    {
                        BackWingFrameX = 8;
                        ++BackWingFrameCounter;
                        if (BackWingFrameCounter >= 5)
                        {
                            BackWingFrameCounter = 0;
                            BackWingFrameY++;   
                        }
                        if (BackWingFrameY >= BackWingFrameMax - 5)
                            BackWingFrameY = 0;
                    }
                    break;
            }
            #endregion

            #region Willbur Animation
            switch (WillburFrameType)
            {
                case (int)WillburAnimationID.Fin:
                    {
                        WillburFrameX = WillburFrameY = 0;
                        WillburFrameCounter = 0;
                    }
                    break;
                case (int)WillburAnimationID.PhaseTransition:
                    {
                        WillburFrameX = 1;
                        ++WillburFrameCounter;
                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                        if (WillburFrameY >= WillburFrameMax - 4)
                            WillburFrameY = WillburFrameMax - 4;
                    }
                    break;
                case (int)WillburAnimationID.Idle:
                    {
                        WillburFrameX = 2;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case (int)WillburAnimationID.Angry:
                    {
                        WillburFrameX = 3;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case (int)WillburAnimationID.Worried:
                    {
                        WillburFrameX = 4;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case (int)WillburAnimationID.Happy:
                    {
                        WillburFrameX = 5;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax - 6)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case (int)WillburAnimationID.LookBackAndForth:
                    {
                        WillburFrameX = 6;
                        ++WillburFrameCounter;
                        if (WillburFrameY >= WillburFrameMax - 3)
                            WillburFrameY = 0;
                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case (int)WillburAnimationID.Stare:
                    {
                        WillburFrameX = 7;
                        if (WillburFrameY == 5 && WillburFrameCounter <= 0 && FargoSoulsUtil.HostCheck)
                            SoundEngine.PlaySound(FargosSoundRegistry.plink with { Volume = 0.3f}, NPC.Center);
                        ++WillburFrameCounter;
                        if (WillburFrameY >= 7 && blinkAmount == 1)
                            WillburFrameY = 6;
                        if (WillburFrameY >= 7 && blinkAmount != 1)
                        {
                            blinkAmount++;
                            WillburFrameY = 3;
                        }

                        if (WillburFrameCounter >= 10)
                        {
                            WillburFrameCounter = 0;
                            WillburFrameY++;
                        }
                    }
                    break;
                case (int)WillburAnimationID.Shock:
                    {
                        WillburFrameX = 0;
                        WillburFrameY = 1;
                        WillburFrameCounter = 0;
                    }
                    break;
            }
            #endregion

            #region Engine Animation
            switch (EngineFrameType)
            {
                case (int)EngineAnimationID.Still:
                    {
                        EngineFrameX = EngineFrameY = 0;
                        EngineFrameCounter = 0;
                    }
                    break;

                case (int)EngineAnimationID.MissingPlate:
                    {
                        EngineFrameX = 0;
                        EngineFrameY = 1;
                        EngineFrameCounter = 0;
                    }
                    break;

                case (int)EngineAnimationID.PhaseTransition:
                    {
                        if (EngineFrameX == 0)
                            EngineFrameX = 1;
                        ++EngineFrameCounter;
                        if (EngineFrameCounter >= 5)
                        {
                            EngineFrameCounter = 0;
                            ++EngineFrameY;

                            if (EngineFrameY >= EngineFrameMax - 2  && EngineFrameX == 1)
                            {
                                EngineFrameY = 0;
                                EngineFrameX = 2;
                            }

                            if (EngineFrameY >= EngineFrameMax && EngineFrameX == 2)
                                EngineFrameY = EngineFrameMax - 1;
                                
                        }
                    }
                    break;

                case (int)EngineAnimationID.ThrusterLoop:
                    {
                        EngineFrameX = 3;

                        ++EngineFrameCounter;
                        if (EngineFrameCounter >= 5)
                        {
                            EngineFrameCounter = 0;
                            ++EngineFrameY;
                        }
                        if (EngineFrameY >= EngineFrameMax - 4)
                            EngineFrameY = 0;
                    }
                    break;

                case (int)EngineAnimationID.FastThrusterLoop:
                    {
                        EngineFrameX = 4;
                        ++EngineFrameCounter;
                        if (EngineFrameCounter >= 5)
                        {
                            EngineFrameCounter = 0;
                            ++EngineFrameY;
                        }
                        if (EngineFrameY >= EngineFrameMax - 5)
                            EngineFrameY = 0;
                    }
                    break;

                case (int)EngineAnimationID.InactiveThrusters:
                    {
                        EngineFrameX = 5;
                        EngineFrameY = 0;
                        EngineFrameCounter = 0;
                    }
                    break;

                case (int)EngineAnimationID.DownThrusters:
                    {
                        EngineFrameX = 6;
                        ++EngineFrameCounter;
                        if (EngineFrameCounter >= 5)
                        {
                            EngineFrameCounter = 0;
                            ++EngineFrameY;
                        }
                        if (EngineFrameY >= EngineFrameMax - 5)
                            EngineFrameY = 0;
                    }
                    break;
                case (int)EngineAnimationID.UpThrusters:
                    {
                        EngineFrameX = 7;
                        ++EngineFrameCounter;
                        if (EngineFrameCounter >= 5)
                        {
                            EngineFrameCounter = 0;
                            ++EngineFrameY;
                        }
                        if (EngineFrameY >= EngineFrameMax - 5)
                            EngineFrameY = 0;
                    }
                    break;
            }
            #endregion

            #region Head Animation
            switch (HeadFrameType)
            {
                
                case (int)HeadAnimationID.Still:
                    {
                        HeadFrameX = HeadFrameY = 0;
                        HeadFrameCounter = 0;
                    }
                    break;

                case (int)HeadAnimationID.LaserPrep:
                    {
                        if (HeadFrameX != 1)
                        {
                            HeadFrameX = 1;
                            HeadFrameY = 0;
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY++;
                        }
                        if (HeadFrameY >= HeadFrameMax - 3)
                        {
                            HeadFrameY = HeadFrameMax - 4;
                            HeadFrameType = (int)HeadAnimationID.LaserLoop;
                        }
                            
                    }
                    break;

                case (int)HeadAnimationID.LaserLoop:
                    {
                        if (HeadFrameX != 2)
                        {
                            HeadFrameX = 2;
                            HeadFrameY = 0;
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY++;
                        }
                        if (HeadFrameY >= HeadFrameMax - 8)
                            HeadFrameY = 0;
                    }
                    break;

                case (int)HeadAnimationID.Nuke:
                    {
                        if (HeadFrameX != 3)
                        {
                            HeadFrameX = 3;
                            HeadFrameY = 0;                      
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY++;
                        }
                        if (HeadFrameY >= HeadFrameMax - 3)
                            HeadFrameY = HeadFrameMax - 4;
                    }
                    break;

                case (int)HeadAnimationID.Mines:
                    {
                        if (HeadFrameX != 4)
                        {
                            HeadFrameX = 4;
                            HeadFrameY = 0;
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY++;
                        }
                        if (HeadFrameY >= HeadFrameMax - 7)
                            HeadFrameY = 0;
                    }
                    break;

                case (int)HeadAnimationID.ClosingMouth:
                    {
                        if (HeadFrameX != 5)
                        {
                            HeadFrameX = 5;
                            HeadFrameY = 0;
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY++;
                        }
                        if (HeadFrameY >= HeadFrameMax - 3)
                            HeadFrameY = HeadFrameMax - 4;
                    }
                    break;

                case (int)HeadAnimationID.Roar:
                    {
                        if (HeadFrameX != 6)
                        {
                            HeadFrameX = 6;
                            HeadFrameY = 0;
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY++;
                        }
                        if (HeadFrameY >= HeadFrameMax)
                            HeadFrameY = HeadFrameMax - 1;
                    }
                    break;

                case (int)HeadAnimationID.Inactive:
                    {
                        HeadFrameX = 7;
                        HeadFrameY = 0;
                        HeadFrameCounter = 0;
                    }
                    break;

                case (int)HeadAnimationID.OpeningMouth:
                    {
                        if (HeadFrameX != 5)
                        {
                            HeadFrameX = 5;
                            HeadFrameY = 6;
                        }
                        ++HeadFrameCounter;
                        if (HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            HeadFrameY--;
                        }
                        if (HeadFrameY <= 2)
                            HeadFrameY = 2;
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
