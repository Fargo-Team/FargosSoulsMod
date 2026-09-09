using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MechanicalBosses
{
    public class MechElectricOrb : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Bosses/MechanicalBosses", Name);
        public static readonly SoundStyle ShotSound = FargosSoundRegistry.ElectricOrbShot with { PitchVariance = 0.3f, Volume = 7f };
        public const int Red = 0;
        public const int Blue = 1;
        public const int Yellow = 2;
        public const int Green = 3;
        private ref float ColorAI => ref Projectile.ai[2];
        public float ColorType
        {
            get => Projectile.friendly || (WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors) || Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()) ? ColorAI : Red;
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 10;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.alpha = 50;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.hostile = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            Rectangle trailHitbox = projHitbox;
            trailHitbox.X = (int)Projectile.oldPosition.X;
            trailHitbox.Y = (int)Projectile.oldPosition.Y;
            if (trailHitbox.Intersects(targetHitbox))
                return true;

            return false;
        }

        bool lastSecondAccel;

        public override void AI()
        {
            if (++Projectile.frameCounter > 6)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }
            if (Projectile.localAI[1] == 0)
            {
                SoundEngine.PlaySound(ShotSound with { Volume = 0.3f, MaxInstances = 4 }, Projectile.position);
                Projectile.localAI[1] = 1f;

                //doing it this way so projs that inherit from Electric Orb dont inherit the accel
                lastSecondAccel = Projectile.type == ModContent.ProjectileType<MechElectricOrb>();
            }

            if (Projectile.localAI[0] == 0)
                Projectile.localAI[0] = Main.rand.NextBool() ? 1 : -1;
            Projectile.Opacity = 1;
            Projectile.rotation += MathF.PI * 0.05f * Projectile.localAI[0];

            Color color = ColorType switch
            {
                Blue => Color.Teal,
                Green => Color.Green,
                Yellow => Color.Yellow,
                _ => Color.Red
            };

            if (Main.rand.NextBool(6))
            {
                Vector2 dir = Vector2.Normalize(-Projectile.velocity.RotatedByRandom(MathF.PI * 0.2f));
                float spd = Math.Max(4, Projectile.velocity.Length() / 2);
                Particle p = new ElectricSpark(Projectile.Center, dir * spd, color * 0.7f, Main.rand.NextFloat(0.7f, 1f), 20);
                p.Spawn();
            }

            float r = color.R / 255f;
            float g = color.G / 255f;
            float b = color.B / 255f;
            Lighting.AddLight(Projectile.Center, r, g, b);

            if (lastSecondAccel && Projectile.ai[0] == -1 && --Projectile.ai[1] < 0)
                Projectile.velocity *= 1.03f;

            //cap proj velocity so to reduce the gap in its hitbox
            float ratio = Projectile.velocity.Length() / (Projectile.width * 3);
            if (ratio > 1)
                Projectile.velocity /= ratio;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            switch (ColorAI)
            {
                case Blue: // destro
                    target.AddBuff(BuffID.Electrified, 60);
                    break;
                case Green: // spaz
                    target.AddBuff(BuffID.CursedInferno, 120);
                    break;
                case Yellow: // reti
                    target.AddBuff(BuffID.Ichor, 180);
                    break;
                default: // prime
                    target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 180);
                    break;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);

            Color color = ColorType switch
            {
                Blue => Color.Teal,
                Green => Color.Green,
                Yellow => Color.Yellow,
                _ => Color.Red
            };

            for (int i = 0; i < 3; i++)
            {
                Vector2 dir = Vector2.Normalize(-Projectile.velocity.RotatedByRandom(MathF.PI)) * Main.rand.NextFloat();
                float spd = Math.Max(2, Projectile.velocity.Length() / 4);
                Particle p = new ElectricSpark(Projectile.Center, dir * spd, color * 0.7f, Main.rand.NextFloat(0.7f, 1f), 20);
                p.Spawn();
            }

            if (!Main.dedServ)
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position, new Vector2(Projectile.velocity.X * 0.05f, Projectile.velocity.Y * 0.05f), Main.rand.Next(16, 18), 1f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int sizeX = texture.Width / 4;
            int frameY = Projectile.frame * sizeY;
            int frameX = (int)ColorType * sizeX;
            Rectangle rectangle = new(frameX, frameY, sizeX, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i += 0.33f)
            {
                Color oldColor = ColorType switch
                {
                    Blue => Color.Teal,
                    Green => Color.Green,
                    Yellow => Color.Yellow,
                    _ => Color.Red
                };
                oldColor.A = 50;
                float modifier = (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                oldColor *= modifier;
                float scale = (Projectile.scale / 2) + (Projectile.scale * modifier / 2);
                int max0 = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max0 < 0)
                    continue;
                Vector2 oldPos = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max0], 1 - i % 1) + (origin / 2);
                float oldRot = Projectile.oldRot[max0];
                Main.EntitySpriteDraw(texture, oldPos - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, oldColor,
                    oldRot, origin, scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Color.White,
                    Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}