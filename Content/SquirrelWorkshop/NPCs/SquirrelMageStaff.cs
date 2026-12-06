using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.SquirrelWorkshop.Enemies;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.NPCs
{

    public class SquirrelMageStaff : ModProjectile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.NPCs.SquirrelMageStaff.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 63;
            Projectile.height = 63;
            //Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
        }
        public float ItemTime;
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float Variant => ref Projectile.ai[1];
        public ref float TelegraphTime => ref Projectile.ai[2];
        public ref float ProjectileCheck => ref Projectile.localAI[0];
        public override bool? CanDamage() => false;
        public int DustType => ((int)Variant) switch { 0 => DustID.GemAmethyst, 1 => DustID.GemTopaz, 2 => DustID.GemSapphire, 3 => DustID.GemEmerald, 4 => DustID.GemRuby, 5 => DustID.AmberBolt, _ => DustID.GemDiamond };
        public override bool CanHitPlayer(Player target) => false;
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.scale = 0;
        }
        Vector2 projTarget;
        public override bool PreAI()
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return false;
            }
            NPC npc = Main.npc[npcIndex];
            if (!npc.TypeAlive([ModContent.NPCType<SquirrelMage>()]) || !npc.HasPlayerTarget)
            {
                Projectile.Kill();
                return false;
            }
            float increment = 1;
            ItemTime += increment;

            if (Projectile.frameCounter++ % RuneWizardStaff.FramesPerFrame == 0)
            {
                Projectile.frame++;
                Projectile.frame %= Main.projFrames[Type];
            }

            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * npc.height / 4;
            if (ItemTime <= 30)
            {
                if (ItemTime <= 10)
                    Projectile.scale += 0.1f;
                Projectile.scale = Math.Min(Projectile.scale, 1);
                if (npc.HasPlayerTarget)
                {
                    Projectile.velocity = npc.DirectionTo(Main.player[npc.target].Center);
                    projTarget = Main.player[npc.target].Center;
                    npc.direction = Projectile.velocity.X.NonZeroSign();
                }
                    
                else
                    Projectile.Kill();
            }

            Vector2 dir = Vector2.Normalize(Projectile.velocity);
            Vector2 wandTip = Projectile.Center + dir * Projectile.height * 0.3f;
            if (ItemTime < TelegraphTime && Projectile.scale >= 1)
            {
                Dust d = Dust.NewDustPerfect(wandTip, DustType);
                d.velocity += dir;
                d.noGravity = true;
            }
            if (ItemTime == TelegraphTime) // shot
            {
                float distance = (projTarget - wandTip).Length();
                SoundEngine.PlaySound(SoundID.Item43, Projectile.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    int p = Projectile.NewProjectile(npc.GetSource_FromThis(), wandTip, dir * 16, ModContent.ProjectileType<SquirrelMageStaffShot>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Variant, distance);
                }
                
            }
            else if (ItemTime > TelegraphTime) // recoil, dissappear
            {
                float recTime = ItemTime - TelegraphTime;
                Vector2 desiredDir = new(-npc.direction * 0.6f, -1);
                Projectile.velocity = Projectile.velocity.RotateTowards(desiredDir.ToRotation(), Math.Max(0, 0.3f - recTime / 50));

                if (recTime >= 30)
                {
                    Projectile.scale -= 0.1f;
                    if (recTime >= 40)
                    {
                        Projectile.Kill();
                    }
                }
            }


            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            float offset = 16 * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            Projectile.timeLeft = 2;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            Projectile.frame = (int)Variant;
            var rectangle = Projectile.GetDefaultFrame();
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rotation = Projectile.rotation;


            Main.EntitySpriteDraw(texture, pos, rectangle, Projectile.GetAlpha(lightColor), rotation, rectangle.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }
    }
}
