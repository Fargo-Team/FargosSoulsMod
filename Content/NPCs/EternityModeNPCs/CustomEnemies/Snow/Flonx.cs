using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.OOA;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Snow
{
    public class Flonx : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/CustomEnemies/Snow", Name);

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 17;

            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Velocity = 1f,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundSnow,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);

            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], quickUnlock: true);
        }

        public override void SetDefaults()
        {
            NPC.damage = 25;
            NPC.lifeMax = 300;
            NPC.defense = 4;
            NPC.width = 80;
            NPC.height = 80;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.rarity = 2;
            Banner = Type;
            BannerItem = ModContent.ItemType<FlonxBanner>();
            NPC.value = Item.buyPrice(0, 1);

            State = (int)States.SpawnChudlings;
            PrevState = -1;

            if (NPC.IsABestiaryIconDummy)
                State = (int)States.Walking;
        }

        public enum States
        {
            Passive = -1,
            Walking,
            Spitting,
            Roll,
            SpawnChudlings
        }

        public ref float Timer => ref NPC.ai[0];

        int State;
        int PrevState;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(State);
            writer.Write(PrevState);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            State = reader.ReadInt32();
            PrevState = reader.ReadInt32();
        }

        public override bool? CanFallThroughPlatforms()
        {
            if (!NPC.HasValidTarget)
                return base.CanFallThroughPlatforms();
            return NPC.Center.Y < Main.player[NPC.target].Center.Y - 30;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.FlinxFur, 1, 4, 9));
        }

        public override void AI()
        {
            Timer++;
            switch ((States)State)
            {
                case States.Passive:
                    Passive();
                    break;
                case States.Walking:
                    Walking();
                    break;
                case States.Spitting:
                    Spitting();
                    break;
                case States.Roll:
                    Roll();
                    break;
                case States.SpawnChudlings:
                    SpawnChudlings();
                    break;
            }
        }

        void Passive()
        {
            foreach (var player in Main.ActivePlayers)
            {
                if (!player.Alive())
                    continue;

                if ((NPC.HasLineOfSight(player.Center) && NPC.Distance(player.Center) < 1000) || NPC.life < NPC.lifeMax)
                {
                    NPC.target = player.whoAmI;
                    NPC.netUpdate = true;
                    ResetToIdle();
                    break;
                }
            }
            if (Timer % 90 == 1)
            {
                NPC.ai[1] = Main.rand.Next([-1, 0, 0, 0, 1]);
                NPC.netUpdate = true;
            }
            WalkToPoint(NPC.Center + 20 * NPC.ai[1] * Vector2.UnitX);
        }

        void Walking()
        {
            if (!NPC.HasValidTarget)
            {
                ResetPassive();
                return;
            }

            Vector2 targetPos = Main.player[NPC.target].Center;
            WalkToPoint(targetPos);

            int delay = 180;
            if (Timer >= delay && NPC.velocity.Y == 0)
            {
                ChooseAttack();
            }
        }

        void WalkToPoint(Vector2 targetPos)
        {

            bool vertical = MathF.Abs(NPC.Center.X - targetPos.X) < 60;
            bool above = NPC.Center.Y - targetPos.Y > 60;

            if (NPC.velocity.Y == 0)
                NPC.direction = (int)NPC.HorizontalDirectionTo(targetPos);

            if (targetPos.X != NPC.Center.X)
                NPC.velocity.X += 0.1f * NPC.direction;
            else if (NPC.velocity.X != 0)
                NPC.velocity.X -= 0.1f * NPC.velocity.X.NonZeroSign();

            if (MathF.Abs(NPC.velocity.X) > 3)
            {
                NPC.velocity.X -= 0.1f * MathF.Sign(NPC.velocity.X);
            }
            if (NPC.velocity.Y == 0)
            {
                if (NPC.collideX || (vertical && above))
                {
                    NPC.velocity.Y = -10;
                }
                else
                    Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
            }
        }

        void Spitting()
        {
            int delay = 4 * 15;
            if (Timer < delay)
            {
                if (NPC.velocity.X != 0)
                    NPC.velocity.X -= MathF.Sign(NPC.velocity.X) * 0.3f;
            }
            else if (Timer == delay)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.Sneeze with { Pitch = -0.5f }, NPC.Center);
                SoundEngine.PlaySound(SoundID.NPCDeath12 with { Volume = 0.5f }, NPC.Center);
                NPC.velocity.X -= NPC.direction * 15;
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float angle = -1 * NPC.direction * Main.rand.NextFloat(0.2f, 0.6f);
                        float speed = Main.rand.NextFloat(4f, 6f);
                        NPC.SpawnProjectile(NPC.Center, new Vector2(speed * NPC.direction, 0).RotatedBy(angle), ModContent.ProjectileType<SnotBaseballSplit>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 0.9f), 1f, ai0: 1);
                    }
                }
            }
            else if (Timer > delay)
            {
                NPC.velocity.X -= MathF.Sign(NPC.velocity.X) * 0.3f;
                if (MathF.Abs(NPC.velocity.X) < 0.5f)
                    ResetToIdle();
            }
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.ZoneSnow && spawnInfo.Player.ZoneRockLayerHeight && !spawnInfo.Player.ZoneDungeon && !spawnInfo.PlayerInTown && !spawnInfo.Player.ZoneOldOneArmy && !Main.snowMoon && !Main.pumpkinMoon)
                return 0.01f;

            return 0;
        }

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = new((int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height);
        }

        void Roll()
        {
            if (!NPC.HasValidTarget)
            {
                ResetPassive();
                return;
            }

            int delay = (8 * 2) + 10;
            Player target = Main.player[NPC.target];

            if (Timer < delay)
            {
                if (NPC.velocity.X != 0)
                    NPC.velocity.X -= MathF.Sign(NPC.velocity.X) * 0.3f;
            }
            else if (Timer == delay)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, NPC.Center);
                NPC.direction = (int)NPC.HorizontalDirectionTo(target.Center);
                NPC.velocity = new Vector2(10 * NPC.direction, -7);
            }
            else if (Timer > delay)
            {
                if (NPC.ai[1] == 0)
                    NPC.ai[1] = 1;

                if (NPC.velocity.Y == 0 && NPC.ai[1] != 3)
                {
                    NPC.ai[1] = 2;
                    Point bottomTile = NPC.Bottom.ToTileCoordinates();
                    if (Timer % 3 == 0)
                    {
                        for (int i = -2; i < 3; i++)
                        {
                            Point coords = new(bottomTile.X + i, bottomTile.Y);
                            Tile t = Main.tile[coords.X, coords.Y];
                            if (t.HasUnactuatedTile)
                            {
                                WorldGen.KillTile(coords.X, coords.Y, true, true);
                            }
                        }
                    }

                    if (Timer % 6 == 0)
                        SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.7f, Volume = 0.2f }, NPC.Center);
                }

                if (NPC.ai[1] == 2)
                {
                    NPC.rotation += NPC.direction * 0.15f;
                    if (NPC.collideX || NPC.velocity.X == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f }, NPC.Center);
                        NPC.velocity.X = NPC.direction * -10f;
                        NPC.velocity.Y = -5;
                        NPC.rotation = 0;
                        NPC.ai[1] = 3;
                    }
                    else
                        Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
                }
                else if (NPC.ai[1] == 3)
                {
                    NPC.velocity.X -= NPC.velocity.X.NonZeroSign() * 0.2f;
                    if (MathF.Abs(NPC.velocity.X) < 0.1f)
                    {
                        ResetToIdle();
                    }
                }
            }
        }

        void SpawnChudlings()
        {
            int type = ModContent.NPCType<Flunx>();

            if (MathF.Abs(NPC.velocity.X) > 1)
                NPC.velocity.X *= 0.96f;
            else
                NPC.velocity.X = 0;

            if (NPC.velocity.X == 0 && NPC.velocity.Y == 0)
            {
                if (Timer % 15 == 0)
                {
                    SoundEngine.PlaySound(SoundID.NPCHit11 with { Pitch = -0.6f }, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Point pos = NPC.Center.ToPoint();
                        NPC spawn = NPC.NewNPCDirect(NPC.GetSource_FromThis(), pos.X, pos.Y, type, NPC.whoAmI, NPC.whoAmI, Timer == 60 ? 0 : 1);
                        if (spawn.whoAmI != Main.maxNPCs)
                        {
                            float spread = 0.35f;
                            spawn.velocity = -7 * Vector2.UnitY.RotatedBy(Main.rand.NextFloat(-spread, spread));
                            spawn.netUpdate = true;
                        }
                    }
                }
                if (Timer > 45)
                {
                    ResetPassive();
                }
            }
            else
            {
                Timer--;
            }
        }

        void ChooseAttack()
        {
            Timer = 0;
            int choice = PrevState == (int)States.Passive ? Main.rand.Next(1, 3) : (int)3 - PrevState;
            if (FargoSoulsUtil.HostCheck)
            {
                State = (int)choice;
                NPC.netUpdate = true;
            }
        }

        void ResetToIdle()
        {
            Timer = 0;
            NPC.ai[1] = 0;
            PrevState = State;
            State = (int)States.Walking;
            NPC.netUpdate = true;
        }

        void ResetPassive()
        {
            Timer = 0;
            NPC.ai[1] = 0;
            PrevState = State;
            State = (int)States.Passive;
            NPC.netUpdate = true;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                // gores
                for (int i = 1; i <= 4; i++)
                {
                    continue;
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"CoffinGore{i}").Type, NPC.scale);
                }
            }

        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool bestiaryImage = NPC.IsBestiaryDummy(false, out _);
            bool preview = NPC.IsBestiaryDummy(true, out bool hover);
            Vector2 offset = bestiaryImage ? new Vector2(-20, 0) : Vector2.Zero;

            if (preview)
            {
                NPC.frame.Y = 0;
                NPC.frame.X = hover ? 4 : 0;
            }

            Asset<Texture2D> texture = ModContent.Request<Texture2D>(Texture, ReLogic.Content.AssetRequestMode.ImmediateLoad);
            Rectangle frame = texture.Frame(5, Main.npcFrameCount[Type], NPC.frame.X, NPC.frame.Y);
            SpriteEffects flip = NPC.direction != 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 origin = frame.Size() / 2f;

            if (State == (int)States.Roll && NPC.ai[1] == 2)
            {
                offset.Y += 4f;
            }

            Main.EntitySpriteDraw(texture.Value, NPC.Center + offset - screenPos, frame, drawColor, NPC.rotation, origin, NPC.scale, flip);

            if (bestiaryImage)
            {
                Timer++;
                Asset<Texture2D> flunx = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/CustomEnemies/Snow/Flunx");
                for (int i = 0; i < 3; i++)
                {
                    FlunxDraw(i, (int)(Timer + (7 * i)) % 30);
                }

                void FlunxDraw(int index, int timer)
                {
                    Rectangle frame = flunx.Frame(2, 1, index == 0 ? 0 : 1);
                    Vector2 pos = NPC.Center + new Vector2(25 * (index + 1), 30f - ((timer * (30f - timer)) / 30f));
                    Vector2 scale = new Vector2(MathF.Min(0.7f + timer * 0.05f, 1), MathF.Max(1.3f - timer * 0.05f, 1));
                    spriteBatch.Draw(flunx.Value, pos + offset - screenPos, frame, drawColor, 0f, frame.Size() / 2, scale, SpriteEffects.None, 0f);
                }
            }

            return false;
        }

        public override void FindFrame(int frameHeight)
        {
            switch ((States)State)
            {
                case States.Passive:
                case States.Walking:
                    if (NPC.velocity.X == 0)
                    {
                        NPC.frame.X = 0;
                        NPC.frame.Y = 0;
                    }
                    else if (NPC.velocity.Y < 0)
                    {
                        NPC.frame.X = 2;
                        NPC.frame.Y = NPC.velocity.Y < -3f ? 2 : 3;
                    }
                    else if (!Falling())
                    {
                        NPC.frame.X = 1;
                        if (NPC.frameCounter++ > 4)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y++;
                        }
                        if (NPC.frame.Y >= 8)
                            NPC.frame.Y = 0;
                    }
                    break;
                case States.Spitting:
                    if (NPC.frame.X != 3)
                    {
                        NPC.frameCounter = -1;
                        NPC.frame.X = 3;
                        NPC.frame.Y = 0;
                    }
                    if (NPC.frameCounter++ > 3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= Main.npcFrameCount[Type])
                            NPC.frame.Y -= 1;
                    }
                    break;
                case States.Roll:
                    if (Timer < 10)
                    {
                        NPC.frameCounter = -1;
                        NPC.frame.X = 0;
                        NPC.frame.Y = 0;
                    }
                    else if (NPC.frame.X != 2)
                    {
                        NPC.frameCounter = -1;
                        NPC.frame.X = 2;
                        NPC.frame.Y = 0;
                    }

                    if (NPC.frame.Y < 2)
                    {
                        if (NPC.frameCounter++ > 8)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y++;
                        }
                    }
                    else if (NPC.frame.Y < 4)
                    {
                        NPC.frame.Y = NPC.velocity.Y < -3f ? 2 : 3;
                        if (NPC.velocity.Y > 0)
                        {
                            NPC.frame.Y = 4;
                        }
                    }
                    else if (NPC.frame.Y < 6)
                    {
                        Falling();
                    }
                    if (NPC.ai[1] == 2)
                    {
                        if (NPC.frame.Y < 7)
                        {
                            NPC.frame.Y = 7;
                            NPC.frameCounter = -1;
                        }
                        if (NPC.frameCounter++ > 4)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y++;
                            if (NPC.frame.Y > 11)
                                NPC.frame.Y--;
                        }
                    }
                    else if (NPC.ai[1] == 3)
                    {
                        if (!Falling())
                        {
                            NPC.frame.X = 2;
                            NPC.frame.Y = 3;
                            if (NPC.velocity.Y == 0)
                            {
                                NPC.frame.X = 0;
                                NPC.frame.Y = 0;
                            }
                        }
                    }
                    break;
            }

            bool Falling()
            {
                bool res = NPC.velocity.Y > 0;
                if (res)
                {
                    NPC.frame.X = 2;
                    if (NPC.frameCounter++ > 4)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                    }
                    if (NPC.frame.Y >= 7)
                        NPC.frame.Y = 4;
                }
                return res;
            }
        }
    }
}
