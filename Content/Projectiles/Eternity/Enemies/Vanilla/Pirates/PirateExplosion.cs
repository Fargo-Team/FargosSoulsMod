
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates
{
    public class PirateExplosion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ObsidianExplosion.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        private int fpf = 4;
        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 160;
            Projectile.aiStyle = 0;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Main.projFrames[Type] * fpf;
            Projectile.tileCollide = false;
            Projectile.light = 0.75f;
            Projectile.ignoreWater = true;
            //Projectile.extraUpdates = 1;
            AIType = ProjectileID.Bullet;

            Projectile.scale = 1f;

        }
        public override void OnSpawn(IEntitySource source)
        {
            
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);

            if (Projectile.ai[0] == 1) Projectile.scale = 0.2f;
            if (Projectile.ai[0] == 2) Projectile.scale = 0.4f;
            if (Projectile.ai[0] == 3) Projectile.scale = 0.8f;
            Projectile.netUpdate = true;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter > fpf)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }
            if (Projectile.ai[1] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item110, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Projectile.ai[1] = 1;
            }
            if (Projectile.frame >= Main.projFrames[Type])
            {
                Projectile.Kill();
            }
            Projectile.velocity = Vector2.Zero;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
        public override bool CanHitPlayer(Player target)
        {
            return Projectile.ai[0] == 0;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.scale);
            base.SendExtraAI(writer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.scale = reader.ReadSingle();
            base.ReceiveExtraAI(reader);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawPos = Projectile.Center;
            if (Projectile.ai[0] == 1)
            {
                drawPos = Projectile.Center + FlyingDutchman.BGOffset(1, Projectile.Center);
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: drawPos);

            if (Projectile.ai[0] == 1)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                shader.Apply();
                FargoSoulsUtil.GenericProjectileDraw(Projectile, Main.ColorOfTheSkies*0.2f, drawPos: drawPos);

                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
    }
}
