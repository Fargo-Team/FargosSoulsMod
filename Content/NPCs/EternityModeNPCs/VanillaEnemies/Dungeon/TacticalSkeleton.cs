using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class TacticalSkeleton : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.TacticalSkeleton);
        Vector2 hidingPos = Vector2.Zero;
        bool rope = false;
        bool hiding = true;
        bool shooting = false;
        int shootTimer = 0;
        float spiner = 0;
        bool release = false;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.WriteVector2(hidingPos);
            binaryWriter.Write7BitEncodedInt(shootTimer);
            binaryWriter.Write(shooting);
            binaryWriter.Write(hiding);
            binaryWriter.Write(release);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            hidingPos = binaryReader.ReadVector2();
            shootTimer = binaryReader.Read7BitEncodedInt();
            shooting = binaryReader.ReadBoolean();
            hiding = binaryReader.ReadBoolean();
            release = binaryReader.ReadBoolean();
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return false;
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            Rectangle source = new(0, 0, t.Width(), t.Height() / 21);
            if (shooting)
            {
                SetGunSource(npc);
            }
            if (!hiding && rope)
            {
                Asset<Texture2D> rope = TextureAssets.Tile[TileID.Rope];
                Rectangle rource = new(94, 0, 8, 16);
                Rectangle rourceEnd = new(110, 0, 12, 16);
                Vector2 ropeOrigin = hidingPos - new Vector2(0, 8);
                Vector2 ropeKnot = npc.Center + new Vector2(0, 10).RotatedBy(npc.rotation);
                for (int i = 0; i < npc.Distance(ropeOrigin); i += rource.Height)
                {
                    Vector2 pos = ropeKnot + npc.DirectionTo(ropeOrigin + new Vector2(8*npc.direction,0)) * i;
                    spriteBatch.Draw(rope.Value, pos - Main.screenPosition, rource, Lighting.GetColor(pos.ToTileCoordinates()), npc.AngleTo(ropeOrigin) + MathHelper.PiOver2, rource.Size() / 2, 1, SpriteEffects.None, 1);
                }
                spriteBatch.Draw(rope.Value, ropeOrigin - Main.screenPosition, rourceEnd, Lighting.GetColor(ropeOrigin.ToTileCoordinates()), 0, rourceEnd.Size() / 2, 1, SpriteEffects.None, 1);
                SetGunSource(npc);
            }
            if (hiding && rope)
            {
                spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, source, drawColor * 0.5f, -MathHelper.PiOver2, source.Size() / 2, npc.scale, SpriteEffects.None, 1);
                return false;
            }
            if (hiding && !rope)
            {
                source = new Rectangle(18, 18, 16, 8);
                
                int type = 0;
                if (GenVars.crackedType == TileID.CrackedGreenDungeonBrick) type = 1;
                if (GenVars.crackedType == TileID.CrackedPinkDungeonBrick) type = 2;
                drawVase(npc.BottomLeft, type, drawColor);
                spriteBatch.Draw(t.Value, npc.Top - Main.screenPosition + new Vector2(7, 18), source, drawColor, 0, source.Size() / 2, npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> rope = TextureAssets.Tile[TileID.Rope];
            Rectangle source = new(2, 2, 14, 10);
            if (!hiding && this.rope)
                spriteBatch.Draw(rope.Value, npc.Center - Main.screenPosition + new Vector2(0, 10).RotatedBy(npc.rotation), source, drawColor, MathHelper.PiOver2, source.Size() / 2, npc.scale, SpriteEffects.None, 1);
            base.PostDraw(npc, spriteBatch, screenPos, drawColor);
        }
        private void SetGunSource(NPC npc)
        {
            float angle = 0;
            if (npc.HasValidTarget) angle = MathHelper.ToDegrees(npc.AngleTo(Main.player[npc.target].Center) - npc.rotation);
            if (angle < -25 && angle > -155)
            {
                npc.frame.Y = npc.frame.Height * 3;
                if (angle < -50 && angle > -130)
                    npc.frame.Y = npc.frame.Height * 4;

            }
            else if (angle > 25 && angle < 180 - 25)
            {
                npc.frame.Y = npc.frame.Height * 1;
                if (angle > 90 - 25 && angle < 90 + 25)
                    npc.frame.Y = npc.frame.Height * 0;
            }
            else
            {
                npc.frame.Y = npc.frame.Height * 2;
            }
        }
        public override void OnFirstTick(NPC npc)
        {
            hidingPos = npc.Center;
            for (int i = 0; i < 50; i++)
            {
                Point pos = npc.Center.ToTileCoordinates() + new Point(0, -i);
                if (WorldGen.SolidTile(pos))
                {
                    hidingPos = pos.ToWorldCoordinates() + new Vector2(0, 16+8);
                    rope = true;
                    if (i < 10)
                    {
                        hidingPos = npc.Center;
                        rope = false;
                    }
                    break;
                }
            }
            base.OnFirstTick(npc);
        }
        public void drawVase(Vector2 bottomLeft, int type, Color drawcolor)
        {
            Asset<Texture2D> t = TextureAssets.Tile[TileID.Statues];
            Point sourcepos = new Point(1656, 0);
            if (type == 1) sourcepos.X += 38;
            if (type == 2) sourcepos.X += 38 * 2;
            bottomLeft.Y -= 16 * 3; //actually draw starting from the top left, but using bottom left in param is easier to position
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Rectangle source = new Rectangle(sourcepos.X + 18*i, sourcepos.Y + 18*j, 16, 16);
                    Vector2 drawPos = bottomLeft + new Vector2(i * 16, j * 16);
                    Main.EntitySpriteDraw(t.Value, drawPos - Main.screenPosition, source, drawcolor, 0, Vector2.Zero, 1, SpriteEffects.None);
                }
            }
        }
        public override bool SafePreAI(NPC npc)
        {
            //return true;
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
            }
            else
            {
                
                Player player = Main.player[npc.target];
                float angle = MathHelper.ToDegrees(npc.AngleTo(player.Center));
                if (((npc.Distance(player.Center) < 400 && Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1) && hiding && !rope) ||
                        (npc.Distance(player.Center) < 800) && Collision.CanHitLine(npc.Bottom, 1, 1, player.Center, 1, 1) && hiding && rope && angle > 20 && angle < 160) || release)
                {
                    release = false;
                    hiding = false;
                    if (!rope)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.Shatter, npc.Center);
                            SoundEngine.PlaySound(SoundID.Zombie2, npc.Center);
                            for (int i = 0; i < 10; i++)
                            {
                                Gore.NewGoreDirect(npc.GetSource_FromAI(), npc.position + new Vector2(Main.rand.NextFloat(0, npc.width), Main.rand.NextFloat(0, npc.height)), Vector2.Zero, Main.rand.Next(GoreID.GreekPot1, GoreID.GreekPot6 + 1));
                            }
                        }
                        npc.velocity = new Vector2(npc.Center.X < player.Center.X ? 5 : -5, -5);
                        shooting = true;
                        shootTimer = 160;
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.Zombie2, npc.Center);
                        npc.velocity = new Vector2(Main.rand.NextFloat(-2, 2), -5);
                    }
                }
            }
            if (!hiding && rope)
            {
                if (npc.Distance(hidingPos) > 400)
                {
                    npc.Center = hidingPos + npc.DirectionFrom(hidingPos) * 400;
                    if (npc.Center.X < hidingPos.X)
                    {
                        npc.velocity.X += 0.05f;
                        if (npc.velocity.X < 0) npc.velocity.X += 0.02f;
                    }else if (npc.Center.X > hidingPos.X)
                    {
                        npc.velocity.X -= 0.05f;
                        if (npc.velocity.X > 0) npc.velocity.X -= 0.02f;
                    }
                }
                shooting = false;
                if (npc.HasValidTarget) {
                    Player player = Main.player[npc.target];
                    shooting = true;
                    shootTimer++;
                    if (shootTimer == 120)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center,
                                    (npc.DirectionTo(player.Center) * Main.rand.NextFloat(10, 14)).RotatedByRandom(MathHelper.ToRadians(5)),
                                    ProjectileID.BulletDeadeye, FargoSoulsUtil.ScaledProjectileDamage((int)(npc.damage * 1.5)), 1);

                            }
                        }
                        npc.velocity += npc.DirectionFrom(player.Center) * 5;
                        SoundEngine.PlaySound(SoundID.Item38);
                        shootTimer = 0;
                    }
                    npc.direction = player.Center.X > npc.Center.X ? 1 : -1;
                    npc.spriteDirection = npc.direction;
                    
                }
                spiner = MathHelper.Lerp(spiner, 0, 0.03f);
                npc.rotation = npc.AngleTo(hidingPos) + MathHelper.PiOver2 + MathHelper.ToRadians((60+spiner) * npc.direction);
                return false;
            }
            if (hiding && !rope)
            {
                npc.velocity.X = 0;
                return false;
            }
            if (!hiding && !rope && npc.HasValidTarget)
            {
                shooting = false;
                Player player = Main.player[npc.target];
                npc.direction = player.Center.X > npc.Center.X ? 1 : -1;
                npc.spriteDirection = npc.direction;
                if (Collision.CanHitLine(npc.Top, 1, 1, player.Center, 1, 1))
                {
                    shootTimer++;
                    
                    if (shootTimer > 120)
                    {
                        shooting = true;
                        if (npc.collideY)
                        npc.velocity.X *= 0.9f;
                    }
                    if (shootTimer == 180)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center,
                                    (npc.DirectionTo(player.Center) * Main.rand.NextFloat(10, 14)).RotatedByRandom(MathHelper.ToRadians(5)),
                                    ProjectileID.BulletDeadeye, FargoSoulsUtil.ScaledProjectileDamage((int)(npc.damage * 1.5)), 1);

                            }
                        }
                        SoundEngine.PlaySound(SoundID.Item38);
                    }
                    if (shootTimer == 210)
                    {
                        shooting = false;
                        shootTimer = 0;
                    }
                    if (shooting)
                    {
                        return false;
                    }
                }
            }
            if (hiding && hidingPos != Vector2.Zero && rope)
            {
                npc.Center = hidingPos;
                return false;
            }
            
            return base.SafePreAI(npc);
        }
        public override void OnHitByAnything(NPC npc, Player player, NPC.HitInfo hit, int damageDone)
        {
            spiner += hit.Knockback * 10;
            if (hiding)
            {
                release = true;
                NetSync(npc);
            }

            base.OnHitByAnything(npc, player, hit, damageDone);
        }
        public override void AI(NPC npc)
        {
            if (!shooting)
            {
                npc.ai[2] = 0;
            }
            base.AI(npc);

            
        }
    }
}
