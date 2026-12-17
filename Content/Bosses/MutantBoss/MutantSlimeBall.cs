
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantSlimeBall : ModProjectile
    {
        public int sheet => (int)Projectile.localAI[0];
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantSlimeBall_2.KEY;
        private static Asset<Texture2D> MutantSlimeBall_1;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            if (!Main.dedServ)
            {
                MutantSlimeBall_1 = FargoTexture.Content.Bosses.MutantBoss.MutantSlimeBall_1.Asset;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.aiStyle = -1;
            //Projectile.aiStyle = 14;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hostile = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.scale = 1.5f;
            Projectile.alpha = 50;

            Projectile.extraUpdates = 0;
            Projectile.timeLeft = 90 * (Projectile.extraUpdates + 1);
        }

        public override void OnSpawn(IEntitySource source)
        {
            //choose a texture to use
            Projectile.localAI[0] = Main.rand.Next(1, 3);
            Projectile.ai[2] = Main.rand.Next(Projectile.localAI[0] == 2 ? 12 : 18);
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - (float)Math.PI / 2;

            if (++Projectile.frameCounter % 4 == 0)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            if (++Projectile.localAI[1] > 10 && Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()))
            {
                float yOffset = Projectile.Center.Y - Main.npc[EModeGlobalNPC.mutantBoss].Center.Y;
                if (Math.Sign(yOffset) == Math.Sign(Projectile.velocity.Y) && Projectile.Distance(Main.npc[EModeGlobalNPC.mutantBoss].Center) > 1200 + Projectile.ai[0])
                    Projectile.timeLeft = 0;
            }
        }

        public override void OnKill(int timeleft)
        {
            Color color = new(0, 80, 255, 100);
            switch (Projectile.ai[2])
            {
                case <= 2: color = new(0, 80, 255, 100); break;
                case <= 5: color = new(0, 220, 40, 100); break;
                case <= 8: color = new(200, 0, 255, 150); break;
                case <= 11: color = new(250, 30, 90, 90); break;
                case <= 14: color = new(0, 0, 0, 50); break;
                case <= 17: color = new(255, 30, 0, 100); break;
            }

            if (!Projectile.hostile)
            {
                for (int i = 0; i < 20; i++)
                {
                    int num469 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.TintableDust, -Projectile.velocity.X * 0.2f,
                        -Projectile.velocity.Y * 0.2f, 150, color, 2f);
                    Main.dust[num469].noGravity = true;
                    Main.dust[num469].velocity *= 2f;
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = MathHelper.Clamp(sheet, 1, 2) == 2 ? Terraria.GameContent.TextureAssets.Projectile[Type].Value : MutantSlimeBall_1.Value;
            int num156 = texture2D13.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new((texture2D13.Width / (Projectile.localAI[0] == 2 ? 12 : 18)) * (int)Projectile.ai[2], y3, texture2D13.Width / (Projectile.localAI[0] == 2 ? 12 : 18), num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = color26 * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}