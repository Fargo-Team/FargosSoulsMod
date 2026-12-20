using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class MutantSpawn : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Pets.MutantSpawn.KEY;
        public int FrameX;
        public int mutantSpawnFrame;
        public int mutantSpawnFrameCounter;
        public float State;
        public enum StateType
        {
            Idle,
            Walk,
            Fall,
            Fly,
            SleepOrSit
        }
        public float animationDelay = 0;
        public float jumpDelay = 0;
        public float blinkDelay = 0;
        public bool shouldJump = false;
        public bool shouldTailSway = false;
        public bool shouldBlink = false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;

            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, Main.projFrames[Type], 4)
                .WithOffset(new(-10, 2))
                .WithCode(CustomPreviewAnimation)
                .WithSpriteDirection(-1);
        }
        private void CustomPreviewAnimation(Projectile proj, bool walking)
        {
            var p = (MutantSpawn)proj.ModProjectile;
            if (walking)
            {
                p.FrameX = 64;
                if (proj.frame >= 5)
                    proj.frame = 0;
            }
            else
            {
                p.FrameX = 0;
                if (proj.frame >= 5)
                    proj.frame = 0;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 34;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Pet;
            AIType = ProjectileID.BlackCat;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.extraUpdates = 1;
        }
        public bool yFlip; //used to suppress y velocity (pet fastfalls with an extra update per tick otherwise)
        public float notlocalai1 = 0f;
        public Player Owner => Main.player[Projectile.owner];
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(notlocalai1);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            notlocalai1 = reader.ReadSingle();
        }

        public override bool PreAI()
        {
            CheckRoutine(ModContent.BuffType<MutantSpawnBuff>());
            Animate();
            Owner.blackCat = false;
            return true;
        }
        public override void AI()
        {
            if(jumpDelay > 0)
                jumpDelay--;

            if (Owner.justJumped && Projectile.ai[0] != 1)
            {
                jumpDelay = 50;
                shouldJump = true;
            }
            if (shouldJump && jumpDelay == 0)
            {
                Projectile.velocity.Y -= 7f;
                shouldJump = false;
            }

            if (Projectile.tileCollide && Projectile.velocity.Y > 0) //pet updates twice per tick, this is called every tick; effectively gives it normal gravity when tangible
            {
                yFlip = !yFlip;
                if (yFlip)
                    Projectile.position.Y -= Projectile.velocity.Y;
            }

            if (Owner.velocity == Vector2.Zero) //run code when not moving
                BeCompanionCube();

            if (Projectile.ai[0] == 1)
                State = (int)StateType.Fly;

            if (Projectile.ai[0] == 0)
            {
                if (Projectile.velocity.X < 0.01f)
                {
                    State = (int)StateType.Idle;
                }
                if (Projectile.velocity.Y > 0.8f)
                    State = (int)StateType.Fall;

                if (Math.Abs(Projectile.velocity.X) > 0.5f)
                    State = (int)StateType.Walk;

                if (Owner.sitting.isSitting || Owner.sleeping.isSleeping)
                    State = (int)StateType.SleepOrSit;
            }

            if (State == (int)StateType.Idle)
            {
                animationDelay += 1f;
                if (animationDelay == 40f)
                    shouldTailSway = true;
                if (animationDelay > 70f)
                {
                    animationDelay = 0;
                    shouldTailSway = false;
                }
                int rand = Main.rand.Next(10);
                blinkDelay += 1f;
                if (blinkDelay == 100f + rand)
                    shouldBlink = true;
                if (blinkDelay > 110f + rand)
                {
                    blinkDelay = 0;
                    shouldBlink = false;
                }
            }
            if (State == (int)StateType.SleepOrSit)
            {
                int rand = Main.rand.Next(10);
                blinkDelay += 1f;
                if (blinkDelay == 100f + rand)
                    shouldBlink = true;
                if (blinkDelay > 110f + rand)
                {
                    blinkDelay = 0;
                    shouldBlink = false;
                }
            }
        }
        public override void PostAI()
        {
            Projectile.frame = mutantSpawnFrame;
            Projectile.frameCounter = mutantSpawnFrameCounter;
        }
        public void BeCompanionCube()
        {
            if (Main.dedServ)
                return;
            Player player = Main.player[Projectile.owner];
            Color color;
            color = Lighting.GetColor((int)Projectile.Center.X / 16, (int)Projectile.Center.Y / 16);
            Vector3 vector3_1 = color.ToVector3();
            color = Lighting.GetColor((int)player.Center.X / 16, (int)player.Center.Y / 16);
            Vector3 vector3_2 = color.ToVector3();

            if (vector3_1.Length() < 0.15f && vector3_2.Length() < 0.15)
            {
                notlocalai1 += 1;
            }
            else if (notlocalai1 > 0)
            {
                notlocalai1 -= 1;
            }

            notlocalai1 = MathHelper.Clamp(notlocalai1, -3600f, 600);

            if (notlocalai1 > Main.rand.Next(300, 600) && !player.immune)
            {
                notlocalai1 = Main.rand.Next(30) * -10 - 300;

                switch (Main.rand.Next(3))
                {
                    case 0: //stab
                        if (Projectile.owner == Main.myPlayer)
                        {
                            SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                            // TODO: figure out old args
                            player.Hurt(Terraria.DataStructures.PlayerDeathReason.ByOther(6), 777, 0, false, false, -1, false);
                            player.immune = false;
                            player.immuneTime = 0;
                        }
                        break;

                    case 1: //spawn mutant
                        if (Projectile.owner == Main.myPlayer)
                        {
                            FargoSoulsUtil.NewNPCEasy(Projectile.GetSource_FromThis(), Projectile.Center, ModContent.NPCType<MutantBoss>());
                            FargoSoulsUtil.PrintLocalization("Announcement.HasAwoken", new Color(175, 75, 255), Language.GetTextValue($"Mods.{Mod.Name}.NPCs.MutantBoss.DisplayName"));
                        }
                        break;

                    default:
                        if (Projectile.owner == Main.myPlayer)
                        {
                            CombatText.NewText(Projectile.Hitbox, Color.LimeGreen, Language.GetTextValue($"Mods.{Mod.Name}.Items.SpawnSack.NotSafe"));
                        }
                        break;
                }
            }
        }
        private void CheckRoutine(int buffType)
        {
            if (!Owner.Alive() || !Owner.HasBuff(buffType))
            {
                Owner.FargoSouls().MutantSpawn = false;
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            const int maxDistance = 2000;
            if (Projectile.Distance(Owner.Center) > maxDistance)
                Projectile.Center = Owner.Center;
        }
        private void Animate()
        {
            switch (State)
            {
                case (int)StateType.Idle:
                    FrameX = 0;
                    if (++mutantSpawnFrameCounter> 6)
                    {
                        mutantSpawnFrameCounter = 0;
                        if (shouldTailSway)
                        {
                            mutantSpawnFrame= ++mutantSpawnFrame % 5;
                        }
                        else
                            mutantSpawnFrame = 4;
                    }
                    break;

                case (int)StateType.Walk:
                    FrameX = 64;
                    if (++mutantSpawnFrameCounter > 3)
                    {
                        mutantSpawnFrameCounter = 0;
                        mutantSpawnFrame = ++mutantSpawnFrame % 5;
                    }
                    break;

                case (int)StateType.Fall:
                    FrameX = 128;
                    if (++mutantSpawnFrameCounter > 5)
                    {
                        mutantSpawnFrameCounter = 0;
                        mutantSpawnFrame = ++mutantSpawnFrame % 2;
                    }
                    if (mutantSpawnFrame == 2 || mutantSpawnFrame == 3 || mutantSpawnFrame == 4)
                        mutantSpawnFrame = 0;
                    break;

                case (int)StateType.Fly:
                    FrameX = 192;
                    if (++mutantSpawnFrameCounter > 5)
                    {
                        mutantSpawnFrameCounter = 0;
                        mutantSpawnFrame = ++mutantSpawnFrame % 4;
                    }
                    if (mutantSpawnFrame == 4)
                        mutantSpawnFrame = 0;
                    break;

                case (int)StateType.SleepOrSit:
                    if (!Owner.sleeping.FullyFallenAsleep)
                    {
                        FrameX = 256;
                        mutantSpawnFrame = 0;
                    }
                    else
                    {
                        FrameX = 320;
                        if (++mutantSpawnFrameCounter > 50)
                        {
                            mutantSpawnFrameCounter = 0;
                            mutantSpawnFrame = ++mutantSpawnFrame % 3;
                        }
                    }
                    break;
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = Main.player[Projectile.owner].position.Y > Projectile.Center.Y;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D mutantSpawn = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;

            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(FrameX, y3, 64, num156);
            Rectangle rectangleBlink = new(384, 0, 64, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 offset = Projectile.spriteDirection < 0 ? new Vector2(-10,0) : new Vector2(10, 0);

            Texture2D afterimages = FargoTexture.Content.Projectiles.Pets.MutantSpawn_Glow.Asset.Value;
            for (int i = 1; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.White * Projectile.Opacity * 0.4f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(afterimages, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY) + offset, new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(mutantSpawn, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + offset, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
            if (shouldBlink && State == (int)StateType.Idle)
                Main.EntitySpriteDraw(mutantSpawn, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + offset, new Microsoft.Xna.Framework.Rectangle?(rectangleBlink), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
            if (shouldBlink && State == (int)StateType.SleepOrSit && Owner.sitting.isSitting)
                Main.EntitySpriteDraw(mutantSpawn, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + offset + new Vector2(0,6), new Microsoft.Xna.Framework.Rectangle?(rectangleBlink), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);

            return false;
        }
    }
}