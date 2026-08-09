using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Verlet;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class FleshHandHungry : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 900;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.tileCollide = false;
        }

        public int MaxRange = 16 * 25;
        ref float Timer => ref Projectile.ai[0];
        ref float State => ref Projectile.ai[1];
        public Vector2 RandomHoverMain;
        public Vector2 RandomHoverSide;
        public Vector2 mousePos;
        public List<VerletSegment> VerletChain;
        public int ChainLength = 10;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(RandomHoverMain);
            writer.WriteVector2(RandomHoverSide);
            writer.WriteVector2(mousePos);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            RandomHoverMain = reader.ReadVector2();
            RandomHoverSide = reader.ReadVector2();
            mousePos = reader.ReadVector2();
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Vector2 hand = owner.HandPosition != null ? (Vector2)owner.HandPosition : owner.MountedCenter;
            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(State == 0 ? owner.FargoSouls().GetLocalMousePosition() : Projectile.Center, 1200, true));

            if (Projectile.frameCounter++ >= 4 && Main.projFrames[Type] > 1)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            if (Projectile.ai[2] == 0)
            {
                //random scale, needs to be set numbers or else it causes chain drawing to rarely crash maybe???
                Projectile.scale *= Main.rand.NextFromList(0.9f, 0.95f, 1f, 1.05f, 1.1f);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.NPCDeath13 with { Pitch = 0.3f, Volume = 0.66f }, Projectile.Center);
                Projectile.ai[2] = 1;
            }

            Timer++;
            if (State == 0) //chained
            {
                if (Timer % 100 == 0 || Timer == 1)
                    RandomHoverMain = Main.rand.NextVector2Circular(80, 80);
                if (Timer % 30 == 0 || Timer == 1)
                    RandomHoverSide = Main.rand.NextVector2Circular(20, 20);

                float distance = Math.Min(320, owner.Distance(owner.FargoSouls().GetLocalMousePosition()));
                Vector2 desiredPos = owner.Center + (Vector2.Normalize(owner.FargoSouls().GetLocalMousePosition() - owner.Center) * distance) + RandomHoverMain + RandomHoverSide;

                if (target.Alive() && target.Distance(owner.FargoSouls().GetLocalMousePosition()) < 300) //small homing/auto assist effect
                    desiredPos = Vector2.Lerp(desiredPos, target.Hitbox.ClosestPointInRect(desiredPos), 0.5f);

                if (Timer % 100 < 50) //real hungries alternate between having high range and low range, this mimics that but less extreme
                    desiredPos = Vector2.Lerp(desiredPos, hand, 0.2f);

                float accel = 0.6f;
                float decel = 0.4f;
                float resistance = Projectile.velocity.Length() * accel / 20f;
                if (Projectile.Distance(desiredPos) > 25)
                    Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.position, desiredPos, Projectile.velocity, accel - resistance, decel + resistance);

                //further anti clumping
                foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI))
                {
                    if (p.Center.Distance(Projectile.Center) < 20)
                    {
                        if (Projectile.position.X < p.position.X)
                            Projectile.velocity.X -= 1f;
                        else Projectile.velocity.X += 1f;
                        if (Projectile.position.Y < p.position.Y)
                            Projectile.velocity.Y -= 1f;
                        else Projectile.velocity.Y += 1f;
                    }
                }
                Projectile.rotation = Projectile.DirectionTo(hand).ToRotation() - MathHelper.PiOver2;
                Projectile.spriteDirection = Math.Sign(hand.X - Projectile.position.X);

                if (Projectile.Center.Distance(owner.Center) > 600)
                    Timer += 480; //snap if too far

                if (Main.rand.NextBool(30))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 1.7f);
                    if (!Main.rand.NextBool(3))
                        d.noGravity = true;
                    else d.scale = 1.2f;
                }

                //release
                if (Timer >= 480 && Main.rand.NextBool(10))
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = 0.2f }, Projectile.Center);

                    if (target.Alive())
                    {
                        State = 1;
                        Timer = 0;
                        Projectile.velocity = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * 10;
                        Projectile.damage *= 2;
                        Projectile.penetrate = 3;
                        Projectile.usesIDStaticNPCImmunity = false;
                        Projectile.usesLocalNPCImmunity = true;
                        Projectile.localNPCHitCooldown = 10;
                        Projectile.netUpdate = true;
                        Projectile.tileCollide = true;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = 0.2f }, Projectile.Center);

                        Dust d = Dust.NewDustDirect(Projectile.Center, Projectile.width, Projectile.height, DustID.Blood, Scale: 1.7f);
                        if (!Main.rand.NextBool(3))
                            d.noGravity = true;
                        else d.scale = 1f;
                        d.velocity += Projectile.velocity / 2;

                        ChainDust();
                    }
                    else Projectile.Kill();
                }

                if (VerletChain == null || VerletChain.Count < ChainLength)
                {
                    VerletChain = new List<VerletSegment>(ChainLength);
                    for (int i = 0; i < ChainLength; i++)
                    {
                        VerletSegment segment = new(Projectile.Center + Vector2.UnitY * i);
                        VerletChain.Add(segment);
                    }

                    VerletChain[0].Locked = true;
                    VerletChain[VerletChain.Count - 1].Locked = true;
                }

                VerletChain[0].oldPosition = VerletChain[0].Position;
                VerletChain[0].Position = hand;
                VerletChain[VerletChain.Count - 1].oldPosition = VerletChain[VerletChain.Count - 1].Position;
                VerletChain[VerletChain.Count - 1].Position = Projectile.Center + Projectile.velocity;
                VerletChain = VerletSegment.VerletSimulation(VerletChain, 5, 1);
            }
            else //unchained
            {
                if (Timer > 20) Timer = 20;
                float desiredFlySpeedInPixelsPerFrame = 10 + Timer;
                const float amountOfFramesToLerpBy = 25; // minimum of 1, please keep in full numbers even though it's a float!
                if (target.Alive() && target.CanBeChasedBy(Projectile))
                {
                    Vector2 desiredVelocity = Projectile.SafeDirectionTo(target.Center) * desiredFlySpeedInPixelsPerFrame;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                }
                else Projectile.velocity *= 1.01f;
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 1.7f);
                d.velocity -= Projectile.velocity;
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale = 1.2f;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return base.OnTileCollide(oldVelocity);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            //reduced damage to targets behind walls like yoyos
            if (State == 0 && !Collision.CanHit(Projectile, target))
                modifiers.SourceDamage *= 0.75f;
        }

        public override void OnKill(int timeleft)
        {
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Scale: 2.5f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.velocity *= 2f;
                }
                else
                {
                    d.fadeIn = 1;
                    d.scale = 2f;
                }
                d.velocity += Projectile.velocity / 2;
            }

            if (State == 0)
                ChainDust();
        }

        public void ChainDust()
        {
            if (VerletChain != null)
            {
                for (int i = 0; i <= VerletChain.Count - 1; i++)
                {
                    Vector2 position = VerletChain[i].Position;
                    Dust d = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(5, 5), DustID.Blood, Alpha: 100, Scale: 1.7f);
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.scale = 2f;
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0 && owner.Alive() && VerletChain != null)
            {
                Texture2D chain = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/BossWeapons", "FleshHandHungryChain").Value;
                for (int i = 0; i <= VerletChain.Count - 1; i++)
                {
                    Vector2 position = VerletChain[i].Position;
                    float rotation = i == VerletChain.Count - 1 ? VerletChain[i].Position.AngleFrom(VerletChain[i - 1].Position) : VerletChain[i].Position.AngleTo(VerletChain[i + 1].Position);
                    Color light = Lighting.GetColor(position.ToTileCoordinates());
                    Vector2 scale = new(Projectile.scale);
                    Vector2 offset = Vector2.Zero;

                    if (i != VerletChain.Count - 1)
                    {
                        float height = chain.Height * Projectile.scale;
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i + 1].Position) - height;
                        if (i == 0)
                        {
                            scale.Y /= 1.5f;
                            offset = (emptyspace + height) / height * 12 * Vector2.UnitX.RotatedBy(rotation);
                        }
                        scale.Y *= ((emptyspace + height) / height) + .01f;
                    }
                    else
                    {
                        float height = chain.Height * Projectile.scale;
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i - 1].Position) - height;
                        scale.Y /= 1.5f;
                        offset = (emptyspace + height) / height * -12 * Vector2.UnitX.RotatedBy(rotation);
                        scale.Y *= ((emptyspace + height) / height) + .01f;
                    }

                    SpriteEffects pulse = i % 2 == 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                    if (Projectile.timeLeft % 30 < 15)
                        pulse = i % 2 == 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                    Main.EntitySpriteDraw(chain, position + offset - Main.screenPosition, null, light, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, pulse);
                }
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}