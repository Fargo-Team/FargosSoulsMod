using FargowiltasSouls.Content.Projectiles.Eternity.Enemies;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Globals
{
    public abstract class ArmedFighter : EModeNPCBehaviour
    {
        /// <summary>
        /// tweak to align to the shoulder of the enemy
        /// </summary>
        public Vector2 ShoulderOffset;
        /// <summary>
        /// the origin of the sword sprite
        /// should be where the npcs hand holds it from
        /// </summary>
        public Vector2 swordOrigin = new(0,0);
        public string armTexture = "";
        public Rectangle? armSource = null;
        public string swordTexture = "";
        public float armRotation = 0;
        /// <summary>
        /// relative to the arm
        /// </summary>
        public float swordRotation = 0;
        /// <summary>
        /// flip the sword texture horizontally (such as for backswings)
        /// </summary>
        public bool flipSword = false;
        /// <summary>
        /// The angle the sprite of the sword is at
        /// used to correcly align the sword for use with flipSword
        /// </summary>
        public float swordAngle;
        /// <summary>
        /// allows you to get the position of the sword if you need to in enemy ai.
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="upShoulder"></param>
        /// <returns></returns>
        public Vector2 swordPos(NPC npc, bool upShoulder = false)
        {
            //vanilla does frames by the actual y pos on the texture (this assumes vanilla frame finding)
            int frameNumber = (npc.frame.Y / npc.frame.Height);
            Asset<Texture2D> arm = ModContent.Request<Texture2D>(armTexture);
            Rectangle source = new Rectangle(0, 0, arm.Width(), arm.Height());

            //flip Y rotation if facing the other direction
            Vector2 armrotvec = armRotation.ToRotationVector2();
            armrotvec.Y *= npc.spriteDirection;
            float armrot = armrotvec.ToRotation();

            //getting positions
            Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upShoulder ? 2 : 0)).RotatedBy(npc.rotation);
            return armPos + (armrot +npc.rotation+ (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * source.Height * 0.8f * npc.scale;
        }
        /// <summary>
        /// aims the enemy's arm at the position, taking sprite direction into account
        /// and turning the enemy around if needed
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="position"></param>
        public void AimAt(NPC npc,Vector2 position, bool turnAround = true)
        {
            armRotation = npc.Center.AngleTo(position);
            if (turnAround)
            {
                if (position.X > npc.Center.X) npc.direction = npc.spriteDirection = 1;
                else npc.direction = npc.spriteDirection = -1;
            }
            if (npc.spriteDirection == -1)
            {
                armRotation = -npc.Center.AngleTo(position) + MathHelper.ToRadians(180);
            }
        }
        public static float MirrorAngle(float angle)
        {
            Vector2 vec = angle.ToRotationVector2();
            vec.Y *= -1;
            return vec.ToRotation();
        }
        /// <summary>
        /// draws a backglow around the sword
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="spritebatch"></param>
        /// <param name="glowColor"></param>
        /// <param name="upShoulder"></param>
        public void DrawSwordGlow(NPC npc, SpriteBatch spritebatch, Color glowColor, bool upShoulder = false)
        {
            Vector2 swordPos = this.swordPos(npc, upShoulder);
            Vector2 armrotvec = armRotation.ToRotationVector2();
            armrotvec.Y *= npc.spriteDirection;
            float armrot = armrotvec.ToRotation();

            float swordRot = swordRotation;
            if (flipSword) swordRot += swordAngle * 2;
            if (npc.spriteDirection == 1) swordRot = MirrorAngle(swordRot);

            Asset<Texture2D> sword = ModContent.Request<Texture2D>(swordTexture);
            bool flipOrig = npc.spriteDirection == -1 == flipSword;
            Vector2 origin = new Vector2(flipOrig ? sword.Size().X - swordOrigin.X : swordOrigin.X, swordOrigin.Y);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects swordEffects = effects;
            if (flipSword && effects == SpriteEffects.None) swordEffects = SpriteEffects.FlipHorizontally;
            else if (flipSword) swordEffects = SpriteEffects.None;
            //if (swordEffects == SpriteEffects.FlipHorizontally) swordOrigin.X = sword.Size().X - swordOrigin.X;

            FargoSoulsUtil.DrawGlow(sword, swordPos, npc.rotation + armrot + swordRot, 1, glowColor, 4, origin: origin, spriteDir: swordEffects == SpriteEffects.FlipHorizontally ? -1 : 1);
        }
        /// <summary>
        /// draw arm and sword
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="spriteBatch"></param>
        /// <param name="drawColor"></param>
        /// <param name="whiteTelegraph"> 0-1 strength to overlay a color on the sword</param>
        /// <param name="upShoulder"></param> whether this enemy is currently on a frame where it's arms are displaced 2 pixels higher
        /// <param name="swordColor"></param>
        /// <param name="telegraphColor"></param>
        public void DrawSwordArm(NPC npc, SpriteBatch spriteBatch, Color drawColor, float whiteTelegraph = 0, bool upShoulder = false, Color? swordColor = null, Color? telegraphColor = null, Rectangle? swordRect = null, bool armBehind = false)
        {
            swordColor ??= drawColor;
            telegraphColor ??= Color.White;

            Asset<Texture2D> arm = ModContent.Request<Texture2D>(armTexture);
            Asset<Texture2D> sword = ModContent.Request<Texture2D>(swordTexture);
            //vanilla does frames by the actual y pos on the texture (this assumes vanilla frame finding)
            //int frameNumber = (npc.frame.Y / npc.frame.Height);

            Rectangle source = new Rectangle(0, 0, arm.Width(), arm.Height());
            if (armSource != null) source = (Rectangle)armSource;

            //flip Y rotation if facing the other direction
            Vector2 armrotvec = armRotation.ToRotationVector2();
            armrotvec.Y *= npc.spriteDirection;
            float armrot = armrotvec.ToRotation();

            //getting positions
            Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upShoulder ? 2 : 0)).RotatedBy(npc.rotation);
            Vector2 handPos = armPos + (armrot+npc.rotation + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * source.Height * 0.8f * npc.scale;

            float swordRot = swordRotation;
            if (flipSword) swordRot += swordAngle * 2;
            if (npc.spriteDirection == 1) swordRot = MirrorAngle(swordRot);
            bool flipOrig = npc.spriteDirection == -1 == flipSword;
            Rectangle? swRect = (swordRect != null ? swordRect : null);
            Vector2 sworigin = new Vector2(flipOrig ? sword.Size().X - swordOrigin.X : swordOrigin.X, swordOrigin.Y);
            if (swRect != null)
                sworigin = new Vector2(flipOrig ? (int)swordRect?.Size().X - swordOrigin.X : swordOrigin.X, swordOrigin.Y);

            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects swordEffects = effects;
            if (flipSword && effects == SpriteEffects.None) swordEffects = SpriteEffects.FlipHorizontally;
            else if (flipSword) swordEffects = SpriteEffects.None;
            //if (swordEffects == SpriteEffects.FlipHorizontally) swordOrigin.X = sword.Size().X - swordOrigin.X;



            if (!armBehind)
                drawSword();
            DrawArm(npc, spriteBatch, drawColor, upShoulder);
            if (armBehind)
                drawSword();
            void drawSword()
            {
                spriteBatch.Draw(sword.Value, handPos - Main.screenPosition - Vector2.UnitY * npc.gfxOffY, swRect, swordColor.Value, npc.rotation + armrot + swordRot, sworigin, npc.scale, swordEffects, 1);
                if (whiteTelegraph > 0)
                {
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                    ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(telegraphColor.Value);
                    shader.Apply();
                    spriteBatch.Draw(sword.Value, handPos - Main.screenPosition - Vector2.UnitY * npc.gfxOffY, swRect, telegraphColor.Value * whiteTelegraph, npc.rotation + armrot + swordRot, sworigin, npc.scale, swordEffects, 1);
                    spriteBatch.ResetToDefault();
                }
            }

        }
        //public void DrawSword(NPC npc, SpriteBatch spriteBatch, Color drawColor, bool upShoulder = false)
        //{
        //    Asset<Texture2D> sword = ModContent.Request<Texture2D>(swordTexture);

        //    Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upShoulder ? 2 : 0)).RotatedBy(npc.rotation);
        //    Vector2 handPos = armPos + (armrot + npc.rotation + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * source.Height * 0.8f * npc.scale;

        //    spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, swordColor.Value, npc.rotation + armrot + swordRot, sworigin, npc.scale, swordEffects, 1);
        //    if (whiteTelegraph > 0)
        //    {
        //        spriteBatch.PrepareForShaders();
        //        ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(telegraphColor.Value);
        //        shader.Apply();
        //        spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, telegraphColor.Value * whiteTelegraph, npc.rotation + armrot + swordRot, sworigin, npc.scale, swordEffects, 1);
        //        spriteBatch.ResetToDefault();
        //    }
        //}
        /// <summary>
        /// draws only the arm
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="spriteBatch"></param>
        /// <param name="drawColor"></param>
        /// <param name="upShoulder"></param>
        public void DrawArm(NPC npc, SpriteBatch spriteBatch, Color drawColor, bool upShoulder = false)
        {
            Asset<Texture2D> arm = ModContent.Request<Texture2D>(armTexture);
            Rectangle source = new Rectangle(0, 0, arm.Width(), arm.Height());
            if (armSource != null) source = (Rectangle)armSource;
            DrawArm(npc, spriteBatch, arm, source, npc.GetRealDrawColor(drawColor), armRotation, npc.scale, new Vector2(source.Width - 2 , source.Height / 2), upShoulder);
        }
        /// <summary>
        /// draws only the arm, with custom settings
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="spriteBatch"></param>
        /// <param name="texture"></param>
        /// <param name="source"></param>
        /// <param name="drawColor"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="origin"></param>
        /// <param name="upShoulder"></param>
        /// <param name="shoulderOffset"></param>
        public void DrawArm(NPC npc, SpriteBatch spriteBatch, Asset<Texture2D> texture, Rectangle? source, Color drawColor, float rotation, float scale, Vector2 origin, bool upShoulder = false, Vector2? shoulderOffset = null)
        {
            Vector2 off = ShoulderOffset;
            if (shoulderOffset != null) off = shoulderOffset.Value;
            Vector2 armrotvec = rotation.ToRotationVector2();
            armrotvec.Y *= npc.spriteDirection;
            float armrot = armrotvec.ToRotation();
            Vector2 armPos = npc.Center - new Vector2(off.X * npc.scale * npc.spriteDirection, off.Y * npc.scale + (upShoulder ? 2 : 0)).RotatedBy(npc.rotation);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 neworigin = origin;
            if (source != null && effects == SpriteEffects.FlipHorizontally) neworigin.X = source.Value.Width - origin.X;
            else if (effects == SpriteEffects.FlipHorizontally) neworigin.X = texture.Width() - origin.X;
            spriteBatch.Draw(texture.Value, armPos - Main.screenPosition - Vector2.UnitY * npc.gfxOffY, source, drawColor, npc.rotation + armrot, neworigin, scale, effects, 1);
        }
        /// <summary>
        /// spawns a SwordHitbox projectile to deal damage for this npc swinging its sword
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="length">how long the sword is</param>
        /// <param name="time">how long the hitbox stays active</param>
        /// <param name="rotationOffset">offset in case your sword texture is weird</param>
        /// <param name="testDust">visualize the hit line end point for testing</param>
        public static void SpawnHitbox(NPC npc, int length, int time, float rotationOffset = 0, bool testDust = false)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                Projectile proj = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<SwordHitbox>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, -1, npc.whoAmI, length, time);
                proj.localAI[0] = rotationOffset;
                proj.localAI[1] = testDust ? 1 : 0;
                proj.netUpdate = true;
            }
        }
    }
}
