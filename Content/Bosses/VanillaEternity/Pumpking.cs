using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.PumpkinMoon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Fargowiltas.Assets.Textures.FargoMutantAssets;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class Pumpking : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Pumpking);

        public int AttackTimer;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            Asset<Texture2D> glow = TextureAssets.PumpkingFace;
            Asset<Texture2D> glowier = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.PumpkinMoon.PumpkingGlow.Asset;
            //Asset<Texture2D> cloak = TextureAssets.PumpkingCloak;

            //vanilla still draws this anyway so ig not
            //Rectangle cloakSource = new(0, cloak.Height() / 5 * ((int)npc.localAI[1]), cloak.Width(), cloak.Height() / 5);
            //spriteBatch.Draw(cloak.Value, npc.Center + new Vector2(0, 80) - Main.screenPosition, cloakSource, drawColor, 0, cloakSource.Size() / 2, 1, SpriteEffects.None, 1);

            Rectangle headSource = new Rectangle(0, 0, t.Width(), t.Height());
            Rectangle faceSource = new Rectangle(0, 0, glow.Width(), glow.Height());
            Vector2 drawPos = npc.Center + new Vector2(0, -3) - Main.screenPosition;
            float rot = npc.rotation;
            if (npc.ai[3] == 0)
            {
                float x = AttackTimer % 60;
                float z = Math.Clamp((x - 30) / 30f, 0, 1);
                drawPos += Main.rand.NextVector2Circular(4, 4) * z;
                rot += MathHelper.ToRadians(Main.rand.NextFloat(-10, 10) * z);
            }

                spriteBatch.Draw(t.Value, drawPos, npc.frame, npc.GetRealDrawColor(drawColor), rot, npc.frame.Size() / 2, 1, SpriteEffects.None, 1);
            if (npc.ai[3] == 0)
            {
                float x = AttackTimer % 60;
                float z = Math.Clamp((x - 30) / 30f, 0, 1);
                if (z > 0)
                {
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                    ArmorShaderData shader2 = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                    shader2.Apply(npc, new Terraria.DataStructures.DrawData?());
                    spriteBatch.Draw(t.Value, drawPos, npc.frame, new Color(255, 255, 100) * z*0.1f, rot, npc.frame.Size() / 2, 1, SpriteEffects.None, 1);
                    Main.spriteBatch.ResetToDefault();
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                    for (int i =0; i < 2; i++)
                        spriteBatch.Draw(glowier.Value, drawPos + Main.rand.NextVector2Circular(4, 4) * z, npc.frame with { Width = glowier.Width() }, new Color(255, 255, 0) * z, npc.rotation, (npc.frame with { Width = glowier.Width() }).Size() / 2, 1f, SpriteEffects.None, 1);
                    Main.spriteBatch.ResetToDefault();
                }
            }

            for (int i = 0; i < 4; i++)
                spriteBatch.Draw(glow.Value, npc.Center + new Vector2(0, -3) + Main.rand.NextVector2Circular(2,2) - Main.screenPosition, npc.frame, Color.White * 0.5f, npc.rotation, npc.frame.Size() / 2, 1, SpriteEffects.None, 1);
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            return base.SafePreAI(npc);
        }
        public override void AI(NPC npc)
        {
            //npc.velocity = Vector2.Zero;
            //npc.ai[3] = 0;
            npc.ai[1] = 0;
            //npc.ai[2] = 0;
            npc.localAI[2] = 0;
            AttackTimer++;
            if (AttackTimer > 180 && npc.ai[3] == 2)
            {
                AttackTimer = 0;
                npc.ai[3] = 1;
                npc.netUpdate = true;
            }
            if (AttackTimer > 280 && npc.ai[3] == 1)
            {
                AttackTimer = 0;
                npc.ai[3] = 0;
                npc.netUpdate = true;
            }
            if (npc.ai[3] == 0)
            {
                if (AttackTimer % 60 == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_FlameburstTowerShot, npc.Center);
                    Vector2 vel = new Vector2(5 * (AttackTimer % 120 == 0 ? 1 : -1), -25)  + npc.velocity;
                    for (int i = 0; i < 15; i++)
                    {
                        Dust d = Dust.NewDustDirect(npc.Center + new Vector2(0, 40), 0, 0, DustID.Torch);
                        d.velocity = Main.rand.NextVector2Circular(5, 5) + vel*0.2f + npc.velocity;
                    }
                    if (FargoSoulsUtil.HostCheck)
                        for (int i = 0; i < 5; i++)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + new Vector2(0, 40), vel.RotatedByRandom(MathHelper.ToRadians(5)) * Main.rand.NextFloat(0.8f, 1f), ModContent.ProjectileType<PumpkingFireball>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1);
                        }
                }
                npc.localAI[2] = 0;
                if (AttackTimer > 240)
                {
                    AttackTimer = 0;
                    npc.ai[3] = 2;
                    npc.netUpdate = true;
                }
            }
            //npc.velocity = Vector2.Zero;
            base.AI(npc);
        }
    }

    public class PumpkingPart : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PumpkingBlade);
        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailingMode[NPCID.PumpkingBlade] = 1;
            NPCID.Sets.TrailCacheLength[NPCID.PumpkingBlade] = 7;
        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
        }
        public int trailLength;
        public int attackState = 0;

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            for (int i = 0; i < trailLength; i++)
            {
                Color trailColor = Color.White;
                trailColor *= (float)(NPCID.Sets.TrailCacheLength[npc.type] - i) / trailLength * (trailLength / 7f);
                Vector2 oldPos = npc.oldPos[i];
                oldPos += npc.Size / 2;
                float oldRot = npc.oldRot[i];
                spriteBatch.Draw(t.Value, oldPos - Main.screenPosition, null, trailColor, npc.rotation, t.Size() / 2, npc.scale, npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            }
            Main.spriteBatch.ResetToDefault();
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override bool SafePreAI(NPC npc)
        {
            NPC owner = FargoSoulsUtil.NPCExists(npc.ai[1], NPCID.Pumpking);
            if (owner == null)
            {
                npc.active = false;
                return false;
            }
            npc.spriteDirection = -(int)npc.ai[0];
            int timer = owner.GetGlobalNPC<Pumpking>().AttackTimer;
            if (!owner.HasValidTarget)
            {
                Vector2 targetPos = owner.Center + new Vector2(-200 * npc.ai[0], 0);

                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 0.3f, 0.3f);
                npc.rotation = Utils.AngleLerp(npc.rotation, 0, 0.7f);
                return false;
            }
            Player target = Main.player[owner.target];
            if (owner.ai[3] == 0)
            {
                if (attackState > 0) attackState = 0;
                if (attackState == 0)
                {
                    trailLength = 0;
                    Vector2 targetPos = owner.Center + new Vector2(-80 * npc.ai[0], -40);
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 0.5f, 0.5f);
                    npc.rotation = Utils.AngleLerp(npc.rotation, MathHelper.ToRadians(-45 * npc.spriteDirection), 0.4f);
                }
            }
            if (owner.ai[3] == 2)
            {
                if (attackState > 1) attackState = 0;
                if (attackState == 0)
                {
                    trailLength = 0;
                    Vector2 targetPos = owner.Center + new Vector2(-140 * npc.ai[0], -80);
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 0.3f, 0.3f);
                    npc.rotation = Utils.AngleLerp(npc.rotation, MathHelper.ToRadians(-45*npc.spriteDirection), 0.4f);
                    if (timer == 100 && ((target.Center.X < owner.Center.X && npc.spriteDirection == -1) || (target.Center.X > owner.Center.X && npc.spriteDirection == 1)))
                    {
                        attackState = 1;
                    }
                }
                if (attackState == 1)
                {
                    float x = (timer - 100) / 60f;
                    Vector2 offset = new Vector2(-140 * npc.ai[0], -80);
                    offset = offset.RotatedBy(MathHelper.Lerp(0, MathHelper.ToRadians(100 * npc.spriteDirection) , x));
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, owner.Center + offset, npc.velocity, 0.8f, 0.8f);
                    npc.rotation = (npc.AngleFrom(owner.Center) + MathHelper.ToRadians(-20));
                    if (npc.spriteDirection == -1) npc.rotation = (npc.AngleTo(owner.Center) + MathHelper.ToRadians(20));
                    if (timer % 10 == 0)
                    {
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.DirectionFrom(owner.Center) * 0.1f, ProjectileID.FlamingScythe, FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, ai0: npc.rotation);
                        SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                    }
                    if (timer >= 160)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 0.1f, ProjectileID.FlamingScythe, FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, ai0: npc.rotation);
                        attackState = 0;
                    }
                }
            }
            if (owner.ai[3] == 1)
            {
                if (attackState == 0) {
                    if (trailLength > 0) trailLength--;
                    Vector2 targetPos = owner.Center + new Vector2(-200 * npc.ai[0], 0);

                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 0.3f, 0.3f);
                    npc.rotation = Utils.AngleLerp(npc.rotation, 0, 0.7f);
                    if ((timer == 100 && npc.ai[0] == 1) || (timer == 200 && npc.ai[0] == -1))
                    {
                        attackState = 1;
                        npc.velocity = npc.DirectionTo(target.Center) * 25;
                        SoundEngine.PlaySound(SoundID.Item71, npc.Center);
                    }
                }
                if (attackState == 1)
                {
                    if (trailLength < 7) trailLength++;
                    if (npc.Distance(owner.Center) > 500) attackState = 2;
                    npc.rotation = npc.velocity.ToRotation() + MathHelper.PiOver2;

                }
                if (attackState == 2)
                {
                    npc.velocity *= 0.95f;
                    if (npc.velocity.Length() < 1) attackState = 3;
                }
                if (attackState == 3)
                {
                    npc.rotation = npc.velocity.ToRotation() - MathHelper.PiOver2;
                    Vector2 targetPos = owner.Center + new Vector2(-200 * npc.ai[0], 0);
                    npc.velocity = npc.DirectionTo(targetPos) * 25;
                    if (npc.Distance(targetPos) < 150)
                    {
                        npc.velocity *= 0.4f;
                        attackState = 0;
                    }
                }
                
            }


            return false;
        }
    }
}
