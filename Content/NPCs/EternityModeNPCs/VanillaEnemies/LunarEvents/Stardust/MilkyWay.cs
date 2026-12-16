using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
    public class MilkyWay : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.StardustTowerMark);
        public static int MaxTime => 600;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = MaxTime;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1.25f;
        }

        public override void SendExtraAI(BinaryWriter writer) => writer.Write(Projectile.localAI[0]);
        public override void ReceiveExtraAI(BinaryReader reader) => Projectile.localAI[0] = reader.ReadSingle();
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.rotation = Main.rand.NextFloat(MathHelper.Pi);
            if (source is EntitySource_Parent parent && parent.Entity is NPC sourceNPC && sourceNPC.type == NPCID.StardustWormHead)
            {
                Projectile.localAI[0] = sourceNPC.whoAmI;
            }
        }

        public override void AI()
        {
            Projectile.ai[0]++;

            foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI))
            {
                if (p.Center.Distance(Projectile.Center) < Projectile.width)
                {
                    if (Projectile.position.X < p.position.X)
                        Projectile.velocity.X -= 0.3f;
                    else Projectile.velocity.X += 0.3f;
                }

                if (p.ai[1] - 1 == Projectile.ai[1] && Projectile.localAI[0] == p.localAI[0])
                    Projectile.ai[2] = p.whoAmI;
            }
            Projectile.velocity *= 0.98f;
            Projectile.rotation += Projectile.velocity.X * 0.05f;
        }

        public override bool? CanDamage() => (Projectile.ai[0] > 10 && Projectile.ai[0] < MaxTime - 20) ? base.CanDamage() : false;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.ai[2] > 0 && Main.projectile[(int)Projectile.ai[2]] is Projectile p && p.type == Type)
                return Collision.CheckAABBvLineCollision(targetHitbox.Location.ToVector2(), targetHitbox.Size(), Projectile.Center, p.Center) ? true : base.Colliding(projHitbox, targetHitbox);
            return base.Colliding(projHitbox, targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[2] > 0 && Main.projectile[(int)Projectile.ai[2]] is Projectile p && p.type == Type)
            {
                Texture2D line = TextureAssets.Extra[ExtrasID.StardustTowerMark].Value;
                float dist = (Projectile.Center - p.Center).Length();
                float rot = Projectile.Center.AngleTo(p.Center) - MathHelper.PiOver2;
                float opa = Utils.GetLerpValue(-5f, 20f, Projectile.ai[0], clamped: true) * Utils.GetLerpValue(MaxTime, MaxTime - 40, Projectile.ai[0], clamped: true);
                Vector2 scale = new(1f, (dist / (float)line.Height) * opa * opa);
                Main.EntitySpriteDraw(line, Projectile.GetDrawPosition(), null, Color.LightCyan * 0.5f * opa * opa, rot, Vector2.UnitX * line.Width / 2, scale, SpriteEffects.None);
            }

            Main.DrawPrettyStarSparkle(1f, SpriteEffects.None, Projectile.GetDrawPosition(), new(255, 255, 255, 0), Color.CornflowerBlue, Projectile.ai[0], -5f, 20f, MaxTime - 40, MaxTime, Projectile.rotation, new(Projectile.scale), new(Projectile.scale));
            return false;
        }
    }
}