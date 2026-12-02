 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Patreon.BallisticBanana;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class DynamiteSquirrel : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.DynamiteSquirrel.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 9;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = Projectile.height = 30;
            Projectile.aiStyle = ProjAIStyleID.CommonFollow;
            AIType = ProjectileID.FlinxMinion;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;

            Projectile.minionSlots = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        private float realFrameCounter;
        private int realFrame;
        private bool Latched;
        private int FrameX;
        ref float AttackTimer => ref Projectile.ai[0];
        ref float StuckNPC => ref Projectile.ai[1];
        ref float LatchOffset => ref Projectile.ai[2];
        public bool CanExplode;
        public float ExplosionTimer;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(realFrame);
            writer.Write(realFrameCounter);
            writer.Write(Latched);
            writer.Write(FrameX);
            writer.Write(ExplosionTimer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            realFrame = reader.ReadInt32();
            realFrameCounter = reader.ReadSingle();
            Latched = reader.ReadBoolean();
            FrameX = reader.ReadInt32();
            ExplosionTimer = reader.Read();
        }
        public override bool MinionContactDamage() => (!Latched || CanExplode) || base.MinionContactDamage();
        public override void OnSpawn(IEntitySource source)
        {
            FrameX = Main.rand.NextBool() ? 1 : 0;
        }
        public override bool PreAI()
        {
            if (Latched)
            {
                Player player = Main.player[Projectile.owner];
                int npc = (int)StuckNPC;
                Projectile.ignoreWater = true;
                Projectile.tileCollide = false;
                if (Main.npc[npc].Alive() && Main.npc[npc].CanBeChasedBy(Projectile))
                {
                    Projectile.Center = Main.npc[npc].Center - Projectile.velocity - new Vector2(LatchOffset, 0).RotatedBy(Projectile.velocity.ToRotation());
                    Projectile.gfxOffY = Main.npc[npc].gfxOffY;
                    Projectile.rotation = Projectile.rotation.AngleTowards(Projectile.velocity.ToRotation() + (-Projectile.direction > 0 ? -MathHelper.Pi : MathHelper.TwoPi), 0.1f);
                    Vector2 trueCenter = Projectile.Center + Projectile.velocity;

                    //rather than static iframes or balancing off low base dmg, hitrate decreases per minion stuck in an enemy
                    //this should help it be less predatory with flat tag while also not being terrible at low slot counts (nudge nudge mushroom boi)
                    //slightly meaner than normal since this doesnt affect explosion timer
                    int minioncount = Main.projectile.Where(p => p.active && p.type == Projectile.type && p.ai[1] == StuckNPC && p.owner == player.whoAmI).Count();
                    int attackCD = 10 + (4 * minioncount);

                    if (AttackTimer++ > attackCD)
                    {
                        AttackTimer = Main.rand.Next(-2, 3) * minioncount;
                        Vector2 pos = trueCenter + ((Main.npc[npc].Center - trueCenter) / 2);
                        FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), Main.npc[npc].Center, Vector2.Zero, ModContent.ProjectileType<SquirrelScratch>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai1: npc);

                        Vector2 pawpos = -Projectile.direction > 0 ? (trueCenter + (Vector2.One * 12).RotatedBy(Projectile.rotation - MathHelper.Pi)) : trueCenter + (Vector2.One * 12).RotatedBy(Projectile.rotation + MathHelper.Pi + MathHelper.PiOver2);
                        SoundEngine.PlaySound(SoundID.Item169 with { Pitch = 0.6f }, pawpos);
                        for (int i = 0; i < 10; i++)
                        {
                            Dust d = Dust.NewDustPerfect(pawpos + Projectile.velocity / 10, DustID.Smoke);
                            d.velocity -= Projectile.velocity / Main.rand.Next(8, 13);
                            d.noGravity = true;
                        }

                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = pawpos,
                            Velocity = -Projectile.velocity / Main.rand.Next(8, 13) + Main.rand.NextVector2Circular(2, 2),
                            DrawColor = Color.Black,
                            Scale = new(0.5f),
                            Lifetime = 30,
                            Rotation = Main.rand.NextFloat(-1f, 1f)
                        });
                    }

                    if (++ExplosionTimer >= 420)
                    {
                        if (ExplosionTimer == 420 && !Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite, Projectile.Center);
                            for (int i = 0; i < 4; i++)
                            {
                                Vector2 vel = Vector2.One.RotatedBy(MathHelper.TwoPi / 4 * i) / 2;
                                Gore g = Gore.NewGoreDirect(Projectile.GetSource_FromThis(), Projectile.position + Projectile.velocity, vel, Main.rand.Next(61, 64), 0.7f);
                            }
                        }

                        Dust d = Dust.NewDustPerfect(trueCenter - Projectile.velocity / 3, DustID.Torch, Scale: Projectile.scale);
                        d.velocity.Y -= 3;
                        d.noGravity = true;
                    }
                    else if (Projectile.GetGlobalProjectile<DragonMinionGlobalProjectile>().DragonBuffTime > 0)
                    {
                        //dumbass fucking joke theyre on fire so they blow up faster fuck my life
                        ExplosionTimer = 420;
                    }
                    if (ExplosionTimer == 590 && !Main.dedServ)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_KoboldFlyerChargeScream with { Pitch = 0.5f }, trueCenter);
                    }
                    if (ExplosionTimer >= 600)
                    {
                        CanExplode = true;
                        Projectile.Kill();
                    }
                }
                else Detach();

                foreach (NPC newtarget in Main.ActiveNPCs)
                {
                    if (newtarget.Alive() && newtarget.whoAmI == player.MinionAttackTargetNPC && npc != newtarget.whoAmI)
                    {
                        Detach();
                        break;
                    }
                }

                return false;
            }

            return base.PreAI();
        }

        public void Detach()
        {
            Latched = false;
            AttackTimer = StuckNPC = LatchOffset = 0; //reset for vanilla ai
            Projectile.velocity = new(Main.rand.NextFloat(-5f, 5f), -Main.rand.NextFloat(8f, 12f));
            Projectile.netUpdate = true;
        }

        public override void PostAI()
        {
            Player player = Main.player[Projectile.owner];

            if (!Latched)
            {
                if (Projectile.ai[0] != 0) //flying
                {
                    if (Math.Abs(Projectile.velocity.X) > 1)
                        Projectile.direction = Projectile.velocity.X.NonZeroSign();

                    Dust d = Dust.NewDustDirect(new Vector2(Projectile.position.X + (Projectile.width / 2) - 4f, Projectile.position.Y + (Projectile.height / 2) - 4f) - Projectile.velocity, 10, 10, Main.rand.NextBool(4) ? DustID.Smoke : DustID.Torch, (0f - Projectile.velocity.X) * 0.5f, Projectile.velocity.Y * 0.5f, Scale: 1.3f);
                    d.velocity *= 0.2f;
                    d.velocity.Y -= 0.2f;
                    d.noGravity = true;
                    d.noLight = true;
                    Projectile.rotation = Projectile.velocity.ToRotation() + (-Projectile.direction > 0 ? -MathHelper.Pi : MathHelper.TwoPi);
                }
                else Projectile.rotation = 0;

                if (ExplosionTimer > 0 && ExplosionTimer < 420)
                    ExplosionTimer--;
                else if (ExplosionTimer >= 420) //if the fuse is lit its too late
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center - (Vector2.UnitY * 8).RotatedBy(Projectile.rotation), DustID.Torch, Scale: Projectile.scale);
                    d.velocity.Y -= 3;
                    d.noGravity = true;
                    if (++ExplosionTimer >= 600)
                    {
                        CanExplode = true;
                        Projectile.Kill();
                    }
                }
            }
            Projectile.spriteDirection = -Projectile.direction;

            if (!player.Alive()) player.FargoSouls().SquirrelMinion = false;
            if (player.FargoSouls().SquirrelMinion) Projectile.timeLeft = 2;

            //jump if grounded and very close to enemies (grounded velocity is always +0.4f from vanilla gravity)
            if (Projectile.velocity.Y == 0.4f && !Latched)
            {
                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 16 * 3, true));
                if (n != null && n.CanBeChasedBy(Projectile))
                {
                    //force flinx ai to jump. yes this is what vanilla does to make it jump
                    Vector2 vector = n.Center;
                    float dist = (vector.Y - Projectile.Center.Y) * -1;
                    if (dist < 60f) Projectile.velocity.Y = -6f;
                    else if (dist < 80f) Projectile.velocity.Y = -7f;
                    else if (dist < 100f) Projectile.velocity.Y = -8f;
                    else if (dist < 120f) Projectile.velocity.Y = -9f;
                    else if (dist < 140f) Projectile.velocity.Y = -10f;
                    else if (dist < 160f) Projectile.velocity.Y = -11f;
                    else if (dist < 190f) Projectile.velocity.Y = -12f;
                    else if (dist < 210f) Projectile.velocity.Y = -13f;
                    else if (dist < 270f) Projectile.velocity.Y = -14f;
                    else if (dist < 310f) Projectile.velocity.Y = -15f;
                    else Projectile.velocity.Y = -16f;
                }
            }

            if (Projectile.velocity.X == 0 && Projectile.velocity.Y == 0.4f && !Latched) //grounded
            {
                if (Projectile.velocity.X == 0)
                    realFrame = 0;
            }
            else if (!Latched) //running
            {
                realFrameCounter += Math.Abs(Projectile.velocity.X);
                if (realFrameCounter > 6)
                {
                    realFrameCounter = 0;
                    realFrame += 1;
                }

                if (realFrame < 1 || realFrame >= 5)
                    realFrame = 1;
            }
            else //scritching
            {
                if (realFrameCounter++ > 3)
                {
                    realFrameCounter = 0;
                    realFrame += 1;
                }

                if (realFrame < 5 || realFrame >= Main.projFrames[Type])
                    realFrame = 5;
            }

            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                if (Projectile.localAI[2]++ >= 10)
                {
                    Projectile.ai[0] = 1; //tell it to begin flying bc its stuck in tiles
                    Projectile.localAI[2] = 0;
                }
            }

            Projectile.frame = realFrame;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (!Latched && Projectile.ai[0] != 1 && target.CanBeChasedBy(Projectile))
            {
                if (target.whoAmI == player.MinionAttackTargetNPC || !player.HasMinionAttackTargetNPC)
                {
                    Latched = true;
                    AttackTimer = 0;
                    StuckNPC = target.whoAmI;
                    LatchOffset = ((target.width + target.height) / 2) * Main.rand.NextFloat(0.3f, 0.7f);
                    Projectile.velocity = Main.npc[target.whoAmI].Center - Projectile.Center;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Projectile.velocity.Y -= 6f;
                }
            }
        }

        public override bool? CanHitNPC(NPC target)
        {
            return target.CanBeChasedBy(Projectile) || CanExplode ? base.CanHitNPC(target) : false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = Projectile.shouldFallThrough;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnKill(int timeLeft)
        {
            if (CanExplode)
            {
                //latch ai is weird with position so this has to be done
                Vector2 truePosition = Projectile.position + Projectile.velocity;
                Vector2 trueCenter = Projectile.Center + Projectile.velocity;

                for (int k = 0; k < 20; k++)
                {
                    int d = Dust.NewDust(truePosition, Projectile.width, Projectile.height, DustID.Blood, 0, -1f);
                    Main.dust[d].scale += 0.5f;
                }

                if (!Main.dedServ)
                {
                    Gore g = Gore.NewGoreDirect(Projectile.GetSource_FromThis(), trueCenter, Main.rand.NextVector2Circular(12, 12), FrameX == 1 ? 897 : 433, Projectile.scale);
                    g.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
                }

                Projectile.Resize(128, 128);
                truePosition = Projectile.position + Projectile.velocity; //recenter these
                trueCenter = Projectile.Center + Projectile.velocity;

                Projectile.damage *= 8;
                if (Projectile.owner == Main.myPlayer)
                    Projectile.Damage();

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath1, trueCenter);
                    SoundEngine.PlaySound(SoundID.Item110, trueCenter);
                }

                for (int i = 0; i < 10; i++)
                {
                    int dust = Dust.NewDust(truePosition, Projectile.width, Projectile.height, DustID.Torch, Alpha: 100, Scale: 2.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 5f;
                    dust = Dust.NewDust(truePosition, Projectile.width, Projectile.height, DustID.Torch, Alpha: 100);
                    Main.dust[dust].velocity *= 3f;
                }

                for (int j = 0; j < 4; j++)
                {
                    int gore = Gore.NewGore(Projectile.GetSource_FromThis(), trueCenter, default, Main.rand.Next(61, 64));
                    Main.gore[gore].velocity *= 0.4f;
                    Main.gore[gore].velocity += new Vector2(1f, 1f).RotatedBy(MathHelper.TwoPi / 4 * j);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = texture.Frame(2, Main.projFrames[Type], FrameX, Projectile.frame);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color c = lightColor;
            if (Latched && ExplosionTimer > 480)
            {
                float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
                c = Color.Lerp(Color.White, Color.Orange, (ExplosionTimer - 480) / 120) * lightLevel;
                c.A = 255;
            }
            Main.EntitySpriteDraw(texture, Projectile.GetDrawPosition(), rectangle, Projectile.GetAlpha(c), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }


    //invisible projectile just to register damage
    public class SquirrelScratch : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.SummonTagDamageMultiplier[Type] = 0.75f;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.timeLeft = 1;
            Projectile.friendly = true;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Main.player[Projectile.owner].HorizontalDirectionTo(target.Center).NonZeroSign();
        }
    }
}