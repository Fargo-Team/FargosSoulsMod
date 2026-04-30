using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class MechLureProjectile : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Summons", Name);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 33;
            Projectile.height = 42;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60 * 8;
            Projectile.light = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.BaronAmbience, Projectile.Center);
            base.OnSpawn(source);
        }
        private float panInterpolant;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X && Math.Abs(oldVelocity.X) > 1f)
            {
                Projectile.velocity.X = oldVelocity.X * -0.9f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y && Math.Abs(oldVelocity.Y) > 1f)
            {
                Projectile.velocity.Y = oldVelocity.Y * -0.9f;
            }
            return false;
        }
        public override void AI()
        {
            int baronType = ModContent.NPCType<BanishedBaron>();
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
            }
            int baronID = NPC.FindFirstNPC(baronType);
            if (Projectile.ai[0] == 120)
            {
                if (baronID >= 0 && baronID < Main.maxNPCs)
                {
                    Projectile.Kill();
                    return;
                }
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Baron/BaronSummon"), Projectile.Center);

                int playerID = Player.FindClosest(Projectile.Center, 1, 1);
                if (FargoSoulsUtil.HostCheck && Main.player[playerID] != null && Main.player[playerID].active)
                {
                    NPC.SpawnOnPlayer(playerID, ModContent.NPCType<BanishedBaron>());
                }
            }
            Projectile.velocity *= 0.978f;

            if (!Collision.WetCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.velocity.Y += 0.4f;
            }

            if (Projectile.velocity.ToRotation() > MathHelper.Pi)
            {
                Projectile.rotation = 0f - MathHelper.Pi * Projectile.velocity.X / 25;
            }
            else
            {
                Projectile.rotation = 0f + MathHelper.Pi * Projectile.velocity.X / 25;
            }

            if (FargowiltasSouls.CalamityFables != null)
            {
                panInterpolant += 0.01f;
                if (panInterpolant >= 0.7f)
                    panInterpolant = 0.7f;
                CameraPanSystem.PanTowards(Projectile.Center, panInterpolant);
                CameraPanSystem.ZoomIn(panInterpolant / 4);
            }

            if (baronID >= 0 && baronID < Main.maxNPCs)
            {
                NPC baron = Main.npc[baronID];
                if (baron.TypeAlive<BanishedBaron>())
                {
                    if (Projectile.Colliding(Projectile.Hitbox, baron.Hitbox))
                    {
                        SoundEngine.PlaySound(SoundID.Item2, Projectile.Center); //crunch
                        Projectile.Kill();
                    }
                }
            }

            Projectile.ai[0]++;
        }
    }
}