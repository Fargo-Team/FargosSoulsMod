 
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using rail;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class BoneShield : ModProjectile
    {
        public static readonly SoundStyle ShieldHit = new SoundStyle("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/ShieldHit") with { Variants = [1, 2] };
        public static readonly SoundStyle ShieldBreak = new SoundStyle("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/ShieldBreak") with { PauseBehavior = PauseBehavior.PauseWithGame };
        public static readonly SoundStyle ShieldHitPlayer = new SoundStyle("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/ShieldBash") with { PauseBehavior = PauseBehavior.PauseWithGame };
        public ref float OwnerIndex => ref Projectile.ai[0];
        public ref float ShieldHealth => ref Projectile.ai[1];
        public ref float ShieldMaxHealth => ref Projectile.localAI[1];
        public ref float AttackTimer => ref Projectile.ai[2];
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.BoneShield.KEY;
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 36;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.hide = false;
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            int variant = Main.npc[(int)OwnerIndex].type switch
            {
                NPCID.AngryBones => 0,
                NPCID.AngryBonesBig => 1,
                NPCID.AngryBonesBigMuscle => 2,
                NPCID.AngryBonesBigHelmet => 3,
                _ => 0
            };
            Rectangle rect = new(0, 24 * variant, 18, 24);
            Vector2 origin = rect.Size() / 2f;
            lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
            SpriteEffects effects = SpriteEffects.None;

            Color glowColorBase = AngryBones.weaponGlowColor((int)Projectile.localAI[0]);
            if (OwnerIndex > -1 && Main.npc[(int)OwnerIndex].spriteDirection == -1)
            {
                effects = SpriteEffects.FlipHorizontally;
            }
            float fade = 30;
            if (AttackTimer > 0 && AttackTimer < AngryBones.TelegraphTime + fade)
            {
                float progress = AttackTimer / AngryBones.TelegraphTime;
                if (progress > 1)
                    progress = 1 - (AttackTimer - AngryBones.TelegraphTime) / fade;
                progress *= progress;
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2;
                    Color glowColor = glowColorBase with { A = 0 } * 0.7f * lightLevel * progress * 2f;


                    //Main.EntitySpriteDraw(t.Value, Projectile.Center + afterimageOffset - Main.screenPosition, rect, glowColor, Projectile.rotation, t.Size() / 2, Projectile.scale, effects);
                }
            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, origin, 1, effects);
            if (OwnerIndex >= 0)
            {
                Main.instance.DrawHealthBar(Projectile.Bottom.X, Projectile.Bottom.Y, (int)ShieldHealth, (int)ShieldMaxHealth, 0.8f, 0.5f);
            }
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[1]);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[1] = reader.ReadSingle();
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (OwnerIndex > -1)
            {
                NPC owner = Main.npc[(int)OwnerIndex];
                if (owner != null && owner.active && AngryBones.AllBones.Contains(owner.type))
                {
                    ShieldHealth = owner.lifeMax * 0.8f;
                    ShieldMaxHealth = ShieldHealth;
                }
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (OwnerIndex > -1)
            {
                NPC owner = Main.npc[(int)OwnerIndex];
                if (owner.Alive() && AngryBones.AllBones.Contains(owner.type))
                {
                    owner.velocity.X -= 6 * info.HitDirection;
                    owner.velocity.Y -= 2;
                    SoundEngine.PlaySound(ShieldHitPlayer with { Volume = 0.45f}, owner.Center);
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            //SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
                d.velocity *= 0.5f;
            }
        }
        public override bool CanHitPlayer(Player target)
        {
            return AttackTimer > AngryBones.TelegraphTime && AttackTimer < AngryBones.TelegraphTime + AngryBones.AttackTime ? base.CanHitPlayer(target) : false;
        }
        public override void AI()
        {

            if ((int)OwnerIndex >= 0 && (Main.npc[(int)OwnerIndex] == null || !Main.npc[(int)OwnerIndex].Alive() || !AngryBones.AllBones.Contains(Main.npc[(int)OwnerIndex].type)))
            {
                OwnerIndex = -1;
                Projectile.Kill();
            }
            else
            {
                int index = (int)OwnerIndex;

                if (!index.IsWithinBounds(Main.maxNPCs))
                {
                    Projectile.Kill();
                    return;
                }

                NPC owner = Main.npc[index];

                if (!owner.Alive())
                {
                    Projectile.Kill();
                    return;
                }

                owner.knockBackResist = 0;
                if (owner.TryGetGlobalNPC(out AngryBones skele))
                    AttackTimer = skele.AttackTimer;

                Projectile.tileCollide = false;
                Projectile.timeLeft = 200;
                if (owner.spriteDirection == 1)
                {
                    Projectile.Center = owner.Left + new Vector2(20, 0);
                }
                else
                {
                    Projectile.Center = owner.Right + new Vector2(-20, 0);
                }
                //Projectile.Center += new Vector2(15 * owner.spriteDirection, 0);
                Projectile.velocity = Vector2.Zero;
                float downAngle = 20 * owner.spriteDirection;
                float upAngle = -15 * owner.spriteDirection;
                int frame = owner.frame.Y / owner.frame.Height;
                if (frame >= 5 && frame <= 7 || frame >= 12 && frame <= 14)
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(downAngle), 0.04f);
                }
                else
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(upAngle), 0.04f);
                }
                if (Projectile.ai[1] <= 0)
                {
                    SoundEngine.PlaySound(ShieldBreak with { Volume = 0.85f }, Projectile.Center);
                    owner.knockBackResist = 0.3f;
                    owner.GetGlobalNPC<AngryBones>().HeldProjectile = -1;

                    if (!Main.dedServ)
                    {
                        int variant = owner.type switch
                        {
                            NPCID.AngryBones => 0,
                            NPCID.AngryBonesBig => 1,
                            NPCID.AngryBonesBigMuscle => 2,
                            NPCID.AngryBonesBigHelmet => 3,
                            _ => 0
                        };
                        Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Top, Projectile.velocity, ModContent.Find<ModGore>(Mod.Name, $"ShieldGore{variant + 1}_A").Type, Projectile.scale);
                        Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Bottom, Projectile.velocity, ModContent.Find<ModGore>(Mod.Name, $"ShieldGore{variant + 1}_B").Type, Projectile.scale);
                    }
                    Projectile.Kill();

                }
            }
        }
    }
}
