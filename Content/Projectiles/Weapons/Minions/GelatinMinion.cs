using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Minions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class GelatinMinion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.netImportant = true;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.extraUpdates = 0;
            Projectile.tileCollide = false;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        private enum States
        {
            Idle = 0,
            Shooting,
            Dashing
        }

        public ref float Timer => ref Projectile.ai[0];
        int State = 0;
        int wingY = 0;

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            State = reader.ReadInt32();
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(State);
        }

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.Alive())
            {
                player.FargoSouls().GelatinMinions.Add(Projectile.whoAmI);
            }
            return base.PreAI();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.Alive() || !player.HasBuff(ModContent.BuffType<GelatinMinionBuff>()))
            {
                player.FargoSouls().GelatinMinion = false;
                Projectile.Kill();
            }
            else
                Projectile.timeLeft = 2;

            ref float wingTime = ref Projectile.ai[1];
            if (wingTime++ > 4)
            {
                wingY++;
                wingTime = 0;
                if (State == (int)States.Dashing)
                {
                    if (wingY >= 8)
                        wingY = 6;
                }
                else
                {
                    if (wingY >= 6)
                        wingY = 0;
                }
            }

            int frames = State == (int)States.Shooting ? 2 : 4;
            if (Projectile.frameCounter++ > frames)
            {
                Projectile.frameCounter = 0;
                switch ((States)State)
                {
                    case States.Idle:
                        Projectile.frame++;
                        if (Projectile.frame >= 3)
                            Projectile.frame = 0;
                        break;
                    case States.Dashing:
                        break;
                    case States.Shooting:
                        if (Projectile.frame == 3)
                        {
                            Projectile.frame = 4;
                            if (Timer > 4)
                            {
                                Projectile.frame = 0;
                                State = (int)States.Idle;
                            }
                        }
                        else
                            Projectile.frame = 3;

                        if (wingY >= 6)
                            wingY = 0;
                        break;
                }
            }

            if (player.Distance(Projectile.Center) > 2500)
                Projectile.Center = player.Center;

            Vector2 cursorPos = player.FargoSouls().GetLocalMousePosition();
            float rotToCursor = Projectile.Center.AngleTo(cursorPos);
            float cursorDist = Projectile.Distance(cursorPos);

            if (State != (int)States.Dashing)
            {
                float deadzone = 15f;
                if (cursorDist > deadzone)
                {
                    float speed = (cursorDist * cursorDist - cursorDist) / 100000f;
                    Projectile.velocity += speed * Vector2.UnitX.RotatedBy(rotToCursor);
                    Projectile.velocity = Projectile.velocity.ClampLength(0, 10);
                }
                Projectile.rotation = 0;

                // Prevent slimes from stacking on top of each other
                foreach (int i in player.FargoSouls().GelatinMinions)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.whoAmI != Projectile.whoAmI && p.Center.DistanceSQ(Projectile.Center) < 400)
                    {
                        p.velocity -= 0.1f * p.SafeDirectionTo(Projectile.Center);
                    }
                }
            }
            else
            {
                Projectile.velocity *= 0.98f;
            }

            Projectile.spriteDirection = (int)Projectile.HorizontalDirectionTo(Projectile.Center - Projectile.velocity);

            if (Timer++ >= 20 && State == (int)States.Dashing)
            {
                State = 0;
                Projectile.frame = 0;
            }

            int target = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 2500, false);
            if (target >= 0 && Timer >= 60)
            {

                NPC npc = Main.npc[target];
                if (!npc.Alive())
                    return;

                if (npc.Distance(cursorPos) > 200)
                {
                    if (Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    {
                        FargoSoulsUtil.DustRing(Projectile.Center, 10, DustID.Grubby, 2f, scale: 1.5f);
                        SoundEngine.PlaySound(SoundID.Item17, Projectile.Center);
                        Projectile.frame = 4;
                        Projectile.frameCounter = 0;
                        float shootSpeed = 20f * Vector2.UnitX.RotatedBy(Projectile.Center.AngleTo(npc.Center)).Length();
                        Vector2 velocity = FargoSoulsUtil.PredictiveAim(Projectile.Center, npc.Center, npc.velocity, shootSpeed);
                        if (Main.myPlayer == Projectile.owner)
                            Projectile.NewProjectile(Projectile.InheritSource(Projectile), Projectile.Center, velocity, ModContent.ProjectileType<GelatinCrystalProj>(), Projectile.damage, 0f, Projectile.owner, ai2: Main.rand.Next(0, 3));
                        Timer = 0;
                        State = (int)States.Shooting;
                    }
                }
                else
                {
                    FargoSoulsUtil.DustRing(Projectile.Center, 10, DustID.Grubby, 2f, scale: 1.5f);
                    SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                    Projectile.velocity = 20 * Vector2.UnitX.RotatedBy(Projectile.Center.AngleTo(npc.Center));
                    State = (int)States.Dashing;
                    Projectile.frame = 3;
                    wingY = 6;
                    Projectile.rotation = Projectile.velocity.ToRotation();
                    Projectile.spriteDirection = (int)Projectile.HorizontalDirectionTo(Projectile.Center - Projectile.velocity);
                    if (Projectile.spriteDirection > 0)
                        Projectile.rotation += MathHelper.Pi;
                    Timer = 0;
                }
                Projectile.netUpdate = true;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override bool MinionContactDamage() => State == (int)States.Dashing;

        Asset<Texture2D> wingTexture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", "GelatinMinion_Wings"));
        public override bool PreDraw(ref Color lightColor)
        {
            Rectangle wingFrame = wingTexture.Value.Frame(1, 10, 0, wingY);

            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Type].Value;


            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float lerpVal = 0.5f + 0.4f * MathF.Sin(MathHelper.TwoPi * (Projectile.ai[1] / 240f));
            Color color = Color.Lerp(Color.Purple, new(255, 0, 125, 255), lerpVal).MultiplyRGB(lightColor * 2f);
            Vector2 wingOffset = new Vector2(10 * Projectile.spriteDirection, -6).RotatedBy(Projectile.rotation);

            if (State == (int)States.Dashing)
            {
                spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                wingOffset = new Vector2(Projectile.spriteDirection * 10, -6).RotatedBy(Projectile.rotation);

                Rectangle frontWing = wingTexture.Value.Frame(1, 10, 0, 6 + (2 * (wingY - 6)));
                Rectangle backWing = wingTexture.Value.Frame(1, 10, 0, 7 + (2 * (wingY - 6)));
                for (int k = Projectile.oldPos.Length - 1; k >= 0; k--)
                {
                    Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + Projectile.Size / 2 + new Vector2(0f, Projectile.gfxOffY);
                    Vector2 wingPos = Projectile.oldPos[k] - Main.screenPosition + Projectile.Size / 2 + new Vector2(0f, Projectile.gfxOffY) + wingOffset;
                    Main.EntitySpriteDraw(wingTexture.Value, wingPos, backWing, GetTrailColor(lightColor, k), Projectile.rotation, wingFrame.Size() / 2, Projectile.scale, spriteEffects, 0);
                    Main.EntitySpriteDraw(texture2D13, drawPos, rectangle, GetTrailColor(color, k), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
                    Main.EntitySpriteDraw(wingTexture.Value, wingPos, frontWing, GetTrailColor(lightColor, k), Projectile.rotation, wingFrame.Size() / 2, Projectile.scale, spriteEffects, 0);
                }
                Main.EntitySpriteDraw(wingTexture.Value, Projectile.Center - Main.screenPosition + wingOffset, backWing, lightColor, Projectile.rotation, wingFrame.Size() / 2, Projectile.scale, spriteEffects, 0);
                Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition, rectangle, color, Projectile.rotation, rectangle.Size() / 2, Projectile.scale, spriteEffects, 0);
                Main.EntitySpriteDraw(wingTexture.Value, Projectile.Center - Main.screenPosition + wingOffset, frontWing, lightColor, Projectile.rotation, wingFrame.Size() / 2, Projectile.scale, spriteEffects, 0);
            }
            else
            {
                Main.EntitySpriteDraw(wingTexture.Value, Projectile.Center - Main.screenPosition + wingOffset, wingFrame, lightColor, Projectile.rotation, wingFrame.Size() / 2, Projectile.scale, spriteEffects, 0);
                Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition, rectangle, color, Projectile.rotation, rectangle.Size() / 2, Projectile.scale, spriteEffects, 0);
            }
            return false;

            Color GetTrailColor(Color orig, int k)
            {
                return Projectile.GetAlpha(orig) * 0.3f * ((Projectile.oldPos.Length - k) / ((float)Projectile.oldPos.Length * 2));
            }
        }
    }
}
