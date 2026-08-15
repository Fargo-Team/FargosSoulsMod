using FargowiltasSouls.Assets.Textures;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{

    public class SandstoneRocks : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/CursedCoffin", "FallingSandstone");
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60 * 5;

            Projectile.hide = true;
        }
        public ref float SpriteVariant => ref Projectile.localAI[2];

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(SpriteVariant);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            SpriteVariant = reader.ReadSingle();
        }
        public override void AI()
        {
            Projectile.velocity.Y += 0.3f;
            Projectile.rotation += Projectile.velocity.X / 70f;

        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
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
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {

            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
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

            if (!Main.dedServ)
            {
                int a = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Top, -Projectile.velocity * 0.05f, ModContent.Find<ModGore>(Mod.Name, $"BrickGore{goreType}").Type, Projectile.scale);
                int b = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Top, -Projectile.velocity * 0.05f, ModContent.Find<ModGore>(Mod.Name, $"BrickGore{goreType + 1}").Type, Projectile.scale);
                Main.gore[a].timeLeft = 10;
                Main.gore[b].timeLeft = 10;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (SpriteVariant == 0)
            {
                SpriteVariant = 1;
                Projectile.frame = Main.rand.Next(4, 7); // 4-6 in falling sandstone sheet is sandstone proper
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}