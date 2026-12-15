using System;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Nekomi
{
    public class NekomiDevi : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.DeviBoss.DeviBoss_Bosses.KEY;

        private bool IsVanity => Projectile.ai[2] == 1f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 12;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 50;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.netImportant = true;
            Projectile.timeLeft = 115;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.scale = 1;

            if (IsVanity)
            {
                EquipTexture head = EquipLoader.GetEquipTexture(EquipType.Head, Main.player[Projectile.owner].head);
                bool nekomiVanity = head != null && head.IsVanitySet(Main.player[Projectile.owner].head, Main.player[Projectile.owner].body, Main.player[Projectile.owner].legs);
                if (!(Main.player[Projectile.owner].Patreon().Closet && Main.player[Projectile.owner].FargoSouls().EridanusEmpower && nekomiVanity))
                {
                    Projectile.Kill();
                    return;
                }

                Projectile.timeLeft = 2;
                Projectile.direction = Projectile.spriteDirection = -Main.player[Projectile.owner].direction;
                Vector2 targetPos = Main.player[Projectile.owner].Center + new Vector2(150 * Projectile.direction, -50);

                if (Projectile.Distance(targetPos) > 30)
                    Movement(targetPos, 0.6f);

                if (++Projectile.frameCounter > 4)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= 4)
                        Projectile.frame = 0;
                }

                return;
            }

            if (++Projectile.ai[0] == 50) //spawn axe
            {
                Projectile.netUpdate = true;
                if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 offset = new Vector2(0, -275).RotatedBy(Math.PI / 4 * Projectile.spriteDirection);
                    FargoSoulsUtil.NewSummonProjectile(Projectile.GetSource_FromThis(), Projectile.Center + offset, Vector2.Zero, ModContent.ProjectileType<NekomiAxe>(),
                        Projectile.originalDamage, Projectile.knockBack, Projectile.owner, 0f, Projectile.identity);
                }
            }
            else if (Projectile.ai[0] < 100)
            {
                Projectile.direction = Projectile.spriteDirection = -Main.player[Projectile.owner].direction;
                Vector2 targetPos = Main.player[Projectile.owner].Center + new Vector2(100 * Projectile.direction, -100);

                if (Projectile.Distance(targetPos) > 50)
                    Movement(targetPos, 1f);
            }
            else if (Projectile.ai[0] == 99 || Projectile.ai[0] == 100)
            {
                Projectile.netUpdate = true;

                if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 targetPos = Main.MouseWorld;

                    Projectile.direction = Projectile.spriteDirection = Projectile.Center.X > targetPos.X ? 1 : -1;

                    targetPos.X += 180 * Projectile.direction;

                    if (Projectile.ai[0] == 100)
                    {
                        Projectile.velocity = (targetPos - Projectile.Center) / Projectile.timeLeft;

                        Projectile.position += Projectile.velocity; //makes sure the offset is right
                    }
                }
            }

            if (++Projectile.frameCounter > 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
        }

        private void Movement(Vector2 targetPos, float speedModifier)
        {
            if (Projectile.Center.X < targetPos.X)
            {
                Projectile.velocity.X += speedModifier;
                if (Projectile.velocity.X < 0)
                    Projectile.velocity.X += speedModifier * 2;
            }
            else
            {
                Projectile.velocity.X -= speedModifier;
                if (Projectile.velocity.X > 0)
                    Projectile.velocity.X -= speedModifier * 2;
            }
            if (Projectile.Center.Y < targetPos.Y)
            {
                Projectile.velocity.Y += speedModifier;
                if (Projectile.velocity.Y < 0)
                    Projectile.velocity.Y += speedModifier * 2;
            }
            else
            {
                Projectile.velocity.Y -= speedModifier;
                if (Projectile.velocity.Y > 0)
                    Projectile.velocity.Y -= speedModifier * 2;
            }
            if (Math.Abs(Projectile.velocity.X) > 24)
                Projectile.velocity.X = 24 * Math.Sign(Projectile.velocity.X);
            if (Math.Abs(Projectile.velocity.Y) > 24)
                Projectile.velocity.Y = 24 * Math.Sign(Projectile.velocity.Y);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.GetDrawPosition();
            Rectangle rectangle = new(80 * (Projectile.spriteDirection == -1 ? 3 : 2), 64 * Projectile.frame, 80, 64);
            Vector2 origin2 = rectangle.Size() / 2f;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.PinkDye);
            shader.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = new(255, 255, 255, 75);
                color27 = Projectile.GetAlpha(color27);
                color27 *= 0.75f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(texture, position, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 150) * Projectile.Opacity * 0.75f;
        }
    }
}