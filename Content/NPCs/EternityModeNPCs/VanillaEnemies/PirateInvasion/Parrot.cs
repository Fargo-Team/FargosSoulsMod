using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class Parrot : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Parrot);
        public override void SetDefaults(NPC entity)
        {
            base.SetDefaults(entity);
        }
        public override void SetStaticDefaults()
        {
            ItemID.Sets.KillsToBanner[ItemID.ParrotBanner] = 5;
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (npc.ai[1] == 0)
            {
                npc.active = false;
            }
            npc.ai[1] = 0;
            npc.netUpdate = true;
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(DynamiteAttack);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            DynamiteAttack = binaryReader.ReadBoolean();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        public override bool NeedSaving(NPC npc)
        {
            return Main.invasionType == InvasionID.PirateInvasion;
        }
        public bool DynamiteAttack = false;
        public override bool SafePreAI(NPC npc)
        {
            NPC owner = FargoSoulsUtil.NPCExists(npc.ai[0], NPCID.PirateCaptain);
            if (owner == null)
            {
                npc.StrikeInstantKill();
                return false;
            }
            npc.damage = 0;
            npc.dontTakeDamage = true;
            
            npc.ai[1]++;
            npc.noTileCollide = true;
            PirateCaptain captain = owner.GetGlobalNPC<PirateCaptain>();
            captain.ParrotDoingDynamite = DynamiteAttack;
            if (DynamiteAttack && owner.HasValidTarget)
            {
                Vector2 targetPos = Main.player[owner.target].Center + new Vector2(MathF.Sin(npc.ai[1] / 50f) * 400, -450);
                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 0.4f, 0.4f);
                if (npc.ai[1] >= 500)
                {
                    DynamiteAttack = false;
                    npc.ai[1] = 0;
                    npc.netUpdate = true;
                }
            }
            if (!(captain.Attack == PirateCaptain.Attacks.WaitingForParrot || captain.Attack == PirateCaptain.Attacks.LaunchForParrot || captain.Attack == PirateCaptain.Attacks.Reposition))
            {
                npc.ai[2] = 0;
                npc.ai[3] = 0;
            }
            if (captain.Attack == PirateCaptain.Attacks.WaitingForParrot || captain.Attack == PirateCaptain.Attacks.LaunchForParrot || (captain.Attack == PirateCaptain.Attacks.Reposition && captain.Value != 1))
            {
                //Main.NewText(npc.ai[2]);
                if (npc.ai[2] == 0)
                {
                    npc.ai[1] = 0;
                    npc.ai[2] = npc.Center.X;
                    npc.ai[3] = npc.Center.Y;
                    npc.netUpdate = true;
                }
                else
                {
                    float x = npc.ai[1] / 60f;
                    if (x > 1) x = 1;
                    Vector2 originalPos = new Vector2(npc.ai[2], npc.ai[3]);
                    Vector2 targetPos = Vector2.Lerp(originalPos, owner.Center - new Vector2(10 * -owner.spriteDirection, 22), -(MathF.Cos(MathF.PI * x) - 1) / 2);
                    //Dust.NewDustDirect(originalPos, 1, 1, DustID.Terra).velocity *= 0;
                    //Main.NewText(-(MathF.Cos(MathF.PI * x) - 1) / 2);
                    if (npc.ai[1] > 2)
                        npc.velocity = targetPos - npc.Center;
                    if (npc.ai[1] >= 60)
                    {
                        if (captain.Attack == PirateCaptain.Attacks.LaunchForParrot)
                        {
                            captain.ParrotMode = true;
                            captain.Attack = PirateCaptain.Attacks.ParrotFiring;
                            captain.AttackTimer = 0;
                            npc.ai[2] = 0;
                            npc.ai[3] = 0;
                            npc.netUpdate = true;
                        }
                        if (captain.Attack == PirateCaptain.Attacks.Reposition)
                        {
                            captain.ParrotMode = true;
                            captain.AttackTimer = 0;
                            npc.ai[2] = 0;
                            npc.ai[3] = 0;
                            npc.netUpdate = true;
                        }
                        npc.Center = owner.Center - new Vector2(10 * -owner.spriteDirection, 22);
                    }
                    if (npc.ai[1] >= 90)
                    {
                        //Main.NewText("h");
                        DynamiteAttack = true;
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<Dynamite>(), FargoSoulsUtil.ScaledProjectileDamage(120), 1, ai0: npc.whoAmI, ai1: i);
                            }
                        }
                        npc.ai[1] = 0;
                        npc.ai[2] = 0;
                        npc.ai[3] = 0;
                        npc.netUpdate = true;
                    }
                }
            }
            else if (captain.ParrotMode)
            {
                npc.ai[1] = 0;
                npc.Center = owner.Center - new Vector2(10*-owner.spriteDirection, 22);
                npc.velocity = owner.velocity;
            }
            else if (!DynamiteAttack)
            {
                npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(owner.Center + new Vector2(MathF.Sin(npc.ai[1]/50f)*200, -300))*10, 0.03f);
            }
            return base.SafePreAI(npc);
        }

    }
}
