using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.KingSlime;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SkyAndRain;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hallow
{
    public class RainbowSlime : Slimes
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.RainbowSlime);

        public bool SpawnedByOtherSlime;
        public bool MasoSlime;
        public int State;
        public int ThirdJumpCount;
        public float AttackCounter;
        public float StretchY;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(SpawnedByOtherSlime);
            binaryWriter.Write(State);
            binaryWriter.Write(ThirdJumpCount);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            SpawnedByOtherSlime = binaryReader.ReadBoolean();
            State = binaryReader.ReadInt32();
            ThirdJumpCount = binaryReader.ReadInt32();
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailingMode[NPCID.RainbowSlime] = 1;
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
            npc.buffImmune[BuffID.Wet] = true;
            if (!SpawnedByOtherSlime)
            {
                npc.lifeMax *= 4;
                npc.life = npc.lifeMax;
                npc.scale *= 2;
                npc.width *= 2;
                npc.height *= 2;
                npc.knockBackResist = 0f;
            }
            else
            {
                State = 1;
                AttackCounter = 31;
                Counter = 90;
            }

            if (MasoSlime)
            {
                npc.lifeMax *= 2;
                npc.life = npc.lifeMax;
                npc.scale *= 1.5f;
                npc.width = (int)(npc.width * 1.5f);
                npc.height = (int)(npc.height * 1.5f);
                npc.knockBackResist /= 2f;
            }
        }

        public override bool SafePreAI(NPC npc)
        {
            if (!SpawnedByOtherSlime || MasoSlime)
            {
                if (npc.GetLifePercent() <= 0.2f && npc.velocity.Y == 0)
                {
                    State = 0;
                    npc.dontTakeDamage = true;
                    npc.ai[0] = -100;
                    if (Counter == 0)
                    {
                        new ExpandingBloomParticle(npc.Center, Vector2.Zero, Main.DiscoColor, Vector2.One, Vector2.One * 30, 60, true, Color.Transparent).Spawn();
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/VanillaEternity/KingSlime/KSCharge"), npc.Center);
                    }
                    if (Counter++ >= 60)
                    {
                        npc.life = 0;
                        npc.dontTakeDamage = false;
                        npc.checkDead();
                    }
                }
            }
            else if (npc.dontTakeDamage)
            {
                if (Counter > 0) Counter--;
                if (Counter == 0) npc.dontTakeDamage = false;
            }
            return base.SafePreAI(npc);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);
            Player target = Main.player[npc.target];
            if (npc.wet)
            {
                if (npc.velocity.Y > -6f)
                    npc.velocity.Y = -6f;
            }
            if (State == 0)
            {
                if (npc.velocity.Y == 0)
                {
                    npc.ai[0] += 200; //always be bouncing
                    if (npc.ai[0] < -1500)
                    {
                        if (ThirdJumpCount++ >= (!SpawnedByOtherSlime ? 1 : 2))
                        {
                            State = 1;
                            ThirdJumpCount = 0;
                        }
                    }
                }
            }

            if (State == 1)
            {
                npc.knockBackResist = 0f;
                if (AttackCounter++ < 30)
                {
                    npc.ai[0] = -100; //stop
                    StretchY = FargoSoulsUtil.SineInOut(2 * (AttackCounter / 30));
                    StretchY = MathF.Pow(StretchY, 0.5f);
                    StretchY = MathHelper.Clamp(StretchY, 0, 1);
                }
                if (AttackCounter == 30)
                {
                    npc.TargetClosest();
                    npc.noTileCollide = true;
                    npc.velocity.Y = SpawnedByOtherSlime ? -14 : -18;
                    int direction = Math.Sign(target.Center.X - npc.Center.X);
                    int pastPlayer = SpawnedByOtherSlime ? 1000 : 2000;
                    Vector2 desiredDestination = target.Center + (Vector2.UnitX * pastPlayer * direction);

                    //jump arc stolen from old ks
                    float jumpTime = Math.Abs(2 * npc.velocity.Y / npc.gravity);
                    npc.velocity.X = (desiredDestination.X - npc.Center.X) / jumpTime;
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/VanillaEternity/KingSlime/KSJump"), npc.Center);

                    //jump higher if target is way higher
                    if (target.Center.Y < npc.position.Y + npc.height - 400)
                        npc.velocity.Y *= 1.5f;

                    for (int i = 0; i < (SpawnedByOtherSlime ? 10 : 20); i++)
                    {
                        int p = Dust.NewDust(npc.position, npc.width, npc.height, DustID.RainbowTorch, Alpha: 100, newColor: Main.DiscoColor, Scale: 2f);
                        Main.dust[p].noGravity = true;
                        Main.dust[p].velocity *= 5f;
                        Main.dust[p].velocity += -npc.velocity / 2;
                    }
                }
                if (AttackCounter > 30 && AttackCounter < 120)
                {
                    if (AttackCounter % (SpawnedByOtherSlime ? 12 : 6) == 0 && AttackCounter > 40 && Counter == 0 && FargoSoulsUtil.HostCheck)
                    {
                        SoundEngine.PlaySound(SoundID.Item17, npc.Center);
                        Vector2 vel = new(Main.rand.NextFloat(-0.5f, 0.5f), 2);
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Bottom, vel, ModContent.ProjectileType<RainbowSlimeSpike>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.5f), 0f, Main.myPlayer);
                    }

                    /*int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, npc.velocity, ProjectileID.RainbowBack, 0, 1);
                    if (p != Main.maxProjectiles)
                    {
                        Main.projectile[p].friendly = false;
                        Main.projectile[p].hostile = false;
                        Main.projectile[p].FargoSouls().Rainbow = true;
                        Main.projectile[p].Opacity /= 4;
                        Main.projectile[p].scale = SpawnedByOtherSlime ? 1 : 2;
                    }*/
                }
                if (AttackCounter > 90 && Counter == 0)
                    npc.TargetClosest();
                if (AttackCounter > 60)
                    npc.noTileCollide = false;
                if ((npc.velocity.Y == 0 && AttackCounter >= 60) || npc.wet)
                {
                    if (SpawnedByOtherSlime)
                        npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                    npc.noTileCollide = false;
                    State = 0;
                    AttackCounter = 0;
                }
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.Slimed, 120);
            target.AddBuff(ModContent.BuffType<FlamesoftheUniverseBuff>(), 120);
        }

        public override void ModifyHoverBoundingBox(NPC npc, ref Rectangle boundingBox)
        {
            boundingBox = npc.Hitbox;
        }

        public override bool CheckDead(NPC npc)
        {
            //spawn ks projectiles regardless of split
            if (FargoSoulsUtil.HostCheck)
            {
                int count = SpawnedByOtherSlime ? 3 : 6;
                for (int i = -count; i <= count; i++)
                {
                    Vector2 dir = -Vector2.UnitY.RotatedBy(MathHelper.PiOver2 * 0.6f * i / count);
                    dir = dir.RotatedByRandom(MathHelper.PiOver2 * 0.07f);
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + dir * Main.rand.NextFloat(10f, 40f), dir * Main.rand.NextFloat(8f, 14f), ModContent.ProjectileType<KingSlimeBall>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.66f), 0f, Main.myPlayer);
                }
            }

            if (!SpawnedByOtherSlime || MasoSlime)
            {
                npc.active = false;
                if (npc.DeathSound != null)
                    SoundEngine.PlaySound(npc.DeathSound.Value, npc.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    //split into 2
                    for (int i = -1; i < 2; i += 2)
                    {
                        int slimeIndex = NPC.NewNPC(npc.GetSource_FromAI(), (int)(npc.position.X + npc.width / 2), (int)(npc.position.Y + npc.height), NPCID.RainbowSlime);
                        if (slimeIndex != Main.maxNPCs)
                        {
                            NPC slime = Main.npc[slimeIndex];
                            slime.GetGlobalNPC<RainbowSlime>().SpawnedByOtherSlime = true;
                            if (!MasoSlime && WorldSavingSystem.MasochistModeReal)
                                slime.GetGlobalNPC<RainbowSlime>().MasoSlime = true;
                            slime.GetGlobalNPC<RainbowSlime>().ThirdJumpCount = i + 1;
                            slime.velocity = new Vector2(5 * i, -14);
                            //slime.dontTakeDamage = true;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, slimeIndex);
                        }
                    }
                }
                for (int i = 0; i < 20; i++)
                {
                    int p = Dust.NewDust(npc.position, npc.width, npc.height, DustID.RainbowTorch, Alpha: 100, newColor: Main.DiscoColor, Scale: 2f);
                    Main.dust[p].noGravity = true;
                    Main.dust[p].velocity *= 2f;
                }
                return false;
            }
            else if (FargoSoulsUtil.HostCheck)
            {
                //small chance to spawn a diva slime instead of normal slimes because there is whimsy on earth
                if (Main.rand.NextBool(15))
                {
                    NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.TownSlimeRainbow);
                    return base.CheckDead(npc);
                }

                List<int> slimes = [NPCID.Crimslime, NPCID.Pinky, NPCID.Gastropod, NPCID.CorruptSlime];
                for (int i = -1; i < 2; i += 2)
                {
                    int type = Main.rand.NextFromList(slimes.ToArray());
                    slimes.Remove(type);
                    int spawn = NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.BlueSlime);
                    Main.npc[spawn].SetDefaults(type);
                    Main.npc[spawn].velocity = new Vector2(5 * i, -14);
                }
            }

            return base.CheckDead(npc);
        }

        public float StretchX = 0;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (State == 1 && AttackCounter > 30 && AttackCounter < 120)
            {
                Main.instance.LoadProjectile(250);
                Texture2D rainbow = TextureAssets.Projectile[250].Value;
                Vector2 origin22 = new(rainbow.Width / 2, 0f);
                Vector2 npcorigin = npc.Size / 2;
                int traillength = (npc.scale > 1) ? npc.oldPos.Length - 1 : npc.oldPos.Length - 4;
                for (int i = traillength; i > 0; i--)
                {
                    Vector2 drawpos = npc.oldPos[i] + npcorigin;
                    if (drawpos != npcorigin)
                    {
                        Vector2 prevpos = npc.oldPos[i - 1] + npcorigin;
                        float rot = (prevpos - drawpos).ToRotation() - (float)Math.PI / 2f;
                        Vector2 rainbowscale = new(npc.scale, Vector2.Distance(drawpos, prevpos) / rainbow.Height);
                        Color c = Color.White with { A = 127 } * (1f - i / npc.oldPos.Length);
                        Main.EntitySpriteDraw(rainbow, drawpos - Main.screenPosition, null, c, rot, origin22, rainbowscale, effects);
                    }
                }
            }

            if (!npc.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.Transform);
            }

            var t = TextureAssets.Npc[npc.type].Value;
            var frameCount = Main.npcFrameCount[npc.type];
            var frameVertical = npc.frame.Y / npc.frame.Height;
            var frame = t.Frame(1, frameCount, 0, frameVertical);

            Vector2 scale = Vector2.One * npc.scale;
            float xStretch = MathF.Pow(Math.Abs(npc.velocity.Y) / 20f, 0.5f);
            StretchX = MathHelper.Lerp(StretchX, xStretch, 0.3f);
            if (StretchY > 0)
                scale.Y *= 1 - StretchY * 0.55f;
            if (StretchX > 0)
                scale.X *= 1 - StretchX * 0.42f;
            float offset = !SpawnedByOtherSlime ? 8f : 4f;

            var drawData = new DrawData(t, npc.Bottom - screenPos + new Vector2(0f, offset), frame, drawColor, npc.rotation, frame.Size() * new Vector2(0.5f, 1f), scale, effects);
            GameShaders.Misc["FargowiltasSouls:KingSlime"].Apply(drawData);
            drawData.Draw(spriteBatch);
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();
            return false;
        }
    }
}
