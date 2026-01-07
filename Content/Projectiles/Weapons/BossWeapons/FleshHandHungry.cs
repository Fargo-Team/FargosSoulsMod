using System;
using System.IO;
using System.Linq;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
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
            Main.projFrames[Type] = 6;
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

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Pitch = 0.3f, Volume = 0.66f}, Projectile.Center);

            //random scale, needs to be set numbers or else it causes chain drawing to rarely crash
            Projectile.scale *= Main.rand.NextFromList(0.9f, 0.95f, 1f, 1.05f, 1.1f);
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.whoAmI == Main.myPlayer)
                mousePos = Main.MouseWorld;
            Vector2 hand = owner.HandPosition != null ? (Vector2)owner.HandPosition : owner.MountedCenter;
            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(State == 0 ? mousePos : Projectile.Center, 1200, true));

            if (Projectile.frameCounter++ >= 4 && Main.projFrames[Type] > 1)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            Timer++;
            if (State == 0) //chained
            {
                if (Timer % 100 == 0 || Timer == 1)
                    RandomHoverMain = Main.rand.NextVector2Circular(80, 80);
                if (Timer % 30 == 0 || Timer == 1)
                    RandomHoverSide = Main.rand.NextVector2Circular(20, 20);

                float distance = Math.Min(320, owner.Distance(mousePos));
                Vector2 desiredPos = owner.Center + (Vector2.Normalize(mousePos - owner.Center) * distance) + RandomHoverMain + RandomHoverSide;

                if (target.Alive() && target.Distance(mousePos) < 300) //small homing/auto assist effect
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

                if (Projectile.Center.Distance(owner.Center) > 1000)
                    Projectile.Center = owner.Center;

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
            }
            else //unchained
            {
                if (Timer > 20) Timer = 20;
                float desiredFlySpeedInPixelsPerFrame = 10 + Timer;
                const float amountOfFramesToLerpBy = 25; // minimum of 1, please keep in full numbers even though it's a float!
                if (target.Alive())
                {
                    Vector2 desiredVelocity = Projectile.SafeDirectionTo(target.Center) * desiredFlySpeedInPixelsPerFrame;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                }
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
            Main.player[Projectile.owner].usedAegisFruit = false;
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
            Player owner = Main.player[Projectile.owner];
            Vector2 hand = owner.HandPosition != null ? (Vector2)owner.HandPosition : owner.MountedCenter;
            for (int i = 0; i < Projectile.Distance(hand); i += (int)(TextureAssets.Chain12.Value.Height * Projectile.scale))
            {
                Vector2 pos = Projectile.Center + new Vector2(i, 0).RotatedBy(Projectile.AngleTo(hand));
                Dust d = Dust.NewDustPerfect(pos + Main.rand.NextVector2Circular(5, 5), DustID.Blood, Alpha: 100, Scale: 1.7f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale = 2f;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0 && owner.Alive() && owner.HandPosition.HasValue)
            {
                Vector2 hand = owner.HandPosition.Value;
                Texture2D chain = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/BossWeapons", "FleshHandHungryChain").Value;
                float scale = Projectile.scale;
                for (int i = 0; i < Projectile.Distance(hand); i += (int)(chain.Height * scale))
                {
                    Vector2 pos = Projectile.Center + new Vector2(i, 0).RotatedBy(Projectile.AngleTo(hand));
                    Color light = Lighting.GetColor(pos.ToTileCoordinates());
                    Main.EntitySpriteDraw(chain, pos - Main.screenPosition, null, light, Projectile.AngleTo(hand) + MathHelper.PiOver2, chain.Size() / 2, scale, SpriteEffects.None);
                }
            }
            
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}