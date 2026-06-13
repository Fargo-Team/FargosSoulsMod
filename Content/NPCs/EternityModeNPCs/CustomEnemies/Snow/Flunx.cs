using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Snow
{
    public class Flunx : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/CustomEnemies/Snow", Name);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath6;

            NPC.width = 20;
            NPC.height = 20;
            NPC.aiStyle = -1;
            NPC.lifeMax = 24;
            NPC.defense = 2;
            NPC.damage = 20;
            NPC.knockBackResist = 0.3f;
            NPC.value = 0f;
            Scale = Vector2.One;
        }

        Vector2 Scale = Vector2.One;

        bool landedOnce = false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(landedOnce);
            writer.WriteVector2(Scale);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            landedOnce = reader.ReadBoolean();
            Scale = reader.ReadVector2();
        }

        public override void AI()
        {
            ref float timer = ref NPC.ai[2];
            ref float state = ref NPC.ai[3];

            if (timer++ == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    float speedX = 0.2f * NPC.velocity.X + Main.rand.NextFloat(0.1f, 0.2f);
                    float speedY = NPC.velocity.Y * Main.rand.NextFloat(0.2f, 0.3f);
                    Dust d = Dust.NewDustDirect(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.SnowBlock);
                    d.velocity = new Vector2(speedX, speedY);
                }
            }

            NPC.TargetClosest();
            Entity target = null;
            if (NPC.HasValidTarget && NPC.HasPlayerTarget && state >= 0)
            {
                if (state == 1 && !Collision.CanHitLine(NPC.Center, 1, 1, Main.player[NPC.target].Center, 1, 1))
                {
                    target = Main.npc[(int)NPC.ai[0]];
                }
                else
                {
                    target = Main.player[NPC.target];
                    state = 2;
                }
            }

            if (target != null && target is Player p && !p.Alive())
            {
                state = 1;
                target = null;
            }

            if (state == 1)
            {
                target = Main.npc[(int)NPC.ai[0]];
                if (!target.active)
                {
                    NPC.velocity.X *= 0.97f;
                }
                else
                {
                    float dist = NPC.Distance(target.Center);
                    if (dist > 300)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.SnowBlock);
                            d.velocity *= 0.5f;
                        }
                        NPC.Center = target.Center;
                    }
                }
            }

            if (NPC.velocity.Y == 0 && !landedOnce)
            {
                landedOnce = true;
                state = 1;
            }

            if (target != null)
            {
                if (NPC.velocity.Y == 0)
                {
                    if (state == 2)
                        SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.2f }, NPC.Center);
                    for (int i = 0; i < 2; i++)
                    {
                        Dust d = Dust.NewDustDirect(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.SnowBlock);
                    }

                    float xDist = MathF.Abs(NPC.Center.X - target.Center.X);
                    float mult = (target is Player) ? MathHelper.Max(1, 2.5f - (0.005f * xDist)) : 1f;
                    NPC.velocity.Y = -4f * Main.rand.NextFloat(0.9f, 1.1f) * mult;
                    NPC.netUpdate = true;
                    Scale.Y = 1.8f;
                    Scale.X = 0.2f;
                }
                int dir = (int)NPC.HorizontalDirectionTo(target.Center);
                if (landedOnce && (MathF.Abs(NPC.velocity.X) < 6f || dir != NPC.velocity.X.NonZeroSign()))
                    NPC.velocity.X += dir * 0.15f;
            }

            NPC.spriteDirection = NPC.velocity.X.NonZeroSign();
            if (Scale.X < 1f)
            {
                Scale.X += 0.05f;
            }
            if (Scale.Y > 1f)
            {
                Scale.Y -= 0.05f;
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && !Main.dedServ)
            {

                for (int i = 1; i <= 4; i++)
                {
                    int type = Main.rand.Next(11, 14);
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    Gore.NewGore(NPC.GetSource_FromThis(), pos, Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi), type, NPC.scale * 0.5f);
                }
            }

        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = ModContent.Request<Texture2D>(Texture, AssetRequestMode.ImmediateLoad);
            Rectangle frame = texture.Frame(2, 1, (int)NPC.ai[1]);
            SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, frame, drawColor, NPC.rotation, frame.Size() / 2, Scale, flip, 0f);
            return false;
        }
    }
}
