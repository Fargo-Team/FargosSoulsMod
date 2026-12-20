using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    public class ChaosBall : ModProjectile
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
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 300;
            Projectile.scale = 0.05f;
            Projectile.hostile = true;

            base.SetDefaults();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 120);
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
            _strip.PrepareStrip(Projectile.oldPos, Projectile.oldRot, ColorFunction, WidthFunction, -Main.screenPosition + Projectile.Size / 2, null, true);
            _strip.DrawTrail();
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            //recolor the fireball to purple from orange with dye shader
            ArmorShaderData shader2 = GameShaders.Armor.GetShaderFromItemId(ItemID.PurpleDye);
            shader2.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            Rectangle source = new Rectangle(0, t.Height() / Main.projFrames[ProjectileID.Flamelash] * Projectile.frame, t.Width(), t.Height() / Main.projFrames[ProjectileID.Flamelash]);
            Main.spriteBatch.Draw(t.Value, Projectile.Center - Main.screenPosition, source, lightColor, Projectile.rotation - MathHelper.PiOver2, new Vector2(source.Width / 2, source.Height * 0.6f), Projectile.scale, SpriteEffects.None, 1);

            //disable dye shader
            Main.spriteBatch.ResetToDefault();
            return false;
        }
        public override void AI()
        {
            //grow
            if (Projectile.ai[0] < 60 * Goblins.SorcererSpeedModifier)
            {
                float scale = 1;
                NPC owner = FargoSoulsUtil.NPCExists(Projectile.ai[1], NPCID.GoblinSorcerer);
                if (owner != null && owner.TryGetGlobalNPC(out Goblins goblin) && goblin.BuffedTime > 0)
                {
                    scale = Goblins.SorcererBuffedModifier * 0.8f;
                }
                Vector2 center = Projectile.Center;
                Projectile.width = Projectile.height = (int)(16 * Projectile.scale);
                Projectile.ai[0]++;
                float x = Projectile.ai[0] / (60 * Goblins.SorcererSpeedModifier);
                Projectile.scale = MathHelper.Lerp(0, scale, 1 - MathF.Pow(1 - x, 3));
                if (Projectile.scale > scale) Projectile.scale = scale;
                Projectile.Center = center;
                Vector2 dustPos = center + new Vector2(40, 0).RotatedByRandom(MathHelper.TwoPi);
                Dust d = Dust.NewDustDirect(dustPos, 1, 1, DustID.ShadowbeamStaff, Scale: 0.8f);
                d.velocity = dustPos.DirectionTo(Projectile.position) * 8;
                if (owner != null)
                {
                    Projectile.Center = owner.Top - new Vector2(0, 20);
                }
                else
                {
                    Projectile.Kill();
                }
            }
            //launch
            if (Projectile.ai[0] == (int)(60 * Goblins.SorcererSpeedModifier))
            {
                int p = Player.FindClosest(Projectile.Center, 1, 1);
                if (p >= 0)
                {
                    Player player = Main.player[p];
                    Projectile.velocity = Projectile.DirectionTo(player.Center) * 7;
                    Projectile.ai[2] = p;
                }
                Vector2 center = Projectile.Center;
                Projectile.width = Projectile.height = 16;
                Projectile.Center = center;
                SoundEngine.PlaySound(SoundID.Item20, Projectile.Center);
                Projectile.ai[0]++;
                Projectile.netUpdate = true;

            }
            //home (slightly)
            if (Projectile.ai[0] > 60 * Goblins.SorcererSpeedModifier)
            {
                Player player = FargoSoulsUtil.PlayerExists(Projectile.ai[2]);
                if (player != null)
                {
                    Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.AngleTo(player.Center), MathHelper.ToRadians(0.5f));
                }
            }
            //shrink
            if (Projectile.timeLeft < 60 * Goblins.SorcererSpeedModifier)
            {
                float x = Projectile.timeLeft / (60f * Goblins.SorcererSpeedModifier);
                Projectile.scale = MathHelper.Lerp(0, 1, 1 - MathF.Pow(1 - x, 3));
                Projectile.width = Projectile.height = (int)(16 * Projectile.scale);
            }
            Lighting.AddLight(Projectile.Center, Color.MediumPurple.ToVector3());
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
            Projectile.rotation = Projectile.velocity.ToRotation();
            //flames of animation go up when not moving like irl fire
            if (Projectile.velocity == Vector2.Zero)
            {
                Projectile.rotation = MathHelper.PiOver2;
            }
            base.AI();
        }
        public VertexStrip _strip = new VertexStrip();
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 1f;
            return MathHelper.SmoothStep(baseWidth, 5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.MediumPurple, Color.DarkViolet, completionRatio);
        }
    }
}
