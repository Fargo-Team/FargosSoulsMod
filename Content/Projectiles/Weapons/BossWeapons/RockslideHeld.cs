using System;
using System.IO;
using System.Linq;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class RockslideHeld : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 12;
            ProjectileID.Sets.NoLiquidDistortion[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 25;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.FargoSouls().DeletionImmuneRank = 1;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public float shakeAmount;
        public int FrameX;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(shakeAmount);
            writer.Write(FrameX);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            shakeAmount = reader.Read();
            FrameX = reader.ReadInt32();
        }
        public override bool? CanDamage() => false;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner == null || !owner.Alive() || (!owner.channel && Projectile.ai[0] == 1) || owner.CannotUseItems())
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.frameCounter++ >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            //direction
            Vector2 pcenter = owner.RotatedRelativePoint(owner.MountedCenter);
            if (Main.myPlayer == Projectile.owner)
                Projectile.spriteDirection = Projectile.direction = owner.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
            Projectile.position = pcenter + new Vector2(24f * owner.direction, 0) - Projectile.Size / 2f;
            owner.ChangeDir(Projectile.direction);
            owner.heldProj = Projectile.whoAmI;
            owner.SetDummyItemTime(2);
            owner.itemRotation = Projectile.rotation * Projectile.direction;
            Vector2 visualCenter = Projectile.Center + new Vector2(-6 * Projectile.direction, 0);

            if (Projectile.ai[0] > 0) //in endlag
            {
                if (Projectile.ai[1] == 0)
                    Projectile.ai[1] = Projectile.ai[0];

                if (Projectile.ai[0] > 1) // 1 tells it to die rather than 0
                    Projectile.ai[0]--;

                if (Projectile.ai[0] < Projectile.ai[1] / 2)
                {
                    FrameX = 1;
                    Projectile.frame = (int)Math.Round(MathHelper.Lerp(6, 0, Projectile.ai[0] / (int)(Projectile.ai[1] / 2)), MidpointRounding.AwayFromZero);
                }
            }
            else
            {
                //spawn proj
                int rock = ModContent.ProjectileType<RockslideRock>();
                if (!Main.projectile.Where(p => p.active && p.type == rock && p.ai[2] == 0 && p.owner == owner.whoAmI).Any())
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), visualCenter - Vector2.UnitY * 200, Main.rand.NextVector2CircularEdge(1, 1), rock, Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                }

                //dust
                Projectile p = Main.projectile.FirstOrDefault(p => p.active && p.type == rock && p.ai[2] == 0 && p.owner == owner.whoAmI, null)!;
                if (p != null && owner.CheckMana(owner.HeldItem))
                {
                    shakeAmount = p.ai[1] - 4f;
                    if ((p.ai[1] < 5 && Main.rand.NextBool(2)) || Main.rand.NextBool(5))
                    {
                        float scale = 1f + (0.1f * p.ai[1]);
                        Dust d = Dust.NewDustPerfect(visualCenter + Main.rand.NextVector2Circular(2, 2), ModContent.DustType<RockslideDust>(), Scale: scale);
                        d.velocity += new Vector2(0, Main.rand.NextFloat(-1, -2));
                        d.customData = p;
                    }
                }
            }

            if (FrameX == 0 || Projectile.frame < 3)
                Lighting.AddLight(visualCenter, Color.Orange.ToVector3());
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = t.Frame(2, 12, FrameX, Projectile.frame);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (FrameX == 0 || Projectile.frame < 3)
            {
                Texture2D gate = TextureAssets.Extra[ExtrasID.PortalGateHalo2].Value;
                Color c = Color.OrangeRed;
                c.A = 0;
                c *= 0.3f;
                Vector2 pos = Projectile.Center + new Vector2(-5 * Projectile.spriteDirection, -9);
                Vector2 scale = Vector2.One * Projectile.scale;
                scale.X *= 0.5f;
                Main.spriteBatch.Draw(gate, pos - Main.screenPosition, null, c, Projectile.rotation, gate.Size() / 2, scale, spriteEffects, 0);
            }

            //incorrect sheeting whateverrrr ignore it
            Vector2 offset = FrameX == 1 ? new(-8 * Projectile.spriteDirection, 0) : Vector2.Zero;

            //why do you make my arm glow :(
            /*Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2;
                Main.EntitySpriteDraw(t, Projectile.Center + offset + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Color.Goldenrod, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            }
            Main.spriteBatch.ResetToDefault();*/

            Main.spriteBatch.Draw(t, Projectile.Center + offset - Main.screenPosition, rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}