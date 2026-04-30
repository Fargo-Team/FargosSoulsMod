using System.Collections.Generic;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Jungle
{
    public class DerplingTongue : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.TendonHook);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.hide = true;
        }
        public List<VerletSegment> VerletChain;
        public int ChainLength = 10;
        public int Counter;
        public override void AI()
        {
            NPC owner = Main.npc[(int)Projectile.ai[0]];
            Player target = Main.player[(int)Projectile.ai[2]];

            if (owner == null || !owner.Alive())
            {
                Projectile.Kill();
                return;
            }

            if (VerletChain == null || VerletChain.Count < ChainLength)
            {
                VerletChain = new List<VerletSegment>(ChainLength);
                for (int i = 0; i < ChainLength; i++)
                {
                    VerletSegment segment = new(Projectile.Center + Vector2.UnitY * i);
                    VerletChain.Add(segment);
                }

                VerletChain[0].Locked = true;
                VerletChain[VerletChain.Count - 1].Locked = true;
            }

            Vector2 offset = owner.type == NPCID.Derpling ? new(owner.width / 3 * owner.direction, -owner.height / 2) : new(owner.width / 4 * owner.direction, owner.height / 3);
            Vector2 mouthPos = owner.Center + offset;
            VerletChain[0].oldPosition = VerletChain[0].Position;
            VerletChain[0].Position = mouthPos;
            VerletChain[VerletChain.Count - 1].oldPosition = VerletChain[VerletChain.Count - 1].Position;
            VerletChain[VerletChain.Count - 1].Position = Projectile.Center + Projectile.velocity;
            VerletChain = VerletSegment.VerletSimulation(VerletChain, 5, 1);

            if (VerletChain != null)
            {
                float rotangle = Projectile.Center.AngleFrom(VerletChain[VerletChain.Count - 1].Position);
                Projectile.rotation = rotangle + (Projectile.ai[1] == 2 ? MathHelper.PiOver2 : -MathHelper.PiOver2);
            }

            if (Projectile.Distance(mouthPos) >= 360 && Projectile.ai[1] != 2)
            {
                Projectile.ai[1] = 2;
                Projectile.velocity *= -0.1f;
                Projectile.netUpdate = true;
            }

            if (Projectile.ai[1] == 2) //retracting
            {
                Projectile.velocity = Projectile.velocity.MoveTowards(Projectile.DirectionTo(mouthPos) * (owner.type == NPCID.Herpling ? 16 : 8), 4f);
                Projectile.damage = 0;
                if (Projectile.Distance(mouthPos) < 8)
                    Projectile.Kill();
            }
            else if (Projectile.ai[1] == 1) //sucking on player
            {
                if (target != null && target.Alive() && Counter < 60)
                {
                    if (Counter % 10 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item3 with { Volume = 0.75f, Pitch = 1.5f, MaxInstances = 5 }, Projectile.Center);

                        int heal = Main.rand.Next(10, 21);
                        owner.HealEffect(heal);
                        owner.life += heal;
                        if (owner.life > owner.lifeMax)
                            owner.life = owner.lifeMax;
                        owner.netUpdate = true;
                    }
                    Counter++;
                    Projectile.Center = target.Center;
                    Projectile.velocity = Vector2.Zero;
                }
                else
                {
                    Projectile.ai[1] = 2;
                    Projectile.netUpdate = true;
                }
            }
            else if (Projectile.ai[1] == 0) //going outwards 
            {
                //limited homing
                if (Projectile.timeLeft <= 590 && target != null && target.Alive() && Projectile.Distance(target.Center) < 16*10 && Counter < 10)
                {
                    Vector2 desiredVelocity = Projectile.SafeDirectionTo(target.Center) * 16;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / 8);
                    Counter++;
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<BloodthirstyBuff>(), 240);
            target.AddBuff(ModContent.BuffType<BleedingOutBuff>(), 60);

            if (Main.npc[(int)Projectile.ai[0]].Alive())
            {
                target.longInvince = true;
                if (Projectile.ai[1] == 0)
                    Projectile.ai[1] = 1;
                Projectile.ai[2] = target.whoAmI;
                Counter = 0;
                Projectile.netUpdate = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[1] = 2;
            Projectile.velocity = Projectile.oldVelocity * -0.1f;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
            return base.OnTileCollide(oldVelocity);
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Main.npc[(int)Projectile.ai[0]] != null && Main.npc[(int)Projectile.ai[0]].Alive() && VerletChain != null)
            {
                Texture2D chain = TextureAssets.Chains[0].Value;
                for (int i = 0; i <= VerletChain.Count - 1; i++)
                {
                    Vector2 position = VerletChain[i].Position;
                    float rotation = i == VerletChain.Count - 1 ? VerletChain[i].Position.AngleFrom(VerletChain[i - 1].Position) : VerletChain[i].Position.AngleTo(VerletChain[i + 1].Position);
                    Color light = Lighting.GetColor(position.ToTileCoordinates());
                    Vector2 scale = new(Projectile.scale);
                    Vector2 offset = Vector2.Zero;

                    if (i != VerletChain.Count - 1)
                    {
                        float height = chain.Height * Projectile.scale;
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i + 1].Position) - height;
                        if (i == 0)
                        {
                            scale.Y /= 1.6f;
                            offset = (emptyspace + height) / height * 12 * Vector2.UnitX.RotatedBy(rotation);
                        }
                        scale.Y *= ((emptyspace + height) / height) + .01f;
                    }
                    else
                    {
                        float height = chain.Height * Projectile.scale;
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i - 1].Position) - height;
                        scale.Y /= 1.3f;
                        offset = (emptyspace + height) / height * -12 * Vector2.UnitX.RotatedBy(rotation);
                        scale.Y *= ((emptyspace + height) / height) + .01f;
                    }

                    Main.EntitySpriteDraw(chain, position + offset - Main.screenPosition, null, light * Projectile.Opacity, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, SpriteEffects.None);
                }
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
