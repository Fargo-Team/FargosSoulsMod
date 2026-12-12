using FargowiltasSouls.Assets.Sounds;

using FargowiltasSouls.Content.Items.Weapons.Challengers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class AcornCannonHeld : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.ChallengerItems.AcornCannonHeld.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.hide = true;
            Projectile.ignoreWater = true;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        ref float Timer => ref Projectile.ai[0];
        ref float Count => ref Projectile.ai[1];
        ref float RotationTimer => ref Projectile.ai[2];
        public bool Released;
        public bool ChargeVisual;
        public bool CanShoot;
        public Vector2 mousePos;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Released);
            writer.Write(ChargeVisual);
            writer.Write(CanShoot);
            writer.WriteVector2(mousePos);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Released = reader.ReadBoolean();
            ChargeVisual = reader.ReadBoolean();
            CanShoot = reader.ReadBoolean();
            mousePos = reader.ReadVector2();
        }
        public override void OnSpawn(IEntitySource source)
        {
            //immediately fire proj to feel more responsive
            Timer = 30;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player == null || !player.Alive() || player?.HeldItem?.ModItem is not AcornCannon cannon)
            {
                Projectile.Kill();
                return;
            }
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter, true);
            bool endlag = false;

            if (player.whoAmI == Main.myPlayer)
                mousePos = Main.MouseWorld;

            Projectile.direction = player.DirectionTo(mousePos).X.NonZeroSign();
            player.ChangeDir(Projectile.direction);
            Projectile.velocity = pcenter.DirectionTo(mousePos);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            Vector2 position = Projectile.Center + new Vector2(16, 10 * player.direction).RotatedBy(Projectile.rotation);
            Projectile.velocity = position.DirectionTo(mousePos);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);

            if (!player.CannotUseItems())
            {
                if (player.channel && !player.WillSwapItemNextUse()) //holding
                {
                    Timer++;
                    if (Timer >= player.itemAnimationMax)
                    {
                        if (cannon.Charge <= 0 && player.whoAmI == Main.myPlayer)
                        {
                            cannon.LoadChunk(player, Projectile);
                            if (CanShoot)
                                Shoot(false, player);
                        }
                        else Shoot(false, player);
                        Timer = 0;
                        Count++;
                    }
                    Projectile.frame = Math.Clamp((int)Count - 2, 0, 3);
                    if (Count > 4 && !ChargeVisual)
                    {
                        ChargeVisual = true;
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.Item64, player.Center);
                            FargoSoulsUtil.DustRing(Projectile.Center + new Vector2(16, 10 * player.direction).RotatedBy(Projectile.rotation) + Vector2.Normalize(Projectile.velocity * player.HeldItem.shootSpeed) * Projectile.width + player.velocity, 20, DustID.WoodFurniture, 3, scale: 1.5f);
                        }
                    }
                }
                else //releasing
                {
                    Projectile.frame = 0;
                    if (!Released)
                    {
                        Released = true;
                        if (Count > 4 && !player.WillSwapItemNextUse())
                        {
                            if (cannon.Charge < 5 && player.whoAmI == Main.myPlayer)
                            {
                                cannon.LoadChunk(player, Projectile);
                                if (CanShoot)
                                    Shoot(true, player);
                            }
                            else Shoot(true, player);
                            Timer = -player.itemAnimationMax * 2;
                        }
                        else Timer -= player.itemAnimationMax;
                    }
                    Timer++;
                    endlag = true;
                    if (Timer >= 0)
                        Projectile.Kill();
                }

                if (RotationTimer > 0)
                    RotationTimer -= endlag ? 0.25f : 1;
            }
            else Projectile.Kill();
        }

        public void Shoot(bool log, Player player)
        {
            Vector2 velocity = Projectile.velocity * player.HeldItem.shootSpeed;
            Vector2 position = Projectile.Center + new Vector2(16, 10 * player.direction).RotatedBy(Projectile.rotation) + Vector2.Normalize(velocity) * Projectile.width;
            if (log)
            {
                if (player.whoAmI == Main.myPlayer)
                    ((AcornCannon)player.HeldItem.ModItem).Charge -= 5;
                FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), position, velocity * 1.5f, ModContent.ProjectileType<AcornLog>(), Projectile.damage * 2, Projectile.knockBack * 3, Projectile.owner);
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustPerfect(position + player.velocity, Main.rand.NextBool() ? DustID.WoodFurniture : DustID.Grass, (velocity / Main.rand.NextFloat(10, 20)).RotatedByRandom(MathHelper.Pi / 10) + player.velocity);
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.scale = 1.5f;
                    }
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.Item61 with { Pitch = -0.3f }, Projectile.Center);
                RotationTimer = 10;
            }
            else
            {
                if (player.whoAmI == Main.myPlayer)
                    ((AcornCannon)player.HeldItem.ModItem).Charge--;

                FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), position, velocity, ModContent.ProjectileType<MiniAcorn>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustPerfect(position + player.velocity, DustID.WoodFurniture, (velocity / Main.rand.NextFloat(10, 20)).RotatedByRandom(MathHelper.Pi / 10) + player.velocity, Scale: 0.6f);
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.scale = 1;
                    }
                }

                if (!Main.dedServ)
                    SoundEngine.PlaySound(FargosSoundRegistry.TrojanCannon with { Volume = 0.6f }, Projectile.Center);
                RotationTimer = 5;
            }

            //reset itemanimaitionmax to help account for dynamic changes in attack speed
            player.ApplyItemAnimation(player.HeldItem);
            Projectile.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            if (player != null && player.Alive())
            {
                Texture2D texture = TextureAssets.Projectile[Type].Value;
                Vector2 drawPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * player.gfxOffY;
                if (Projectile.frame == 3)
                    drawPos += Main.rand.NextVector2CircularEdge(0.5f, 0.5f);
                int sizeY = texture.Height / Main.projFrames[Type];
                int frameY = Projectile.frame * sizeY;
                Rectangle rectangle = new(0, frameY, texture.Width, sizeY);
                float rot = Projectile.rotation + MathHelper.Pi + (RotationTimer * -0.1f * player.direction);
                SpriteEffects flip = player.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
                Main.EntitySpriteDraw(texture, drawPos, rectangle, lightColor, rot, new Vector2(16, player.direction > 0 ? 24 : 8), Projectile.scale, flip);
            }
            return false;
        }
    }
}
