using Fargowiltas.Content.NPCs;
using Fargowiltas.Content.NPCs.AbominationnNPC;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.AbomBoss;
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
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class AbomCage : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Goblins", Name);
        public override void SetDefaults()
        {
            NPC.damage = 0;
            NPC.lifeMax = 1000;
            NPC.width = 100;
            NPC.height = 80;
            NPC.noTileCollide = false;
            NPC.noGravity = false;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath43;
            NPC.friendly = false;
            NPC.scale = 1f;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            this.ExcludeFromBestiary();
            base.SetStaticDefaults();
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> cage = TextureAssets.Npc[Type];
            Asset<Texture2D> abom = TextureAssets.Npc[ModContent.NPCType<Abominationn>()];
            Rectangle abomStill = new Rectangle(0, 0, 84, 60);
            Rectangle abomFall = new Rectangle(0, 60, 84, 60);

            float abomrot = NPC.ai[3];
            Vector2 abomPos = new Vector2(NPC.localAI[0], NPC.localAI[1]);
            spriteBatch.Draw(abom.Value, abomPos - Main.screenPosition, NPC.ai[2] == 0 ? abomStill : abomFall, drawColor, abomrot, abomStill.Size() / 2, 1, SpriteEffects.None, 0);

            spriteBatch.Draw(cage.Value, NPC.Center - Main.screenPosition, null, drawColor, NPC.rotation, cage.Size() / 2, NPC.scale, SpriteEffects.None, 0);
            return false;
        }
        public override void AI()
        {
            if (NPC.localAI[0] == 0 || NPC.localAI[1] == 0)
            {
                NPC.localAI[0] = NPC.Center.X;
                NPC.localAI[1] = NPC.Center.Y;
            }
            if (NPC.collideY)
            {
                if (NPC.velocity.Y > 1)
                {

                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit57, NPC.Center);

                    NPC.rotation = MathHelper.WrapAngle(NPC.rotation);
                    //snap rotation to closest cardinal direction
                    float[] anglediff = [FargoSoulsUtil.RotationDifference(NPC.rotation.ToRotationVector2(), 0f.ToRotationVector2()),
                        FargoSoulsUtil.RotationDifference(NPC.rotation.ToRotationVector2(), MathHelper.PiOver2.ToRotationVector2()),
                        FargoSoulsUtil.RotationDifference(NPC.rotation.ToRotationVector2(), MathHelper.Pi.ToRotationVector2()),
                        FargoSoulsUtil.RotationDifference(NPC.rotation.ToRotationVector2(), -MathHelper.PiOver2.ToRotationVector2())];
                    int index = anglediff.IndexOf(anglediff.Min());
                    if (index == -1 || index == 0)
                    {
                        NPC.rotation = 0;
                    }
                    else if (index == 1) NPC.rotation = MathHelper.PiOver2;
                    else if (index == 2) NPC.rotation = MathHelper.Pi;
                    else if (index == 3) NPC.rotation = -MathHelper.PiOver2;

                    //for tile collision consistency
                    //make taller if lands on tall side
                    if (index == 1 || index == 3)
                    {
                        Vector2 bottom = NPC.Bottom;
                        NPC.height = 116;
                        NPC.Bottom = bottom;
                    }
                    //make shorter if lands on short side
                    else
                    {
                        Vector2 bottom = NPC.Bottom;
                        NPC.height = 92;
                        NPC.Bottom = bottom;
                    }

                    int attack = Main.rand.Next([1, 2]);
                    if (attack == 1)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 vel = new Vector2(1, 0).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-10,10)));
                            vel.X *= Main.rand.Next([1, -1]);
                            vel *= Main.rand.NextFloat(0.2f, 0.5f);
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Bottom, vel, ModContent.ProjectileType<AbomPhoenix>(), FargoSoulsUtil.ScaledProjectileDamage(20), 1,ai0:1);
                        }
                    }
                    if (attack == 2)
                    {
                        for (int i = 0; i < 15; i++)
                        {
                            Vector2 vel = new Vector2(0, -Main.rand.NextFloat(15, 18)).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-35, 35)));
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Bottom, vel, ModContent.ProjectileType<AbomSickle>(), FargoSoulsUtil.ScaledProjectileDamage(20), 1, ai0: 1);
                        }
                    }

                }
                    NPC.velocity.X *= 0.8f;

            }
            if (NPC.velocity.Y != 0 && !NPC.collideY)
            {
                NPC.rotation += MathHelper.ToRadians(5 * (NPC.velocity.X > 0 ? 1 : -1));
            }
            Vector2 abomPos = new Vector2(NPC.localAI[0], NPC.localAI[1]);
            Vector2 abomVel = new Vector2(NPC.localAI[2], NPC.localAI[3]);
            int padding = 20;
            Rectangle abomBounds = new Rectangle((int)NPC.TopLeft.X + padding, (int)NPC.TopLeft.Y + padding, NPC.width-padding*2, NPC.height-padding*2);
            if (abomVel.Y < 10) abomVel.Y += 0.1f;
            abomPos += abomVel;
            if (abomPos.Y < abomBounds.Y)
            {
                //Main.NewText(abomBounds.Y - abomPos.Y);
                abomVel.Y = (abomBounds.Y - abomPos.Y) * 0.8f;
                abomPos.Y = abomBounds.Y;
                
            }
            if (abomPos.Y > abomBounds.Y+abomBounds.Height)
            {
                abomVel.Y = (abomBounds.Y + abomBounds.Height - abomPos.Y) * 0.8f;
                abomPos.Y = abomBounds.Y+abomBounds.Height;
            }
            if (abomPos.X < abomBounds.X)
            {
                abomVel.X = (abomBounds.X - abomPos.X) * 0.8f;
                abomPos.X = abomBounds.X;
            }
            if (abomPos.X > abomBounds.X + abomBounds.Width)
            {
                abomVel.X = (abomBounds.X + abomBounds.Width - abomPos.X) * 0.8f;
                abomPos.X = abomBounds.X + abomBounds.Width;
            }
            if (Math.Abs(abomBounds.Y + abomBounds.Height - abomPos.Y) < 4)
            {
                abomVel.X *= 0.9f;
                NPC.ai[2] = 0;
            }
            else
            {
                NPC.ai[2] = 1;
            }
            NPC.ai[3] += MathHelper.ToRadians(abomVel.Length());
            NPC.localAI[0] = abomPos.X; NPC.localAI[1] = abomPos.Y;
            NPC.localAI[2] = abomVel.X; NPC.localAI[3] = abomVel.Y;

            if (NPC.ai[0] >= 1)
            {
                int time = 180;
                int blastCD = 30;
                NPC.ai[0]++;
                if (NPC.ai[0] > time * (2 / 3f))
                {
                    blastCD = 10;
                }
                if (NPC.ai[0] % blastCD == 0)
                {
                    Projectile.NewProjectileDirect(NPC.GetSource_FromAI(),
                        NPC.TopLeft + new Vector2(Main.rand.NextFloat(0, NPC.width), Main.rand.NextFloat(0, NPC.height)),
                        Vector2.Zero, ModContent.ProjectileType<AbomBlast>(), 0, 0);
                }
                if (NPC.ai[0] >= time)
                {
                    NPC.StrikeInstantKill();
                    if (!Main.dedServ)
                    {
                        Gore.NewGore(NPC.GetSource_Death(), NPC.TopLeft, NPC.velocity * 0.3f, ModContent.Find<ModGore>(Mod.Name, "AbomCageGore1").Type, NPC.scale);
                        Gore.NewGore(NPC.GetSource_Death(), NPC.TopRight, NPC.velocity * 0.3f, ModContent.Find<ModGore>(Mod.Name, "AbomCageGore2").Type, NPC.scale);
                        Gore.NewGore(NPC.GetSource_Death(), NPC.Bottom, NPC.velocity * 0.3f, ModContent.Find<ModGore>(Mod.Name, "AbomCageGore3").Type, NPC.scale);
                        Gore.NewGore(NPC.GetSource_Death(), NPC.Bottom, NPC.velocity * 0.3f, ModContent.Find<ModGore>(Mod.Name, "AbomCageGore4").Type, NPC.scale);
                        Gore.NewGore(NPC.GetSource_Death(), NPC.BottomRight, NPC.velocity * 0.3f, ModContent.Find<ModGore>(Mod.Name, "AbomCageGore5").Type, NPC.scale);
                    }
                    NPC.NewNPCDirect(NPC.GetSource_Death(), NPC.Center, ModContent.NPCType<ReleasedAbom>());
                }
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life < 0)
            {
                NPC.life = 1;
                NPC.dontTakeDamage = true;
                NPC.ai[0]++;
                
            }
            base.HitEffect(hit);
        }
        public override bool? CanFallThroughPlatforms()
        {
            return true;
        }
    }
}
