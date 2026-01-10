using System.IO;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", "AcornCannon");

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
        ref float CanShoot => ref Projectile.ai[2];
        public bool Released;
        public float RotationTimer;
        public int ScaleLerpTimer;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Released);
            writer.Write(RotationTimer);
            writer.Write(ScaleLerpTimer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Released = reader.ReadBoolean();
            RotationTimer = reader.Read();
            ScaleLerpTimer = reader.ReadInt32();
        }
        public override void OnSpawn(IEntitySource source)
        {
            //immediately fire proj to feel more responsive
            Timer = 30;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player == null || !player.Alive())
            {
                Projectile.Kill();
                return;
            }
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter, true);
            bool endlag = false;

            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.direction = player.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
                player.ChangeDir(Projectile.direction);
                Projectile.velocity = pcenter.DirectionTo(Main.MouseWorld);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                Vector2 position = Projectile.Center + new Vector2(16, 10 * player.direction).RotatedBy(Projectile.rotation);
                Projectile.velocity = position.DirectionTo(Main.MouseWorld);
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);
            }

            if (!player.CannotUseItems())
            {
                if (player.channel) //holding
                {
                    Timer += player.FargoSouls().AttackSpeed;
                    if (Timer >= player.HeldItem.useTime) //preferred over itemanimationmax to account for dynamic changes in attack speed via timers
                    {
                        if (AcornCannon.Charge <= 0 && player.whoAmI == Main.myPlayer)
                        {
                            AcornCannon.LoadChunk(player, Projectile);
                            if (CanShoot != -1)
                                Shoot(false, player);
                        }
                        else Shoot(false, player);
                        Timer = 0;
                        Count++;
                    }

                    if (Count > 4)
                    {
                        if (ScaleLerpTimer == 0 && !Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.Item64, player.Center);
                            FargoSoulsUtil.DustRing(Projectile.Center + new Vector2(16, 10 * player.direction).RotatedBy(Projectile.rotation) + player.velocity, 20, DustID.WoodFurniture, 3, scale: 1.5f);
                        }
                        if (ScaleLerpTimer < 10)
                            ScaleLerpTimer++;
                    }
                }
                else //releasing
                {
                    if (!Released)
                    {
                        Released = true;
                        if (Count > 4)
                        {
                            if (AcornCannon.Charge < 5 && player.whoAmI == Main.myPlayer)
                            {
                                AcornCannon.LoadChunk(player, Projectile);
                                if (CanShoot != -1)
                                    Shoot(true, player);
                            }
                            else Shoot(true, player);
                            Timer = -player.HeldItem.useTime * 2;
                        }
                        else Timer = -player.HeldItem.useTime;
                    }
                    if (Timer > 0) Projectile.Kill();
                    else
                    {
                        Timer += player.FargoSouls().AttackSpeed;
                        endlag = true;
                        if (Timer >= 0)
                            Projectile.Kill();
                    }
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
                AcornCannon.Charge -= 5;
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, velocity * 0.9f, ModContent.ProjectileType<AcornLog>(), Projectile.damage * 2, Projectile.knockBack, Projectile.owner);
                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustPerfect(position + player.velocity, Main.rand.NextBool() ? DustID.WoodFurniture : DustID.Grass, (velocity / Main.rand.NextFloat(10, 20)).RotatedByRandom(MathHelper.Pi / 10) + player.velocity);
                        if (!Main.rand.NextBool(3))
                        {
                            d.noGravity = true;
                            d.scale = 1.5f;
                        }
                    }
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.Item61 with { Pitch = 0.2f}, Projectile.Center);
                RotationTimer = 10;
            }
            else
            {
                AcornCannon.Charge--;
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, velocity, ModContent.ProjectileType<MiniAcorn>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    for (int i = 0; i < 3; i++)
                    {
                        Dust d = Dust.NewDustPerfect(position + player.velocity, DustID.WoodFurniture, (velocity/Main.rand.NextFloat(10, 20)).RotatedByRandom(MathHelper.Pi / 10) + player.velocity, Scale: 0.6f);
                        if (!Main.rand.NextBool(3))
                        {
                            d.noGravity = true;
                            d.scale = 1;
                        }
                    }
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(FargosSoundRegistry.TrojanCannon with { Volume = 0.6f }, Projectile.Center);
                RotationTimer = 5;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            if (player.Alive())
            {
                Texture2D texture = TextureAssets.Projectile[Type].Value;
                Vector2 drawPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * player.gfxOffY;
                float rot = Projectile.rotation + MathHelper.Pi + (RotationTimer * -0.1f * player.direction);
                SpriteEffects flip = player.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
                Vector2 scale = Vector2.One * Projectile.scale;
                if (ScaleLerpTimer != 0 && player.channel)
                {
                    scale.Y *= MathHelper.Lerp(1, 1.1f, ScaleLerpTimer / 10f);
                    drawPos += Main.rand.NextVector2CircularEdge(0.5f, 0.5f);
                }
                Main.EntitySpriteDraw(texture, drawPos, null, lightColor, rot, new Vector2(16, player.direction > 0 ? 16 : 8), scale, flip);
            }
            return false;
        }
    }
}
