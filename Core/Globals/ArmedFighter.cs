using FargowiltasSouls.Content.Projectiles.Eternity.Enemies;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Projectiles.EffectVisual;

namespace FargowiltasSouls.Core.Globals
{
    public abstract class ArmedFighter : EModeNPCBehaviour
    {
        /// <summary>
        /// tweak to align to the shoulder of the enemy
        /// </summary>
        public Vector2 ShoulderOffset;
        /// <summary>
        /// numbers should be -1 or 1, x = -1 means left, x = 1 means right
        /// for getting which corner the origin of the sword sprite should be
        /// </summary>
        public Vector2 swordOriginSide = new Vector2(-1, 1);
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
        /// how far in the spot it tries to center on the hand is
        /// </summary>
        public int swordHandleIndent = 4;
        public Vector2 swordPos(NPC npc)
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
            bool upShoulder = (frameNumber >= 3 && frameNumber <= 5) || frameNumber == 11 || frameNumber == 12;
            Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upShoulder ? 2 : 0));
            return armPos + (armrot + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * source.Height * 0.8f * npc.scale;
        }
        public void DrawSwordGlow(NPC npc, SpriteBatch spritebatch, Color glowColor)
        {
            Vector2 swordPos = this.swordPos(npc);
            Vector2 armrotvec = armRotation.ToRotationVector2();
            armrotvec.Y *= npc.spriteDirection;
            float armrot = armrotvec.ToRotation();
            Asset<Texture2D> sword = ModContent.Request<Texture2D>(swordTexture);
            Vector2 swordOrigin = new Vector2(swordOriginSide.X == -1 ? swordHandleIndent : sword.Size().X - swordHandleIndent, swordOriginSide.Y == -1 ? swordHandleIndent : sword.Size().Y - swordHandleIndent);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects swordEffects = effects;
            if (flipSword && effects == SpriteEffects.None) swordEffects = SpriteEffects.FlipHorizontally;
            else if (flipSword) swordEffects = SpriteEffects.None;
            if (swordEffects == SpriteEffects.FlipHorizontally) swordOrigin.X = sword.Size().X - swordOrigin.X;

            FargoSoulsUtil.DrawGlow(sword, swordPos, npc.rotation + armrot + swordRotation * npc.spriteDirection, 1, glowColor, 4, origin: swordOrigin, spriteDir: swordEffects == SpriteEffects.FlipHorizontally ? -1 : 1);
        }
        /// <summary>
        /// draw the stuff
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="spriteBatch"></param>
        /// <param name="drawColor"></param>
        /// <param name="whiteTelegraph"> 0-1 strength to overlay a color on the sword</param>
        /// <param name="swordColor"></param>
        /// <param name="telegraphColor"></param>
        public void DrawSwordArm(NPC npc, SpriteBatch spriteBatch, Color drawColor, float whiteTelegraph = 0, Color? swordColor = null, Color? telegraphColor = null)
        {
            swordColor ??= drawColor;
            telegraphColor ??= Color.White;

            Asset<Texture2D> arm = ModContent.Request<Texture2D>(armTexture);
            Asset<Texture2D> sword = ModContent.Request<Texture2D>(swordTexture);
            //vanilla does frames by the actual y pos on the texture (this assumes vanilla frame finding)
            int frameNumber = (npc.frame.Y / npc.frame.Height);

            Rectangle source = new Rectangle(0, 0, arm.Width(), arm.Height());
            if (armSource != null) source = (Rectangle)armSource;

            //flip Y rotation if facing the other direction
            Vector2 armrotvec = armRotation.ToRotationVector2();
            armrotvec.Y *= npc.spriteDirection;
            float armrot = armrotvec.ToRotation();

            //getting positions
            bool upShoulder = (frameNumber >= 3 && frameNumber <= 5) || frameNumber == 11 || frameNumber == 12; //based on goblin warrior sheet seeing where the shoulder is up 2 pixels
            Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upShoulder ? 2 : 0));
            Vector2 handPos = armPos + (armrot + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * source.Height * 0.8f * npc.scale;

            Vector2 swordOrigin = new Vector2(swordOriginSide.X == -1 ? swordHandleIndent : sword.Size().X - swordHandleIndent, swordOriginSide.Y == -1 ? swordHandleIndent : sword.Size().Y - swordHandleIndent);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects swordEffects = effects;
            if (flipSword && effects == SpriteEffects.None) swordEffects = SpriteEffects.FlipHorizontally;
            else if (flipSword) swordEffects = SpriteEffects.None;
            if (swordEffects == SpriteEffects.FlipHorizontally) swordOrigin.X = sword.Size().X - swordOrigin.X;

            spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, swordColor.Value, npc.rotation + armrot + swordRotation * npc.spriteDirection, swordOrigin, npc.scale, swordEffects, 1);
            if (whiteTelegraph > 0)
            {
                spriteBatch.PrepareForShaders();
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(telegraphColor.Value);
                shader.Apply();
                spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, telegraphColor.Value * whiteTelegraph, npc.rotation + armrot + swordRotation * npc.spriteDirection, swordOrigin, npc.scale, swordEffects, 1);
                spriteBatch.ResetToDefault();
            }

            spriteBatch.Draw(arm.Value, armPos - Main.screenPosition, source, drawColor, npc.rotation + armrot, new Vector2(npc.spriteDirection == -1 ? source.Width - 2 : 2, source.Height / 2), npc.scale, effects, 1);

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
