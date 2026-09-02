using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Night
{
    public class Zombies : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Zombie,
            NPCID.ArmedZombie,
            NPCID.ArmedZombieCenx,
            NPCID.ArmedZombiePincussion,
            NPCID.ArmedZombieSlimed,
            NPCID.ArmedZombieSwamp,
            NPCID.ArmedZombieTwiggy,
            NPCID.BaldZombie,
            NPCID.FemaleZombie,
            NPCID.PincushionZombie,
            NPCID.SlimedZombie,
            NPCID.TwiggyZombie,
            NPCID.ZombiePixie,
            NPCID.ZombieRaincoat,
            NPCID.ZombieSuperman,
            NPCID.ZombieSweater,
            NPCID.ZombieXmas,
            NPCID.SwampZombie,
            NPCID.SmallSwampZombie,
            NPCID.BigSwampZombie,
            NPCID.TorchZombie,
            NPCID.ArmedTorchZombie,
            NPCID.ZombieDoctor,
            NPCID.ZombieEskimo,
            NPCID.ArmedZombieEskimo,
            NPCID.ZombieMushroom,
            NPCID.ZombieMushroomHat,
            NPCID.ZombieElf,
            NPCID.ZombieElfBeard,
            NPCID.ZombieElfGirl,
            NPCID.SmallSlimedZombie,
            NPCID.BigSlimedZombie,
            NPCID.ZombieMerman,
            NPCID.TheGroom,
            NPCID.TheBride,
            NPCID.MaggotZombie
        );
        public static List<int> RegularZombies = //no halloween/christmas or biome variants 
        [
            NPCID.Zombie,
            NPCID.ArmedZombie,
            NPCID.ArmedZombieCenx,
            NPCID.ArmedZombiePincussion,
            NPCID.ArmedZombieSlimed,
            NPCID.ArmedZombieSwamp,
            NPCID.ArmedZombieTwiggy,
            NPCID.BaldZombie,
            NPCID.FemaleZombie,
            NPCID.PincushionZombie,
            NPCID.SlimedZombie,
            NPCID.TwiggyZombie,
            NPCID.SwampZombie,
            NPCID.SmallSwampZombie,
            NPCID.BigSwampZombie,
            NPCID.TorchZombie,
            NPCID.ArmedTorchZombie,
            NPCID.SmallSlimedZombie,
            NPCID.BigSlimedZombie
        ];

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
            if (Main.rand.NextBool(8) && npc.FargoSouls().CanHordeSplit && npc.type != NPCID.ZombieMerman && npc.type != NPCID.TheGroom && npc.type != NPCID.TheBride)
                EModeGlobalNPC.Horde(npc, 4);

            if (RegularZombies.Contains(npc.type) && Main.raining && Main.LocalPlayer.ZoneOverworldHeight)
                npc.Transform(NPCID.ZombieRaincoat);
            //if (npc.type != NPCID.ZombieEskimo && Main.LocalPlayer.ZoneSnow && Main.rand.NextBool())
            //npc.Transform(NPCID.ZombieEskimo);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);

            if (npc.type == NPCID.ZombieRaincoat)
            {
                if (npc.wet)
                {
                    //slime ai
                    npc.aiStyle = NPCAIStyleID.Slime;
                }
                else
                {
                    //zombie ai
                    npc.aiStyle = NPCAIStyleID.Fighter;
                }
            }

            if (npc.ai[2] >= 45f && npc.ai[3] == 0f && FargoSoulsUtil.HostCheck)
            {
                int tileX = (int)(npc.position.X + npc.width / 2 + 15 * npc.direction) / 16;
                int tileY = (int)(npc.position.Y + npc.height - 15) / 16 - 1;
                Tile tile = Framing.GetTileSafely(tileX, tileY);
                if (tile.TileType == TileID.ClosedDoor || tile.TileType == TileID.TallGateClosed)
                {
                    //WorldGen.KillTile(tileX, tileY);
                    WorldGen.OpenDoor(tileX, tileY, npc.direction);
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 0, tileX, tileY, npc.direction);
                }
            }

            if (Death)
            {
                npc.velocity *= 0.96f;
                npc.damage = 0;
                if (DeathTimer % 7 == 0)
                {
                    Projectile p = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Bottom - Vector2.UnitY * 20, Vector2.UnitX * 6f * Main.rand.Next(1, 4) * (Main.rand.NextBool() ? 1 : -1) + Vector2.UnitY * Main.rand.NextFloat(-3f, 3f), ProjectileID.Mushroom, 0, 0, -1);
                    if (p != null)
                    {
                        p.hostile = true;
                        p.friendly = false;
                        p.DamageType = DamageClass.Default;
                        p.extraUpdates = 0;
                        p.Opacity *= 0.4f;
                    }
                }
                if (++DeathTimer >= 90)
                {
                    npc.dontTakeDamage = false;
                    SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                    npc.StrikeInstantKill();
                }
                return;
            }
        }



        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<RottingBuff>(), 300);
            if (npc.type == NPCID.TheBride || npc.type == NPCID.TheGroom)
                target.AddBuff(ModContent.BuffType<UnluckyBuff>(), 60 * 30);
        }

        public override void OnHitNPC(NPC npc, NPC target, NPC.HitInfo hit)
        {
            base.OnHitNPC(npc, target, hit);
        }
        public bool Death;
        public int DeathTimer;
        public override bool CheckDead(NPC npc)
        {
            if (npc.type != NPCID.ZombieMushroom && npc.type != NPCID.ZombieMushroomHat)
                return base.CheckDead(npc);

            if (Death && DeathTimer >= 90)
                return true;
            npc.life = 1;
            npc.active = true;
            Death = true;
            npc.dontTakeDamage = true;
            npc.netUpdate = true;
            npc.damage = 0;
            return false;
        }
        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);

            switch (npc.type)
            {
                case NPCID.SmallSlimedZombie:
                case NPCID.SlimedZombie:
                case NPCID.BigSlimedZombie:
                case NPCID.ArmedZombieSlimed:
                    if (Main.rand.NextBool() && FargoSoulsUtil.HostCheck)
                        FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, NPCID.BlueSlime);
                    break;
                case NPCID.ZombieMushroom:
                case NPCID.ZombieMushroomHat:
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = -3; i < 3; i++)
                        {
                            Projectile p = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Bottom - Vector2.UnitY * 20, Vector2.UnitX * 6f * i + Vector2.UnitY * Main.rand.NextFloat(-3f, 3f), ProjectileID.Mushroom, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, -1);
                            if (p != null)
                            {
                                p.hostile = true;
                                p.friendly = false;
                                p.DamageType = DamageClass.Default;
                                p.extraUpdates = 0;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
