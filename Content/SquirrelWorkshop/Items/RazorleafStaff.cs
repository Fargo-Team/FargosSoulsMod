using System;
using System.Collections.Generic;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace FargowiltasSouls.Content.SquirrelWorkshop.Items
{
    public class RazorleafStaff : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.RazorleafStaff.KEY;
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.Blue;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.UseSound = SoundID.Item39;
            Item.knockBack = 3;
            Item.damage = 20;
            Item.shootSpeed = 10;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ModContent.ProjectileType<Razorleaf>();
            Item.mana = 14;
            Item.autoReuse = true;
            base.SetDefaults();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int dir = velocity.X.NonZeroSign();
            position = Main.MouseWorld;
            if (Math.Abs(player.Center.X - position.X) > 70f)
                position.X = player.Center.X + 70f * dir;
            if (Math.Abs(player.Center.X - position.X) < 4f)
                position.X = player.Center.X + 4f * dir;
            if (Math.Abs(player.Center.Y - position.Y) > 400f)
                position.Y = player.Center.Y + 400f * velocity.Y.NonZeroSign();

            position = FargoSoulsUtil.FindGround(position, true);
            if (MathF.Abs(position.Y - player.Center.Y) > player.height * 8)
            {
                Vector2 tryAgain = FargoSoulsUtil.FindGround(new Vector2(position.X, player.Center.Y), true);
                if (MathF.Abs(tryAgain.Y - player.Center.Y) <= player.height * 8)
                {
                    position = tryAgain;
                }
                else //aerial backfire
                {
                    position = player.Center;
                    for (int i = -1; i <= 1; i++)
                    {
                        SoundEngine.PlaySound(SoundID.Item39 with { PitchVariance = 0.5f, MaxInstances = 5 }, position);
                        SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.5f, PitchVariance = 0.5f, MaxInstances = 5, Volume = 0.8f }, position);
                        Projectile.NewProjectile(source, position + velocity * 1f, velocity.RotatedBy(0.4f * i) / 4f, type, damage, knockback, ai0: 5, ai1: -1, ai2: i == 0 ? 1.2f : 1f);
                    }
                    return false;
                }
            }

            Tile t = Framing.GetTileSafely(position.ToTileCoordinates());
            float slopeOffset = t.IsHalfBlock || t.TopSlope ? -8f : t.BottomSlope ? -16f : 0;
            position.Y -= 12 + slopeOffset;
            velocity = -Vector2.UnitY + Vector2.UnitX * dir * 0.1f;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, ai1: -1, ai2: 1.2f);

            return false;
        }
    }

    public class Razorleaf : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.Razorleaf.KEY;
        public static int MaxTime => 50;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 56;
            Projectile.friendly = true;
            Projectile.timeLeft = MaxTime;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.scale = 0;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.position = Projectile.Center - Projectile.velocity * Projectile.height / 2;

            float lerper = Math.Min(1, (float)(MaxTime - Projectile.timeLeft) / (MaxTime / 3));
            lerper = Easing.OutBack(lerper);
            Projectile.scale = Projectile.ai[2] * lerper;

            Projectile.width = Projectile.height = (int)(56 * Projectile.scale);
            Projectile.Center = Projectile.position + Projectile.velocity * Projectile.height / 2;

            bool isfirstleaf = true;
            Projectile? firstleaf = null;
            if (Projectile.owner == Main.myPlayer)
            {
                firstleaf = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], Type);
                if (firstleaf != null && firstleaf.Alive())
                {
                    isfirstleaf = false;
                    Projectile.numHits = firstleaf.numHits;
                }
            }
            if (Projectile.timeLeft == MaxTime - 2 && Projectile.ai[0] < 5)
            {
                SoundEngine.PlaySound(SoundID.Item39 with { PitchVariance = 0.5f, MaxInstances = 5 }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.5f, PitchVariance = 0.5f, MaxInstances = 5, Volume = 0.8f }, Projectile.Center);

                if (Projectile.owner == Main.myPlayer)
                {
                    int dir = Projectile.velocity.X.NonZeroSign();
                    Vector2 pos = Projectile.Bottom + Vector2.UnitX * dir * (20 - Projectile.ai[0] * 3f);
                    pos = FargoSoulsUtil.FindGround(pos, true);

                    Tile t = Framing.GetTileSafely(pos.ToTileCoordinates());
                    float slopeOffset = t.IsHalfBlock || t.TopSlope ? -8f : t.BottomSlope ? -16f : 0;

                    if (MathF.Abs(pos.Y - Projectile.Center.Y) > 16 * 6)
                        return;
                    pos.Y -= (12f - Projectile.ai[0] * 2.5f) + slopeOffset;
                    Vector2 vel = Projectile.velocity + dir * Vector2.UnitX * 0.2f;
                    Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos, vel, Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, isfirstleaf ? Projectile.whoAmI : firstleaf!.whoAmI, ai2: Projectile.ai[2] - 0.1f);
                }
            }

            if (Projectile.timeLeft == MaxTime)
            {
                for (int i = 0; i < 10; i++)
                {
                    Vector2 vel = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(0, 6) * Projectile.ai[2] * 1.5f;
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.JunglePlants, Scale: 1.4f * Projectile.ai[2]);
                    d.velocity = d.velocity * 0.3f + vel;
                    d.position -= vel * 4;
                    if (!Main.rand.NextBool(3))
                        d.noGravity = true;
                    else
                    {
                        d.velocity *= 0.66f;
                        d.scale *= 0.66f;
                    }
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 vel = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(0, 3) * Projectile.scale;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.JunglePlants, Scale: 0.9f * Projectile.scale);
                d.velocity = d.velocity * 0.3f + vel;
                d.position -= vel * 4;
                d.noGravity = true;
            }

        }
        public override bool? CanHitNPC(NPC target)
        {
            Projectile firstleaf = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], Type);
            if (firstleaf != null && firstleaf.Alive() && firstleaf.numHits >= 10)
            {
                return false;
            }
            return base.CanHitNPC(target);
        }
        public override bool CanHitPvp(Player target)
        {
            Projectile firstleaf = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], Type);
            if (firstleaf != null && firstleaf.Alive() && firstleaf.numHits >= 10)
            {
                return false;
            }
            return base.CanHitPvp(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile firstleaf = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], Type);
            if (firstleaf != null && firstleaf.Alive())
            {
                firstleaf.numHits++;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)FargowiltasSouls.PacketID.IncrementProjectileNumHit);
                packet.Write((byte)Projectile.owner);
                packet.Write((short)Projectile.identity);
                sbyte increment = 1;
                packet.Write(increment);
                packet.Send();
            }
        }
        public override bool ShouldUpdatePosition() => false;
    }
}
