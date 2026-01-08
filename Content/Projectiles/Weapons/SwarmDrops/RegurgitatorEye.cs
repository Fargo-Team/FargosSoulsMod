using System;
using FargowiltasSouls.Assets.Textures;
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
        public bool LaserSwap;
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

            if (Main.rand.NextBool(30))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 1.7f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale = 1.2f;
            }

            Projectile regurg = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], ModContent.ProjectileType<RegurgitatorHeld>());
            Vector2 idlePos = pcenter + (topEye ? new Vector2(0, -128) : new Vector2(0, 128));

            if (player.channel && regurg != null && regurg.ai[0] >= 0)
                Timer += player.FargoSouls().AttackSpeed;
            else 
            { 
                Timer = 0;
                LaserSwap = false;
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
            scalelerp *= 0.2f;
            Projectile.scale = scalelerp + 0.95f;

            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.spriteDirection = Projectile.direction = Projectile.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
                Projectile.rotation = Projectile.DirectionTo(Main.MouseWorld).ToRotation();

                if (regurg != null && Timer >= 10) //checks if player can shoot etc
                {
                    Timer = 0;
                    LaserSwap = true;
                    //need to consume half as much since theres two eyes
                    bool mana = player.CheckMana(player.HeldItem, player.GetManaCost(player.HeldItem) / 2, pay: true);
                    if (mana)
                    {
                        Vector2 vel = Vector2.Normalize(Projectile.rotation.ToRotationVector2()) * player.HeldItem.shootSpeed;
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center + vel, vel, ModContent.ProjectileType<FleshHandLaser>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, ai2: 2);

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

            Lighting.AddLight(Projectile.Center, 1, 0, 0);
        }

        public override void OnKill(int timeLeft)
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.Alive())
            {
                Texture2D chain = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/BossWeapons", "FleshHandHungryChain").Value;
                for (int b = -1; b <= 1; b++)
                {
                    Vector2 chainConnectPos = Projectile.Center + new Vector2(b * 20, Math.Abs(b) * 5);
                    for (int i = 0; i < Projectile.Distance(owner.Center); i += chain.Height)
                    {
                        Vector2 pos = chainConnectPos + new Vector2(i, 0).RotatedBy(chainConnectPos.AngleTo(owner.Center));
                        Dust d = Dust.NewDustPerfect(pos + Main.rand.NextVector2Circular(5, 5), DustID.Blood, Alpha: 100, Scale: 1.2f);
                        if (!Main.rand.NextBool(3))
                        {
                            d.noGravity = true;
                            d.scale = 1.5f;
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
                Texture2D chain = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/BossWeapons", "FleshHandHungryChain").Value;
                for (int b = -1; b <= 1; b++)
                {
                    Vector2 chainConnectPos = Projectile.Center + ((new Vector2((b * 20) + 2, 0).RotatedBy(Projectile.rotation) + new Vector2(0, Math.Abs(b) * 5) * (Projectile.ai[0] == 0 ? 1 : -1)) * Projectile.scale);
                    for (int i = 0; i < Projectile.Distance(owner.Center); i += chain.Height)
                    {
                        Vector2 pos = chainConnectPos + new Vector2(i, 0).RotatedBy(chainConnectPos.AngleTo(owner.Center));
                        Color light = Lighting.GetColor(pos.ToTileCoordinates());
                        Main.EntitySpriteDraw(chain, pos - Main.screenPosition, null, light, chainConnectPos.AngleTo(owner.Center) + MathHelper.PiOver2, chain.Size() / 2, Projectile.scale, SpriteEffects.None);
                    }
                }
            }

            int frame = (owner != null && owner.channel && (Timer >= 10 || (Timer < 4 && LaserSwap))) ? Projectile.frame + 4 : Projectile.frame;

            Texture2D t = TextureAssets.Projectile[Type].Value;
            int sizeY = t.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frameY = frame * sizeY;
            Rectangle rectangle = new(0, frameY, t.Width, sizeY);
            Vector2 origin = rectangle.Size() / 2f;

            //i dont think this is entirely right but fuck it we ball
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.None;
            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            //FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}