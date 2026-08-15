using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{

    public class TyrantlionSpike : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Tyrantlion", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public static int BaseWidth => 100;
        public static int BaseHeight => 330;
        public override void SetDefaults()
        {
            Projectile.width = BaseWidth;
            Projectile.height = BaseHeight;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60 * 60 * 60;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.hide = true;
        }
        public ref float ShatterTimer => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.localAI[0];
        public ref float Direction => ref Projectile.ai[1];
        public ref float Owner => ref Projectile.ai[2];

        public ref float SpriteVariant => ref Projectile.localAI[2];

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Timer);
            writer.Write(SpriteVariant);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Timer = reader.ReadSingle();
            SpriteVariant = reader.ReadSingle();
        }
        public static Color DustColor => Color.Lerp(Color.Lerp(Color.OrangeRed, Color.Goldenrod, 0.4f), Color.DarkGray, 0.4f);
        public override void AI()
        {
            int ownerid = (int)Owner;
            if (!ownerid.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }
            NPC owner = Main.npc[ownerid];
            if (!owner.TypeAlive<Tyrantlion>())
            {
                Projectile.Kill();
                return;
            }
            float spawnTime = 40;
            if (Timer <= spawnTime)
            {
                float progress = Timer / spawnTime;
                Projectile.scale = progress;
                Projectile.position = Projectile.Center;
                Projectile.width = (int)(BaseWidth * Projectile.scale);
                Projectile.height = (int)(BaseHeight * Projectile.scale);
                Projectile.Center = Projectile.position;
                Vector2 pos = Tyrantlion.FindGround(Projectile.Bottom);
                for (int i = -BaseWidth / 2; i <= BaseWidth / 2 + 15; i += 16)
                {
                    pos.Y = Math.Max(pos.Y, Tyrantlion.FindGround(Projectile.Top + Vector2.UnitX * i).Y);
                }
                pos = Vector2.SmoothStep(pos + Vector2.UnitY * Projectile.height, pos, progress);
                Projectile.Bottom = pos;
                if (Timer < spawnTime)
                {
                    Projectile.position.X += Main.rand.NextFloat(-3, 3);
                }

                for (int i = -1; i <= 1; i += 2)
                {
                    Vector2 dustPos = Projectile.Bottom + i * Vector2.UnitX * Projectile.width / 2;
                    dustPos = Tyrantlion.FindGround(dustPos);
                    Vector2 vel = -Vector2.UnitY * 1.4f + Vector2.UnitX * i;
                    vel *= Main.rand.NextFloat(2f, 6f) * Projectile.scale;
                    vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.5f);
                    Tyrantlion.SmokeParticle(dustPos, vel, DustColor, 30, 1f, 1f);
                }
            }

            if (ShatterTimer != 0)
            {
                int telegraphTime = 90;
                ShatterTimer += Math.Sign(ShatterTimer);

                Vector2 dustPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                Vector2 vel = -Direction * Vector2.UnitX;
                vel *= Main.rand.NextFloat(1f, 14f);
                vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                Tyrantlion.SmokeParticle(dustPos, vel, DustColor, 30, 1f, 1f);

                if (Math.Abs(ShatterTimer) >= telegraphTime)
                {
                    Projectile.netUpdate = true;


                    for (int i = 0; i < 16; i++)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            vel = -Direction * Vector2.UnitX;
                            vel *= Main.rand.NextFloat(1f, 10f);
                            vel = vel.RotateTowards(-Vector2.UnitY.ToRotation(), 0.2f);
                            Projectile.NewProjectile(Projectile.InheritSource(Projectile), Main.rand.NextVector2FromRectangle(Projectile.Hitbox), vel, ModContent.ProjectileType<SandstoneRocks>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        }
                    }

                    if (ShatterTimer < 0)
                    {
                        Projectile.Kill();
                        return;
                    }
                    else
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.TyrantPillarCrunch, Projectile.Center);
                    }

                    ShatterTimer = 0;
                }
            }
            Timer++;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.TyrantPillarCrunch, Projectile.Center);

            if (!Main.dedServ)
            {
                void Spawn(string name)
                {
                    Gore.NewGore(Projectile.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Vector2.Zero, ModContent.Find<ModGore>(Mod.Name, name).Type, 1f);
                }

                int midSize = 3;
                int smallSize = 7;
                string midSizeName = "SandstoneMidSized";
                string smallSizename = "Sandstone";

                int amount = 16;
                for (int i = 0; i < amount; i++)
                {
                    Spawn(smallSizename + "Gore" + Main.rand.Next(smallSize));
                }

                amount = 3;
                for (int i = 0; i < amount; i++)
                {
                    Spawn(midSizeName + "Gore" + Main.rand.Next(midSize));
                }
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (SpriteVariant == 0)
            {
                SpriteVariant = 1;
                Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
                //if (Main.rand.NextBool(500))
                //    Projectile.frame = 3;
            }
            Vector2 drawCenter = Projectile.Center;
            if (ShatterTimer > 0)
                drawCenter.X += Main.rand.NextFloat(-4, 4);
            Projectile.direction = Projectile.spriteDirection = Direction.NonZeroSign();
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: drawCenter);
            return false;
        }
    }
}