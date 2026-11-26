using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using static Fargowiltas.Assets.Textures.FargoMutantAssets;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class PoisonFireball : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaBlaze1;
        public override void SetDefaults()
        {
            
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = false;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            base.SetStaticDefaults();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
           
            base.OnHitPlayer(target, info);
        }
        //VertexStrip _strip = new();
        //float trailWidth = 0;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Rectangle source = new(0, t.Height() / Main.projFrames[Type] * Projectile.frame, t.Width(), t.Height() / Main.projFrames[Type]);



            float x = (200 - Projectile.timeLeft) / 200f;
            float whiteness = (MathF.Sin(x * 40 * x - 1.5f) + 1) / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            ArmorShaderData shader2 = GameShaders.Armor.GetShaderFromItemId(ItemID.SilverDye);
            shader2.Apply(Projectile, new Terraria.DataStructures.DrawData?());
            
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, source, Color.Orange with { A = 80}, Projectile.rotation, source.Size() / 2, Projectile.scale + whiteness/3, SpriteEffects.None);
            Main.spriteBatch.ResetToDefault();





            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            ArmorShaderData shader3 = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                shader3.Apply(Projectile, new Terraria.DataStructures.DrawData?());
                //float z = 1 - Projectile.timeLeft / 60f;

                Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, source, Color.White * whiteness, Projectile.rotation, source.Size() / 2, Projectile.scale + whiteness/3, SpriteEffects.None);
                Main.spriteBatch.ResetToDefault();
            


            return false;
        }
        //public virtual Color stripColor(float progress)
        //{
        //    float lerpValue = Utils.GetLerpValue(0.1f, 0.5f, progress, true);
            
        //    Color result = Color.Lerp(Color.Lerp(Color.White, Color.Orange, 1 * 0.5f), new Color(152, 52, 235), lerpValue) * (1f - Utils.GetLerpValue(0f, 0.98f, progress, false));
        //    result.A /= 8;
        //    return result;
        //}
        //public float stripWidth(float progress)
        //{
        //    return MathHelper.Lerp(trailWidth * 0.9f, trailWidth * 0.5f, progress);
        //}
        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (FargoSoulsUtil.HostCheck)
                Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PoisonCloud>(), Projectile.damage, 1, -1);
            base.OnKill(timeLeft);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Y != Projectile.velocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y;
            }
            if (oldVelocity.X != Projectile.velocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X;
            }
            if (Projectile.timeLeft > 60)
            {
                Projectile.timeLeft = 60;
            }
            return false;
        }
        public override void AI()
        {
            
            NPC owner = Main.npc[(int)Projectile.ai[0]];
            Vector2 targetPos = Projectile.Center + Vector2.UnitX;
            if (owner != null && owner.active && owner.type == ModContent.NPCType<DragonSnatcher>())
            {
                Projectile.Center = owner.Center + new Vector2(-20,0).RotatedBy(owner.rotation);
                targetPos = owner.Center + owner.rotation.ToRotationVector2()*-100;
            }
            else
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.timeLeft > 180)
            {
                float x = (200 - Projectile.timeLeft) / 20f;
                
                Projectile.scale = MathHelper.Lerp(0, 1.5f, Easing.OutSine(x));
            }
            Lighting.AddLight(Projectile.Center, TorchID.Orange);
            if (Projectile.timeLeft % 2 == 0 && !Main.dedServ) 
            {
                Particle p = new SmokeCloudParticle(Projectile.Center + new Vector2(0, 10).RotatedByRandom(MathHelper.ToRadians(360)), Projectile.velocity * 0.8f, new Color(152, 52, 235), 30, Main.rand.NextFloat(0.5f, 0.7f), 1);
                p.Spawn();
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frame++;
                if (Projectile.frame >= 4)
                {
                    Projectile.frame = 0;
                }
                Projectile.frameCounter = 0;
            }
            base.AI();
        }
    }
}
