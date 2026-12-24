
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class SkeletronArm : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Bosses.Skeletron.SkeletronPunch.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 50;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool? CanCutTiles() => false;

        public override bool? CanDamage() => Projectile.scale > 0 ? base.CanDamage() : false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.active && !player.dead && player.FargoSouls().SkeletronArms)
                Projectile.timeLeft = 2;

            float scaler = 0.5f * Projectile.scale;

            Vector2 restingPos = player.Center + new Vector2(140 * Projectile.ai[0], -40) * scaler;
            NPC npc = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 220, center: player.Center));
            if (npc != null && (Collision.CanHitLine(player.Center, 0, 0, npc.Center, 0, 0) || FargoSoulsUtil.Distance(player.Hitbox, npc.Hitbox, false) <= 80)) //line of sight or if enemy is too close
            {
                Vector2 targetPoint = npc.Hitbox.ClosestPointInRect(player.Center);

                if (Projectile.scale < 1)
                    Projectile.scale += 0.05f;
                else
                    Projectile.scale = 1;

                if (Projectile.ai[1] == -2)
                {
                    Projectile.ai[1] = Projectile.ai[0] == 1 ? 25 : 0;
                }
                Projectile.ai[2] = 1;
                if (Projectile.scale < 0.2f)
                {
                    Projectile.ai[1] = 10 + (Projectile.ai[0] == 1 ? 25 : 0);
                }
                else restingPos = targetPoint + npc.AngleTo(player.Center).ToRotationVector2().RotatedBy(MathHelper.ToRadians(30 * -Projectile.ai[0])) * (170 + npc.width) * scaler;

                Projectile.rotation = npc.AngleTo(Projectile.Center);
                if (Projectile.ai[1] <= 0)
                {
                    if (Projectile.ai[1] == 0)
                    {
                        Projectile.velocity = -Projectile.AngleTo(targetPoint).ToRotationVector2() * 35;
                        Projectile.ai[1] = -1;
                    }
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(targetPoint).ToRotationVector2() * 45, 0.14f);
                    if (Projectile.Hitbox.Intersects(npc.Hitbox))
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.1f, Volume = 0.7f}, Projectile.Center);
                        Projectile.ai[1] = 40;
                        Projectile.velocity = Projectile.AngleTo(restingPos).ToRotationVector2() * 10;
                    }
                }
                else
                {
                    Projectile.ai[1]--;

                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(restingPos).ToRotationVector2() * Projectile.Distance(restingPos) / 5, 0.14f);
                }
            }
            else
            {
                npc = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 700, center: player.Center));

                if (npc == null)
                {
                    if (Projectile.scale > 0)
                        Projectile.scale -= 0.05f;
                    else
                        Projectile.scale = 0;
                }
                else
                {
                    if (Projectile.scale < 1)
                        Projectile.scale += 0.05f;
                    else
                        Projectile.scale = 1;
                }

                Projectile.ai[2] = 0;
                Projectile.ai[1] = -2;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(restingPos).ToRotationVector2() * Projectile.Distance(restingPos) / 5, 0.14f);
                Projectile.rotation = MathHelper.ToRadians(90);
            }
            Projectile.Opacity = Projectile.scale;
            //max distance from player
            if (Projectile.Distance(player.Center) > 300)
            {
                Projectile.Center = player.Center + Projectile.AngleFrom(player.Center).ToRotationVector2() * 300;

            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (player.FargoSouls().SupremeDeathbringerFairy)
            {
                target.AddBuff(BuffID.Slimed, 120);
            }

            int head = target.realLife >= 0 ? target.realLife : target.whoAmI;
            foreach (NPC npc in Main.npc.Where(npc => npc.active && (npc.whoAmI == head || npc.realLife == head || (target.type is NPCID.EaterofWorldsHead or NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail) && (npc.type is NPCID.EaterofWorldsHead or NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail))))
            {
                Projectile.localNPCImmunity[npc.whoAmI] = Projectile.localNPCHitCooldown;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead || !player.FargoSouls().SkeletronArms)
                return false;
            string path = "FargowiltasSouls/Assets/Textures/Content/Projectiles/Accessories/SupremeDeathbringerFairy/";
            string hand = "NecroBrewHand" + (player.FargoSouls().SupremeDeathbringerFairy ? "_SDF" : string.Empty);
            var fist = ModContent.Request<Texture2D>(path + hand);
            var arm = ModContent.Request<Texture2D>(path + "NecroBrewArmInner");
            var arm2 = ModContent.Request<Texture2D>(path + "NecroBrewArmOuter");

            Vector2 wrist = Projectile.Center + new Vector2(0, Projectile.height / 2).RotatedBy(Projectile.rotation - MathHelper.PiOver2);

            float distPlayer = wrist.Distance(player.Center);
            float armlength = 64 * Projectile.scale;
            float armlengthsqr = MathF.Pow(armlength, 2);

            float forarmAngle = MathF.Acos((MathF.Pow(distPlayer, 2)) / (2 * distPlayer * armlength));
            if (MathHelper.ToDegrees(forarmAngle) is float.NaN) forarmAngle = 0;

            //if (Projectile.ai[0] == 1)
            //Main.NewText(MathHelper.ToDegrees(forarmAngle));
            Vector2 jointPos = wrist + (wrist.AngleTo(player.Center) + forarmAngle * -Projectile.ai[0]).ToRotationVector2() * armlength;
            float armScale = Projectile.scale;

            Main.EntitySpriteDraw(arm2.Value, wrist - Main.screenPosition, null, Projectile.GetAlpha(lightColor), wrist.AngleTo(jointPos) - MathHelper.PiOver2, new Vector2(arm2.Value.Width, -20) / 2, armScale, SpriteEffects.None);
            Main.EntitySpriteDraw(arm.Value, jointPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), jointPos.AngleTo(player.Center) - MathHelper.PiOver2, new Vector2(arm.Value.Width, -10) / 2, armScale, SpriteEffects.None);

            if (Projectile.ai[1] == -1)
            {
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Main.EntitySpriteDraw(fist.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null, Projectile.GetAlpha(lightColor) * 0.5f * (1 - (float)i / Projectile.oldPos.Length), Projectile.rotation, fist.Value.Size() / 2, Projectile.scale, Projectile.ai[0] == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipVertically | SpriteEffects.FlipHorizontally, 0);
                }
            }

            Main.EntitySpriteDraw(fist.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, fist.Value.Size() / 2, Projectile.scale, Projectile.ai[0] == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipVertically | SpriteEffects.FlipHorizontally, 0);
            return false;
        }
    }
}