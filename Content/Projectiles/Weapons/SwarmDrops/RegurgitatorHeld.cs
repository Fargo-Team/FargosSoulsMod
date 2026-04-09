using System;
using System.IO;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Dusts;
using Luminance.Assets;
using Luminance.Core.Graphics;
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
    public class RegurgitatorHeld : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", "Regurgitator");

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NoLiquidDistortion[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 102;
            Projectile.height = 62;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.FargoSouls().DeletionImmuneRank = 1;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public override bool? CanDamage() => false;
        ref float Timer => ref Projectile.ai[0];
        ref float ReleaseHungry => ref Projectile.ai[1];
        ref float HungryBuffer => ref Projectile.ai[2];
        public bool ReleaseState;
        public int HungryCounter;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(ReleaseState);
            writer.Write(HungryCounter);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            ReleaseState = reader.ReadBoolean();
            HungryCounter = reader.ReadInt32();
        }
        public override void OnSpawn(IEntitySource source)
        {
            Timer = -70;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.Alive())
                Projectile.Kill();
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter, true);

            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.direction = player.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
                Projectile.velocity = pcenter.DirectionTo(Main.MouseWorld);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                Vector2 position = Projectile.Center + new Vector2(80, player.direction > 0 ? 34 : -34).RotatedBy(Projectile.rotation);
                Projectile.velocity = position.DirectionTo(Main.MouseWorld);
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);
            }

            if (!player.CannotUseItems())
            {
                player.ChangeDir(Projectile.direction);
                Vector2 velocity = Projectile.velocity * player.HeldItem.shootSpeed;
                Vector2 position = Projectile.Center + new Vector2(80, player.direction > 0 ? 34 : -34).RotatedBy(Projectile.rotation) + Vector2.Normalize(velocity) * Projectile.width;

                if (ReleaseState) //happens regardless of mouse click
                {
                    if (ReleaseHungry > 0 && Timer >= -200 && FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = velocity;
                        if (HungryCounter == 2)
                            vel = vel.RotatedBy(MathHelper.Pi / 6);
                        else if (HungryCounter == 3)
                            vel = vel.RotatedBy(-MathHelper.Pi / 6);
                        else if (HungryCounter != 5)
                            vel = vel.RotatedByRandom(MathHelper.Pi / 20);
                        else vel *= 1.5f;
                        if (HungryCounter == 4)
                            vel /= 3;
                        
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, vel, ModContent.ProjectileType<RegurgitatorMass>(), Projectile.damage * 10, Projectile.knockBack, Projectile.owner, HungryCounter);
                        HungryCounter++;
                        ReleaseHungry--;
                        Timer = -206;
                    }

                    Timer += player.FargoSouls().CachedAttackSpeed;
                    if (Timer >= -150) //~50f of endlag, holdout should stay if you hold when it ends
                    {
                        Timer = 0;
                        ReleaseHungry = 0;
                        HungryCounter = 0;
                        ReleaseState = false;
                        player.channel = true;
                    }
                }
                else if (player.channel) //holding
                {
                    Timer += player.FargoSouls().CachedAttackSpeed;

                    if (Timer > -11)
                    {
                        int evilEyes = ModContent.ProjectileType<RegurgitatorEye>();
                        if (player.ownedProjectileCounts[evilEyes] < 2 && Main.myPlayer == Projectile.owner)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), pcenter, Vector2.Zero, evilEyes, Projectile.originalDamage, Projectile.knockBack, player.whoAmI, 0, Projectile.whoAmI);
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), pcenter, Vector2.Zero, evilEyes, Projectile.originalDamage, Projectile.knockBack, player.whoAmI, 1, Projectile.whoAmI);
                        }
                    }

                    //charge level indication
                    ReleaseHungry = Math.Min((int)Math.Round((Timer - 60f) / 60f, MidpointRounding.ToPositiveInfinity), 6);
                    if (ReleaseHungry != HungryBuffer && ReleaseHungry > 0)
                    {
                        for (int i = 0; i < 15; i++)
                        {
                            Dust d = Dust.NewDustPerfect(position, ModContent.DustType<FleshHandDust>(), Main.rand.NextVector2Circular(5, 5), 100, Color.Red, Scale: Main.rand.NextFloat(1.2f, 1.8f));
                            d.noGravity = true;
                            d.customData = player;
                        }
                        if (ReleaseHungry == 6)
                        {
                            Projectile.localAI[0] = 30;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = 0.5f, Volume = 0.5f }, position);
                        }
                        else if (!Main.dedServ)
                        {
                            float pitch = -0.5f + (ReleaseHungry / 10f);
                            SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = pitch }, position);
                        }
                    }
                    int chance = (int)Math.Abs(7 - ReleaseHungry) * 5;
                    if (ReleaseHungry > 0 && Main.rand.NextBool(chance))
                    {
                        Particle p = new ElectricSpark(position, velocity / 5 + Main.rand.NextVector2Circular(5, 5), Color.DarkRed, Main.rand.NextFloat(0.75f, 1.5f), Main.rand.Next(35, 55), true, Color.DarkRed);
                        p.Spawn();
                    }

                    if (ReleaseHungry == 6 && !Main.gamePaused)
                    {
                        Vector2 randompos = position + (Main.rand.NextVector2Square(-40, 20) * Projectile.direction);
                        Vector2 vel = Main.rand.NextVector2Circular(2, 2);
                        vel.Y -= Projectile.height / 10;
                        Vector2 scale = Vector2.One * Main.rand.NextFloat(0.5f, 1.5f);
                        if (Main.rand.NextBool(4))
                            new ExpandingBloomParticle(randompos, vel, Color.DarkRed, scale, Vector2.Zero, 30).Spawn();
                    }

                    HungryBuffer = ReleaseHungry;
                }
                else //letting go
                {
                    if (Timer < 60)
                        Projectile.Kill();

                    if (Timer >= 60)
                    {
                        ReleaseHungry = Math.Min((int)Math.Round((Timer - 60f) / 60f, MidpointRounding.ToPositiveInfinity), 6);
                        Timer = -200;
                        ReleaseState = true;
                    }
                }
            }
            else Projectile.Kill();

            if (Projectile.localAI[0] > 0)
                Projectile.localAI[0]--;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * player.gfxOffY;
            float rot = Projectile.rotation + MathHelper.Pi;
            int direction = player.direction;
            SpriteEffects flip = direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            float shake = 0;
            float scale = Projectile.scale;
            if (Timer < -10) //start anim
                shake = MathHelper.Lerp(-0.5f, 3, (Timer + 70) / 60);
            else if (Timer < 0) //start anim aftermath
                shake = MathHelper.Lerp(3, 0, (Timer + 10) / 10);
            if (ReleaseHungry > 0) //shake per stored hungry
            {
                shake = ReleaseHungry / 12f;
                if (ReleaseHungry == 6) shake *= 2;
                scale += ReleaseHungry / 20f;
            }

            if (shake < 0) 
                shake = 0;
            drawPos += Main.rand.NextVector2CircularEdge(shake, shake);

            Main.EntitySpriteDraw(texture, drawPos, null, lightColor, rot, new Vector2(40, player.direction > 0 ? 48 : 12), scale, flip);

            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.localAI[0] > 0 && player.Alive())
            {
                Vector2 velocity = Projectile.velocity * player.HeldItem.shootSpeed;
                Vector2 position = Projectile.Center + new Vector2(80, player.direction > 0 ? 30 : -34).RotatedBy(Projectile.rotation) + Vector2.Normalize(velocity) * Projectile.width;
                Texture2D shine = MiscTexturesRegistry.ShineFlareTexture.Value;
                float flarescale = Projectile.localAI[0] / 90;
                for (int i = 0; i < 4; i++)
                {
                    Main.spriteBatch.Draw(shine, position - Main.screenPosition, null, Color.Red with { A = 0 }, Main.GlobalTimeWrappedHourly * 2f, shine.Size() * 0.5f, flarescale + 0.05f, 0, 0f);
                    Main.spriteBatch.Draw(shine, position - Main.screenPosition, null, Color.Purple with { A = 0 }, Main.GlobalTimeWrappedHourly * -2f, shine.Size() * 0.4f, flarescale + 0.04f, 0, 0f);
                }
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
        }
    }
}