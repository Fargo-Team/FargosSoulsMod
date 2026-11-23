using Fargowiltas.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class BabySnatcher : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.BabySnatcher.KEY;
        public override void SetDefaults()
        {
            NPC.width = NPC.height = 24;
            NPC.noTileCollide = true;
            NPC.lifeMax = 40;
            NPC.damage = 40;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.noGravity = true;
            NPC.knockBackResist = 0.1f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            Main.npcFrameCount[Type] = 4;
            NPC.frame.Width = 29;
            NPC.frame.Height = 41;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 5)
            {
                NPC.frame.Y += NPC.frame.Height;
                if (NPC.frame.Y >= NPC.frame.Height * Main.npcFrameCount[Type])
                {
                    NPC.frame.Y = 0;
                }
                NPC.frameCounter = 0;
            }
            base.FindFrame(frameHeight);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (!Main.dedServ)
            {
                if (NPC.life <= 0)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "BabySnatcherGore1").Type);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "BabySnatcherGore2").Type);
                }
                for (int i = 0; i < 5; i++)
                {
                    Vector2 vel = new Vector2(5 * hit.HitDirection, 0);
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.JunglePlants, vel.X, vel.Y);
                }
            }
            base.HitEffect(hit);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Asset<Texture2D> chain = FargoTexture.Content.Bosses.DragonSnatcher.BabySnatcher_Chain.Asset;
            Rectangle source = new(0, NPC.frame.Y, NPC.frame.Width, NPC.frame.Height);

            Vector2 pos = new Vector2(NPC.ai[0], NPC.ai[1]);
            Vector2 target = NPC.Center;
            while (pos.Distance(target) > 16)
            {
                spriteBatch.Draw(chain.Value, pos - Main.screenPosition, null, drawColor, pos.AngleTo(target) + MathHelper.PiOver2, new Vector2(chain.Width()/2, chain.Height()), NPC.scale, SpriteEffects.None, 0);
                pos += pos.DirectionTo(target) * 16;
            }
            spriteBatch.Draw(t.Value, NPC.Center - Main.screenPosition, source, drawColor, NPC.rotation + MathHelper.Pi, source.Size() / 2, NPC.scale, SpriteEffects.None, 0);
            return false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            NPC.ai[0] = NPC.Center.X -8;
            NPC.ai[1] = NPC.Center.Y +6;
            NPC.netUpdate = true;
            base.OnSpawn(source);
        }
        public override void AI()
        {
            NPC.TargetClosest();
            if (NPC.HasValidTarget)
            {
                Player target = Main.player[NPC.target];
                NPC.rotation = NPC.rotation.ToRotationVector2().RotateTowards(NPC.AngleTo(target.Center), MathHelper.ToRadians(5)).ToRotation();
                if (NPC.Distance(new Vector2(NPC.ai[0], NPC.ai[1])) < 30)
                {
                    NPC.rotation = NPC.AngleTo(target.Center);
                }
            }
            if (NPC.ai[2] == 0)
            {
                SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
                for (int i = 0; i < 15; i++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.JungleGrass);
                    d.velocity *= 0.4f;
                }
                NPC.ai[2] = 1;
            }
            Vector2 targetPos = new Vector2(NPC.ai[0], NPC.ai[1]) + new Vector2(100, 0).RotatedBy(NPC.rotation);
            if (NPC.Distance(targetPos) > 10)
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(targetPos)*8, 0.05f);

            //Dust.NewDustDirect(new Vector2(NPC.ai[0], NPC.ai[1]), 0, 0, DustID.Terra).velocity *= 0;
            base.AI();
        }
    }
}
