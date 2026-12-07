using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public class BaronMine : ModProjectile
    {
        public bool home = true;
        public bool BeenOutside = false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 110;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.Opacity = 0f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 180);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X && Math.Abs(oldVelocity.X) > 1f)
            {
                Projectile.velocity.X = oldVelocity.X * 0f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y && Math.Abs(oldVelocity.Y) > 1f)
            {
                Projectile.velocity.Y = oldVelocity.Y * 0f;
            }
            return false;
        }
        private Vector2 drawOffset = Vector2.Zero;
        public bool Floating => Projectile.ai[0] == 1;
        public bool Flying => Projectile.ai[0] == 2;
        public bool Underwater => Projectile.ai[0] == 3;
        public int EndTime => Floating ? 160 : 120;
        Vector2 Origin = Vector2.Zero;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(Origin);
            writer.Write(Projectile.rotation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Origin = reader.ReadVector2();
            Projectile.rotation = reader.ReadSingle();
        }
        public override void OnSpawn(IEntitySource source)
        {
            Origin = Projectile.Center;
            Origin = FargoSoulsUtil.FindGround(Origin);
        }
        public override bool? CanDamage()
        {
            if (Floating && Projectile.localAI[2] < 60)
                return false;
            return base.CanDamage();
        }
        public override void AI()
        {
            bool light = Underwater;
            if (Projectile.localAI[0] == 0 && FargoSoulsUtil.HostCheck)
            {
                Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
                Projectile.netUpdate = true;
            }
            float modifier = Floating ? 0.4f : 1f;
            Projectile.rotation += modifier * MathHelper.ToRadians(Projectile.velocity.Length());

            if (++Projectile.localAI[1] > EndTime * 0.33f && Projectile.frame != 2)
            {
                ++Projectile.frame;
                Projectile.localAI[1] = 0;
            }
            if (Floating)
            {
                if (++Projectile.localAI[2] < 45)
                {
                    Projectile.velocity *= 0;
                    Projectile.Opacity = 0;
                    Projectile.scale = 0;
                }
                else if (Projectile.localAI[2] > 40 + 15)
                {
                    Projectile.scale = (float)Utils.Lerp(0, 1, Math.Clamp((Projectile.localAI[0] - 40) / 30, 0, 1));
                    if (Projectile.Opacity < 1f)
                        Projectile.Opacity += 0.1f;
                }
                if (Projectile.Opacity <= 0.75f)
                    light = false;
                Projectile.hide = true;

                if (Projectile.Opacity < 0.75f)
                {
                    for (int i = 0; i < 1; i++)
                    {
                        if (Main.netMode != NetmodeID.Server)
                        {
                            Vector2 pos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                            pos.Y = Math.Min(pos.Y, FargoSoulsUtil.FindGround(pos).Y);
                            pos.Y += Main.rand.Next(-6, 6);
                            Particle p = new Bubble(pos, -Vector2.UnitY * 16, 1, 30, rotation: Main.rand.NextFloat(MathF.Tau));
                            p.Spawn();

                            p = new SmokeCloudParticle(pos, -Vector2.UnitY * 16, Color.WhiteSmoke, 60, 0.4f, 1f);
                            p.Spawn();
                        }
                        Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0, -24, 0, default, 1f);
                    }
                }
            }
            else
            {
                Projectile.Opacity = 1f;
                int scaleupTime = 15;
                Projectile.scale = (float)Utils.Lerp(0, 1, Math.Clamp(Projectile.localAI[0] / scaleupTime, 0, 1));
            }

            if (++Projectile.localAI[0] > EndTime)
            {
                Projectile.Kill();
            }

            float length = 2.5f * Projectile.localAI[0] / EndTime;
            drawOffset = Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * length;

            if (!Projectile.tileCollide)
            {
                if (!Collision.SolidCollision(Projectile.position, Projectile.height, Projectile.width)) //this check is inside to stop checking once tileCollide is on
                {
                    Projectile.tileCollide = !Floating;
                }
            }
            if (Underwater)
            {
                if (!Collision.WetCollision(Projectile.position, Projectile.width, Projectile.height) && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                {
                    Projectile.velocity.Y += 0.3f;
                }
            }
            if (Floating) //floating
            {
                if (Projectile.localAI[0] > EndTime - 60)
                {
                    Projectile.velocity *= 0.93f;
                }
                else
                {
                    if (Collision.WetCollision(Projectile.position, Projectile.width, Projectile.height) || Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                    {
                        if (Projectile.velocity.Y > 0)
                            Projectile.velocity.Y *= 0.94f;
                        Projectile.velocity.Y -= 0.15f;
                    }
                    else
                    {
                        if (Projectile.velocity.Y < 0)
                            Projectile.velocity.Y /= 3;
                        Projectile.velocity.Y += 0.3f;
                    }
                }

                Projectile.velocity.X *= 0.97f;
            }
            if (Flying || Underwater) //slowing down
            {
                Projectile.velocity *= 0.97f;
            }

            if (light)
                Lighting.AddLight(Projectile.Center, Color.DeepPink.ToVector3());
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.netUpdate = true;
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Firework_Pink, Scale: 1f);
                d.velocity *= 3;
                d.velocity.Y -= 2;
            }
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item110, Projectile.Center);

            if (!Main.dedServ)
            {
                int sparkDuration = 20;
                float sparkVel = 200f / sparkDuration;
                int amt = 12;
                for (int i = 0; i < amt; i++)
                {
                    Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                    vel /= 1.2f;
                    Vector2 cloudoffset = Main.rand.NextVector2Circular(200f, 200f);
                    cloudoffset /= 30;
                    var p = new SmokeCloudParticle(Projectile.Center + cloudoffset, vel, Color.WhiteSmoke, 60, 0.5f, 1f);
                    p.Spawn();
                }
                for (int i = 1; i <= 3; i++)
                {
                    Vector2 pos = Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width / 2), Main.rand.NextFloat(Projectile.height / 2));
                    Vector2 velocity = (Vector2.UnitX * 8).RotatedByRandom(MathHelper.TwoPi);
                    Gore.NewGore(Projectile.GetSource_FromThis(), pos, velocity, ModContent.Find<ModGore>(Mod.Name, $"BaronMineGore{i}").Type, Projectile.scale);
                }
            }

            // the places the spikes spawn from are vaguely slightly offset visually from the rotation of the projectile. investigate:
            float speedmod = Flying ? 2.5f : Floating ? 1.5f : 1.5f;
            float offset = 24;
            for (int i = 0; i < 8; i++)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 pos = new Vector2(0, 1).RotatedBy(Projectile.rotation + i * MathHelper.TwoPi / 8);
                    Vector2 vel = pos * Main.rand.NextFloat(5, 6) * speedmod;
                    pos *= offset;
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + pos, vel, ModContent.ProjectileType<BaronShrapnel>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 0);
                    if (p != Main.maxProjectiles)
                    {
                        Main.projectile[p].hostile = Projectile.hostile;
                        Main.projectile[p].friendly = Projectile.friendly;
                    }
                }
            }

            if (!Main.dedServ && Floating)
            {
                Texture2D texture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/BanishedBaron/BaronChains", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                int x = texture.Height / 2 - 28;
                x *= 4;
                Vector2 pos = Projectile.Center;
                Vector2 diff = Origin - pos;
                for (int i = 0; i < 100; i++)
                {
                    if (diff.Length() < x + 1)
                        break;

                    pos += diff.SafeNormalize(Vector2.Zero) * Math.Min(diff.Length(), x);
                    diff = Origin - pos;

                    int j = Main.rand.Next(4);
                    if (!Main.dedServ)
                        Gore.NewGore(Projectile.GetSource_FromThis(), pos, Vector2.Zero, ModContent.Find<ModGore>(Mod.Name, $"BaronChainGore{j}").Type, Projectile.scale);
                }
            }

        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color = Floating ? Color.White : lightColor;

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (Floating)
            {
                Texture2D texture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/BanishedBaron/BaronChains", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                Vector2 position = Projectile.Center;
                Vector2 mountedCenter = Origin;
                float num1 = texture.Height / 2 - 28;
                Vector2 vector24 = mountedCenter - position;
                float rotation = (float)Math.Atan2(vector24.Y, vector24.X) - 1.57f;
                bool flag = true;
                if (float.IsNaN(position.X) && float.IsNaN(position.Y))
                    flag = false;
                if (float.IsNaN(vector24.X) && float.IsNaN(vector24.Y))
                    flag = false;

                int i = 0;
                List<Vector2> positions = [];
                while (flag)
                    if (vector24.Length() < num1 + 1.0)
                    {
                        flag = false;
                    }
                    else
                    {
                        int frameX = i % 3 == 0 ? 1 : 0;
                        int frameY = i % 2;
                        Rectangle sourceRectangle = new(frameX * (texture.Width - 12) / 2, frameY * texture.Height / 2, texture.Width / 2, texture.Height / 2);
                        Vector2 origin = new(sourceRectangle.Width * 0.5f, sourceRectangle.Height * 0.5f);

                        Vector2 vector21 = vector24;
                        vector21.Normalize();
                        position += vector21 * num1;
                        vector24 = mountedCenter - position;
                        Color color2 = Lighting.GetColor((int)position.X / 16, (int)(position.Y / 16.0));
                        color2 *= Projectile.Opacity;
                        if (frameY == 0)
                            Main.EntitySpriteDraw(texture, position - Main.screenPosition, sourceRectangle, color2, rotation, origin, 1f, SpriteEffects.None, 0);
                        else
                            positions.Add(position);
                        i++;

                    }
                i = 0;
                foreach (var pos in positions)
                {
                    int frameX = i % 4 != 0 ? 1 : 0;
                    int frameY = 1;
                    Rectangle sourceRectangle = new(frameX * (texture.Width - 12) / 2, frameY * texture.Height / 2, texture.Width / 2, texture.Height / 2);
                    Vector2 origin = new(sourceRectangle.Width * 0.5f, sourceRectangle.Height * 0.5f);
                    Color color2 = Lighting.GetColor((int)pos.X / 16, (int)(pos.Y / 16.0));
                    Main.EntitySpriteDraw(texture, pos - Main.screenPosition, sourceRectangle, color2, rotation, origin, 1f, SpriteEffects.None, 0);
                    i++;
                }
            }

            Texture2D spikesGlow = ModContent.Request<Texture2D>(Texture + "_spikesglow").Value;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Projectile.GetAlpha(color * 0.75f);
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];

                Color sColor = Color.DeepPink * 0.75f;
                sColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Main.EntitySpriteDraw(texture2D13, value4 + drawOffset + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
                Main.EntitySpriteDraw(spikesGlow, value4 + drawOffset + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Rectangle?(rectangle), sColor, num165, origin2, Projectile.scale, effects, 0);
            }
            Vector2 minePosition = Projectile.Center + drawOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            Main.EntitySpriteDraw(texture2D13, minePosition, new Rectangle?(rectangle), Projectile.GetAlpha(color), Projectile.rotation, origin2, Projectile.scale, effects, 0);

            Texture2D glow = ModContent.Request<Texture2D>(Texture + "_glow").Value;
            float ratio = Projectile.localAI[0] / EndTime;
            Color spikesColor = Color.Lerp(Color.White, Color.DeepPink, ratio);
            Main.EntitySpriteDraw(glow, minePosition, new Rectangle?(rectangle), Color.White, Projectile.rotation, origin2, Projectile.scale, effects, 0);

            Main.EntitySpriteDraw(spikesGlow, minePosition, new Rectangle?(rectangle), spikesColor, Projectile.rotation, origin2, Projectile.scale, effects, 0);

            return false;
        }
    }
}

