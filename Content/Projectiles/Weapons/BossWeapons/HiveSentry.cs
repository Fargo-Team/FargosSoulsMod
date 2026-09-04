using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class HiveSentry : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public ref float HornetLocation => ref Projectile.ai[2];
        public ref float BeeTimer => ref Projectile.ai[1];
        public List<VerletSegment> VerletChain;
        public int ChainLength = 6;
        public float Tension = 0;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 42;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.sentry = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Projectile hornet = Main.projectile[(int)HornetLocation];
            Vector2 offset = new Vector2(-4, 0);
            Vector2 offset2 = new Vector2(0, 10);
            Vector2 gravityacc = new Vector2(0, 0.2f);

            if (VerletChain == null || VerletChain.Count < ChainLength)
            {
                VerletChain = new List<VerletSegment>(ChainLength);
                for (int i = 0; i < ChainLength; i++)
                {
                    VerletSegment segment = new(Projectile.Center + Vector2.UnitY * i);
                    VerletChain.Add(segment);
                }
            }

            VerletChain[0].oldPosition = VerletChain[0].Position;
            VerletChain[0].Position = hornet.Bottom + offset;

            VerletChain[VerletChain.Count - 1].oldPosition = VerletChain[VerletChain.Count - 1].Position;
            VerletChain[VerletChain.Count - 1].Position = Projectile.Top + offset2;

            VerletChain = VerletSegment.VerletSimulation(VerletChain, 6, 2);

            Vector2 towardshornet = Projectile.DirectionTo(hornet.Bottom + offset).SafeNormalize(Vector2.Zero);

            Tension = (Projectile.Distance(hornet.Bottom + offset) * 0.004f);

            Projectile.velocity = Projectile.velocity + gravityacc;
            Projectile.rotation = Projectile.position.AngleTo(hornet.position) + MathHelper.PiOver2;

            if (Math.Abs(Main.windSpeedCurrent) > 0)
                Projectile.velocity.X += Main.windSpeedCurrent *  0.2f;

            if (Projectile.Distance(hornet.Bottom + offset) > 45)
            {
                Projectile.velocity = Projectile.velocity.MoveTowards(towardshornet * 16, (float)Math.Round(Tension, 3));
                if (Projectile.velocity == Vector2.UnitY * Projectile.velocity || Projectile.velocity == Vector2.UnitX * Projectile.velocity)
                    Projectile.velocity = Vector2.Zero;
            }

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
            if (Projectile.velocity.Y < -16f)
            {
                Projectile.velocity.Y = -16f;
            }

            if (BeeTimer > 0)
                BeeTimer -= 1;
            // collision checks

            foreach (var p in Main.ActiveProjectiles) // other projectiles
            {
                if (Projectile.Colliding(Projectile.Hitbox, p.Hitbox) && !(Projectile.Distance(hornet.Bottom + offset) > 200) && p.velocity != Vector2.Zero 
                    && p.type != Projectile.type &&  p.type != ModContent.ProjectileType<BeeVisual>() && p.type != ModContent.ProjectileType<HiveField>())
                {
                    Projectile.velocity += p.velocity.SafeNormalize(Vector2.UnitY) * 0.5f;
                    Projectile.velocity += p.velocity.SafeNormalize(Vector2.UnitX) * 0.5f;
                }
                if (Projectile.Colliding(Projectile.Hitbox, p.Hitbox) && BeeTimer == 0
                    && p.type != Projectile.type && p.type != ModContent.ProjectileType<BeeVisual>() && p.type != ModContent.ProjectileType<HiveField>() && p.type != ModContent.ProjectileType<HiveHornet>())
                {
                    BeeTimer = 20;
                    HiveField.BeeZone(Projectile.Center, 100, 1, Projectile.InheritSource(Projectile));
                }
            }

            foreach (var npc in Main.ActiveNPCs) // npcs
            {
                if (Projectile.Colliding(Projectile.Hitbox, npc.Hitbox) && !(Projectile.Distance(hornet.Bottom + offset) > 200) && npc.velocity != Vector2.Zero)
                {
                    Projectile.velocity += npc.velocity.SafeNormalize(Vector2.UnitY) * 0.5f;
                    Projectile.velocity += npc.velocity.SafeNormalize(Vector2.UnitX) * 0.5f;
                }
                if (Projectile.Colliding(Projectile.Hitbox, npc.Hitbox) && BeeTimer == 0 && npc.friendly != true)
                {
                    BeeTimer = 20;
                    HiveField.BeeZone(Projectile.Center, 100, 1, Projectile.InheritSource(Projectile));
                }
            }

            foreach (var player in Main.ActivePlayers) // players
            {
                if (Projectile.Colliding(Projectile.Hitbox, player.Hitbox) && !(Projectile.Distance(hornet.Bottom + offset) > 200) && player.velocity != Vector2.Zero)
                {
                    Projectile.velocity += player.velocity.SafeNormalize(Vector2.UnitY) * 0.5f;
                    Projectile.velocity += player.velocity.SafeNormalize(Vector2.UnitX) * 0.5f;
                }
                if (Projectile.Colliding(Projectile.Hitbox, player.Hitbox)&& BeeTimer == 0)
                {
                    BeeTimer = 20;
                    HiveField.BeeZone(Projectile.Center, 100, 1, Projectile.InheritSource(Projectile));
                }
            }

            float distance = Vector2.Distance(owner.Center, Projectile.Center);

            //kill if too far away
            if (distance > 4000)
            {
                Projectile.Kill();
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }
            Vector2 objectPosition = targetHitbox.TopLeft();
            Vector2 objectDimensions = targetHitbox.Size();
            return (Collision.CheckAABBvLineCollision(objectPosition, objectDimensions, Projectile.Top, Projectile.Bottom));
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity -= Projectile.velocity * 0.5f;
            Vector4 vector = Collision.SlopeCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            Projectile.position.X = vector.X;
            Projectile.position.Y = vector.Y;
            Projectile.velocity.X = vector.Z;
            Projectile.velocity.Y = vector.W;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 center = Projectile.Center;
            Projectile hornet = Main.projectile[(int)HornetLocation];
            Vector2 offset2 = new Vector2(-4, 0);
            Vector2 offset3 = new Vector2(0, 10);
            if (VerletChain != null)
            {
                Texture2D chain = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/BossWeapons/HiveChain", AssetRequestMode.ImmediateLoad).Value;
                Texture2D chainEnd = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/BossWeapons/HiveChainEnd", AssetRequestMode.ImmediateLoad).Value;
                for (int i = 0; i <= VerletChain.Count - 1; i++)
                {
                    Vector2 position = VerletChain[i].Position;
                    float rotation = i == VerletChain.Count - 1 ? VerletChain[i].Position.AngleFrom(VerletChain[i - 1].Position) : VerletChain[i].Position.AngleTo(VerletChain[i + 1].Position);
                    Color light = Lighting.GetColor(position.ToTileCoordinates());
                    Vector2 scale = new(Projectile.scale);
                    Vector2 offset = Vector2.Zero;

                    if (i < 5)
                    {
                        float height = chain.Height * Projectile.scale;
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i + 1].Position) - height;
                        if (i == 0)
                        {
                            emptyspace = (hornet.Bottom + offset2).Distance(VerletChain[1].Position) - height;
                        }
                        if (i == 1)
                        {
                            emptyspace = VerletChain[0].Position.Distance(VerletChain[2].Position) - height;
                        }
                        if (i == 2)
                        {
                            emptyspace = VerletChain[1].Position.Distance(VerletChain[3].Position) - height;
                        }
                        if (i == 3)
                        {
                            emptyspace = VerletChain[2].Position.Distance(VerletChain[4].Position) - height;
                        }
                        if (i == 4)
                        {
                            emptyspace = VerletChain[4].Position.Distance(Projectile.Top + offset3) - height;
                        }
                        scale.Y *= ((emptyspace + height) / height) + .01f;
                    }

                    if (i < 4)
                    {
                        Main.EntitySpriteDraw(
                            chain,
                            position - Main.screenPosition,
                            null,
                            light * Projectile.Opacity, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, SpriteEffects.None);
                    }
                    else if (i == 4)
                    {
                        Main.EntitySpriteDraw(
                            chainEnd,
                            position- Main.screenPosition,
                            null,
                            light * Projectile.Opacity, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, SpriteEffects.None);
                    }
                }
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: center);
            return false;
        }
    }
}