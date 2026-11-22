using FargowiltasSouls.Assets.Sounds;
 
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class BoneFlail : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.BoneFlail.KEY;

        public static readonly SoundStyle FlailLoop = new("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/FlailLoop");

        public static Asset<Texture2D> Chain, Handle;

        public override void Load()
        {
            Chain = FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.BoneFlailChain.Asset;
            Handle = FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.BoneFlailHandle.Asset; 
        }

        public ref float TypeCache => ref Projectile.localAI[0];
        public ref float Bounces => ref Projectile.localAI[1];
        public int FlailType;
        public ref float OwnerIndex => ref Projectile.ai[0];
        public ref float AttackTimer => ref Projectile.ai[1];

        public ref float AttackState => ref Projectile.ai[2];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 2;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
            Projectile.aiStyle = -1;
            //Projectile.hide = true;

            Projectile.penetrate = -1;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
            //writer.Write(Projectile.localAI[2]);
            writer.Write(FlailType);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
            //Projectile.localAI[2] = reader.ReadSingle();
            FlailType = reader.ReadInt32();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if ((int)OwnerIndex >= 0 && (Main.npc[(int)OwnerIndex] == null || !Main.npc[(int)OwnerIndex].active || !AngryBones.AllBones.Contains(Main.npc[(int)OwnerIndex].type)))
            {
                OwnerIndex = -1;
            }
            Projectile.hide = false;
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Asset<Texture2D> chain = Chain;
            Asset<Texture2D> handle = Handle;
            Rectangle rect = new(0, 34 * (int)FlailType, 34, 34);
            Vector2 origin = rect.Size() / 2f;

            lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
            Color glowColorBase = AngryBones.weaponGlowColor((int)Projectile.localAI[0]);
            bool attacking = AttackState > 0 || OwnerIndex < 0;
            float progress = attacking ? 1 : 0;
            SpriteEffects effects = SpriteEffects.FlipHorizontally;

            float sizeInterpolant = (float)Math.Sin(Projectile.rotation) + 1;
            sizeInterpolant /= 2f;
            //Main.NewText(sizeInterpolant);
            if (AttackState != 0 || OwnerIndex <= -1)
                sizeInterpolant = 0;
            float scale = MathHelper.Lerp(Projectile.scale, Projectile.scale * 0.65f, sizeInterpolant);
            if (progress == 0)
            {
                progress = Utils.GetLerpValue(SwingTime - AngryBones.TelegraphTime, SwingTime, AttackTimer, true);
            }
            if (progress > 0.025f)
            {
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2;
                    Color glowColor = glowColorBase with { A = 0 } * 0.7f * lightLevel * progress * 2f;


                    //Main.EntitySpriteDraw(t.Value, Projectile.Center + afterimageOffset - Main.screenPosition, rect, glowColor, Projectile.rotation, origin, Projectile.scale, effects);
                }
            }

            Vector2 internalPosition = new Vector2(Projectile.localAI[1], Projectile.localAI[2]);
            Vector2 handPosition = internalPosition - new Vector2(6, 0).RotatedBy(Projectile.AngleTo(internalPosition));
            Color color = Projectile.GetAlpha(Color.Lerp(Color.Black * 0.8f, lightColor, scale));
            if (OwnerIndex > -1)
            {
                float chainScale = Projectile.scale * 0.7f;
                for (int i = 0; i < Projectile.Distance(handPosition); i += (int)(chain.Width() * chainScale))
                {
                    Texture2D textureToUse = chain.Value;
                    Main.EntitySpriteDraw(textureToUse, handPosition - new Vector2(i, 0).RotatedBy(Projectile.AngleTo(handPosition)) - Main.screenPosition, null, color, Projectile.AngleTo(handPosition), textureToUse.Size() / 2, chainScale, SpriteEffects.None);
                }
                //Main.EntitySpriteDraw(handle.Value, handPosition - Main.screenPosition, null, lightColor, Projectile.AngleTo(handPosition), handle.Size() / 2, chainScale, SpriteEffects.None);
            }
            float rot = 5 * scale;

            if (AttackState != 0)
            {
                rot = Projectile.AngleTo(handPosition);
            }

            if (OwnerIndex <= -1)
                rot = Projectile.rotation;

            Main.EntitySpriteDraw(t.Value, Projectile.Center - new Vector2() - Main.screenPosition, rect, color, rot, origin, scale, effects);
            //Projectile.hide = true;
            return false;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
                d.velocity *= 0.5f;
            }
            if (FargoSoulsUtil.HostCheck)
            {
                if (AngryBones.HellBone.Contains((int)TypeCache))
                {
                    Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ProjectileID.InfernoHostileBlast, Projectile.damage, 10);
                    proj.timeLeft = 30;
                    NetMessage.SendData(MessageID.SyncProjectile, number: proj.whoAmI);
                }
                if (AngryBones.RustBone.Contains((int)TypeCache))
                {
                    Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BloodDroplet>(), Projectile.damage, 10);
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig);
            if (++Bounces >= 6)
                Projectile.Kill();
            
            if (oldVelocity.Y != Projectile.velocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            if (oldVelocity.X != Projectile.velocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (!AngryBones.BlueBone.Contains((int)TypeCache))
            {
                Projectile.velocity *= 0.7f;
            }

            return false;
        }
        public static int SwingTime => 200;
        public bool playedSoundLoop;
        public override void AI()
        {
            if ((int)OwnerIndex >= 0 && (Main.npc[(int)OwnerIndex] == null || !Main.npc[(int)OwnerIndex].active || !AngryBones.AllBones.Contains(Main.npc[(int)OwnerIndex].type)))
            {
                OwnerIndex = -1;
            }

            if (OwnerIndex == -1)
            {
                Projectile.tileCollide = true;
                Projectile.velocity = (Projectile.position - Projectile.oldPos[1]).SafeNormalize(Vector2.Zero) * 8;
                OwnerIndex = -2;
            }
            else if (OwnerIndex == -2)
            {
                Projectile.velocity += new Vector2(0, 0.2f);
                Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.Length() * 2);
            }
            else
            {
                int index = (int)OwnerIndex;

                if (!index.IsWithinBounds(Main.maxNPCs))
                {
                    OwnerIndex = -1;
                }

                NPC owner = Main.npc[index];

                if (!owner.Alive())
                    OwnerIndex = -1;

                TypeCache = owner.type;
                FlailType = Main.npc[(int)OwnerIndex].type switch
                {
                    NPCID.AngryBones => 0,
                    NPCID.AngryBonesBig => 1,
                    NPCID.AngryBonesBigMuscle => 2,
                    NPCID.AngryBonesBigHelmet => 3,
                    _ => 0
                };
                if (AttackState == 0)
                {   

                    if (!playedSoundLoop)
                    {
                        playedSoundLoop = true;
                        SoundEngine.PlaySound(FlailLoop with { Volume = 0.55f, IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, Projectile.Center, delegate (ActiveSound s)
                        {
                            s.Position = Projectile.Center;
                            if (Main.gameMenu || !Projectile.Alive() || AttackState != 0)
                            {
                                playedSoundLoop = false;
                                return false;
                            }

                            return true;
                        });
                    }
                    owner.knockBackResist = 0.3f;
                    Projectile.tileCollide = false;
                    Projectile.rotation += MathHelper.ToRadians(15) * owner.direction;
                    Projectile.timeLeft = 200;

                    Vector2 displacement = Projectile.rotation.ToRotationVector2() * 40;
                    if (displacement.Y > 0) displacement.Y *= 0.3f;
                    displacement.X *= 0.85f;
                    Projectile.Center = owner.Center + new Vector2((-4 * owner.direction) + displacement.X, -40);
                    Projectile.velocity = Vector2.Zero;

                    Player target = Main.player[owner.target];
                    if (target != null && target.active && !target.dead && Collision.CanHitLine(owner.Center, 1, 1, target.Center, 1, 1))
                    {
                        AttackTimer++;
                        if (AttackTimer >= SwingTime)
                        {
                            AttackTimer = 0;
                            AttackState = 1;
                            SoundEngine.PlaySound(FargosSoundRegistry.LeashBreak, Projectile.Center);
                        }
                    }
                }
                else if (AttackState == 1)
                {
                    Projectile.tileCollide = true;
                    Player target = Main.player[owner.target];
                    if (AttackTimer == 0)
                    {
                        Projectile.velocity = Projectile.AngleTo(target.Center).ToRotationVector2() * 8;
                    }
                    if (AttackTimer > 20)
                    {
                        Projectile.velocity *= 0.99f;
                    }
                    AttackTimer++;
                    if (AttackTimer >= 30)
                    {
                        AttackTimer = 0;
                        AttackState = 2;
                    }
                    Projectile.rotation = Projectile.velocity.ToRotation();
                    owner.velocity.X = 0;
                    owner.knockBackResist = 0;
                }
                else if (AttackState == 2)
                {
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(owner.Center).ToRotationVector2() * 10, 0.08f);
                    if (Projectile.Distance(owner.Center) <= 20)
                    {
                        AttackState = 0;
                    }
                    //Projectile.rotation = -Projectile.velocity.ToRotation();
                    owner.velocity.X = 0;
                    owner.knockBackResist = 0;
                }
            }
        }
    }
}
