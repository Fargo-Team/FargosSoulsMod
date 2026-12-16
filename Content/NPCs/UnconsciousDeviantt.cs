using Fargowiltas.Content.NPCs.DevianttNPC;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs
{
    public class UnconsciousDeviantt : ModNPC
    {
        public override string Texture => FargoTexture.Content.NPCs.UnconsciousDeviantt.KEY;
        float slidingInterpolant;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 11;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };

            NPCID.Sets.DoesntDespawnToInactivityAndCountsNPCSlots[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 250;
            NPC.height = 42;
            NPC.width = 50;
            NPC.dontTakeDamageFromHostiles = true;
            NPC.noTileCollide = false;
        }

        public override bool CanChat() => true;

        public override void SetChatButtons(ref string button, ref string button2)
        {
            State state = (State)NPC.ai[0];
            if (state == State.WakeUp)
                button = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Button2");
            else if (state == State.Panic)
                button = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Button3");
            else
                button = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Button1");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                hitChatButton = true;
                NPC.GetChat();

                State state = (State)NPC.ai[0];
                if (state == State.AwaitingWake)
                    Main.npcChatText = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Hat1");
                else if (state == State.WakeUp)
                    Main.npcChatText = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Hat2");
                else if (state == State.Panic)
                {
                    //FargowiltasSouls.Instance.Call("GiveDevianttGifts");

                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        var packet = Mod.GetPacket();
                        packet.Write((byte)FargowiltasSouls.PacketID.WakeUpDeviantt);
                        packet.Write((byte)NPC.whoAmI);
                        packet.Send();
                    }
                    else
                        WakeUp(NPC);
                }
            }
        }

        public static void WakeUp(NPC npc)
        {
            WorldSavingSystem.deviUnconscious = false;
            WorldSavingSystem.matthewCanSpawn = true;
            npc.Transform(ModContent.NPCType<Deviantt>());
            npc.velocity.Y += -3;
        }

        public override string GetChat()
        {
            State state = (State)NPC.ai[0];
            if (state == State.WakeUp)
                return Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Hat1");
            else if (state == State.Panic)
                return Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Hat2");
            return Language.GetTextValue("Mods.FargowiltasSouls.NPCs.UnconsciousDeviantt.Unconscious");
        }

        public override void ChatBubblePosition(ref Vector2 position, ref SpriteEffects spriteEffects)
        {
            position.Y -= 10;
            if (NPC.direction == -1)
            {
                position.X -= 5;
            }
            else
                position.X += 5;
        }

        public override void OnSpawn(IEntitySource source)
        {
            WorldSavingSystem.deviUnconscious = true;

            int p = Player.FindClosest(NPC.Center, 3000, 3000);
            if (p.IsWithinBounds(Main.maxPlayers) && Main.player[p] is Player player && player.Alive() && NPC.Center.X < player.Center.X)
                NPC.direction = 1;
            else
                NPC.direction = -1;
        }

        public bool hasPlayedLoop;

        public enum State
        {
            Falling,
            Slide,
            AwaitingWake,
            WakeUp,
            Panic
        }

        public bool hitChatButton;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(slidingInterpolant);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            slidingInterpolant = reader.ReadSingle();
        }
        public override void AI()
        {
            //DrawOffsetY = 2;
            //Main.NewText(NPC.ai[1]);
            //Main.NewText(speedlerp);
            //Main.NewText(NPC.velocity);
            //Main.NewText(NPC.direction);
            switch ((State)NPC.ai[0])
            {
                case State.Falling:
                    {
                        frame = 0;
                        NPC.ai[1] = MathHelper.Clamp(NPC.ai[1] + 0.008f, 0, 1);
                        NPC.velocity.X += 0.15f * NPC.direction;
                        NPC.position.Y += 32 * NPC.ai[1];
                        //NPC.rotation = 15 * NPC.direction;
                        NPC.netUpdate = true;

                        if (!hasPlayedLoop && FargoSoulsUtil.HostCheck)
                        {
                            hasPlayedLoop = true;
                            SoundEngine.PlaySound(FargosSoundRegistry.DeviFallLoop with { IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center, delegate (ActiveSound s)
                            {
                                s.Position = NPC.Center;

                                if (Main.gameMenu || !NPC.Alive() || NPC.ai[0] != 0)
                                {
                                    hasPlayedLoop = true;
                                    return false;
                                }
                                return true;
                            });
                        }


                        if (Collision.SolidCollision(NPC.Bottom, NPC.width, NPC.height))
                        {    
                            frame = 1;
                            NPC.rotation = 0;
                            NPC.ai[0] = (int)State.Slide;
                            //FargoSoulsUtil.ScreenshakeRumble(5);
                            CameraSystem.StartScreenshake(NPC.Center, 2, 30);
                            SoundEngine.PlaySound(FargosSoundRegistry.DeviFloorImpact, NPC.Center);
                            Gore gore = Gore.NewGoreDirect(NPC.GetSource_FromThis(), NPC.Bottom, new Vector2(5, 0), Main.rand.Next(11, 14), Scale: 0.8f);
                            Gore gore1 = Gore.NewGoreDirect(NPC.GetSource_FromThis(), NPC.Bottom, new Vector2(-5, 0), Main.rand.Next(11, 14), Scale: 0.8f);
                        }
                    }
                    break;

                case State.Slide:
                    {
                        slidingInterpolant = MathHelper.Clamp(slidingInterpolant + 0.014f, 0, 1);
                        NPC.velocity.X = MathHelper.Lerp(5 * NPC.direction, 0, slidingInterpolant);
                  

                        if (NPC.velocity.X == 0)
                            NPC.ai[0] = (int)State.AwaitingWake;
                    }
                    break;

                case State.AwaitingWake:
                    {
                        if (NPC.frameCounter++ >= 4)
                        {
                            NPC.frameCounter = 0;
                            if (frame++ >= 4)
                                frame = 4;
                        }
                        if (hitChatButton)
                        {
                            NPC.ai[0] = (int)State.WakeUp;
                        }
                    }
                    break;

                case State.WakeUp:
                    {
                        if (NPC.frameCounter++ >= 8)
                        {
                            NPC.frameCounter = 0;
                            if (frame++ >= 6)
                                frame = 5;
                        }

                        if (hitChatButton)
                        {
                            NPC.ai[0] = (int)State.Panic;
                            frame = 5;
                        }
                    }
                    break;

                case State.Panic:
                    {
                        if (NPC.frameCounter++ >= 8)
                        {
                            NPC.frameCounter = 0;
                            if (frame++ >= 10)
                                frame = 9;
                        }
                    }
                    break;
            }

            if (Main.LocalPlayer.talkNPC == NPC.whoAmI && NPC.ai[0] >= 3)
            {
                NPC.ai[2] = MathHelper.Clamp(NPC.ai[2] + 0.01f, 0, 1);
                CameraSystem.SlideCameraToPosition(NPC.Center, NPC.ai[2]);
                CameraSystem.ZoomIn(MathHelper.Lerp(0, 0.3f, NPC.ai[2]));
            }
            else if (NPC.ai[0] >= 3)
                NPC.ai[2] = 0;

            if (hitChatButton)
                hitChatButton = false;

            //wake up on her own if it becomes nighttime or left alone long enough
            if (Main.dayTime == false || NPC.timeLeft < 60)
            {
                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    var packet = Mod.GetPacket();
                    packet.Write((byte)FargowiltasSouls.PacketID.WakeUpDeviantt);
                    packet.Write((byte)NPC.whoAmI);
                    packet.Send();
                }
                else
                    WakeUp(NPC);
            }
        }

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = new((int)NPC.position.X, (int)NPC.position.Y, NPC.width * 3, NPC.height * 3);
        }

        int frame;
        public override void FindFrame(int frameHeight)
        {
            NPC.frame.Y = frameHeight * frame;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Vector2 position = NPC.Center - screenPos + new Vector2(0, NPC.gfxOffY);
            Rectangle rect = new(NPC.direction == 1 ? 72 : 0, NPC.frame.Y, 72, NPC.frame.Height);
            Vector2 origin = rect.Size() / 2f;

            spriteBatch.Draw(texture, position, rect, drawColor, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
