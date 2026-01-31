using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;
using Terraria.DataStructures;
using ReLogic.Content;
using Terraria.Graphics.Shaders;
using Terraria.Graphics;
using System;
using Terraria.Audio;
using System.IO;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    public class ShadowTentacle : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.ChaosBall;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
            //manual
            ProjectileID.Sets.TrailingMode[Type] = -1;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 50;
            Projectile.scale = 1;
            Projectile.hostile = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 25;
            base.SetDefaults();
            
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 5*60);
        }
        public override bool CanHitPlayer(Player target)
        {
            return Projectile.timeLeft > 35;
        }
        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] =  reader.ReadSingle();
        }
        public override void AI()
        {
            Projectile.damage = 1;
            if (Projectile.ai[0] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item103 with { MaxInstances = 3}, Projectile.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.ai[0] = Projectile.velocity.ToRotation() + MathHelper.ToRadians(Main.rand.NextFloat(-60, 60));
                    Projectile.ai[1] = Projectile.Center.X;
                    Projectile.ai[2] = Projectile.Center.Y;
                    Projectile.localAI[0] = Projectile.velocity.ToRotation();
                    Projectile.netUpdate = true;
                }
            }
            float x = 1 - Projectile.timeLeft / 50f;
            float angleInc = MathHelper.Lerp(0, 10, x);
            Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.ai[0], MathHelper.ToRadians(angleInc));
            if (Projectile.timeLeft < 30)
            {
                Projectile.velocity = Vector2.Zero;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.timeLeft > 30)
            {
                for (int i = Projectile.oldPos.Length-1; i > 0; i--)
                {
                    Projectile.oldPos[i] = Projectile.oldPos[i - 1];
                    Projectile.oldRot[i] = Projectile.oldRot[i - 1];
                }
                Projectile.oldPos[0] = Projectile.position;
                Projectile.oldRot[0] = Projectile.rotation;
            }
            else
            {
                for (int i = 0; i <  Projectile.oldPos.Length; i++)
                {
                    if (Projectile.oldPos[i] != null && Projectile.oldPos[i] != Vector2.Zero)
                    {
                        Vector2 origin = new Vector2(Projectile.ai[1], Projectile.ai[2]);
                        Projectile.oldPos[i] = Vector2.Lerp(Projectile.oldPos[i], (origin + Projectile.localAI[0].ToRotationVector2() * Projectile.oldPos[i].Distance(origin) * 0.8f), 0.08f);
                        if (i > 0)
                            Projectile.oldRot[i] = Projectile.oldPos[i].AngleFrom(Projectile.oldPos[i - 1]);
                    }
                    
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[ProjectileID.Flamelash];

            //forgot this was set to lightdisc when i couldnt figure it out but it looks fine so im not touching it
            //primtrail
            
            MiscShaderData shader = GameShaders.Misc["LightDisc"];
            shader.UseSaturation(-2.8f);
            shader.UseOpacity(5f);
            shader.Apply(null);
            shader.SetShaderTexture(TextureAssets.Extra[ExtrasID.FlameLashTrailShape]);
            shader.SetShaderTexture2(TextureAssets.Extra[ExtrasID.FlameLashTrailErosion]);
            _strip.PrepareStrip(Projectile.oldPos, Projectile.oldRot, ColorFunction, WidthFunction, -Main.screenPosition + Projectile.Size/2, null, true);
            _strip.DrawTrail();
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);

            //recolor the fireball to purple from orange with dye shader
            //ArmorShaderData shader2 = GameShaders.Armor.GetShaderFromItemId(ItemID.PurpleDye);
            //shader2.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            Rectangle source = new Rectangle(0, t.Height() / Main.projFrames[ProjectileID.Flamelash] * Projectile.frame, t.Width(), t.Height() / Main.projFrames[ProjectileID.Flamelash]);
            //Main.spriteBatch.Draw(t.Value, Projectile.Center - Main.screenPosition, source, lightColor, Projectile.rotation - MathHelper.PiOver2, new Vector2(source.Width/2, source.Height * 0.6f), Projectile.scale, SpriteEffects.None, 1);

            //disable dye shader
            //Main.spriteBatch.End();
            //Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            return false;
        }
        
        public VertexStrip _strip = new VertexStrip();
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 10f;
            if (Projectile.timeLeft < 10) baseWidth *= Projectile.timeLeft / 10f;

            return MathHelper.SmoothStep(1, baseWidth, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {

            int lastIndex = 0;
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == null || Projectile.oldPos[i] == Vector2.Zero)
                {
                    lastIndex = i - 1;
                    break;
                }
            }
            int currIndex = (int)(completionRatio * Projectile.oldPos.Length);
            float x = 1;
            if (currIndex >= lastIndex - 5)
            {
                Main.NewText("yo");
                x = 1 - (currIndex - (lastIndex-5)) / 4f;
            }
            float realPercent = (completionRatio * Projectile.oldPos.Length) / lastIndex;
            realPercent = Math.Clamp(realPercent, 0, 1);
            //Main.NewText(completionRatio * Projectile.oldPos.Length);
            //float x = 1 - realPercent;
            return Color.Lerp(new Color(68, 42, 94), new Color(42, 8, 77), completionRatio) * (x);
        }
    }
}
