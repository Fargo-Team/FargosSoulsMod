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
    public class ChaosBallWarlock : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.ChaosBall;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 300;
            Projectile.scale = 1;
            Projectile.hostile = true;
            
            base.SetDefaults();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 6 * 60);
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
            _strip.PrepareStrip(Projectile.oldPos, Projectile.oldRot, ColorFunction, WidthFunction, -Main.screenPosition + Projectile.Size/2.1f, null, true);
            _strip.DrawTrail();
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();

            Main.spriteBatch.PrepareForShaders();

            //recolor the fireball to purple from orange with dye shader
            ArmorShaderData shader2 = GameShaders.Armor.GetShaderFromItemId(ItemID.PurpleDye);
            shader2.Apply(Projectile, new Terraria.DataStructures.DrawData?());
            
            Rectangle source = new Rectangle(0, t.Height() / Main.projFrames[ProjectileID.Flamelash] * Projectile.frame, t.Width(), t.Height() / Main.projFrames[ProjectileID.Flamelash]);

            Main.spriteBatch.Draw(t.Value, Projectile.Center - Main.screenPosition, source, lightColor, Projectile.rotation - MathHelper.PiOver2, new Vector2(source.Width / 2, source.Height * 0.6f), Projectile.scale, SpriteEffects.None, 1);
            if (Projectile.ai[0] == (int)AIType.Shotgun && Projectile.localAI[1] > 10)
            {
                ArmorShaderData shader3 = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(Color.White);
                shader3.Apply(Projectile, new Terraria.DataStructures.DrawData?());
                Main.spriteBatch.Draw(t.Value, Projectile.Center - Main.screenPosition, source,
                    lightColor * ((Projectile.localAI[1] - 10) / 40f),
                    Projectile.rotation - MathHelper.PiOver2,
                    new Vector2(source.Width / 2, source.Height * 0.6f),
                    Projectile.scale, SpriteEffects.None, 1);
            }

            //disable dye shader
            Main.spriteBatch.ResetToDefault();
            return false;
        }
        public enum AIType
        {
            Normal,
            Orbit,
            Shotgun,
            Fall
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Color.MediumPurple.ToVector3());
            Projectile.rotation = Projectile.velocity.ToRotation();
            AIType ai = (AIType)Projectile.ai[0];
            NPC owner = FargoSoulsUtil.NPCExists((int)Projectile.ai[1], NPCID.GoblinSummoner);
            Player target = FargoSoulsUtil.PlayerExists((int)Projectile.ai[2]);
            if (owner != null && target != null)
            {
                if (ai == AIType.Normal)
                {
                    if (Projectile.localAI[0] == 0)
                    {
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.AngleTo(target.Center), MathHelper.ToRadians(0.8f));
                        if (Projectile.Distance(owner.Center) > target.Distance(owner.Center))
                        {
                            Projectile.localAI[0] = 1;
                            
                        }
                    }
                }
                
            }
            if (ai == AIType.Shotgun)
            {
                int flightTime = 50;
                Projectile.localAI[1]++;
                if (Projectile.localAI[1] < 20)
                {
                    float x = Projectile.localAI[1] / 20f;

                    Projectile.scale = MathHelper.Lerp(0.1f, 2f, 1 - MathF.Pow(1 - x, 3));
                    Projectile.Resize((int)(20 * Projectile.scale), (int)(20 * Projectile.scale));
                }
                if (Projectile.localAI[1] >= flightTime - 40)
                {
                    Projectile.velocity *= 0.98f;
                }
                if (Projectile.localAI[1] >= flightTime)
                {
                    for (int i = 0; i < 30; i++)
                    {
                        Dust.NewDustDirect(Projectile.Center , 1, 1, DustID.Shadowflame, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                    }
                    SoundEngine.PlaySound(SoundID.Item89, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item110, Projectile.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Projectile.rotation.ToRotationVector2().RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-30, 30))) * Main.rand.NextFloat(10f, 15f), Projectile.type, Projectile.damage, 1, -1, (int)AIType.Normal, -1, Projectile.ai[2]);
                        }
                    }
                    Projectile.Kill();
                }

            }
            if (ai == AIType.Fall)
            {
                if (Projectile.velocity.Y < 10) Projectile.velocity.Y += 0.2f * (Projectile.velocity.Y > 0 ? 2 : 1);
                Projectile.velocity.X *= 0.98f;
            }
            if (ai == AIType.Orbit && owner != null)
            {
                if (Projectile.localAI[1] == 0) Projectile.localAI[0] = Projectile.velocity.ToRotation();
                Projectile.localAI[1]++;
                float x = Projectile.localAI[1] / 80;
                float dist = MathHelper.Lerp(0, 300, -(MathF.Cos(MathF.PI * x) - 1) / 2);
                if (Projectile.localAI[1] > 80) dist = 300;
                float speed = 2;
                if (Projectile.localAI[1] > 200)
                {
                    speed = MathHelper.Lerp(2, 0, (Projectile.localAI[1] - 200) / 60);
                }if (Projectile.localAI[1] > 260) speed = 0;
                if (Projectile.localAI[1] < 260)
                {
                    Projectile.localAI[0] += MathHelper.ToRadians(1 * speed);
                    Vector2 pos = owner.Center + new Vector2(0,-40) + new Vector2(dist, 0).RotatedBy(Projectile.localAI[0]);
                    //Projectile.velocity = Projectile.Center - pos;
                    Projectile.rotation = (pos - Projectile.Center).ToRotation();
                    Projectile.Center = pos;
                }
                if (Projectile.localAI[1] == 260)
                {
                    SoundEngine.PlaySound(SoundID.Item20, Projectile.Center);
                    Projectile.timeLeft = 200;
                    Projectile.velocity = Projectile.DirectionFrom(owner.Center + new Vector2(0, -40)) * 10;
                    Vector2 vel = -Projectile.velocity;
                    for (int i = 0; i < 10; i++)
                    {
                        Dust.NewDustDirect(Projectile.Center, 1, 1, DustID.Shadowflame, vel.X, vel.Y);
                    }
                    Projectile.netUpdate = true;
                }
                
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[ProjectileID.Flamelash])
                {
                    Projectile.frame = 0;
                }
                Projectile.frameCounter = 0;
            }
        }
        public VertexStrip _strip = new VertexStrip();
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 0.75f;
            return MathHelper.SmoothStep(baseWidth, 5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.MediumPurple, Color.DarkViolet, completionRatio);
        }
    }
}
