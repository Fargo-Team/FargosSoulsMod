using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class RegurgitatorEye : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/SwarmWeapons", Name);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NoLiquidDistortion[Type] = true;
            Main.projFrames[Type] = 8;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public override bool? CanDamage() => false;
        ref float Timer => ref Projectile.ai[2];
        ref float IdleMovementTimer => ref Projectile.localAI[0];
        public bool LaserShot;

        public List<VerletSegment> VerletChain1;
        public List<VerletSegment> VerletChain2;
        public List<VerletSegment> VerletChain3;
        public const int ChainLength = 10;
        public Vector2 HoverOffset;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(LaserShot);
            writer.WriteVector2(HoverOffset);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            LaserShot = reader.ReadBoolean();
            HoverOffset = reader.ReadVector2();
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath12 with { Pitch = -0.3f, MaxInstances = 6}, Projectile.Center);
            Timer = -15;

            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Scale: 2.5f);
                d.velocity.Y += Main.rand.NextFloat(2, 10) * (Projectile.ai[0] == 0 ? -1 : 1);
                d.velocity.X *= 1.5f;
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.velocity *= 2f;
                }
                else
                {
                    d.fadeIn = 2;
                    d.scale = 2f;
                }
                d.velocity += Projectile.velocity / 2;
            }
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.Alive() || player.ownedProjectileCounts[ModContent.ProjectileType<RegurgitatorHeld>()] < 1)
                Projectile.Kill();
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter, true);

            Projectile.timeLeft = 2;
            bool topEye = Projectile.ai[0] == 0;
            Projectile regurg = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], ModContent.ProjectileType<RegurgitatorHeld>());
            Vector2 regurgpos = regurg == null ? player.Center : regurg.Center + regurg.velocity + new Vector2(22, player.direction * 22).RotatedBy(regurg.rotation);
            Vector2 idlePos = pcenter + (topEye ? new Vector2(0, -128) : new Vector2(0, 128)) + HoverOffset;

            if (player.channel && regurg != null && regurg.ai[0] >= 0)
            {
                if (IdleMovementTimer < 0)
                    IdleMovementTimer = 30; //go back to peering immediately
                Timer += player.FargoSouls().CachedAttackSpeed;
                IdleMovementTimer++;
            }
            else
            {
                Timer = 0;
                LaserShot = false;
                if (IdleMovementTimer > 0)
                {
                    IdleMovementTimer = 0;
                    HoverOffset = Vector2.Zero;
                    Projectile.netUpdate = true;
                }
                IdleMovementTimer--;
            }

            if (Main.rand.NextBool(30))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 1.7f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale = 1.2f;
            }

            //let's take a look...
            foreach (NPC target in Main.npc.Where(target => target.CanBeChasedBy(Projectile) && target.Distance(Projectile.Center) < 1000))
            {
                float rotgoal = Projectile.SafeDirectionTo(target.Center).ToRotation(); //if its being looked at enough
                if (Projectile.rotation <= rotgoal + 0.2 && Projectile.rotation >= rotgoal - 0.2)
                {
                    if (IdleMovementTimer > 30 && Main.rand.NextBool(5))
                    {
                        IdleMovementTimer = 0;
                        HoverOffset = Vector2.Normalize(Projectile.SafeDirectionTo(target.Center)) * 80 + Main.rand.NextVector2Circular(32, 32);
                        Projectile.netUpdate = true;
                    }
                    break;
                }
            }
            if (IdleMovementTimer > 60 && Main.rand.NextBool(5)) //not taking a look
            {
                IdleMovementTimer = 0;
                HoverOffset = Main.rand.NextVector2Circular(32, 32);
                Projectile.netUpdate = true;
            }

            float distance = Vector2.Distance(Projectile.Center, idlePos);
            if (distance > 1000) //teleport when out of range
                Projectile.Center = idlePos;
            Vector2 dist = idlePos - Projectile.Center;
            if (distance < 1f)
                Projectile.velocity *= 0.5f;
            if (dist != Vector2.Zero)
            {
                if (dist.Length() < 1f)
                    Projectile.velocity = dist;
                else Projectile.velocity = dist * 0.25f;
            }

            Projectile.position.X = (int)Projectile.position.X;
            Projectile.position.Y = (int)Projectile.position.Y;
            float scalelerp = Main.mouseTextColor / 200f - 0.35f;
            Projectile.scale = (scalelerp * 0.2f) + 0.95f;

            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.spriteDirection = Projectile.direction = Projectile.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
                Projectile.rotation = Projectile.DirectionTo(Main.MouseWorld).ToRotation();

                if (regurg != null && Timer >= 10) //checks if player can shoot etc
                {
                    Timer = 0;
                    LaserShot = true;
                    //need to consume half as much since theres two eyes
                    bool mana = player.CheckMana(player.HeldItem, player.GetManaCost(player.HeldItem) / 2, pay: true);
                    if (mana)
                    {
                        Vector2 vel = Vector2.Normalize(Projectile.rotation.ToRotationVector2()) * player.HeldItem.shootSpeed;
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center + vel, vel, ModContent.ProjectileType<RegurgitatorLaser>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

                        //dust
                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 dvel = vel.RotatedByRandom(MathHelper.Pi / 20) * Main.rand.NextFloat(0.4f, 0.6f);
                            Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5) + (dvel * 2), DustID.RedTorch, Alpha: 100, Scale: 2);
                            d.noGravity = true;
                            d.velocity = dvel + player.velocity;
                        }
                    }
                    else
                    {
                        regurg.Kill();
                        Projectile.Kill();
                    }
                }
            }

            if (Projectile.frameCounter++ >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % (Main.projFrames[Type] / 2);
            }

            //6 verlets ohmy
            for (int b = -1; b <= 1; b++)
            {
                List<VerletSegment> list = b == -1 ? VerletChain1 : b == 0 ? VerletChain2 : VerletChain3;
                Vector2 chainConnectPos = Projectile.Center + Projectile.velocity + new Vector2(b * 20, (Math.Abs(b) * -20) + 20).RotatedBy(Projectile.rotation + MathHelper.PiOver2);
                if (list == null || list.Count < ChainLength)
                {
                    list = new List<VerletSegment>(ChainLength);
                    for (int i = 0; i < ChainLength; i++)
                    {
                        VerletSegment segment = new(chainConnectPos + Vector2.UnitY * i);
                        list.Add(segment);
                    }

                    list[0].Locked = true;
                    list[list.Count - 1].Locked = true;
                }

                list[0].oldPosition = list[0].Position;
                list[0].Position = regurgpos;
                list[list.Count - 1].oldPosition = list[list.Count - 1].Position;
                list[list.Count - 1].Position = chainConnectPos;
                Vector2 gravity = (Vector2.UnitX * -6).RotatedBy(Projectile.rotation);
                list = VerletSegment.VerletSimulation(list, 5, 5, gravity);

                if (b == -1) VerletChain1 = list;
                else if (b == 0) VerletChain2 = list;
                else VerletChain3 = list;
            }

            Lighting.AddLight(Projectile.Center, 1, 0, 0);
        }

        public override void OnKill(int timeLeft)
        {
            Player owner = Main.player[Projectile.owner];
            for (int b = -1; b <= 1; b++)
            {
                List<VerletSegment> list = b == -1 ? VerletChain1 : b == 0 ? VerletChain2 : VerletChain3;
                if (list != null && owner.Alive())
                {
                    for (int i = 0; i <= list.Count - 1; i++)
                    {
                        Vector2 position = list[i].Position;
                        Dust d = Dust.NewDustPerfect(position + Main.rand.NextVector2Circular(5, 5), DustID.Blood, Alpha: 100, Scale: 1.7f);
                        if (!Main.rand.NextBool(3))
                        {
                            d.noGravity = true;
                            d.scale = 2f;
                        }
                    }
                }
            }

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
            SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = -0.1f }, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.Alive())
            {
                Texture2D chain = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/SwarmWeapons", "RegurgitatorEyeChain").Value;
                for (int b = -1; b <= 1; b++)
                {
                    List<VerletSegment> list = b == -1 ? VerletChain1 : b == 0 ? VerletChain2 : VerletChain3;
                    if (list != null)
                    {
                        for (int i = 0; i <= list.Count - 1; i++)
                        {
                            Vector2 position = list[i].Position;
                            float rotation = i == list.Count - 1 ? list[i].Position.AngleFrom(list[i - 1].Position) : list[i].Position.AngleTo(list[i + 1].Position);
                            Color light = Lighting.GetColor(position.ToTileCoordinates());
                            Vector2 scale = new(Projectile.scale);
                            Vector2 offset = Vector2.Zero;

                            if (i != list.Count - 1)
                            {
                                float height = chain.Height * Projectile.scale;
                                float emptyspace = list[i].Position.Distance(list[i + 1].Position) - height;
                                if (i == 0)
                                    offset = (emptyspace + height) / height * 16 * Vector2.UnitX.RotatedBy(rotation);
                                scale.Y *= (emptyspace + height) / height + .05f;
                            }
                            else
                            {
                                float height = chain.Height * Projectile.scale;
                                float emptyspace = list[i].Position.Distance(list[i - 1].Position) - height;
                                //offset = (emptyspace + height) / height * -16 * Vector2.UnitX.RotatedBy(rotation);
                                scale.Y *= (emptyspace + height) / height + .05f;
                            }

                            SpriteEffects pulse = i % 2 == 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                            if (Main.GameUpdateCount % 30 < 15)
                                pulse = i % 2 == 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                            Main.EntitySpriteDraw(chain, position + offset - Main.screenPosition, null, light, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, pulse);
                        }
                    }
                }
            }

            int frame = (owner != null && owner.channel && (Timer >= 10 || (Timer < 4 && LaserShot))) ? Projectile.frame + 4 : Projectile.frame;
            Texture2D t = TextureAssets.Projectile[Type].Value;
            int sizeY = t.Height / Main.projFrames[Type];
            int frameY = frame * sizeY;
            Rectangle rectangle = new(0, frameY, t.Width, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}