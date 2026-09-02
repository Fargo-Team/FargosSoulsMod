using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public class TrojanSquirrelHead : TrojanSquirrelLimb
    {
        public bool ReverseHeadAnimation = false;

        public int HeadAnimationType;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 5;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            NPC.lifeMax = 600;
            NPC.DeathSound = FargosSoundRegistry.TrojanHeadDeath;
            NPC.width = baseWidth = 90;
            NPC.height = baseHeight = 78;
        }

        public ref float State => ref NPC.ai[0];
        public enum StateEnum
        {
            Idle,
            Acorns,
            Squirrels
        }
        public override void AI()
        {
            //return;
            base.AI();

            if (body == null)
                return;

            NPC.velocity = Vector2.Zero;
            NPC.target = body.target;
            NPC.direction = NPC.spriteDirection = body.direction;
            NPC.Center = body.Bottom + new Vector2(NPC.direction < 0 ? -10 : 30f * NPC.direction, -163f) * body.scale;
            NPC.damage = 0; // no contact damage

            switch ((int)State)
            {
                case (int)StateEnum.Idle:
                    if (body.ai[0] == 0 && body.localAI[0] <= 0)
                    {
                        NPC.ai[1] += WorldSavingSystem.EternityMode ? 1.5f : 1f;

                        //HeadAnimationType = 1;

                        if (body.dontTakeDamage)
                            NPC.ai[1] += 1f;

                        int threshold = 240;

                        //structured like this so body gets priority first
                        int stallPoint = threshold - 30;
                        if (NPC.ai[1] > stallPoint)
                        {
                            TrojanSquirrel squirrel = body.As<TrojanSquirrel>();
                            if (squirrel.arms != null && squirrel.arms.ai[0] != 0f) //wait if other part is attacking
                                NPC.ai[1] = stallPoint;
                        }

                        if (NPC.ai[1] > threshold && Math.Abs(body.velocity.Y) < 0.05f)
                        {
                            State = 1 + NPC.ai[2];
                            NPC.ai[1] = 0;
                            if (Main.expertMode)
                                NPC.ai[2] = NPC.ai[2] == 0 ? 1 : 0;
                            NPC.netUpdate = true;

                        }
                    }
                    break;

                case (int)StateEnum.Acorns: //acorn spray
                    if (NPC.ai[1] == 0 && !WorldSavingSystem.MasochistModeReal)
                    {
                        //telegraph
                        SoundEngine.PlaySound(FargosSoundRegistry.TrojanGunStartup with { PauseBehavior = PauseBehavior.PauseWithGame}, NPC.Center);
                        HeadAnimationType = 2;


                        Vector2 pos = NPC.Center;
                        pos.X += 22 * NPC.direction; //FUCKING LAUGH
                        pos.Y += 22;

                        /*
                        for (int j = 0; j < 20; j++)
                        {
                            int d = Dust.NewDust(pos, 0, 0, DustID.GrassBlades, Scale: 3f);
                            Main.dust[d].noGravity = true;
                            Main.dust[d].velocity *= 4f;
                            Main.dust[d].velocity.X += NPC.direction * Main.rand.NextFloat(6f, 18f);
                        }
                        */
                    }
                    int atkFreq = body.dontTakeDamage || WorldSavingSystem.MasochistModeReal ? 45 : 45;
                    if (++NPC.ai[1] % atkFreq == 0)
                    {
                        int atkC = (int)(NPC.ai[1] / atkFreq);
                        bool doAttack = true;
                        if (!WorldSavingSystem.MasochistModeReal && NPC.localAI[1] == 0)
                        {
                            NPC.localAI[1] = 1;
                            doAttack = false; //skip the first normally
                        }

                        if (doAttack)
                        {
                            Vector2 pos = ShootCenter;

                            const float gravity = 0.2f;
                            float time = 100f;
                            int mult = WorldSavingSystem.MasochistModeReal ? 110 : 75;
                            Vector2 distance = Main.player[NPC.target].Center + Vector2.UnitX * NPC.direction * mult * (4 - atkC) - pos;// + player.velocity * 30f;
                            int minDist = 240;
                            distance.X = Math.Max(Math.Abs(distance.X), minDist) * Math.Sign(distance.X);
                            distance *= 1.2f;
                            distance.X /= time;
                            distance.Y = distance.Y / time - 0.5f * gravity * time;
                            for (int i = 1; i < 4; i++)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    SoundEngine.PlaySound(FargosSoundRegistry.TrojanCannon, pos);
                                    Vector2 rand = Main.rand.NextVector2Square(-0.45f, 0.75f);
                                    rand.X += NPC.direction * (i - 2) * 0.7f;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, distance + rand,
                                        ModContent.ProjectileType<TrojanAcorn>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                                }
                            }
                        }
                    }

                    if (NPC.ai[1] > 210)
                    {
                        State = (int)StateEnum.Idle;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                        //HeadAnimationType = 1;
                    }
                    break;

                case (int)StateEnum.Squirrels: //squirrel barrage
                    {
                        HeadAnimationType = 4;

                        NPC.ai[1]++;

                        int duration = 60 * 4;
                        int freq = 80;
                        if (WorldSavingSystem.MasochistModeReal)
                        {
                            freq = (int)(freq * 3f / 4);
                            duration = (int)(duration * 3f / 4);
                        }

                        body.velocity.X *= 0.99f;

                        if (NPC.ai[1] > freq && NPC.ai[1] % freq < 20)
                        {

                        }
                        else
                        {
                            if (NPC.frame.X == 138 * 3)
                            {
                                NPC.frame.Y = 0;
                                NPC.frameCounter = 0;
                            }
                        }
                        if (NPC.ai[1] % freq == 0)
                        {
                            float safe1 = body.Center.X + NPC.direction * Main.rand.Next(200, 500);
                            float safe2 = safe1 + NPC.direction * 400;

                            int dist = 24;
                            int safeSize = 110;
                            SoundEngine.PlaySound(SoundID.Item61, ShootCenter);


                            for (int i = 0; i < 50; i++)
                            {
                                Vector2 pos = body.Center + NPC.direction * Vector2.UnitX * dist * i;
                                if (Math.Abs(pos.X - safe1) < safeSize || Math.Abs(pos.X - safe2) < safeSize)
                                    continue;
                                ShootSquirrelAt(pos);
                            }



                        }

                        if (NPC.ai[1] > duration)
                        {
                            State = (int)StateEnum.Idle;
                            NPC.ai[1] = 0;
                            NPC.netUpdate = true;
                            //HeadAnimationType = 1;
                        }
                    }
                    break;
            }
        }

        public override void FindFrame(int frameHeight)
        {

            switch (HeadAnimationType)
            {
                //Walking.
                case 1:
                    {
                        NPC.frame.X = 0;
                        if (++NPC.frameCounter >= 12)
                        {
                            NPC.frameCounter = 0;

                            if (NPC.frame.Y >= frameHeight * 2)
                                ReverseHeadAnimation = true;

                            if (NPC.frame.Y <= 0)
                                ReverseHeadAnimation = false;

                            if (ReverseHeadAnimation)
                            {
                                NPC.frame.Y -= frameHeight;
                            }
                            else
                                NPC.frame.Y += frameHeight;
                        }
                    }
                    break;

                //Acorns
                case 2:
                    {
                        if (NPC.frame.X == 0)
                            NPC.frame.X = 138;
                        if (NPC.frame.X == 138)
                        {
                            if (++NPC.frameCounter >= 12)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                            }
                            if (NPC.frame.Y == frameHeight * 4)
                            {
                                NPC.frameCounter--;
                                NPC.frame.Y = 0;
                                NPC.frame.X += 138;
                            }
                        }
                        if (NPC.frame.X == 138 * 2)
                        {
                            if (++NPC.frameCounter >= 12)
                            {

                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;

                            }
                            if (NPC.frame.Y == frameHeight * 4)
                            {
                                NPC.frameCounter--;
                                NPC.frame.Y = 0;
                                NPC.frame.X += 138;
                            }
                        }
                        if (NPC.frame.X == 138 * 3)
                        {
                            if (++NPC.frameCounter >= 12)
                            {
                                if (NPC.frame.Y >= frameHeight * 3)
                                    NPC.frame.Y = 0;
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;

                            }
                        }

                        if (State != (int)StateEnum.Acorns)
                            HeadAnimationType = 3;

                    }
                    break;

                //Close head again.
                case 3:
                    {
                        if (NPC.frame.X > 138 * 3)
                            NPC.frame.X = 138 * 3;
                        if (NPC.frame.X == 138)
                        {
                            if (++NPC.frameCounter >= 6)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y -= frameHeight;
                            }
                            if (NPC.frame.Y == 0)
                            {
                                NPC.frameCounter--;
                                NPC.frame.Y = 0;
                                NPC.frame.X = 0;
                                HeadAnimationType = 1;
                            }
                        }
                        if (NPC.frame.X == 138 * 2)
                        {
                            if (++NPC.frameCounter >= 6)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y -= frameHeight;

                            }
                            if (NPC.frame.Y == 0)
                            {
                                NPC.frameCounter--;
                                NPC.frame.Y = frameHeight * 4;
                                NPC.frame.X -= 138;
                            }
                        }
                        if (NPC.frame.X == 138 * 3)
                        {
                            if (++NPC.frameCounter >= 6)
                            {
                                if (NPC.frame.Y == 0)
                                {
                                    NPC.frameCounter--;
                                    NPC.frame.Y = frameHeight * 4;
                                    NPC.frame.X -= 138;
                                }

                                NPC.frameCounter = 0;
                                NPC.frame.Y -= frameHeight;

                            }
                        }

                    }
                    break;

                //Squirrel Rain
                case 4:
                    {
                        if (NPC.frame.X == 0)
                            NPC.frame.X = 138;
                        if (NPC.frame.X == 138)
                        {
                            if (++NPC.frameCounter >= 3)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                            }
                            if (NPC.frame.Y == frameHeight * 4)
                            {
                                NPC.frameCounter--;
                                NPC.frame.Y = 0;
                                NPC.frame.X += 138;
                            }
                        }
                        if (NPC.frame.X == 138 * 2)
                        {
                            if (++NPC.frameCounter >= 3)
                            {

                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;

                            }
                            if (NPC.frame.Y == frameHeight * 4)
                            {
                                NPC.frameCounter--;
                                NPC.frame.Y = 0;
                                NPC.frame.X += 138;
                            }
                        }
                        if (NPC.frame.X == 138 * 3)
                        {
                            if (++NPC.frameCounter >= 3)
                            {
                                if (NPC.frame.Y >= frameHeight * 3)
                                    NPC.frame.Y = 0;
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;

                            }
                        }

                        if (State != (int)StateEnum.Squirrels)
                            HeadAnimationType = 3;
                    }
                    break;
                default:
                    goto case 1;
            }

        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture2D13 = TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = new Rectangle(NPC.frame.X, NPC.frame.Y, NPC.frame.Width / 4, NPC.frame.Height);
            Vector2 origin2 = rectangle.Size() / 2f;
            //NPC.direction = 1;


            Color color26 = drawColor;
            color26 = NPC.GetAlpha(color26);

            SpriteEffects effects = NPC.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (body != null)
            {
                var trojan = body.As<TrojanSquirrel>();
                Main.EntitySpriteDraw(texture2D13, body.Top - screenPos + new Vector2(10f, NPC.gfxOffY - 30 * NPC.scale) + trojan.bodyOffset, new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, NPC.rotation, origin2, NPC.scale, effects, 0);
            }

            return false;
        }
        public Vector2 ShootCenter => NPC.Center + NPC.direction * Vector2.UnitX * NPC.scale * 30f;
        private void ShootSquirrelAt(Vector2 target)
        {
            float gravity = 0.3f;
            const float origTime = 100;
            float time = origTime;
            if (body.dontTakeDamage)
                time -= 10;
            if (WorldSavingSystem.MasochistModeReal)
                time -= 10;

            gravity *= origTime / time;

            Vector2 distance = target - ShootCenter;// + player.velocity * 30f;
            distance.X += Main.rand.NextFloat(-40, 40);
            distance.X /= time;
            distance.Y = distance.Y / time - 0.5f * gravity * time;

            distance.Y += Main.rand.NextFloat(-1f, 1f) * 0.4f;

            distance.X += Math.Min(4f, Math.Abs(NPC.velocity.X)) * Math.Sign(NPC.velocity.X);

            if (FargoSoulsUtil.HostCheck)
            {
                float ai1 = time + Main.rand.Next(-10, 11) - 1;
                Projectile.NewProjectile(NPC.GetSource_FromThis(), ShootCenter, distance,
                    ModContent.ProjectileType<TrojanSquirrelProj>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, gravity, ai1);
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                Vector2 pos = NPC.Center;
                if (!Main.dedServ)
                {
                    Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"TrojanSquirrelGore1").Type, NPC.scale);
                    Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>("Fargowiltas", $"TophatSquirrelGore").Type, NPC.scale);
                }
            }
        }
    }
}
