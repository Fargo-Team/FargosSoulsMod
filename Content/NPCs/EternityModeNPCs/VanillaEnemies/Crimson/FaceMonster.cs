using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Crimson
{
    public class FaceMonster : EModeNPCBehaviour
    {
        public int HeadTimer = 0;
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.FaceMonster);

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(HeadTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            HeadTimer = binaryReader.ReadInt32();
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Crimson.FaceMonster_Faceless.Asset;
            if (HeadTimer == 241)
            {
                Rectangle source = new Rectangle(0, npc.frame.Y, npc.frame.Width, npc.frame.Height);
                Main.spriteBatch.Draw(t.Value, npc.Bottom - Main.screenPosition, source, drawColor, npc.rotation, new Vector2(source.Width / 2, source.Height-4), npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override bool SafePreAI(NPC npc)
        {
            if (HeadTimer == 241)
            {
                FargoSoulsUtil.FighterAI(npc, 1, 3, 0.1f, targetRect: npc.Hitbox with { X = (int)npc.position.X + 100 * npc.spriteDirection });
                return false;
            }
            if (!npc.HasValidTarget)
            {
                return true;
            }
            Player target = Main.player[npc.target];
            if (HeadTimer < 200) HeadTimer++;
            if ((HeadTimer > 200 && HeadTimer < 240) || (FargoSoulsUtil.HostCheck && HeadTimer == 200 && npc.collideY && target.Distance(npc.Center) < 300 &&Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1)))
            {
                if (HeadTimer == 200)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Vector2 vec = npc.DirectionTo(target.Center) * 3;
                        Dust.NewDust(npc.Center - new Vector2(0, 10), 0, 0, DustID.Blood, vec.X, vec.Y, Scale: 1.4f);
                    }
                    SoundEngine.PlaySound(SoundID.NPCHit1);
                }
                HeadTimer++;
                
            }
            if (FargoSoulsUtil.HostCheck && HeadTimer == 240)
            {
                SoundEngine.PlaySound(SoundID.Zombie8, npc.Center);
                SoundEngine.PlaySound(SoundID.NPCDeath12, npc.Center);
                NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center - new Vector2(0, 0), ModContent.NPCType<FaceMonsterHead>(), start: npc.whoAmI, ai0: npc.whoAmI);
                for (int i = 0; i < 20; i++)
                {
                    Vector2 vec = npc.DirectionTo(target.Center) * 5;
                    Dust.NewDust(npc.Center - new Vector2(0, 10), 0, 0, DustID.Blood, vec.X, vec.Y, Scale: 1.4f);
                }
                HeadTimer++;
            }
            
            return base.SafePreAI(npc);
        }
    }
    public class FaceMonsterHead : ModNPC
    {
        public override string Texture => FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Crimson.FaceMonster_Face.KEY;
        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 26;
            NPC.damage = 25;
            NPC.defense = 10;
            NPC.lifeMax = 70;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath2;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = false;
            NPC.aiStyle = -1;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            return false;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Asset<Texture2D> vein = ModContent.Request<Texture2D>("Terraria/Images/Chain12");
            if (FargoSoulsUtil.NPCExists(NPC.ai[0], NPCID.FaceMonster) is NPC owner && owner != null)
            {
                Vector2 top = owner.Center - new Vector2(4*NPC.spriteDirection, 10);
                int loop = 0;
                //Vector2 start = top;
                //Vector2 end = NPC.Center;
                //Vector2 control = top - new Vector2(0, 20);
                //for (int i = 0; i < owner.Center.Distance(NPC.Center); i += 14)
                //{
                //    loop++;
                //    Rectangle source = new Rectangle(0, (loop % 2 == 0 ? 0 : 14), 16, 14);
                //    float l = i / owner.Center.Distance(NPC.Center);
                //    float l2 = (i+14) / owner.Center.Distance(NPC.Center);
                //    Vector2 curpos = Vector2.Lerp(Vector2.Lerp(start, control, l), Vector2.Lerp(control, end, l), l);
                //    Vector2 nextPos = Vector2.Lerp(Vector2.Lerp(start, control, l2), Vector2.Lerp(control, end, l2), l2);
                //    spriteBatch.Draw(vein.Value, curpos - Main.screenPosition, source, drawColor, curpos.AngleTo(nextPos) + MathHelper.PiOver2, source.Size() / 2, new Vector2(1,curpos.Distance(nextPos)/14), SpriteEffects.None, 1);
                //}
                Vector2 vec = top;
                while (vec.Distance(NPC.Center) > 14)
                {
                    loop++;
                    vec += top.DirectionTo(NPC.Center) * 14;
                    Rectangle source = new Rectangle(0, (loop % 2 == 0 ? 0 : 14), 16, 14);
                    spriteBatch.Draw(vein.Value, vec - Main.screenPosition, source, drawColor, vec.AngleTo(top) + MathHelper.PiOver2, source.Size() / 2, 1, SpriteEffects.None, 1);
                }
            }
            spriteBatch.Draw(t.Value, NPC.Center - Main.screenPosition, null, drawColor, NPC.rotation, t.Size() / 2, NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            return false;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < 20; i++)
            {
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.Knockback * hit.HitDirection);
            }
            
            base.HitEffect(hit);
        }
        public override void AI()
        {
            if (FargoSoulsUtil.NPCExists(NPC.ai[0], NPCID.FaceMonster) is NPC owner && owner != null)
            {
                NPC.realLife = owner.whoAmI;
                NPC.spriteDirection = owner.spriteDirection;
                NPC.rotation = NPC.AngleFrom(owner.Center);
                if (NPC.spriteDirection == -1) NPC.rotation += MathHelper.Pi;
                if (owner.HasValidTarget)
                {
                    NPC.target = owner.target;
                    Player target = Main.player[NPC.target];
                    if (NPC.ai[1] == 0)
                    {
                        NPC.velocity = NPC.DirectionTo(target.Center - new Vector2(0,12))*10;
                    }
                    else if (NPC.ai[1] < 18 && NPC.velocity.Length() > 0)
                    {
                        NPC.velocity *= 0.98f;
                    }else if (NPC.ai[1] >= 18)
                    {
                        NPC.noTileCollide = true;
                        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(owner.Center)*10, 0.08f);
                        if (NPC.Distance(owner.Center) < 20)
                        {
                            NPC.realLife = -1;
                            NPC.active = false;
                            owner.GetGlobalNPC<FaceMonster>().HeadTimer = 0;
                        }
                    }
                    NPC.ai[1]++;
                }
                else
                {
                    NPC.noTileCollide = true;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(owner.Center) * 10, 0.08f);
                    if (NPC.Distance(owner.Center) < 20)
                    {
                        NPC.realLife = -1;
                        NPC.active = false;
                        NPC.netUpdate = true;
                        owner.GetGlobalNPC<FaceMonster>().HeadTimer = 0;
                        owner.netUpdate = true;
                    }
                }
            }
            else
            {
                NPC.active = false;
            }
            base.AI();
        }
    }
}
