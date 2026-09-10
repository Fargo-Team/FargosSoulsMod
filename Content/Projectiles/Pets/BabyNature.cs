using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class BabyNature : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);

        private static Asset<Texture2D> Glow;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            Main.projPet[Type] = true;

            Glow = ModContent.Request<Texture2D>(Texture + "_Glow");
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 5, 5).WithOffset(new(-10, 0)).WithCode(CustomPreviewAnimation);
        }

        private void CustomPreviewAnimation(Projectile proj, bool walking)
        {
            var p = (BabyNature)proj.ModProjectile;
            if (walking)
            {
                p.FrameX = (int)AnimationType.Walk;
                proj.frameCounter = (int)(proj.frameCounter + 1f);

                if (proj.frame >= 4)
                    proj.frame = 0;
            }
            else
            {
                p.FrameX = (int)AnimationType.Idle;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 22;

            Projectile.aiStyle = ProjAIStyleID.Pet;
            Projectile.friendly = true;
            Projectile.netImportant = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(3, Main.projFrames[Type], FrameX, Projectile.frame);
            Vector2 origin = frame.Size() / 2;
            origin.Y += 25;

            var effects = Projectile.direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color color = Projectile.GetAlpha(lightColor) * Projectile.Opacity;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(Glow.Value, Projectile.Center - Main.screenPosition, frame, Color.White * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }

        public Player Owner => Main.player[Projectile.owner];
        public bool Idle => Math.Min(Projectile.velocity.X * Projectile.direction, 1) < 0.9f;
        public int FrameX;

        public ref float State => ref Projectile.ai[0];

        public enum StateType
        {
            Walk,
            Fly,
            Sleep
        }

        public enum AnimationType
        {
            Idle,
            Walk,
            Other
        }

        public override bool PreAI()
        {
            CheckRoutine(ModContent.BuffType<BabyNatureBuff>());

            Animate();

            const float gravity = 0.3f;
            switch (State)
            {
                case (int)StateType.Walk:
                    Projectile.velocity.Y += gravity;

                    int maxIdleTime = FargoSoulsUtil.SecondsToFrames(10);
                    if (Idle && Owner.afkCounter > maxIdleTime)
                    {
                        State = (int)StateType.Sleep;
                        FargoSoulsPlayer.Squeak(Projectile.Center, 0.5f);

                        return false;
                    }
                    break;

                case (int)StateType.Sleep:
                    Projectile.velocity.Y += gravity;
                    Projectile.velocity.X *= 0.95f;

                    const int idleMaxDistance = 150;
                    if (Projectile.Distance(Owner.Center) > idleMaxDistance)
                    {
                        State = (int)StateType.Walk;
                    }
                    return false;
            }

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;

                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.Item44 with { PitchRange = (0, 0.3f) }, Projectile.Center);
            }

            return true;
        }

        public override void AI()
        {
            if (State == (int)StateType.Fly)
            {
                Projectile.direction = Math.Sign(Owner.Center.X - Projectile.Center.X);
                Projectile.rotation = Projectile.velocity.X / 15;
            }
        }

        private void CheckRoutine(int buffType)
        {
            if (!Owner.Alive() || !Owner.HasBuff(buffType))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            const int maxDistance = 3000;
            if (Projectile.Distance(Owner.Center) > maxDistance)
                Projectile.Center = Owner.Center;
        }

        private void Animate()
        {
            const int animationSpeed = 5;
            const int maxWalkFrames = 3;

            switch (State)
            {
                case (int)StateType.Walk:
                    if (Idle)
                    {
                        FrameX = (int)AnimationType.Idle;
                        if (++Projectile.frameCounter > animationSpeed)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame = ++Projectile.frame % Main.projFrames[Type];
                        }
                    }
                    else
                    {
                        FrameX = (int)AnimationType.Walk;

                        if (Projectile.frame >= maxWalkFrames)
                            Projectile.frame = 0;

                        float speed = 0.1f + Projectile.velocity.Length() / 2;
                        Projectile.frameCounter += (int)speed;

                        if (Projectile.frameCounter > animationSpeed)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame++;
                        }
                    }
                    break;

                case (int)StateType.Fly:
                    FrameX = (int)AnimationType.Other;
                    Projectile.frameCounter = 0;
                    Projectile.frame = 0;
                    break;

                case (int)StateType.Sleep:
                    FrameX = (int)AnimationType.Other;
                    Projectile.frameCounter = 0;
                    Projectile.frame = 1;
                    break;
            }
        }
    }
}
