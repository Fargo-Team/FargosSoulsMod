
using Fargowiltas;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Space;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SkyAndRain
{
    public class HarpySystem : ModSystem
    {
        public static List<Vector2> HarpyChests = new();
        public override void PostWorldGen()
        {
            for (int i = 0; i < Main.chest.Length; i++)
            {
                Chest chest = Main.chest[i];
                if (chest == null)
                {
                    continue;
                }
                Tile chestTile = Main.tile[chest.x, chest.y];
                //have to check frame because all chests are the same tile ID, frameX 13 is skyware chest
                if (chestTile.TileType == TileID.Containers && chestTile.TileFrameX == 13 * 36)
                {
                    HarpyChests.Add(new Vector2(chest.x, chest.y) * 16);
                }
            }
            base.PostWorldGen();
        }
        public override void SaveWorldData(TagCompound tag)
        {
            tag["HarpyChests"] = HarpyChests;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.TryGet("HarpyChests", out List<Vector2> value))
            {
                HarpyChests = value;
            }
        }
        public override void PostUpdateWorld()
        {
           
            if (!FargoWorld.EternityMode)
            {
                return;
            }
            //check around every player 
            for (int p = 0; p < Main.maxPlayers; p++)
            {
                Player player = Main.player[p];
                if (player.Alive() && !CreativePowerManager.Instance.GetPower<CreativePowers.SpawnRateSliderPerPlayerPower>().GetShouldDisableSpawnsFor(player.whoAmI))
                {
                    //for nearby harpy protected chests
                    for (int c = 0; c < HarpyChests.Count; c++)
                    {
                        Vector2 chest = HarpyChests[c];
                        bool shouldSpawn = true;
                        if (chest.Distance(player.Center) > 2000) shouldSpawn = false;
                        //if there arent any harpies nearby protecting it already
                        else
                            for (int n = 0; n < Main.maxNPCs; n++)
                            {
                                NPC npc = Main.npc[n];
                                if (npc.Alive() && ((npc.type == NPCID.Harpy && npc.GetGlobalNPC<Harpy>().protectedChest == chest) || (npc.type == ModContent.NPCType<Harpoyle>() && ((Harpoyle)npc.ModNPC).protectedChest == chest)))
                                {
                                    shouldSpawn = false;
                                    break;
                                }
                            }
                        //spawn perched harpies
                        if (shouldSpawn)
                        {
                            int count = Main.rand.Next(5, 10);
                            List<Vector2> treeSpots = new();
                            //find trees they can perch in
                            for (int t = -40; t < 40; t++)
                            {
                                for (int z = -30; z < 0; z++)
                                {
                                    Point point = chest.ToTileCoordinates() + new Point(t, z);
                                    Tile tile = Main.tile[point];
                                    // is a tree top or is a tree tile with empty tiles above and below (meaning is probably a branch)
                                    if (tile.TileType == TileID.Trees && WorldGen.IsTileALeafyTreeTop(point.X, point.Y))
                                    {
                                        treeSpots.Add(point.ToWorldCoordinates());
                                    }
                                }
                            }
                            for (int i = 0; i < count; i++)
                            {
                                Vector2 pos = chest + new Vector2(Main.rand.NextFloat(-400, 400), -100);
                                bool tree = false;
                                if (Main.rand.NextBool() && treeSpots.Count > 0)
                                {
                                    tree = true;
                                    int spot = Main.rand.Next(0, treeSpots.Count);
                                    pos = treeSpots[spot] + new Vector2(0, -40);
                                    treeSpots.Remove(treeSpots[spot]);
                                }
                                else
                                {
                                    int attempts = 15;
                                    //try to find ground
                                    while (!Collision.SolidCollision(pos, 1, 1, true) && attempts > 0)
                                    {
                                        attempts--;
                                        pos.Y += 10;
                                    }
                                    //dont spawn if failed
                                    if (attempts == 0)
                                    {
                                        continue;
                                    }
                                }

                                pos = pos.ToTileCoordinates().ToWorldCoordinates();
                                pos.Y -= 10;
                                //pos.X += 8;
                                if (Main.rand.NextBool())
                                {
                                    NPC h = NPC.NewNPCDirect(NPC.GetSource_NaturalSpawn(), pos, NPCID.Harpy);
                                    Harpy harpy = h.GetGlobalNPC<Harpy>();
                                    harpy.perched = true;
                                    harpy.protectedChest = chest;
                                    harpy.treePerch = tree;
                                }
                                else
                                {
                                    NPC h = NPC.NewNPCDirect(NPC.GetSource_NaturalSpawn(), pos, ModContent.NPCType<Harpoyle>());
                                    Harpoyle goyle = (Harpoyle)h.ModNPC;
                                    h.ai[3] = tree ? 2 : 1;
                                    goyle.protectedChest = chest;
                                }
                            }
                        }
                    }
                }
            }
            base.PostUpdateWorld();
        }
    }
    public class Harpy : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Harpy);

        public int FlapTimer;
        public int TimeToNextFlap = 60;
        public int shootTimer;
        public bool perched = false;
        public bool treePerch = false;
        public Vector2 protectedChest = Vector2.Zero;
        //relogics dumb ass sets rotation in findframe which i cant do anything about so i have to make my own
        public float rotation;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(FlapTimer);
            binaryWriter.Write(shootTimer);
            binaryWriter.Write(perched);
            binaryWriter.Write(treePerch);
            binaryWriter.WriteVector2(protectedChest);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            FlapTimer = binaryReader.ReadInt32();
            shootTimer = binaryReader.ReadInt32();
            perched = binaryReader.ReadBoolean();
            treePerch = binaryReader.ReadBoolean();
            protectedChest = binaryReader.ReadVector2();
        }
        public override void DrawBehind(NPC npc, int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
        }
        public override void OnKill(NPC npc)
        {
            //stop protecting this chest if youve killed all but one harpies protecting it
            if (protectedChest != Vector2.Zero)
            {
                int[] types = [NPCID.Harpy, ModContent.NPCType<Harpoyle>()];
                int numharps = 0;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.Alive())
                    {
                        if (n.TryGetGlobalNPC(out Harpy harpy) && harpy.protectedChest == protectedChest)
                        {
                            numharps++;
                            if (numharps > 1)
                                break;
                        }
                        else if (n.type == ModContent.NPCType<Harpoyle>() && ((Harpoyle)n.ModNPC).protectedChest == protectedChest)
                        {
                            numharps++;
                            if (numharps > 1)
                                break;
                        }
                    }
                }
                if (numharps <= 1)
                {
                    HarpySystem.HarpyChests.Remove(protectedChest);
                }
            }
        }
        public override bool CheckActive(NPC npc)
        {
            //dont despawn if perched and a player is close by
            //(trying to prevent them from despawning before the player gets close to the protected chest)
            if (perched && Player.FindClosest(npc.Center, 1, 1) is byte plr && plr >= 0 && Main.player[plr].Distance(npc.Center) < 2500)
            {
                return false;
            }
            return base.CheckActive(npc);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
                return base.PreDraw(npc, spriteBatch, screenPos, drawColor);

            Asset<Texture2D> t = TextureAssets.Npc[npc.type];

            if (perched)
            {
                t = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Space.Harpy_Perched.Asset;
                npc.frame.Y = 0;
                npc.spriteDirection = npc.direction;
            }
            else
            {
                if (!npc.HasValidTarget)
                {
                    return true;
                }
                bool shooting = shootTimer > 240 && shootTimer != 283;
                int timeLingerOnDown = shooting ? 15 : 0;
                if (FlapTimer > TimeToNextFlap - 10)
                {

                    npc.frame.Y = (int)(MathHelper.Lerp(0, 5, (TimeToNextFlap - FlapTimer) / 10f)) * npc.frame.Height;
                }
                else if (FlapTimer > TimeToNextFlap - 15 && !shooting)
                {
                    npc.frame.Y = 5 * npc.frame.Height;

                }
                else if (!shooting)
                {
                    npc.frame.Y = 0 * npc.frame.Height;

                }
                else if (FlapTimer > TimeToNextFlap - 10 - 10)
                {
                    npc.frame.Y = 4 * npc.frame.Height;
                }
                else if (FlapTimer > TimeToNextFlap - 10 - 10 - 5)
                {
                    npc.frame.Y = 5 * npc.frame.Height;
                }
                else
                {
                    npc.frame.Y = 0 * npc.frame.Height;
                }
                if (FlapTimer < TimeToNextFlap - 20 && shootTimer > 140)
                {
                    //npc.frame.Y = 4 * npc.frame.Height;
                }
                if (npc.HasValidTarget)
                {
                    Player target = Main.player[npc.target];
                    int dir = target.Center.X > npc.Center.X ? -1 : 1;
                    npc.spriteDirection = -dir;
                }
            }
            //funnyrot is some bullshit to make them sway with tree tops they perch in
            float funnyRot = 0;
            Rectangle source = new Rectangle(0, npc.frame.Y, npc.frame.Width, npc.frame.Height);
            Vector2 origin = source.Size() / 2 + new Vector2(8 * npc.spriteDirection, -8);
            if (treePerch && perched)
            {
                funnyRot = Main.instance.TilesRenderer.GetWindCycle((int)npc.Center.X / 16, (int)npc.Center.Y / 16 + 3, Main.instance.TilesRenderer._treeWindCounter);
                funnyRot = funnyRot / 5;
                origin = source.Size() / 2 + new Vector2(4 * npc.spriteDirection, 32);
            }
            spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition + new Vector2(0, treePerch ? 28 : 0), source, npc.GetNPCColorTintedByBuffs(drawColor), rotation + funnyRot, origin, npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            return false;
        }
        public override void OnHitByAnything(NPC npc, Player player, NPC.HitInfo hit, int damageDone)
        {
            perched = false;
            treePerch = false;
        }

        public override bool SafePreAI(NPC npc)
        {
            int shootCooldown = 240;
            npc.TargetClosest();
            if (!npc.HasValidTarget)
            {
                if (!perched)
                {
                    npc.GravityMultiplier *= 0;
                    npc.velocity.Y -= 0.2f;
                    npc.EncourageDespawn(30);
                }
                return false;
            }
            npc.hide = treePerch && perched;
            Player target = Main.player[npc.target];
            if (perched)
            {
                if (target.Distance(npc.Center) < 300)
                {
                    perched = false;

                    shootTimer = shootCooldown;
                    npc.netUpdate = true;
                    if (treePerch)
                    {
                        Point tree = new((int)npc.Center.X / 16, (int)npc.Center.Y / 16 + 4);
                        MethodInfo info = typeof(WorldGen).GetMethod("ShakeTree", FargoSoulsUtil.UniversalBindingFlags);
                        info.Invoke(null, [tree.X, tree.Y]);
                        SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.8f }, npc.Center);
                    }
                    treePerch = false;
                }
                if (treePerch)
                    npc.GravityMultiplier *= 0;
                return false;
            }

            float targetRot = npc.velocity.X * 0.1f;
            npc.aiStyle = -1;
            npc.GravityMultiplier *= 0.5f;
            npc.GravityIgnoresSpace = true;
            int dir = target.Center.X > npc.Center.X ? -1 : 1;
            Vector2 targetPos = target.Center + new Vector2(280 * dir, -100);
            foreach (NPC w in Main.ActiveNPCs)
            {
                if (w.Alive() && w.type == NPCID.WyvernHead && w.Distance(npc.Center) < 1000)
                {
                    targetPos = target.Center + new Vector2(800 * dir, -200);
                    shootTimer = 200;
                    break;
                }
            }
            float ydist = MathF.Abs((npc.Center.Y - targetPos.Y));
            if (FlapTimer == 0)
            {
                if (shootTimer > shootCooldown)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 6, ProjectileID.HarpyFeather, FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1);
                    npc.velocity.X += dir * 1;
                    shootTimer -= 1;
                }
                else
                {
                    float velAmount = Math.Min(2, npc.Distance(targetPos) / 100);

                    npc.velocity.X += (npc.DirectionTo(targetPos) * velAmount).X;
                }

                npc.velocity.Y = -2.4f;
                TimeToNextFlap = 30;
                if (npc.Center.Y > targetPos.Y && ydist > 60)
                {
                    TimeToNextFlap = 15;
                    if (ydist > 250) npc.velocity.Y -= 1;
                }
                if (npc.Center.Y < targetPos.Y && ydist > 100)
                {
                    TimeToNextFlap = 45;
                }

                FlapTimer = TimeToNextFlap;

                SoundEngine.PlaySound(SoundID.Item32, npc.Center);
                if (shootTimer == 0 && npc.Distance(target.Center) < 600)
                {
                    npc.netUpdate = true;
                    shootTimer = shootCooldown + 3;
                }
            }

            if (shootTimer > shootCooldown - 25)
            {
                targetRot = MathHelper.ToRadians(dir == 1 ? 180 - 45 : 45) - MathHelper.PiOver2;
            }

            float rotChange = rotation.ToRotationVector2().AngleBetween(targetRot.ToRotationVector2()) / 10;
            rotation = rotation.AngleTowards(targetRot, rotChange);
            if (FlapTimer > 0) FlapTimer--;
            if (shootTimer > 0 && shootTimer <= shootCooldown) shootTimer--;
            npc.velocity.X *= 0.99f;
            npc.spriteDirection = dir;
            npc.direction = dir;
            return false;
        }
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            return !perched;
        }
    }
}
