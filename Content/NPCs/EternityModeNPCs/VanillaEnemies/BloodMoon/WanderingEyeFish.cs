using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EyeOfCthulhu;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.BloodMoon
{
    public class WanderingEyeFish : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.EyeballFlyingFish);

        public int TeleDashTimer;
        public int DashCount;
        public Vector2 Pos1;
        public Vector2 Pos2;
        public Vector2 Pos3;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(TeleDashTimer);
            binaryWriter.Write(DashCount);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
            TeleDashTimer = binaryReader.ReadInt32();
            DashCount = binaryReader.ReadInt32();
        }

        public override bool SafePreAI(NPC npc)
        {
            if (npc.HasPlayerTarget && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0) && !Main.dayTime)
                TeleDashTimer++;
            Player player = Main.player[npc.target];
            DelegateMethods.v3_1 = new Vector3(0.8f, 0f, 0);
            Utils.PlotTileLine(npc.Center, npc.Center + npc.velocity, 10, DelegateMethods.CastLight);

            if (TeleDashTimer == 360) //warning flashes
            {
                for (int i = 0; i < 300; i++) // 300 attempts to find 3 valid spots
                {
                    Vector2 pos = player.Center + Main.rand.NextVector2Circular(16 * 20, 16 * 15);
                    if (Collision.CanHitLine(npc.Center, 0, 0, pos, 0, 0) && pos.Distance(player.Center + player.velocity) > 16 * 5)
                    {
                        if (Pos1 == Vector2.Zero)
                            Pos1 = pos;
                        else if (Pos2 == Vector2.Zero && pos.Distance(Pos1) > 16 * 5)
                            Pos2 = pos;
                        else if (Pos3 == Vector2.Zero && pos.Distance(Pos2) > 16 * 5 && pos.Distance(Pos1) > 16 * 5)
                            Pos3 = pos;
                        else break;
                    }
                }
            }
            if (TeleDashTimer == 370) SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = 0.8f }, Pos1);
            if (TeleDashTimer == 380) SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = 0.8f }, Pos2);
            if (TeleDashTimer == 390) SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = 0.8f }, Pos3);

            if (TeleDashTimer >= 360)
            {
                if (Pos1 == Vector2.Zero || Pos2 == Vector2.Zero || Pos3 == Vector2.Zero) //find spots again bc something broke
                {
                    TeleDashTimer = 359;
                }
                else if (TeleDashTimer == 360)
                    SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = 0.8f }, npc.Center);
                if (TeleDashTimer < 390)
                {
                    npc.velocity = Vector2.Zero;
                    npc.spriteDirection = npc.direction = npc.DirectionTo(Pos1).X.NonZeroSign();
                    npc.rotation = npc.SafeDirectionTo(Pos1).ToRotation() + (npc.spriteDirection == -1 ? MathHelper.Pi : 0);
                }
                if (TeleDashTimer >= 390)
                {
                    float coag = npc.FargoSouls().BloodDrinker ? (int)1.5f : 1;
                    if (DashCount == 0 && Pos1 != Vector2.Zero)
                    {
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, Pos1, npc.velocity, 1f * coag, 2f * coag);
                        if (npc.Center.Distance(Pos1) <= 16) SpawnScythes(npc);
                    }
                    if (DashCount == 1 && Pos2 != Vector2.Zero)
                    {
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, Pos2, npc.velocity, 1f * coag, 2f * coag);
                        if (npc.Distance(Pos2) <= 16) SpawnScythes(npc);
                    }
                    if (DashCount == 2 && Pos3 != Vector2.Zero)
                    {
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, Pos3, npc.velocity, 1f * coag, 2f * coag);
                        if (npc.Distance(Pos3) <= 16) SpawnScythes(npc);
                    }
                    npc.rotation = npc.velocity.ToRotation() * npc.spriteDirection;
                    for (int i = 0; i < 2; ++i)
                    {
                        Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.FireworksRGB, npc.velocity.X, npc.velocity.Y, 100, newColor: Color.DarkRed, Scale: 1.2f);
                        d.noGravity = true;
                        d.velocity /= 4f;
                        d.velocity -= npc.velocity;
                    }
                }
                if (TeleDashTimer >= 1200 || DashCount == 3) // reset everything
                {
                    TeleDashTimer = npc.life <= npc.lifeMax / 2 ? 180 : 60;
                    DashCount = 0;
                    Pos1 = Pos2 = Pos3 = Vector2.Zero;
                }
                return false;
            }
            else return base.SafePreAI(npc);
        }
        public void SpawnScythes(NPC npc)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                float rng = MathHelper.ToRadians(Main.rand.NextFloat(0, 360));
                for (int i = 0; i < 5; i++)
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, new Vector2(1f, 1f).RotatedBy(2 * Math.PI / 5 * i + rng), ModContent.ProjectileType<BloodScythe>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0, Main.myPlayer, ai2: 1);
            }
            DashCount += 1;
        }
        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
            target.AddBuff(ModContent.BuffType<AnticoagulationBuff>(), 600);
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D shine = FargoTexture.AdditiveTextures.BloomFlare.Asset.Value;
            float lerp = Utils.Remap(TeleDashTimer, 375, 360, 0f, 1f);
            if (TeleDashTimer >= 360 && TeleDashTimer <= 375)
            {
                Vector2 position = npc.Center + npc.rotation.ToRotationVector2() * npc.spriteDirection * npc.width * 0.4f;
                Main.DrawPrettyStarSparkle(lerp * 5, SpriteEffects.None, position - screenPos, Color.PaleVioletRed with { A = 0 }, Color.Lerp(Color.IndianRed, Color.Red, 0.8f), lerp, 0f, 0.15f, 0.85f, 1f, (float)Math.PI * 1f * lerp, new(3f), new(3f));
            }
            if (TeleDashTimer >= 370 && TeleDashTimer <= 400 && Pos1 != Vector2.Zero)
            {
                lerp = Utils.Remap(TeleDashTimer, 400, 370, 0f, 1f);
                Main.DrawPrettyStarSparkle(lerp * 5, SpriteEffects.None, Pos1 - screenPos, Color.PaleVioletRed with { A = 0 }, Color.Lerp(Color.IndianRed, Color.Red, 0.8f), lerp, 0f, 0.15f, 0.85f, 1f, (float)Math.PI * 1f * lerp, new(3f), new(3f));
            }
            if (TeleDashTimer >= 380 && TeleDashTimer <= 410 && Pos2 != Vector2.Zero)
            {
                lerp = Utils.Remap(TeleDashTimer, 410, 380, 0f, 1f);
                Main.DrawPrettyStarSparkle(lerp * 5, SpriteEffects.None, Pos2 - screenPos, Color.PaleVioletRed with { A = 0 }, Color.Lerp(Color.IndianRed, Color.Red, 0.8f), lerp, 0f, 0.15f, 0.85f, 1f, (float)Math.PI * 1f * lerp, new(3f), new(3f));
            }
            if (TeleDashTimer >= 390 && TeleDashTimer <= 420 && Pos3 != Vector2.Zero)
            {
                lerp = Utils.Remap(TeleDashTimer, 420, 390, 0f, 1f);
                Main.DrawPrettyStarSparkle(lerp * 5, SpriteEffects.None, Pos3 - screenPos, Color.PaleVioletRed with { A = 0 }, Color.Lerp(Color.IndianRed, Color.Red, 0.8f), lerp, 0f, 0.15f, 0.85f, 1f, (float)Math.PI * 1f * lerp, new(3f), new(3f));
            }
        }
    }
}
