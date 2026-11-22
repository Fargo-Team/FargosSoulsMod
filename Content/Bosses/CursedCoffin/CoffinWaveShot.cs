using FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin
{
    public class CoffinWaveShot : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.CoffinWaveShot.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60 * 3;
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.ModNPC is VagrantSoul)
            {
                Projectile.tileCollide = false;
                Projectile.light = 0;
            }
            if (!Main.rand.NextBool(4))
                Projectile.frame = 1;
        }
        public override void AI()
        {
            if (Projectile.localAI[0] < 12)
            {
                Projectile.localAI[0]++;
                Projectile.scale = MathHelper.Lerp(0, 1, Projectile.localAI[0] / 12);
            }

            float rotStr = Projectile.ai[0] == 0 ? 0.06f : 0.03f;
            float rot = MathHelper.PiOver2 * rotStr * MathF.Sin(MathF.Tau * (Projectile.ai[1] / 50f));
            Projectile.velocity = Projectile.velocity.RotatedBy(rot);

            float accel = WorldSavingSystem.MasochistModeReal ? 1.012f : 1.008f;
            if (Projectile.velocity.LengthSquared() < 11f.Squared())
                Projectile.velocity *= accel;

            Projectile.ai[1]++;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 60 * 3);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.tileCollide);
            writer.Write(Projectile.light);
            writer.Write((byte)Projectile.frame);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.tileCollide = reader.ReadBoolean();
            Projectile.light = reader.ReadSingle();
            Projectile.frame = reader.ReadByte();
        }
        private static readonly Color GlowColor = new(224, 196, 252, 0);

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters>? Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

            //draw projectile
            Texture2D texture2D13 = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Vector2 drawOffset = Projectile.rotation.ToRotationVector2() * (texture2D13.Width - Projectile.width) / 2;
            float rot = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center + drawOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(Color.White), rot, origin2, Projectile.scale, effects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int index1 = 0; index1 < 40; ++index1)
            {
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.ShadowbeamStaff, Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-3, 3));
                Main.dust[index2].noGravity = true;
                Dust dust1 = Main.dust[index2];
                dust1.velocity *= 3f;
            }
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.25f;
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.Lerp(Color.Lerp(Color.Purple, Color.MediumPurple, 0.5f), GlowColor, 0.5f), GlowColor with { A = 100 } * 0.5f, completionRatio);
        }

    }
}
