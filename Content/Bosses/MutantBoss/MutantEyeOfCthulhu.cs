using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantEyeOfCthulhu : ModProjectile
    {
        public override string Texture => FargoTexture.EModeResprites.NPC_4.KEY;
        private static Asset<Texture2D> ChainTexture;

        // For flail spin, used to keep track of rotation. For charges, used to set the angle of the charge.
        private ref float SpinAmt => ref Projectile.ai[0];

        private ref float MutantIndex => ref Projectile.ai[2];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = Main.npcFrameCount[NPCID.EyeofCthulhu];
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;

            if (!Main.dedServ)
                ChainTexture = ModContent.Request<Texture2D>(FargoTexture.Content.Projectiles.Weapons.FinalUpgrades.PhantasmalLeashFlailChain.KEY);
        }

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.timeLeft = 450;

            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.alpha = 255;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.hurtCooldowns[1] == 0;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }

        private const float BaseDistance = 425f;
        private const float ScytheOffset = MathHelper.Pi / 3f;
        private const float DashSpeed = 28f;

        public override bool? CanDamage()
        {
            return Projectile.ai[1] >= 30;
        }

        bool spawned;

        public override void AI()
        {
            int npcIndex = (int)MutantIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }
            NPC mutant = Main.npc[npcIndex];
            if (!mutant.TypeAlive([ModContent.NPCType<MutantBoss>()]) || !mutant.HasPlayerTarget)
            {
                Projectile.Kill();
                return;
            }
            if (!(mutant.HasPlayerTarget && Main.player[mutant.target] is Player player && player.Alive()))
            {
                Projectile.Kill();
                return;
            }

            if (mutant.ai[1] < 190)
            {
                mutant.direction = mutant.spriteDirection = (Projectile.Center.X > mutant.Center.X).ToDirectionInt();
            }

            void SpawnProjectile(Vector2 position, Vector2 initialVel)
            {
                Vector2 target = mutant.Center;
                target += Projectile.SafeDirectionTo(target).RotatedBy(ScytheOffset) * 180f;
                float angle = Projectile.SafeDirectionTo(target).ToRotation();

                int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), position, initialVel, ModContent.ProjectileType<MutantEyeServant>(), Projectile.damage, 0, Main.myPlayer);
                if (p != Main.maxProjectiles)
                {
                    Main.projectile[p].timeLeft = Projectile.timeLeft + 210;
                }
            }

            if (!spawned)
            {
                spawned = true;

                SoundEngine.PlaySound(SoundID.ForceRoar, Projectile.Center);

                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<GlowRing>(), 0, 0f, Main.myPlayer, -1, NPCID.EyeofCthulhu);
            }

            float spinEndTime = 200f;
            if (++Projectile.ai[1] < 105f)
            {
                Projectile.alpha -= 8;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;

                SpinAmt += MathHelper.Pi / (Projectile.ai[1] >= 60 ? 20f : 30f);
                float spinDist = MathF.Sin(Projectile.ai[1] / 105f) * BaseDistance;
                Projectile.Center = mutant.Center + Vector2.UnitX.RotatedBy(SpinAmt) * spinDist;
                Projectile.velocity = Vector2.Zero;
                Projectile.rotation = Utils.DirectionTo(mutant.Center, Projectile.Center).ToRotation() - MathHelper.PiOver2;
            }
            else if (Projectile.ai[1] < spinEndTime)
            {
                SpinAmt += MathHelper.Pi / 16f;
                if ((Projectile.ai[1] - 105f) % 30 == 29) SpinAmt += MathHelper.Pi / 45f;

                float spinDist = BaseDistance + MathF.Abs(MathF.Sin(MathHelper.TwoPi * Projectile.ai[1] / 105f)) * 50f;
                Vector2 desiredPos = mutant.Center + Vector2.UnitX.RotatedBy(SpinAmt) * spinDist;
                Projectile.velocity = desiredPos - Projectile.Center;
                Projectile.rotation = Utils.DirectionTo(mutant.Center, Projectile.Center).ToRotation() - MathHelper.PiOver2;

                int freq = ModeHandler.MasochistMode ? 4 : 5;
                if (FargoSoulsUtil.HostCheck && Projectile.ai[1] % freq  == 0)
                {
                    //SpawnProjectile(Projectile.Center, Vector2.Zero);
                    SpawnProjectile(Projectile.Center, Utils.DirectionTo(mutant.Center, Projectile.Center).RotatedByRandom(MathHelper.Pi * 0.06f) * Main.rand.NextFloat(10f, 20f));          
                }
            }
            else
            {
                int chargeInc = ModeHandler.MasochistMode ? 60 : 80;

                if (Projectile.ai[1] == spinEndTime)
                {
                    Projectile.localAI[0] = mutant.Center.X;
                    Projectile.localAI[1] = mutant.Center.Y;
                    SoundEngine.PlaySound(SoundID.Item52, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit19, Projectile.Center);
                    //Projectile.velocity = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2() * DashSpeed * 0.9f;
                    Projectile.velocity *= 0.4f;
                }

                float chargeTimer = Projectile.ai[1] - spinEndTime;
                if (chargeTimer % chargeInc == 0 && Projectile.ai[1] <= spinEndTime + chargeInc * 2)
                {
                    if (Projectile.ai[1] > spinEndTime)
                    {
                        SoundEngine.PlaySound(SoundID.ForceRoarPitched, Projectile.Center);
                        Projectile.velocity = Projectile.DirectionTo(Main.player[mutant.target].Center) * DashSpeed * 1.25f;
                        Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
                        SpinAmt = SpinAmt + MathHelper.Pi + Main.rand.NextFloat(-MathHelper.PiOver4 / 2, MathHelper.PiOver4 / 2);
                    }
                    else
                        SpinAmt = (Projectile.Center + Projectile.velocity * 30).DirectionFrom(Main.player[mutant.target].Center).ToRotation() + Main.rand.NextFloat(-MathHelper.PiOver4 / 2, MathHelper.PiOver4 / 2);
                }

                if (chargeTimer % chargeInc >= chargeInc / 4f && Projectile.ai[1] < spinEndTime + chargeInc * 2 || Projectile.ai[1] < spinEndTime + chargeInc)
                {
                    Vector2 destination = player.Center + Vector2.UnitX.RotatedBy(SpinAmt) * BaseDistance;
                    Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, destination, Projectile.velocity, 1.25f, 1.25f);

                    Projectile.rotation = Projectile.rotation.ToRotationVector2().RotateTowards(Projectile.DirectionTo(Main.player[mutant.target].Center).ToRotation() - MathHelper.PiOver2, 0.22f).ToRotation();
                }
            }

            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= (Projectile.ai[1] >= spinEndTime ? Main.projFrames[Projectile.type] : Main.projFrames[Projectile.type] / 2))
                    Projectile.frame = 0;
            }
            if (Projectile.ai[1] >= spinEndTime && Projectile.frame < 3)
                Projectile.frame = 3;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }

        public override void OnKill(int timeLeft)
        {
            Vector2 goreSpeed = Projectile.oldVelocity / 10f;
            for (int i = 0; i < 2; i++)
            {
                if (!Main.dedServ)
                {
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)), goreSpeed, ModContent.Find<ModGore>(Mod.Name, $"Gore_8").Type);
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)), goreSpeed, ModContent.Find<ModGore>(Mod.Name, $"Gore_9").Type);
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)), goreSpeed, ModContent.Find<ModGore>(Mod.Name, $"Gore_10").Type);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int npcIndex = (int)MutantIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                return false;
            }
            NPC mutant = Main.npc[npcIndex];
            if (!mutant.TypeAlive([ModContent.NPCType<MutantBoss>()]))
            {
                return false;
            }

            Texture2D eye = TextureAssets.Projectile[Type].Value;
            int texHeight = eye.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = texHeight * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, eye.Width, texHeight);
            Vector2 origin = rectangle.Size() / 2f;
            Color color26 = Projectile.GetAlpha(lightColor);

            // Chain
            if (Projectile.ai[1] < 200f)
            {
                Texture2D chain = ChainTexture.Value;
                Vector2 chainPos = Projectile.Center;
                Vector2 chainOrigin = chain.Size() * 0.5f;
                Vector2 chainToMutant = mutant.Center.MoveTowards(chainPos, 4f) - chainPos;
                Vector2 unitChainToMutant = chainToMutant.SafeNormalize(Vector2.Zero);

                float chainSegmentLength = chain.Height;
                if (chainSegmentLength == 0)
                    chainSegmentLength = 10;
                float chainRotation = unitChainToMutant.ToRotation() + MathHelper.PiOver2;
                float chainLengthLeft = chainToMutant.Length() + chainSegmentLength / 2f;

                while (chainLengthLeft > 0f)
                {
                    Color chainColor = Lighting.GetColor(chainPos.ToTileCoordinates()) * Projectile.Opacity;
                    Main.EntitySpriteDraw(chain, chainPos - Main.screenPosition, null, chainColor, chainRotation, chainOrigin, 1f, SpriteEffects.None);

                    chainPos += unitChainToMutant * chainSegmentLength;
                    chainLengthLeft -= chainSegmentLength;
                }
            }

            // Afterimages
            if (Projectile.ai[1] >= 105)
            {

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

                float scale = (Main.mouseTextColor / 200f - 0.35f) * 0.3f + 0.9f;
                scale *= Projectile.scale;

                for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
                {
                    Color afterColor = color26 * 0.75f;
                    afterColor *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                    Vector2 afterPos = Projectile.oldPos[i] + Projectile.Size / 2f;
                    float afterRot = Projectile.oldRot[i];
                    Main.EntitySpriteDraw(eye, afterPos - Main.screenPosition, rectangle, afterColor, afterRot, origin, scale, SpriteEffects.None);
                }
                Main.spriteBatch.ResetToDefault();
            }

            // Eye itself
            Main.EntitySpriteDraw(eye, Projectile.Center - Main.screenPosition, rectangle, color26, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}

