using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.Tyrantlion;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin
{
    public class FallingSandstone : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/CursedCoffin", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;

            Projectile.Opacity = 0;

            Projectile.hide = true;
        }
        public ref float TimeUntilFall => ref Projectile.ai[0];
        public ref float Owner => ref Projectile.ai[1];
        public ref float RotationSpeed => ref Projectile.localAI[1];

        public ref float Frame => ref Projectile.ai[2];
        public override bool? CanDamage()
        {
            if (TimeUntilFall > 0)
                return false;

            if (hasBounced && Projectile.frame == 7)
                return false;

            return true;
        }

        // used for the rare golden brick variant
        public bool hasBounced = false;
        public int opacityLerp;
        //

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[1]);
            writer.Write(hasBounced);
            writer.Write(opacityLerp);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            hasBounced = reader.ReadBoolean();
            Projectile.localAI[1] = reader.ReadSingle();
            opacityLerp = reader.ReadInt32();
        }
        public override void OnSpawn(IEntitySource source)
        {
            // run a 1/4 chance to reroll brick variant if its a golden brick on spawn\
            // to make it rarer.
            if ((int)Frame == 7 && Main.rand.NextBool(4))
                Frame = Main.rand.Next(8);
        }
        public override void AI()
        {
            Projectile.frame = (int)Frame;

            // bricks that land on coffin shatter immediately and deal a tiny bit of damage;
            NPC npc = FargoSoulsUtil.NPCExists((int)Owner, ModContent.NPCType<CursedCoffin>());
            if (npc.Alive())
            {
                if (Projectile.Hitbox.Intersects(npc.Hitbox) && Projectile.velocity.Y! >= 0 && !hasBounced)
                {
                    SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
                    npc.SimpleStrikeNPC(8, 0, false, 0, null, true, 0, true);
                    Projectile.Kill();
                }
            }

            Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1, 0.05f);
            if (TimeUntilFall > 0)
            {
                if (TimeUntilFall % 4 == 0)
                    Projectile.rotation = Main.rand.NextFloat(-MathF.PI / 3, MathF.PI / 3);

                if (TimeUntilFall % 5 == 0)
                {
                    //Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width / 2, Projectile.height, DustID.SandstormInABottle, 0, Main.rand.NextFloat(4, 9), Scale: Main.rand.NextFloat(1f, 2f));
                    //d.noGravity = true;
                    var p = new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox) + Vector2.UnitX * Main.rand.NextFloat(-16, 16), Vector2.UnitY * Main.rand.NextFloat(2, 5), TyrantlionSpike.DustColor * 1f, 90, Main.rand.NextFloat(0.2f, 0.5f), 0.97f);
                    p.Spawn();
                }
            }
            else if (TimeUntilFall == 0)
            {
                RotationSpeed = Main.rand.NextFloat(-MathF.PI / 14, MathF.PI / 14);
                SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            }
            else
            {
                Projectile.velocity.Y += 0.3f;
            }
            if (TimeUntilFall < -30)
            {
                Projectile.tileCollide = true;

                // gradually decrement opacity until 0 and kill the projectile if it is a golden brick 
                // and it has bounced.
                if (Projectile.frame == 7 && hasBounced && Projectile.velocity.Y >= 0)
                {
                    Projectile.Opacity = MathHelper.Lerp(1, 0, ++opacityLerp * 0.02f);
                    if (Projectile.Opacity <= 0)
                        Projectile.Kill();
                }
            }
            TimeUntilFall--;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.frame == 7)
            {
                if (!hasBounced)
                {
                    SoundEngine.PlaySound(SoundID.Item52, Projectile.Center);
                    Projectile.velocity = -oldVelocity * 0.22f;
                    hasBounced = true;
                }
                return false;
            }
            SoundEngine.PlaySound(SoundID.Item50, Projectile.Center);
            return true;
        }
        // shatter immediately when landing on player's heads
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
            Projectile.Kill();
            base.OnHitPlayer(target, info);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SandstormInABottle, Main.rand.NextFloat(2, 4), Main.rand.NextFloat(2, 4), Scale: Main.rand.NextFloat(0.7f, 1.5f));
            }
            int goreType = 1;
            switch (Projectile.frame)
            {
                case 2 or 3:
                    {
                        goreType = 3;
                    }
                    break;
                case 4 or 5 or 6:
                    {
                        goreType = 5;
                    }
                    break;
            }

            if (!Main.dedServ && Projectile.frame != 7)
            {
                int a = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Top, -Projectile.velocity * 0.05f, ModContent.Find<ModGore>(Mod.Name, $"BrickGore{goreType}").Type, Projectile.scale);
                int b = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Top, -Projectile.velocity * 0.05f, ModContent.Find<ModGore>(Mod.Name, $"BrickGore{goreType + 1}").Type, Projectile.scale);
                Main.gore[a].timeLeft = 10;
                Main.gore[b].timeLeft = 10;
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
    }
}
