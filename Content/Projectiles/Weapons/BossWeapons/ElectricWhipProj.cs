using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class ElectricWhipProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.aiStyle = -1;
            Projectile.WhipSettings.RangeMultiplier = 0.85f;
            Projectile.WhipSettings.Segments = 25;
            Projectile.rotation += Projectile.ai[0];
        }

        int[] Cooldowns = new int[Main.maxProjectiles];
        public ref float LightningCounter => ref Projectile.ai[2];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.ai[0] += 1f;
            Projectile.GetWhipSettings(Projectile, out var timeToFlyOut, out var _, out var _);
            Projectile.Center = Main.GetPlayerArmPosition(Projectile) + Projectile.velocity * (Projectile.ai[0] - 1f);
            Projectile.spriteDirection = ((!(Vector2.Dot(Projectile.velocity, Vector2.UnitX) < 0f)) ? 1 : (-1));
            if (Projectile.ai[0] >= timeToFlyOut)
            {
                Projectile.Kill();
                return;
            }

            player.heldProj = Projectile.whoAmI;
            player.MatchItemTimeToItemAnimation();

            Projectile.WhipPointsForCollision.Clear();
            Projectile.FillWhipControlPoints(Projectile, Projectile.WhipPointsForCollision);
            Vector2 vector = Projectile.WhipPointsForCollision[Projectile.WhipPointsForCollision.Count - 1];

            float t3 = Projectile.ai[0] / timeToFlyOut;
            float num5 = Utils.GetLerpValue(0.1f, 0.7f, t3, clamped: true) * Utils.GetLerpValue(0.9f, 0.7f, t3, clamped: true);
            if (num5 > 0.1f && Main.rand.NextFloat() < num5 / 2f)
            {
                Rectangle r4 = Utils.CenteredRectangle(Projectile.WhipPointsForCollision[Projectile.WhipPointsForCollision.Count - 1], new Vector2(30f, 30f));
                Dust d = Dust.NewDustDirect(r4.TopLeft(), r4.Width, r4.Height, ModContent.DustType<ElectricWhipDust>());
                if (!Main.rand.NextBool(3))
                {
                    d.fadeIn = 1;
                    d.noGravity = true;
                }
                else d.scale *= 0.7f;
                d.velocity *= 2;
                d.velocity += Projectile.velocity / 5;
            }

            if (Projectile.ai[0] == (float)(int)(timeToFlyOut / 1.8f)) //originally timeToFlyOut / 2f
            {
                //use Item193 (electric eel) sound here in 1.4.5
                SoundEngine.PlaySound(SoundID.Item153, vector);
                SoundEngine.PlaySound(SoundID.Item94 with { Pitch = 0.5f }, vector);
            }
        }

        public override void Load() => On_Projectile.FillWhipControlPoints += CustomFillWhipControlPoints;
        public override void Unload() => On_Projectile.FillWhipControlPoints -= CustomFillWhipControlPoints;

        //FillWhipControlPoints is called at basically every part of whip position interactions
        //by detouring it we can make basically any movements we want. this is mostly decompiled whip code with some clarity and function edits.
        private void CustomFillWhipControlPoints(On_Projectile.orig_FillWhipControlPoints orig, Projectile proj, List<Vector2> controlPoints)
        {
            if (proj.type != ModContent.ProjectileType<ElectricWhipProj>())
            {
                orig(proj, controlPoints);
                return;
            }

            Projectile.GetWhipSettings(proj, out var timeToFlyOut, out var segments, out var rangeMultiplier);
            float progress = proj.ai[0] / timeToFlyOut;

            float centerPoint = 0.8f; //at what progress point the whip is straight out (1 = earlier 0 = later). originally 0.5f
            float maxAngleMult = 5f; //how wide the angle should cover. originally 10f
            float retractCurveMult = 0.12f; //how much it can curve while retracting. originally 1f

            float num3 = 1f + centerPoint;
            float curvedPoint = MathHelper.Pi * maxAngleMult * (1f - progress * num3) * (float)(-proj.spriteDirection) / (float)segments;
            float extensionValue = progress * num3;
            float retractingValue = 0f;
            if (extensionValue > 1f)
            {
                retractingValue = (extensionValue - 1f) / centerPoint;
                extensionValue = MathHelper.Lerp(1f, 0f, retractingValue);
            }
            float itemTime = (float)(ContentSamples.ItemsByType[Main.player[proj.owner].HeldItem.type].useAnimation * 2) * progress * Main.player[proj.owner].whipRangeMultiplier;
            float dist = proj.velocity.Length() * itemTime * extensionValue * rangeMultiplier / (float)segments;
            Vector2 playerArmPosition = Main.GetPlayerArmPosition(proj);
            Vector2 vector = playerArmPosition;
            Vector2 vector2 = vector;
            Vector2 vector3 = vector;
            float num10 = -MathHelper.PiOver2;
            float num11 = MathHelper.PiOver2 + MathHelper.PiOver2 * (float)proj.spriteDirection;
            float num12 = MathHelper.PiOver2;
            controlPoints.Add(playerArmPosition);
            for (int i = 0; i < segments; i++)
            {
                float windupmult = 12f / Main.player[proj.owner].whipRangeMultiplier; //made for this specific whip
                float distmult = Math.Max(MathHelper.Lerp(windupmult, 2, progress / 0.6f), 2); //originally 2f
                float curveMult = -distmult / windupmult; //originally 1f

                float num13 = (float)i / (float)segments;
                float num14 = curvedPoint * num13 * curveMult;
                Vector2 vector4 = vector + num10.ToRotationVector2() * dist;
                Vector2 vector5 = vector3 + num12.ToRotationVector2() * (dist * distmult);
                Vector2 vector6 = vector2 + num11.ToRotationVector2() * (dist * distmult);
                float num15 = 1f - extensionValue;
                float num16 = 1f - (retractingValue != 0 ? 0 : num15 * num15);
                Vector2 value = Vector2.Lerp(vector5, vector4, num16 * 0.9f + 0.1f);
                Vector2 vector7 = Vector2.Lerp(vector6, value, num16 * 0.7f + 0.3f);
                Vector2 spinningpoint = playerArmPosition + (vector7 - playerArmPosition) * new Vector2(1f, num3);
                float num17 = retractingValue;
                num17 *= num17;
                Vector2 item = spinningpoint.RotatedBy(proj.rotation + (MathHelper.Pi * 1.5f * retractCurveMult * num17 * (float)proj.spriteDirection), playerArmPosition);
                controlPoints.Add(item);
                num10 += num14;
                num12 += num14;
                num11 += num14;
                vector = vector4;
                vector3 = vector5;
                vector2 = vector6;
            }
        }

        private void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.Red);
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = [];
            Projectile.FillWhipControlPoints(Projectile, list);

            DrawLine(list);


            Main.DrawWhip_WhipBland(Projectile, list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Texture2D glow = ModContent.Request<Texture2D>(Texture + "_glow").Value;
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == 1)
                spriteEffects ^= SpriteEffects.FlipHorizontally;

            Rectangle rectangle = texture.Frame(1, 5);
            int height = rectangle.Height;
            rectangle.Height -= 2;
            Vector2 vector = rectangle.Size() / 2f;
            Vector2 vector2 = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                bool flag = false;
                Vector2 origin = vector;
                float scale = 1f;
                if (i == 0)
                {
                    origin.Y -= 4f;
                    flag = true;
                }
                else
                {
                    flag = true;
                    int num = 1;
                    if (i > 10)
                        num = 2;

                    if (i > 20)
                        num = 3;

                    rectangle.Y = height * num;
                }

                if (i == list.Count - 2)
                {
                    flag = true;
                    rectangle.Y = height * 4;
                    scale = 1.3f;
                    Projectile.GetWhipSettings(Projectile, out var timeToFlyOut, out var _, out var _);
                    float t = Projectile.ai[0] / timeToFlyOut;
                    float amount = Utils.GetLerpValue(0.1f, 0.7f, t, clamped: true) * Utils.GetLerpValue(0.9f, 0.7f, t, clamped: true);
                    scale = MathHelper.Lerp(0.5f, 1.5f, amount);
                }

                Vector2 vector3 = list[i];
                Vector2 vector4 = list[i + 1] - vector3;
                if (flag)
                {
                    float rotation = vector4.ToRotation() - (float)Math.PI / 2f;
                    Main.spriteBatch.Draw(glow, vector2 - Main.screenPosition, rectangle, Color.White, rotation, origin, scale, spriteEffects, 0f);
                }

                vector2 += vector4;
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Whip damage falloff
            Projectile.damage = (int)(Projectile.damage * 0.7);

            // IsAWhip does not cover the targeting reticle
            if (target.active)
                Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;

            // Lightning
            if (LightningCounter < 4)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Cooldowns[i] > 0)
                        Cooldowns[i]--;
                    Projectile p = Main.projectile[i];
                    if (p.Alive() && (p.minion || p.sentry) && p.owner == Projectile.owner && Cooldowns[p.whoAmI] <= 0 && p.Distance(target.Center) < 300)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap, Projectile.Center);
                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), p.Center, p.DirectionTo(target.Center) * 20, ModContent.ProjectileType<ElectricWhipLightning>(), Projectile.originalDamage / 2, Projectile.knockBack, Projectile.owner, target.whoAmI);

                        Cooldowns[p.whoAmI] = 45;
                        LightningCounter++;
                        if (LightningCounter >= 4)
                            return;
                    }
                }
            }
        }
    }
}
