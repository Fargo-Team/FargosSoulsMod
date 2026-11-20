using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class HiveSentry : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.HiveSentry.KEY;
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
            Vector2 offset = new Vector2(-4, 0);
            Vector2 offset2 = new Vector2(0, 10);
            Vector2 gravityacc = new Vector2(0, 0.2f);

            Projectile hornet = Main.projectile[(int)FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, HornetLocation, ModContent.ProjectileType<HiveHornet>())];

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

            Projectile.velocity = (Projectile.velocity + gravityacc).RotateTowards(VerletChain[3].Position.AngleTo(VerletChain[4].Position), MathHelper.ToRadians(0.1f));
            Projectile.rotation = Projectile.position.AngleTo(hornet.position) + MathHelper.PiOver2;
            
            // wind
            Tile tile = Framing.GetTileSafely(Projectile.position.ToPoint());
            if (Math.Abs(Main.windSpeedCurrent) > 0 && Projectile.position.Y > Main.worldSurface && !(tile != null && tile.WallType > WallID.None && !WallID.Sets.AllowsWind[tile.WallType]))
                Projectile.velocity.X += Main.windSpeedCurrent * 0.2f;

            if (Projectile.Distance(hornet.Bottom + offset) > 45)
            {
                Projectile.velocity = Projectile.velocity.MoveTowards(towardshornet * 16, (float)Math.Round(Tension, 3));
                Projectile.velocity = Projectile.velocity.RotateTowards(VerletChain[3].Position.AngleTo(VerletChain[4].Position), MathHelper.ToRadians(0.1f));

            }
            if (Projectile.Distance(hornet.Bottom + offset) > 100)
            {
                Projectile.velocity = Projectile.velocity.MoveTowards(towardshornet * 16, (float)Math.Round(Tension, 3)) * 0.95f;
                Projectile.velocity = Projectile.velocity.RotateTowards(VerletChain[3].Position.AngleTo(VerletChain[4].Position), MathHelper.ToRadians(0.1f));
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
            bool speed = Math.Abs(Projectile.velocity.Y) > 10f || Math.Abs(Projectile.velocity.X) > 10f;
            foreach (var p in Main.ActiveProjectiles) // other projectiles
            {
                bool collide = p.Colliding(p.Hitbox, Projectile.Hitbox);
                bool exclude = p.type != Projectile.type
                    && p.type != ModContent.ProjectileType<BeeVisual>()
                    && p.type != ModContent.ProjectileType<HiveHornet>()
                    && p.type != ModContent.ProjectileType<HiveField>()
                    && !(Main.projPet[p.type] && p.minion != true);
                if (collide && exclude)
                {
                    if (BeeTimer == 0)
                    {
                        BeeTimer = 20;
                        BeeZone(Projectile.Center, 200, 1, Projectile.InheritSource(Projectile), Projectile);
                    }
                    if (!(Projectile.Distance(hornet.Bottom + offset) > 100) && p.velocity != Vector2.Zero && !speed)
                    {

                        Projectile.velocity += p.velocity.SafeNormalize(Vector2.UnitY);
                        Projectile.velocity += p.velocity.SafeNormalize(Vector2.UnitX);
                    }
                }
            }

            foreach (var npc in Main.ActiveNPCs) // npcs
            {
                bool collide = Projectile.Colliding(Projectile.Hitbox, npc.Hitbox);
                bool exclude = npc.friendly != true;
                if (collide && exclude)
                {
                    if (BeeTimer == 0)
                    {
                        BeeTimer = 20;
                        BeeZone(Projectile.Center, 200, 1, Projectile.InheritSource(Projectile), Projectile);
                    }
                    if (!(Projectile.Distance(hornet.Bottom + offset) > 100) && npc.velocity != Vector2.Zero && !speed)
                    {
                        Projectile.velocity += npc.velocity.SafeNormalize(Vector2.UnitY);
                        Projectile.velocity += npc.velocity.SafeNormalize(Vector2.UnitX);
                    }
                }
            }

            foreach (var player in Main.ActivePlayers) // players
            {
                bool collide = Projectile.Colliding(Projectile.Hitbox, player.Hitbox);

                if (collide)
                {
                    if (BeeTimer == 0)
                    {
                        BeeTimer = 40;
                        BeeZone(Projectile.Center, 200, 1, Projectile.InheritSource(Projectile), Projectile);
                    }
                    if (!(Projectile.Distance(hornet.Bottom + offset) > 100) && player.velocity != Vector2.Zero && !speed)
                    {
                        if (player.controlDown && player.controlJump)
                        {
                            Projectile.velocity.X += player.velocity.X * 0.3f;
                        }
                        else
                        {
                            Projectile.velocity += player.velocity.SafeNormalize(Vector2.UnitY);
                            Projectile.velocity += player.velocity.SafeNormalize(Vector2.UnitX);
                        }
                    }
                }
            }

            float distance = Vector2.Distance(owner.Center, Projectile.Center);

            if (!hornet.active)
            {
                hornet.Kill();
                Projectile.Kill();
            }

            //kill if too far away
            if (distance > 4000)
            {
                hornet.Kill();
                Projectile.Kill();
            }
        }
        public static void BeeZone(Vector2 pos, int range, int timer, IEntitySource source, Projectile projectile)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.HiveHit, pos);
            Projectile.NewProjectile(source, pos, Vector2.Zero, ModContent.ProjectileType<HiveField>(), 0, 0, projectile.owner, ai0: 35, ai1: 0.5f);

            if (timer % 1 == 0 && FargoSoulsUtil.HostCheck)
            {
                Projectile.NewProjectile(source, pos + Main.rand.NextVector2Circular(range, range) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, projectile.owner, 40);
            }

            foreach (var player in Main.ActivePlayers)
            {
                if (!player.dead && player.Distance(pos) < range)
                {
                    int buffIndex = player.FindBuffIndex(ModContent.BuffType<HiveDamageBuff>());

                    int maxTime = 5;

                    if (player.hostile && player != Main.player[projectile.owner])
                    {
                        if (buffIndex == -1)
                        {
                            player.AddBuff(ModContent.BuffType<HiveDamageBuff>(), (int)(timer * 60));
                        }
                        else
                        {
                            player.buffTime[buffIndex] = Math.Min(player.buffTime[buffIndex] + 4, (int)(maxTime * 60));
                        }
                    }
                    else
                        player.AddBuff(BuffID.Honey, 60 * 2);
                }
            }
            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.friendly != true)
                {
                    if (npc.Center.Distance(pos) < range)
                    {
                        int buffIndex = npc.FindBuffIndex(ModContent.BuffType<HiveDamageBuff>());
                        int maxTime = 5;

                        if (buffIndex == -1)
                            npc.AddBuff(ModContent.BuffType<HiveDamageBuff>(), (int)(timer * 60));
                        else
                        {
                            npc.buffTime[buffIndex] = Math.Min(npc.buffTime[buffIndex] + 4, (int)(maxTime * 60));
                        }
                    }
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            Projectile hornet = Main.projectile[(int)FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, HornetLocation, ModContent.ProjectileType<HiveHornet>())];
            hornet.Kill();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }
            return false;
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
            Projectile hornet = Main.projectile[(int)FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, HornetLocation, ModContent.ProjectileType<HiveHornet>())];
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