 
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class TrueEyeMinion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.TrueEyeMinion.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 8;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        ref float PlayerHitTimer => ref Projectile.localAI[0];
        ref float PlayerHitCooldown => ref Projectile.ai[0];
        public int HitTarget = -1;
        ref float AttackTimer => ref Projectile.localAI[2];

        public Vector2 EyeCenter 
        { 
            get 
            {
                int offset = -7;
                if (Projectile.owner.IsWithinBounds(Main.maxPlayers) && Main.player[Projectile.owner] is Player p && p.Alive() && p.FargoSouls().SoulofTheMaster)
                    offset = 6;
                return Projectile.Center + Vector2.UnitY * offset;
            } 
        }
       

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            NPC target = null;

            int damage = (int)(MasoTrueEyeMinion.BaseDamage(player) * player.ActualClassDamage(DamageClass.Summon));

            if (player.FargoSouls().HeartofTheMaster)
                damage = (int)(MasoTrueEyeMinion.MarkDamage(player) * player.ActualClassDamage(DamageClass.Summon));

            if (player.FargoSouls().SoulofTheMaster)
                damage = (int)(MasoTrueEyeMinion.SoulDamage(player) * player.ActualClassDamage(DamageClass.Summon));

            float shotspeed = 14;

            int hitCD = 60;
            if (player.FargoSouls().SoulofTheMaster)
                hitCD = 24;

            if (player.active && !player.dead && player.FargoSouls().TrueEye)
                Projectile.timeLeft = 2;

            if (PlayerHitTimer > 0 && HitTarget.IsWithinBounds(Main.maxNPCs) && Main.npc[HitTarget] is NPC npc && npc.active && npc.CanBeChasedBy())
                target = npc;

            target ??= Projectile.FindTargetWithinRange(1200, true);

            if (target != null)
            {
                PlayerHitTimer--;
                AttackTimer++;

                if (AttackTimer >= hitCD)
                {
                    Projectile.netUpdate = true;
                    AttackTimer = 0;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 pos = EyeCenter + Projectile.velocity;
                        Vector2 vel = pos.DirectionTo(target.Center);
                        vel *= shotspeed;
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, vel, ModContent.ProjectileType<PhantasmalEyeShot>(), damage, 1f, Projectile.owner, ai0: target.whoAmI, ai2: player.FargoSouls().HeartofTheMaster.ToInt());
                    }
                }

                HoveringMovement(player, () => target.Center - Projectile.Center);
            }
            else //idle
            {
                HitTarget = -1;
                if (AttackTimer < hitCD * 3 / 4)
                    AttackTimer++;
                HoveringMovement(player, () => Vector2.Zero);
            }

            if (PlayerHitCooldown > 0)
                PlayerHitCooldown--;

            int frameCount = player.FargoSouls().SoulofTheMaster ? 8 : 4;
            Projectile.Animate(8, frames: frameCount);
        }
        // Velocity vector is used to position pupil
        // Offset is dif between projectile position and target
        public void HoveringMovement(Player player, Func<Vector2> offset)
        {
            Projectile.Center = player.Top - Vector2.UnitY * Projectile.height * 0.7f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, offset.Invoke().SafeNormalize(Vector2.Zero) * 5, 0.2f);
            Projectile.Center -= Projectile.velocity;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool soul = Projectile.owner.IsWithinBounds(Main.maxPlayers) && Main.player[Projectile.owner] is Player p && p.Alive() && p.FargoSouls().SoulofTheMaster;
            var texture = soul ? FargoTexture.Content.Projectiles.Weapons.Minions.TrueEyeMinion2.Asset.Value : FargoTexture.Content.Projectiles.Weapons.Minions.TrueEyeMinion.Asset.Value;
            int frameCount = soul ? 8 : 4;
            int sizeY = texture.Height / frameCount; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            var rectangle = new Rectangle(0, frameY, texture.Width, sizeY);

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: texture, frame: rectangle);

            var tex = FargoTexture.Content.Projectiles.Weapons.Minions.TrueEyePupil2.Asset;

            Main.EntitySpriteDraw(tex.Value, EyeCenter + Projectile.velocity - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Color.White, 0f, tex.Value.Size() / 2, Projectile.scale, SpriteEffects.None, 0f);

            return false;
        }
    }
}