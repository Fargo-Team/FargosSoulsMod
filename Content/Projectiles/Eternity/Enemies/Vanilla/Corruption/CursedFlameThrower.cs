using Fargowiltas.Content.NPCs;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Corruption
{
    public class CursedFlameThrower : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Flames;

        public float lerp => 0.18f;
        public float halfRange => 250f;
        public float halfRangeReduced => halfRange / 10f;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.alpha = 0;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 120;
            Projectile.aiStyle = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.ai[2] = -1;
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = Main.projFrames[ProjectileID.LunarFlare];
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }
        public override bool? Colliding(Rectangle myRect, Rectangle targetRect)
        {   
            // No everlasting hitbox. Bad.
            if (Projectile.ai[1] == 1)
                return false;
            float num11 = 0f;
            float num12 = Projectile.ai[0] / (halfRangeReduced * 0.9f);
            if (num12 > 1f)
            {
                num12 = 1f;
            }
            float num13 = (Projectile.ai[0] - halfRangeReduced * 0.95f) / halfRangeReduced;
            if (num13 < 0f)
            {
                num13 = 0f;
            }
            Vector2 lineStart = Projectile.Center + Projectile.rotation.ToRotationVector2() * halfRange * num13;
            Vector2 lineEnd = Projectile.Center + Projectile.rotation.ToRotationVector2() * halfRange * 2 * num12;
            for (int i = -1; i <= 1; i++) //cone hitbox
            {
                Vector2 rotatedLineEnd = lineStart + (lineEnd - lineStart).RotatedBy(MathHelper.ToRadians(5 * i));
                if (Collision.CheckAABBvLineCollision(targetRect.TopLeft(), targetRect.Size(), lineStart, rotatedLineEnd, 40f * Projectile.scale, ref num11))
                    return true;
            }
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.CursedInferno, 120);
            base.OnHitPlayer(target, info);
        }
        public override void AI()
        {
            int index = NPC.FindFirstNPC(NPCID.Spazmatism);
            if (index.IsWithinBounds(Main.maxNPCs))
            {
                NPC npc = Main.npc[index];
                if (!(npc == null || !npc.active || npc.type != NPCID.Spazmatism))
                {
                    // if deathray attack end early and don't deal damage
                    if (npc.ai[0] >= 4f && npc.ai[1] == 0)
                        Projectile.ai[1] = 1;

                    if (npc.ai[2] > 50)
                        Projectile.ai[1] = 1;

                    Projectile.timeLeft++;
                    Projectile.Center = npc.Center + npc.velocity.SafeNormalize(Vector2.UnitY) * 62;
                    if (Projectile.ai[1] != 1)
                        Projectile.rotation = npc.rotation + MathHelper.PiOver2;
                }
            }

            else if (((int)Projectile.ai[2]).IsWithinBounds(Main.maxNPCs) && Main.npc[(int)Projectile.ai[2]] is NPC npc && npc != null && npc.active && npc.type == NPCID.Clinger)
            {
                Projectile.Center = npc.Center + npc.rotation.ToRotationVector2() * 30;
                if (Projectile.ai[1] != 1)
                    Projectile.rotation = npc.rotation;
            }
            else
            {
                Projectile.Kill();
                return;
            }

            Projectile.ai[0] += Projectile.ai[1] == 1 ? 0.45f : 0.3f;
            if (Projectile.ai[0] > halfRangeReduced * 1.1f && Projectile.ai[1] != 1)
                Projectile.ai[0] = halfRangeReduced * 0.9f;

            if (Projectile.ai[0] >= halfRangeReduced * 1.95f)
                Projectile.Kill();
            
        }
         
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 projectilePosition = Projectile.Center;
            projectilePosition -= Main.screenPosition;
            float fullRangeReduced = halfRangeReduced * 2f;
            float range = Projectile.ai[0] / halfRangeReduced;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Color color = Color.Transparent;
            Color color1 = Projectile.GetAlpha(new Color(155, 255, 155, 0));
            Color color2 = Projectile.GetAlpha(new Color(30, 180, 30, 50));
            Color color3 = Projectile.GetAlpha(new Color(0, 30, 0, 30));
            ulong num181 = 1; //(ulong)(Projectile.ai[0] / halfRangeReduced * 2);
            for (float iteration = 0f; iteration < 30f; iteration += 0.66f)
            {
                float rotationOffset = Utils.RandomFloat(ref num181) * 0.25f - 0.125f;
                Vector2 rotationVector = (Projectile.rotation + rotationOffset).ToRotationVector2();
                Vector2 endPosition = projectilePosition + rotationVector * halfRange * 2;
                float lerpValue = range + iteration * 0.06666667f;
                int fat = (int)(lerpValue / 0.06666667f);
                if (Projectile.ai[2] >= 0 && iteration+5 < 30 - (Projectile.timeLeft/4f)) continue;
                lerpValue %= 1f;
                if ((lerpValue <= range % 1f || Projectile.ai[0] >= halfRangeReduced) && (lerpValue >= range % 1f || Projectile.ai[0] < fullRangeReduced - halfRangeReduced))
                {
                    if (lerpValue < 0.01f)
                        color = Color.Lerp(Color.Transparent, color1, Utils.GetLerpValue(0f, 0.01f, lerp, true));
                    else if (lerpValue < 0.05f)
                        color = color1;
                    else if (lerpValue < 0.35f)
                        color = Color.Lerp(color1, color2, Utils.GetLerpValue(0.05f, 0.55f, lerp, true));
                    else if (lerpValue < 0.75f)
                        color = Color.Lerp(color2, color3, Utils.GetLerpValue(0.55f, 0.9f, lerp, true));
                    else if (lerpValue < 1f)
                        color = Color.Lerp(color3, Color.Transparent, Utils.GetLerpValue(0.9f, 1f, lerp, true));

                    float scale = 0.9f + lerpValue * 0.5f;
                    scale *= scale;
                    scale *= 0.8f;
                    Vector2 position = Vector2.SmoothStep(projectilePosition, endPosition, lerpValue);
                    Rectangle frame = texture.Frame(1, 7, 0, (int)(lerpValue * 7f));
                    Main.EntitySpriteDraw(texture, position, frame, color, Projectile.rotation + 6.28318548f * (lerpValue + (Main.gamePaused? 0 : Main.GlobalTimeWrappedHourly) * 1.2f) * 0.2f + fat * 1.2566371f, frame.Size() / 2f, scale, SpriteEffects.None, 0);
                }
            }
            return false;
        }

        /*
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color color = Projectile.GetAlpha(lightColor);
            Color color1 = Projectile.GetAlpha(new Color(155, 255, 155, 0));
            Color color2 = Projectile.GetAlpha(new Color(30, 180, 30, 50));
            Color color3 = Projectile.GetAlpha(new Color(0, 30, 0, 30));
            float lerp = 1 - Projectile.timeLeft / 120f;
            if (lerp < 0.01f)
                color = Color.Lerp(Color.Transparent, color1, Utils.GetLerpValue(0f, 0.01f, lerp, true));
            else if (lerp < 0.05f)
                color = color1;
            else if (lerp < 0.35f)
                color = Color.Lerp(color1, color2, Utils.GetLerpValue(0.05f, 0.55f, lerp, true));
            else if (lerp < 0.75f)
                color = Color.Lerp(color2, color3, Utils.GetLerpValue(0.55f, 0.9f, lerp, true));
            else if (lerp < 1f)
                color = Color.Lerp(color3, Color.Transparent, Utils.GetLerpValue(0.9f, 1f, lerp, true));

            float scale = Projectile.scale;
            Vector2 value4 = Projectile.Center;
            if (Projectile.velocity != Vector2.Zero && !Projectile.velocity.HasNaNs())
                value4 -= Vector2.Normalize(Projectile.velocity) * 40f;
            float num165 = Projectile.rotation + Main.GlobalTimeWrappedHourly * 1.2f;

            Vector2 previousPosOffset = Projectile.oldPos[2] - Projectile.position;
            float prevPosRotation = Projectile.oldRot[2] + Main.GlobalTimeWrappedHourly * 1.2f;
            Main.EntitySpriteDraw(texture2D13, previousPosOffset + Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                color, prevPosRotation, origin2, scale, effects, 0);

            Main.EntitySpriteDraw(texture2D13, value4 - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                color, num165, origin2, scale, effects, 0);
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                color, num165, origin2, scale, effects, 0);
            return false;
        }
        */
    }
}
