
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomRitualFTW : BaseArena
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/AbomBoss/AbomDeathScythe";

        private const float realRotation = MathHelper.Pi / 150f;

        public AbomRitualFTW() : base(realRotation, 900f, ModContent.NPCType<AbomBoss>(), -1) { }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.TileContactDamage;
        }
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
            Projectile.rotation += 1f;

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

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<AbomFangBuff>(), 240);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            float leeway = Projectile.width / 2 * Projectile.scale;
            leeway *= 0.75f;
            float radius = threshold - leeway;

            var maxOpacity = Projectile.Opacity * (targetPlayer == Main.myPlayer ? 1f : 0.15f);
            MutantBoss.MutantBoss.DrawAura(Main.spriteBatch, Projectile.Center, radius, Color.DarkOrange, maxOpacity);
            return false;
        }
    }
}