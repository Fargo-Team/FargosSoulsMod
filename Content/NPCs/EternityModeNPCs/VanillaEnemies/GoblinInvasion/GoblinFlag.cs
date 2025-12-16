using FargowiltasSouls.Assets.Sounds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using ReLogic.Content;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinFlag : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            this.ExcludeFromBestiary();

            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            NPC.damage = 30;
            NPC.lifeMax = 1000;
            NPC.width = 10;
            NPC.height = 250;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.HitSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanHit") with { Variants = [1, 2, 3, 4], Volume = 0.2f };
            NPC.DeathSound = FargosSoundRegistry.TrojanHeadDeath;
            NPC.friendly = false;
            base.SetDefaults();
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            //NPC.spriteDirection = -GoblinSystem.InvasionSide;
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            int pieces = 25;
            for (int i = 0; i < pieces; i++)
            {
                Rectangle source = new(0, t.Height() - (t.Height() / pieces * (i+1)), t.Width(), t.Height() / pieces);
                float x = NPC.ai[1] / 60;
                float rotation = Utils.AngleLerp(0, MathHelper.ToRadians(i) * NPC.spriteDirection, MathF.Sin(10 * MathF.PI * x) * x);
                Vector2 drawpos = NPC.Bottom + new Vector2(0, - (i)*((float)t.Height()/pieces)).RotatedBy(rotation/2);
                //Main.NewText(rotation);
                spriteBatch.Draw(t.Value, drawpos - screenPos, source, drawColor, rotation, new Vector2(source.Width / 2, source.Height / 2), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            }

            //spriteBatch.Draw(t.Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, new Vector2(t.Width()/2, t.Height()/2), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            return false;
        }
        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.FargoSouls().DeletionImmuneRank < 1 && !projectile.minion)
            {
                projectile.Kill();
            }
            if (damageDone > NPC.ai[1])
            NPC.ai[1] = damageDone;
            base.OnHitByProjectile(projectile, hit, damageDone);
        }
        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (damageDone > NPC.ai[1])
                NPC.ai[1] = damageDone;
            base.OnHitByItem(player, item, hit, damageDone);
        }
        public override bool CheckActive()
        {
            return Main.invasionType != InvasionID.GoblinArmy;
        }
        public override void AI()
        {
            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest();
            }
            NPC owner = Main.npc[(int)NPC.ai[0]];
            //if ((!owner.active || owner.type != NPCID.GoblinPeon || owner.GetGlobalNPC<Goblins>().AtTargetPos) && NPC.ai[2] == 0)
            //{
            //    NPC.ai[2] = 1;
            //    NPC.velocity = new Vector2(1 * -GoblinSystem.InvasionSide, -5);
            //    return;
            //}
            if (NPC.ai[2] == 2)
            {
                if (NPC.HasValidTarget)
                {

                    Player target = Main.player[NPC.target];
                    if ((target.Center.X > NPC.Center.X && NPC.spriteDirection == -1) ||
                        (target.Center.X < NPC.Center.X && NPC.spriteDirection == 1))
                    {

                        NPC.ai[3]++;
                        if (NPC.ai[3] % 60 == 0)
                        {
                            for (int i = 0; i < Main.maxNPCs; i++)
                            {
                                //NPC n = Main.npc[i];
                                //if (n.active && (n.type == NPCID.GoblinPeon || n.type == NPCID.GoblinWarrior || n.type == NPCID.GoblinArcher) &&
                                //    n.GetGlobalNPC<Goblins>().AngerTimer == 0 && n.GetGlobalNPC<Goblins>().targetPos != Vector2.Zero)
                                //{
                                //    n.GetGlobalNPC<Goblins>().AngerTimer = Main.rand.Next(0, 20);
                                //    n.GetGlobalNPC<Goblins>().AngerAmount = (int)(NPC.ai[3] / 10);
                                //}
                            }
                        }
                    }
                    else
                    {
                        if (NPC.ai[3] > 0)
                        {
                            NPC.ai[3]--;
                        }
                    }
                }
            }
            if (NPC.ai[2] == 1)
            {
                
                
                NPC.noTileCollide = false;
                if (NPC.collideY && Collision.SolidCollision(NPC.BottomLeft, NPC.width, 5))
                {
                    NPC.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Bottom);
                    for (int i = 0; i < 5; i++)
                    {
                        Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, Main.rand.Next(11, 14));
                    }
                    NPC.ai[2] = 2;
                }
                NPC.velocity.Y += 0.3f;
            }
            else if (NPC.ai[2] == 0)
            {
                NPC.Bottom = owner.Center + new Vector2(20 * owner.spriteDirection, 0);
            }
            if (NPC.ai[1] > 0)
                NPC.ai[1] -= 0.5f;
            
            //NPC.life = NPC.lifeMax;
            base.AI();
        }

    }
}
