using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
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

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class RockslideRock : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.RockslideRock.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        ref float Timer => ref Projectile.ai[0];
        ref float Strength => ref Projectile.ai[1];
        ref float State => ref Projectile.ai[2];
        public Vector2 mousePos;
        public int HitPauseTimer;
        public int HitPauseTarget;
        public int PostHitTimer;
        public int KillTimer;
        public int StoredDamageBuff;
        public int ScaleLerpTimer;
        public int GlowTimer;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(mousePos);
            writer.Write(HitPauseTimer);
            writer.Write(HitPauseTarget);
            writer.Write(PostHitTimer);
            writer.Write(KillTimer);
            writer.Write(StoredDamageBuff);
            writer.Write(ScaleLerpTimer);
            writer.Write(GlowTimer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            mousePos = reader.ReadVector2();
            HitPauseTimer = reader.ReadInt32();
            HitPauseTarget = reader.ReadInt32();
            PostHitTimer = reader.ReadInt32();
            KillTimer = reader.ReadInt32();
            StoredDamageBuff = reader.ReadInt32();
            ScaleLerpTimer = reader.ReadInt32();
            GlowTimer = reader.ReadInt32();
        }
        public override bool? CanDamage() => (State == 1 && Projectile.penetrate == 1 && Strength > 2) ? false : base.CanDamage();
        public override void OnSpawn(IEntitySource source)
        {
            Timer = -30;
            Strength = 1;
            SoundEngine.PlaySound(SoundID.Item69, Projectile.Center);
            PostHitTimer = 61;
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner == null || !owner.Alive())
            {
                Projectile.Kill();
                return;
            }
            Projectile book = Main.projectile.FirstOrDefault(book => book.active && book.type == ModContent.ProjectileType<RockslideHeld>() && book.ai[2] == 0 && book.owner == owner.whoAmI, null);
            if (Projectile.alpha > 0)
                Projectile.alpha -= 9;
            Projectile.frame = (int)Strength - 1;

            if (owner.channel && State == 0 && book != null)
            {
                Projectile.rotation += 0.02f * (Strength / 2) * owner.direction;
                Projectile.timeLeft = 2;
                float yMin = 120;
                float yMax = 240;
                Vector2 pos = book.Center + new Vector2(-6 * book.spriteDirection, -MathHelper.Lerp(yMin, yMax, (Strength - 1) / 4f));
                Timer += owner.FargoSouls().CachedAttackSpeed;

                //we want this to be a little swingily and out of control
                float speedmod = 2 - (Strength / 5);
                float accel = 1f * speedmod;
                float decel = 0.75f * speedmod;
                float resistance = Projectile.velocity.Length() * accel / (20f * speedmod);
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, pos, Projectile.velocity, accel - resistance, decel + resistance);

                if (Projectile.velocity == Vector2.Zero) //fix it randomly freezing in place
                    Projectile.velocity = Main.rand.NextVector2CircularEdge(1, 1);

                if (Timer >= 60 && Strength < 5 && owner.CheckMana(owner.HeldItem, pay: true))
                {
                    if (!Main.dedServ)
                    {
                        if (Strength == 4)
                        {
                            SoundEngine.PlaySound(SoundID.Item89 with { Pitch = -0.5f }, owner.Center);
                            SoundEngine.PlaySound(SoundID.Item151 with { Pitch = 0.5f }, owner.Center);
                        }
                        else SoundEngine.PlaySound(SoundID.Item69 with { Pitch = 0.2f * Strength }, Projectile.Center);
                    }

                    Timer = 0;
                    Strength += 1;
                    Projectile.Resize((int)(64 + (32 * Strength)), (int)(64 + (32 * Strength)));
                    Projectile.position.Y -= Math.Abs(MathHelper.Lerp(yMin, yMax, (Strength) / 4f) - MathHelper.Lerp(yMin, yMax, (Strength - 1) / 4f));
                    ScaleLerpTimer = 5;
                }

                if (ScaleLerpTimer > 0)
                {
                    Projectile.scale = MathHelper.Lerp(1, 1.15f, ScaleLerpTimer / 5f);
                    ScaleLerpTimer--;
                }

                if (Strength == 5)
                {
                    if (GlowTimer < 60)
                        GlowTimer++;
                    float mult = MathHelper.Lerp(0, 1, GlowTimer / 60f);
                    Lighting.AddLight(Projectile.Center, Color.Orange.ToVector3() * mult);
                }
            }
            else //launched
            {
                if (State == 0) //set launch stats
                {
                    if (owner.CheckMana(owner.HeldItem, pay: true))
                    {
                        State = 1;
                        ScaleLerpTimer = GlowTimer = 0;
                        Projectile.localNPCHitCooldown = 5;
                        Projectile.ResetLocalNPCHitImmunity();
                        Projectile.penetrate = (int)Strength * 3;
                        Projectile.timeLeft = 600;
                        Projectile.alpha = 0;

                        if (Projectile.owner == Main.myPlayer)
                        {
                            FargoSoulsPlayer.SyncLocalMousePosition(-1, Main.myPlayer);
                        }
                        StoredDamageBuff = (int)Strength * 10;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown with { Pitch = (-0.2f * Strength) + 0.2f }, Projectile.Center);
                        Projectile.velocity = Projectile.Center.DirectionTo(owner.FargoSouls().GetLocalMousePosition()) * owner.HeldItem.shootSpeed;
                        if (book != null)
                            book.ai[0] = owner.itemAnimationMax + 1;
                        else owner.SetDummyItemTime(owner.itemAnimationMax);
                    }
                    else
                    {
                        Projectile.Kill();
                        book?.Kill();
                    }
                }
                else
                {
                    Projectile.aiStyle = ProjAIStyleID.GroundProjectile;

                    //only regain tile collision once it has been outside tiles
                    if (!Projectile.tileCollide && !Collision.SolidTiles(Projectile.position, Projectile.width, Projectile.height))
                        Projectile.tileCollide = true;

                    //hit-lag effect to make it linger on top of enemies for longer
                    if (HitPauseTimer > 0)
                    {
                        HitPauseTimer--;
                        Projectile.position = Projectile.oldPosition;
                        if (Main.npc[HitPauseTarget] != null && Main.npc[HitPauseTarget].Alive())
                        {
                            Projectile.position += Main.npc[HitPauseTarget].position - Main.npc[HitPauseTarget].oldPosition;
                        }
                    }
                    else if (PostHitTimer <= 60)
                    {
                        PostHitTimer--;
                        if (PostHitTimer < 50)
                        {
                            GlowTimer = Math.Abs(PostHitTimer - 60);
                            Projectile.rotation += Projectile.velocity.X * (0.005f * Strength);
                            Projectile.aiStyle = -1;
                            Projectile.velocity *= 0.95f;

                            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, Alpha: 100, Scale: Main.rand.NextFloat(0.75f, 1.5f) * Strength / 2);
                            d.velocity *= 5;
                            d.velocity += Projectile.velocity;
                            d.noGravity = true;

                            if (PostHitTimer <= 0)
                                Projectile.Kill();
                        }
                    }
                    else if (Projectile.velocity.Length() < 8)
                    {
                        if (KillTimer++ >= 60)
                            Projectile.Kill();
                    }

                    if (Projectile.aiStyle == ProjAIStyleID.GroundProjectile)
                        Projectile.rotation -= Projectile.velocity.X * (0.016f * Strength); //rotate less
                }
            }
        }

        public override bool? CanCutTiles() => State == 0 ? false : null;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return FargoSoulsUtil.CircularHitboxCollision(Projectile.Center, projHitbox.Width / 2, targetHitbox);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if ((Projectile.velocity.X != oldVelocity.X && Math.Abs(oldVelocity.X) > 3f) || (Projectile.velocity.Y != oldVelocity.Y && Math.Abs(oldVelocity.Y) > 3f))
            {
                for (int n = 0; n < 10; n++)
                {
                    Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                }

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
                }

                Point scanAreaStart = Projectile.TopLeft.ToTileCoordinates();
                Point scanAreaEnd = Projectile.BottomRight.ToTileCoordinates();
                Projectile.CreateImpactExplosion(2, Projectile.Center, ref scanAreaStart, ref scanAreaEnd, Projectile.width, out bool causedShockwaves);
                Projectile.CreateImpactExplosion2_FlailTileCollision(Projectile.Center, causedShockwaves, Projectile.velocity);

                for (int i = 0; i < 10; i++)
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2), DustID.GoldFlame, Main.rand.NextVector2Circular(3f, 3f));
                    dust.scale = 0.6f;
                    if (i < 5)
                    {
                        dust.noGravity = true;
                        dust.scale = 1.8f;
                    }
                }

                if (Strength >= 5 && Main.LocalPlayer.active && Main.LocalPlayer.Distance(Projectile.Center) < 1600)
                    CameraSystem.StartScreenshake(Projectile.Center, 2, 10);


                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X / 1.5f;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y / 1.5f;
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            //rather than a damage mult, extra charge adds flat dmg that deteriorates on hit
            //most damage from full charge comes from additional pierces and solar rocks
            //deterioration is to help the first few hits be the most important so its not bad on moving bosses
            if (modifiers.GetDamage(Projectile.damage, false) > 2)
            {
                modifiers.FlatBonusDamage += StoredDamageBuff;
                if (StoredDamageBuff > 0)
                    StoredDamageBuff -= 10;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (State == 1)
            {
                if (target.life > hit.Damage)
                {
                    if (Strength > 2)
                        PostHitTimer = 50;
                    if (Projectile.penetrate > 1)
                    {
                        HitPauseTimer = Strength < 4 ? 3 : 4;
                        HitPauseTarget = target.whoAmI;
                        Projectile.netUpdate = true;
                    }
                }
                else if (Projectile.velocity.Length() > 3)
                    Projectile.penetrate++;
            }

            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.5f }, Projectile.Center);
            for (int i = 0; i < 5 * Strength; i++)
            {
                Vector2 pos = target.Center + (Main.rand.NextVector2Circular(5, 5) * Strength);
                int type = Main.rand.NextBool(3) ? DustID.GoldFlame : DustID.Lihzahrd;
                Dust d = Dust.NewDustPerfect(pos, type, Alpha: Main.rand.Next(0, 100), Scale: 1f + (0.2f * Strength));
                d.noGravity = true;
                d.velocity -= Projectile.velocity.RotatedByRandom(MathHelper.PiOver4) / (2f + (6f - Strength) / 3);
                d.velocity *= Main.rand.NextFloat(0.5f, 1.5f);
                if (Main.rand.NextBool(3))
                {
                    d.noGravity = false;
                    d.scale *= 0.6f;
                }
            }

            //ticks spectre-specific softcaps twice
            Player owner = Main.player[Projectile.owner];
            if (owner != null && owner.Alive())
            {
                if (owner.ghostHurt && owner.ghostDmg <= 1500)
                    owner.ghostDmg += Projectile.damage;
                else if (owner.ghostHeal && target.canGhostHeal)
                {
                    float mult = 0.2f - (Projectile.numHits * 0.05f);
                    if (mult > 0)
                    {
                        float heal = Projectile.damage * mult;
                        if (heal > 0 && owner.lifeSteal > 0f)
                            owner.lifeSteal -= heal;
                    }
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (State == 1 && Strength > 2)
            {
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.MutantSword, Projectile.Center);
                    if (Main.LocalPlayer.active && Main.LocalPlayer.Distance(Projectile.Center) < 1600)
                        CameraSystem.StartScreenshake(Projectile.Center, 2 * Strength, 3);
                }

                int max = 2 * (int)Strength;
                for (int i = 0; i < max; i++)
                {
                    Vector2 vel = Main.rand.NextFloat(3, 16) * Vector2.UnitX.RotatedBy(MathHelper.TwoPi / max * i);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ModContent.ProjectileType<RockslideSolarFragment>(), (int)(Projectile.damage * 0.66f), Projectile.knockBack / 5, Projectile.owner);
                }

                for (int i = 0; i < 15; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, Alpha: 100, Scale: Main.rand.NextFloat(0.75f, 1.5f) * Strength / 2);
                    d.velocity *= 5;
                    d.noGravity = true;

                    if (Main.rand.NextBool(3))
                    {
                        d.noGravity = false;
                        d.scale *= 0.6f;
                    }
                }
            }

            for (int i = 0; i < 15 * Strength; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Lihzahrd, Scale: 1.8f + (0.2f * Strength));
                d.noGravity = true;
                d.velocity *= Main.rand.NextFloat(2.5f, 3.5f);
                if (Main.rand.NextBool(3))
                {
                    d.noGravity = false;
                    d.scale *= 0.6f;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 pos = Projectile.Center;
            if (PostHitTimer <= 60 && HitPauseTimer <= 0)
            {
                float shake = Math.Abs(60 - PostHitTimer) / 10;
                pos += Main.rand.NextVector2CircularEdge(shake, shake);
            }
            if (State == 0)
            {
                if (GlowTimer > 0)
                {
                    float mult = MathHelper.Lerp(0, 1, GlowTimer / 60f);
                    FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.Goldenrod * mult, 5);
                }
                else FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: pos);
            }
            else
            {
                Texture2D t = TextureAssets.Projectile[Type].Value;
                SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                //trail
                int length = ProjectileID.Sets.TrailCacheLength[Type];
                float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
                for (int i = 0; i < length; i++)
                {
                    Color oldColor = Color.Yellow * Projectile.Opacity * 0.25f;
                    oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    oldColor *= lightLevel;
                    Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                    float oldRot = Projectile.oldRot[i];
                    Main.spriteBatch.Draw(t, oldPos - Main.screenPosition, Projectile.GetDefaultFrame(), Projectile.GetAlpha(oldColor), oldRot, Projectile.GetDefaultFrame().Size() / 2, Projectile.scale - (0.05f * i), spriteEffects, 0);
                }
                if (GlowTimer > 0)
                {
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                    float mult = MathHelper.Lerp(0, 1, GlowTimer / 60f);
                    for (int j = 0; j < 12; j++)
                    {
                        Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 5;
                        Main.EntitySpriteDraw(t, pos + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), Projectile.GetDefaultFrame(), Color.Goldenrod * mult, Projectile.rotation, Projectile.GetDefaultFrame().Size() / 2, Projectile.scale, spriteEffects, 0);
                    }
                    Main.spriteBatch.ResetToDefault();
                }

                FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: pos);
            }

            if (PostHitTimer < 50)
            {

                Texture2D e = FargoTexture.Content.Projectiles.Weapons.BossWeapons.RockslideRock_glow.Asset.Value;
                Color c = Color.White;
                c *= MathHelper.Lerp(0, 1, Math.Abs(60 - PostHitTimer) / 50f);
                FargoSoulsUtil.GenericProjectileDraw(Projectile, c, e, drawPos: pos);
            }

            return false;
        }
    }
}