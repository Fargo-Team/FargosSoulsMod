using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class TheLightningRodProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        public int damage;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 142;
            Projectile.height = 146;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.alpha = 0;
            Projectile.timeLeft = 45;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }

        private const int maxTime = 80;

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer && !player.controlUseItem && Projectile.ai[0] == 0f)
            {
                Projectile.Kill();
                return false;
            }

            if (player.dead || !player.active || player.ghost)
            {
                Projectile.Kill();
                return false;
            }

            if (Projectile.localAI[0] % 20 == 0)
                SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);

            Vector2 ownerMountedCenter = player.RotatedRelativePoint(player.MountedCenter);
            if (Projectile.ai[0] == 0 && player.velocity.X != 0)
                player.ChangeDir(Math.Sign(player.velocity.X));
            Projectile.direction = player.direction;
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2; //15;
            player.itemAnimation = 2; //15;
                                      //player.itemAnimationMax = 15;

            const float maxRotation = MathHelper.Pi / 6.85f / 1.1f; //spin up to full speed
            float modifier = maxRotation * (Projectile.ai[0] == 0 ? Math.Min(1f, Projectile.localAI[0] / 80f) : 1f);

            if (Projectile.ai[0] == 0f) //while held
            {
                Projectile.localAI[0] += player.GetAttackSpeed(DamageClass.Melee) + player.FargoSouls().CachedAttackSpeed - 1f;

                Projectile.timeLeft = maxTime + 2;

                damage = Projectile.damage;
                Projectile.numHits = 0;

                Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);
                Projectile.rotation += modifier * Projectile.spriteDirection;
                Projectile.velocity = Projectile.rotation.ToRotationVector2();
                Projectile.position -= Projectile.velocity;
                player.itemRotation = MathHelper.WrapAngle(Projectile.rotation);

                if (Projectile.localAI[0] > 40)
                {
                    if (Projectile.ai[1] != 1)
                        SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
                    Projectile.ai[1] = 1f;
                }

                Projectile.direction = Projectile.HorizontalDirectionTo(player.FargoSouls().GetLocalMousePosition()).NonZeroSign();
                player.ChangeDir(Projectile.direction);


                if (Projectile.localAI[0] > 120) //time to throw
                {
                    if (Projectile.owner == Main.myPlayer)
                    {
                        Projectile.ai[0] = 1f;
                        Projectile.localAI[0] = 0f;
                        Projectile.localAI[1] = Projectile.Distance(player.FargoSouls().GetLocalMousePosition());
                        if (Projectile.localAI[1] < 200) //minimum throwing distance
                            Projectile.localAI[1] = 200;
                        Projectile.velocity = Projectile.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition());
                        Projectile.netUpdate = true;
                    }
                }
            }
            else //while thrown
            {
                Projectile.localAI[0] += 1;

                Projectile.damage = (int)(damage * Math.Pow(0.933, Projectile.numHits));
                if (Projectile.damage < damage / 2)
                    Projectile.damage = damage / 2;

                if (Projectile.localAI[0] > maxTime)
                {
                    if (Projectile.owner == Main.myPlayer)
                        Projectile.Kill();
                    return false;
                }
                else //player faces where this was thrown
                {
                    Projectile.direction = Math.Sign(Projectile.Center.X - player.Center.X);
                    player.ChangeDir(Projectile.direction);
                    player.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
                }

                //while going out
                if (Projectile.localAI[0] < maxTime / 2)
                {
                    //rain lightning
                    if (Projectile.localAI[0] % 6 == 0 && Projectile.owner == Main.myPlayer)
                    {
                        int lightningdamage = damage / 2;
                        Vector2 spawnPos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 4, Projectile.height / 2);
                        spawnPos -= Main.rand.NextFloat(900f, 1800f) * Vector2.UnitY;
                        float ai1 = Projectile.Center.Y + Main.rand.NextFloat(-Projectile.height / 4, Projectile.height / 4);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPos, 12f * Vector2.UnitY, ModContent.ProjectileType<TheLightning>(),
                            lightningdamage, Projectile.knockBack / 2, Projectile.owner, Vector2.UnitY.ToRotation(), ai1);
                    }

                    //if hits a solid surface, immediately rebound
                    if (Collision.SolidTiles(Projectile.Center, 2, 2, false) && Projectile.owner == Main.myPlayer)
                    {
                        SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
                        Projectile.localAI[0] = maxTime - Projectile.localAI[0];
                        Projectile.netUpdate = true;
                    }
                }

                Projectile.rotation += modifier * Projectile.spriteDirection * 1.25f; //spin faster when thrown

                float distanceModifier = (float)Math.Sin(Math.PI / maxTime * Projectile.localAI[0]); //fly out and back
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * distanceModifier * Projectile.localAI[1];
            }

            if (Projectile.ai[1] != 0f)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 offset = new Vector2(Projectile.width / 2, 0).RotatedBy(Projectile.rotation + (i == 1 ? MathHelper.Pi / 1.7f : -MathHelper.Pi / 2.5f));
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PortalBoltTrail, Scale: 0.9f);
                    d.position += offset;
                    d.color = Color.LightBlue;
                    d.velocity *= 0.1f;
                    d.velocity += new Vector2(2).RotatedBy(offset.ToRotation());
                    d.noGravity = true;
                }
            }

            Projectile.Center = ownerMountedCenter;
            Projectile.spriteDirection = Projectile.direction;
            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[0] == 0f) //less damage when held
                modifiers.SourceDamage /= 2;

            modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
        }

        public override bool? CanDamage()
        {
            return Projectile.ai[1] != 0f;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Projectile.Distance(FargoSoulsUtil.ClosestPointInHitbox(targetHitbox, Projectile.Center)) <= Projectile.width / 2;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (!target.noTileCollide && !Collision.CanHitLine(Projectile.Center, 0, 0, target.Center, 0, 0))
                return false;

            return base.CanHitNPC(target);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/ChallengerItems", "TheLightningRodProj_glow", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Texture2D outline = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/ChallengerItems", "TheLightningRodProj_outline", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects dir = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.NewText(Projectile.spriteDirection);

            if (Projectile.ai[1] != 0f)
            {
                Color color26 = Color.SkyBlue;//lightColor;
                //color26 = Projectile.GetAlpha(color26);

                if (Projectile.ai[0] != 0)
                {
                    for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                    {
                        Color color27 = color26 * 0.3f;
                        color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                        Vector2 value4 = Projectile.oldPos[i];
                        float num165 = Projectile.oldRot[i];
                        Main.EntitySpriteDraw(outline, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, dir, 0);
                    }
                }
                Main.EntitySpriteDraw(outline, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                color26, Projectile.rotation, origin2, Projectile.scale, dir, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, dir, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                Color.White, Projectile.rotation, origin2, Projectile.scale, dir, 0);

            return false;
        }
    }
}
