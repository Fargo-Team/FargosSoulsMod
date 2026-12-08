using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Content.Items.Armor.Eternal;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class PhantasmalRing : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.Mutant_Cell.KEY;
        private static Asset<Texture2D> MutantSphere_Glow;
        public List<Vector2> EyeLocations = [];
        private const float PI = (float)Math.PI;
        private const float rotationPerTick = PI / 45f;
        private const float threshold = 350;
        private float accel = 0;
        private float accel2 = 0;
        private float accel3 = 0;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
            if (!Main.dedServ)
            {
                MutantSphere_Glow = FargoTexture.Content.Bosses.MutantBoss.MutantSphereGlow.Asset;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale *= 1f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.alpha = 255;
        }
        public override void OnSpawn(IEntitySource source)
        {
            EyeLocations.Clear();
            for (int x = 0; x < 7; x++)
            {
                Vector2 drawOffset = new Vector2(threshold * Projectile.scale / 2f, 0f).RotatedBy(Projectile.ai[0]);
                drawOffset = drawOffset.RotatedBy(2f * PI / 7f * x);
                EyeLocations.Add(Projectile.Center + drawOffset);
            }
        }

        public override void AI()
        {
            if (Main.player[Projectile.owner].active && !Main.player[Projectile.owner].dead && Main.player[Projectile.owner].FargoSouls().PhantasmalRing)
            {
                Projectile.alpha = 0;
            }
            else
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = Main.player[Projectile.owner].Center;

            Projectile.timeLeft = 2;
            Projectile.scale = (1f - Projectile.alpha / 255f) * 0.5f;

            Projectile.ai[0] += rotationPerTick;
            if (Projectile.ai[0] > PI)
            {
                Projectile.ai[0] -= 2f * PI;
                Projectile.netUpdate = true;
            }
            accel += MathHelper.ToRadians(2);
            if (accel > PI)
            {
                accel -= 2f * PI;
            }

            accel2 += MathHelper.ToRadians(6);
            if (accel2 > PI)
            {
                accel2 -= 2f * PI;
            }

            accel3 += MathHelper.ToRadians(5);
            if (accel3 > PI)
            {
                accel3 -= 2f * PI;
            }

            for (int x = 0; x < 7; x++)
            {
                //this is so messy. too bad!
                Vector2 drawOffset = new Vector2(threshold * Projectile.scale / 2f, 0f).RotatedBy(Projectile.ai[0]);
                Vector2 drawOffset2 = new Vector2(threshold * Projectile.scale / 2f, 0f).RotatedBy(accel);
                Vector2 drawOffset3 = new Vector2(threshold * Projectile.scale / 2f, 0f).RotatedBy(accel2);
                Vector2 drawOffset4 = new Vector2(threshold * Projectile.scale / 2f, 0f).RotatedBy(accel3);
                drawOffset = drawOffset.RotatedBy(2f * PI / 7f * x);
                if (EyeLocations[x] != EyeLocations[1] || EyeLocations[x] != EyeLocations[4] || EyeLocations[x] != EyeLocations[2] || EyeLocations[x] != EyeLocations[6])
                    EyeLocations[x] = Projectile.Center + drawOffset;
                EyeLocations[1] = Projectile.Center + drawOffset2.RotatedBy(2f * PI / 7f * x);
                EyeLocations[4] = Projectile.Center + drawOffset3.RotatedBy(2f * PI / 7f * x);
                EyeLocations[2] = Projectile.Center + drawOffset2.RotatedBy(2f * PI / 7f * x);
                EyeLocations[6] = Projectile.Center + drawOffset4.RotatedBy(2f * PI / 7f * x);
            }

            if (++Projectile.localAI[0] > 20)
            {
                Projectile.localAI[0] = 0;
                if (Projectile.owner == Main.myPlayer && Main.player[Projectile.owner].HasEffect<MasoRing>())
                {
                    if (++Projectile.localAI[1] >= 7)
                        Projectile.localAI[1] = 0;
                    if (++Projectile.localAI[1] >= 7)
                        Projectile.localAI[1] = 0;
                    Projectile.localAI[2] = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1500, true);
                    NPC npc = FargoSoulsUtil.NPCExists(Projectile.localAI[2]);
                    if (npc != null)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(npc.Center), ModContent.ProjectileType<RingDeathray>(), Projectile.damage, 0f, Projectile.owner, Projectile.identity, Projectile.localAI[1]);
                    }
                }
            }
        }

        public override bool? CanDamage()
        {
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
        private static Core.WrapperShaderData<ShaderEffect.MutantCellGoopShader.Parameters>? Goop;
        public override void Load()
        {
            DrawAtLayerSystem.OnBeforeProjectiles += StartSpriteBatchDrawFunc;
            Goop = ShaderEffect.MutantCellGoopShader.CreateAutoloadPass();
            Goop.Parameters.Cell = new Vector2[7];
        }
        private static void StartSpriteBatchDrawFunc()
        {
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.ModProjectile is PhantasmalRing mproj)
                {
                    Main.spriteBatch.Begin();
                    mproj.DrawShader(p);
                    Main.spriteBatch.End();
                }
            }
        }
        public void DrawShader(Projectile projectile)
        {
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.HoneycombNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Goop.Parameters.time = Main.GlobalTimeWrappedHourly;
            Goop.Parameters.screenPosition = Main.screenPosition;
            Goop.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Goop.Parameters.projectileCenter = projectile.Center;
            Goop.Parameters.scale = projectile.scale;
            Goop.Parameters.iteration = 7f;
            for (int i = 0; i < 7; i++)
            {
                Goop.Parameters.Cell[i] = EyeLocations[i];
            }

            Goop.Apply();
            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame;
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = Projectile.GetAlpha(Color.White * projectile.Opacity * .3f);
            Texture2D glow = MutantSphere_Glow.Value;
            int rect1 = glow.Height;
            int rect2 = 0;
            Rectangle glowrectangle = new(0, rect2, glow.Width, rect1);
            Vector2 gloworigin2 = glowrectangle.Size() / 2f;
            Color glowcolor = Color.Lerp(new Color(196, 247, 255, 0), Color.Transparent, 0.2f);

            for (int x = 0; x < 7; x++)
            {
                Main.EntitySpriteDraw(texture2D13, EyeLocations[x] - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(glow, EyeLocations[x] - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(glowrectangle), glowcolor,
                    Projectile.rotation, gloworigin2, Projectile.scale * 0.8f, SpriteEffects.None, 0);
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity * .3f;
        }
    }
}