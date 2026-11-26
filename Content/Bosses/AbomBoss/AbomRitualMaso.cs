
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomRitualMaso : BaseArena
    {
        private const float realRotation = -MathHelper.Pi / 180f;

        public AbomRitualMaso() : base(realRotation, 1100f, ModContent.NPCType<AbomBoss>(), -1) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public int Timer = 0;
        public static int StartTime = 90;
        protected override void Movement(NPC npc)
        {
            Projectile.velocity = npc.Center - Projectile.Center;
            if (npc.ai[0] != 8) //snaps directly to abom when preparing for p2 attack
                Projectile.velocity /= 40f;

            rotationPerTick = realRotation;
        }

        public override void AI()
        {
            base.AI();
            Projectile.rotation -= 1f;
            if (Timer < StartTime)
            {
                Timer++;
                threshold = MathHelper.Lerp(2000f, 1100f, (float)Timer / StartTime);
            }

            Player player = Main.LocalPlayer;
            if (player.active && !player.dead && !player.ghost)
            {
                float distance = player.Distance(Projectile.Center);
                if (distance > threshold && distance < threshold * 1.4f)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(player.Hitbox) + (player.position - player.oldPosition);
                    Color c = Color.Lerp(Color.Magenta, Color.OrangeRed, Main.rand.NextFloat());
                    new ElectricSpark(pos, -pos.DirectionTo(player.Center) * Main.rand.NextFloat(5, 10) + (player.position - player.oldPosition), c, Main.rand.NextFloat(1, 1.5f), Main.rand.Next(90, 120), true, c).Spawn();
                    SparkParticleEmitter.SpawnSparkWithBloom(new()
                    {
                        SpawnPosition = pos,
                        Velocity = Vector2.UnitY * Main.rand.NextFloat(-2, 2),
                        DrawColor = c,
                        Scale = new(1),
                        Lifetime = 30
                    }, c);
                }
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 0, 0) * Projectile.Opacity * (targetPlayer == Main.myPlayer ? 1f : 0.15f);
        }
        public override bool CanHitPlayer(Player target)
        {
            if (Timer < StartTime)
                return false;
            return base.CanHitPlayer(target);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 240);
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<AbomFangBuff>(), 240);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Color outerColor = Color.DarkOrange;
            outerColor.A = 0;

            float leeway = Projectile.width / 2 * Projectile.scale;
            leeway *= 0.75f;
            float radius = threshold - leeway;
            var maxOpacity = Projectile.Opacity * (targetPlayer == Main.myPlayer ? 1f : 0.15f);

            MutantBoss.MutantBoss.DrawAura(Main.spriteBatch, Projectile.Center, radius, Color.DarkOrange, maxOpacity);
            return false;
        }
    }
}