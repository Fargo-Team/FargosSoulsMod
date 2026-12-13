using System;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher.Drops
{
    public class BurstingBulb : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.Drops.BurstingBulb.KEY;
        public override void SetDefaults()
        {
            
            Item.damage = 28;
            Item.width = 34;
            Item.height = 34;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.shootSpeed = 8;
            Item.knockBack = 1f;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Orange;
            Item.shoot = ModContent.ProjectileType<BurstingBulbProjectile>();
            Item.useStyle = ItemUseStyleID.Swing;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
        }
        
    }

    public class BurstingBulbProjectile : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.Drops.BurstingBulb.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[2] = 1;
            Projectile.rotation = 0;
            //Main.NewText(Math.Abs(Projectile.velocity.X - oldVelocity.X));
            if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f)
            {
                Projectile.ai[0] = 1;
                Projectile.ai[1] = oldVelocity.Y;
                if (Projectile.velocity.X > oldVelocity.X)
                    Projectile.ai[0] = -1;
            }
            else
            {
                Projectile.ai[0] = 2;
                Projectile.ai[1] = oldVelocity.X;
                if (Projectile.velocity.Y > oldVelocity.Y)
                    Projectile.ai[0] = -2;
            }
            Projectile.velocity = Vector2.Zero;
            if (Projectile.timeLeft > 50) Projectile.timeLeft = 50;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Vector2 scale = new(1, 1);
            Vector2 drawOff = Vector2.Zero;
            Vector2 origin = t.Size() / 2;
            if (Projectile.ai[2] > 0 && Projectile.ai[2] < 15)
            {
                float x = Projectile.ai[2] / (15f);

                if (Projectile.ai[0] % 2 != 0)
                {
                    scale.X = MathHelper.Lerp(1, 0.5f, Easing.OutSine(x));
                    //drawOff.X += (Projectile.height / 2 * scale.X/2) * MathF.Sign(Projectile.ai[0]);
                    origin.X = Projectile.ai[0] > 0 ? t.Width() : 0;
                }
                else
                {
                    scale.Y = MathHelper.Lerp(1, 0.5f, Easing.OutSine(x));
                    //drawOff.Y += (Projectile.height / 2 * scale.Y/2) * MathF.Sign(Projectile.ai[0]);
                    origin.Y = Projectile.ai[0] > 0 ? t.Height() : 0;
                }
            }
            else if (Projectile.ai[2] >= 15 * 3)
            {
                float x = (Projectile.ai[2] - 15) / (10f);
                if (Projectile.ai[0] % 2 != 0)
                {
                    scale.X = MathHelper.Lerp(0.5f, 1, Easing.InOutSine(x));
                    //drawOff.X += (Projectile.height / 2 * scale.X/2) * MathF.Sign(Projectile.ai[0]);
                    origin.X = Projectile.ai[0] > 0 ? t.Width() : 0;
                }
                else
                {
                    scale.Y = MathHelper.Lerp(0.5f, 1, Easing.InOutSine(x));
                    //drawOff.Y += (Projectile.height / 2 * scale.Y/2) * MathF.Sign(Projectile.ai[0]);
                    origin.Y = Projectile.ai[0] > 0 ? t.Height() : 0;
                }
            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition + (origin - t.Size() / 2), null, lightColor * Projectile.Opacity, Projectile.rotation, origin, scale * Projectile.scale, SpriteEffects.None);
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.timeLeft <= 10)
                target.AddBuff(BuffID.OnFire, 15 * 4 * 5);

            base.OnHitPlayer(target, info);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.timeLeft <= 10)
                target.AddBuff(BuffID.OnFire, 15 * 4 * 5);
            if (Projectile.timeLeft > 10) Projectile.timeLeft = 10;
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void OnKill(int timeLeft)
        {
            if (timeLeft > 9)
            {
                Projectile.timeLeft = 9;
                AI();
            }
        }
        public override void AI()
        {
            if (Projectile.timeLeft < 10)
            {
                Projectile.rotation = 0;

                if (Projectile.timeLeft == 9)
                {
                    Projectile.ResetLocalNPCHitImmunity();
                    Projectile.Resize(200, 200);

                    SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.5f, Volume = 0.66f }, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.25f}, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Grass with { Pitch = -0.5f}, Projectile.Center);

                    for (int j = 0; j < 2; j++)
                    {
                        float rot = Main.rand.NextFloat(0, 3.14f);
                        Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BurstingBulbShockwave>(), 0, 0, Projectile.owner, rot);
                    }
                    int cloud = ModContent.ProjectileType<BurstingBulbCloud>();
                    if (Projectile.TryGetOwner(out Player player) && player.ownedProjectileCounts[cloud] > 0)
                    {
                        foreach (Projectile p in Main.ActiveProjectiles)
                        {
                            if (p.owner == Projectile.owner && p.type == cloud)
                            {
                                p.Kill();
                                break;
                            }
                        }
                    }
                    Projectile.velocity = Vector2.Zero;
                    Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, cloud, 0, 0, Projectile.owner);
                    for (int i = 0; i <= 15; i++)
                    {

                        Vector2 off = new Vector2(0, 2).RotatedBy(MathHelper.ToRadians(360f / 15 * i));
                        //Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(100, 100);
                        //new FireParticle(pos, pos.DirectionFrom(Projectile.Center), Color.Orange, 120, 1, true).Spawn();
                        Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, off, ModContent.ProjectileType<VenomousFlames>(), 0, 0, Projectile.owner).DamageType = DamageClass.Magic;

                    }
                }
                Projectile.Opacity = 0;
                float x = 1 - Projectile.timeLeft / 10f;
                float dist = MathHelper.Lerp(20, 100, x);

                //int max = (int)MathHelper.Lerp(5, 10, x);


                return;
            }
            if (Projectile.ai[2] > 0)
            {
                Projectile.ai[2]++;
                if (Projectile.ai[2] > 25)
                {
                    Projectile.ai[2] = 0;
                }
            }
            if (Projectile.ai[0] != 0)
            {

                if (Projectile.ai[2] >= 15)
                {

                    if (Projectile.ai[0] % 2 == 0)
                    {

                        Projectile.velocity.Y = -MathF.Sign(Projectile.ai[0]) * 5;
                        Projectile.velocity.X = Projectile.ai[1];
                    }
                    else
                    {
                        Projectile.velocity.X = -MathF.Sign(Projectile.ai[0]) * 5;
                        Projectile.velocity.Y = Projectile.ai[1];
                    }
                    Projectile.ai[0] = 0;
                    Projectile.ai[1] = 0;
                }
            }
            else
            {
                if (Projectile.timeLeft < 280)
                    Projectile.velocity.Y += 0.2f;
                Projectile.rotation += MathHelper.ToRadians(10 * MathF.Sign(Projectile.velocity.X));
            }
            base.AI();
        }
    }
}
