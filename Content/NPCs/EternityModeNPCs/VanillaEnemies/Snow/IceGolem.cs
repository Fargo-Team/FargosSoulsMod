using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Snow
{
    public class IceGolem : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.IceGolem);

        public int State;
        public int Counter;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(Counter);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            Counter = binaryReader.ReadInt32();
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (npc.GetLifePercent() >= 1f)
                return false;
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }
        public override bool SafePreAI(NPC npc)
        {
            switch (State)
            {
                case 0: // slam
                    {


                        if (!npc.HasPlayerTarget)
                        {
                            Counter = 0;
                            State = 1;
                            NetSync(npc);
                            break;
                        }
                        Player player = Main.player[npc.target];

                        int start = 60;
                        int endlag = 90;

                        if (Counter < start)
                        {
                            Counter++;

                            Vector2 pos = player.Center - Vector2.UnitY * 400;

                            for (int i = 0; i < 8; i++)
                            {
                                Dust.NewDust(npc.position, npc.width, npc.height, DustID.IceTorch);
                                Dust.NewDust(pos - new Vector2(npc.width / 2, npc.height / 2), npc.width, npc.height, DustID.IceTorch);
                            }

                            if (Counter > start - 10)
                            {
                                npc.Opacity -= 1f / 10;
                            }
                            if (Counter == start - 1)
                            {
                                npc.Center = pos;
                                NetSync(npc);
                                npc.velocity.X = 0;
                                npc.velocity.Y = 18f;
                                npc.noGravity = true;
                                npc.noTileCollide = true;
                            }
                        }
                        else
                        {
                            npc.Opacity += 1f / 10;
                            if (npc.Opacity > 1)
                                npc.Opacity = 1;

                            if (Counter == start)
                            {
                                npc.noTileCollide = npc.Bottom.Y < player.Top.Y;
                                npc.velocity.X = 0;
                                if (npc.velocity.Y != 0)
                                    npc.velocity.Y = 18f;
                                if (npc.velocity.Y == 0)
                                {
                                    Counter++;

                                    npc.noGravity = false;
                                    npc.noTileCollide = false;

                                    SoundEngine.PlaySound(SoundID.DeerclopsRubbleAttack with { Volume = 0.6f, Pitch = 0.3f }, npc.Center);

                                    if (FargoSoulsUtil.HostCheck && npc.HasPlayerTarget)
                                    {
                                        // modified deerclops code
                                        Point sourceTileCoords = npc.Bottom.ToTileCoordinates();
                                        for (int amt = -3; amt <= 3; amt++)
                                        {
                                            int num2 = amt * 2;
                                            for (int i = 0; i < 35; i++)
                                            {
                                                int num3 = sourceTileCoords.X + num2 * npc.direction;
                                                int num4 = sourceTileCoords.Y + i;
                                                if (WorldGen.SolidTileAllowBottomSlope(num3, num4))
                                                {
                                                    Vector2 vector3 = new Vector2(0f, -1f).RotatedBy((float)(amt * npc.direction * 0.4f) * 1.4f * ((float)Math.PI / 4f / 3f));
                                                    int num5 = 6 + Main.rand.Next(6);
                                                    Projectile p = FargoSoulsUtil.NewProjectileDirectSafe(npc.GetSource_FromAI(), new Vector2(num3 * 16 + 8, num4 * 16 - 8), vector3 * (8f + Main.rand.NextFloat() * 8f) * 0.92f, ProjectileID.DeerclopsRangedProjectile, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, 0f, num5);
                                                    if (p != null)
                                                    {
                                                        p.tileCollide = true;

                                                        //swapping out onspawn cloud dust for glowing ice dust to be visible at night without projectile.light
                                                        p.localAI[0] = 1;
                                                        p.rotation = p.velocity.ToRotation();

                                                        for (int j = 0; j < 5; j++)
                                                        {
                                                            Dust dust20 = Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.IceTorch, p.velocity * MathHelper.Lerp(0.2f, 0.7f, Main.rand.NextFloat()));
                                                            dust20.velocity += Main.rand.NextVector2Circular(0.5f, 0.5f);
                                                            dust20.scale = 0.8f + Main.rand.NextFloat() * 0.5f;

                                                            Dust dust21 = Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.IceTorch, Main.rand.NextVector2Circular(2f, 2f) + p.velocity * MathHelper.Lerp(0.2f, 0.5f, Main.rand.NextFloat()));
                                                            dust21.velocity += Main.rand.NextVector2Circular(0.5f, 0.5f);
                                                            dust21.scale = 0.8f + Main.rand.NextFloat() * 0.5f;
                                                            dust21.fadeIn = 1f;
                                                        }
                                                    }
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Counter++;
                                FargoSoulsUtil.FighterAI(npc, 1f, 1f);
                                if (Counter > start + endlag)
                                {
                                    Counter = 0;
                                    State = 1;
                                    NetSync(npc);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                case 1: // walk and shoot
                    {
                        FargoSoulsUtil.FighterAI(npc, 1f, 1f);

                        Counter++;

                        int time = 300;

                        int shootStart = 120;
                        int shootDelay = 45;

                        Vector2 origin = npc.Center - Vector2.UnitY * npc.height * 0.4f;

                        if (Counter >= shootStart - 40 && Counter < shootStart)
                        {
                            Vector2 vel = origin.SafeDirectionTo(Main.player[npc.target].Center).RotatedByRandom(MathHelper.PiOver2 * 0.15f) * Main.rand.NextFloat(2f, 3f);
                            int d = Dust.NewDust(origin, 0, 0, DustID.IceTorch, Scale: 2f);
                            Main.dust[d].velocity = vel;
                        }

                        if (Counter >= shootStart && (Counter - shootStart) % shootDelay == 0)
                        {
                            int i = (Counter - shootStart) / shootDelay;

                            for (int j = -1; j <= 1; j += 2)
                            {
                                if (i == 0 && j > 0)
                                    continue;

                                float angle = j * i * MathHelper.PiOver2 / 6f;

                                if (npc.HasPlayerTarget && FargoSoulsUtil.HostCheck)
                                {
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), origin, 7f * origin.SafeDirectionTo(Main.player[npc.target].Center).RotatedBy(angle),
                                            ModContent.ProjectileType<FrostfireballHostile>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, npc.target, 90 + Main.rand.Next(-20, 60));
                                }
                            }
                        }

                        if (Counter == time - 60)
                        {
                            
                        }

                        if (Counter > time)
                        {


                            

                            NetSync(npc);

                            Counter = 0;
                            State = 0;
                        }
                    }
                    break;
            }

            return false;
        }
    }
}
