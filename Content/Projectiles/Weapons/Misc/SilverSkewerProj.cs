using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public abstract class SkewerProj : ModProjectile
    {
        public override string Texture => $"FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/{Name}";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24; // sprite is 18
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 45;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.scale = 1;
        }
        public ref float Charge => ref Projectile.ai[0];
        public ref float ImpaledNPCID => ref Projectile.ai[1];
        public ref float ThrowState => ref Projectile.ai[2]; // 0 : holding, 1 : flying, 2 : impaled
        public override void SendExtraAI(BinaryWriter writer)
        {

        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {

        }
        public static float MaxCharge => 40;
        public float ChargeLevel => Charge / MaxCharge;

        public List<VerletSegment> VerletChain;
        public int ChainLength = 10;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.Alive())
            {
                Projectile.Kill();
                return false;
            }

            if (player?.HeldItem?.shoot != Type)
            {
                Projectile.Kill();
                return false;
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

            VerletChain[0].oldPosition = VerletChain[0].Position;
            VerletChain[0].Position = player.RotatedRelativePoint(player.MountedCenter);
            VerletChain[VerletChain.Count - 1].oldPosition = VerletChain[VerletChain.Count - 1].Position;
            VerletChain[VerletChain.Count - 1].Position = (Projectile.Center - new Vector2(24, 0).RotatedBy(Projectile.rotation)) + Projectile.velocity;
            VerletChain = VerletSegment.VerletSimulation(VerletChain, 5, 3);


            Vector2 ownerMountedCenter = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.direction = player.direction;
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            if (ThrowState == 0) //while held
            {
                if (Projectile.timeLeft <= 160)
                {
                    Projectile.timeLeft = 180;
                    Projectile.netUpdate = true;
                }

                Projectile.velocity = Projectile.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(120));
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.position -= Projectile.velocity;
                player.itemRotation = MathHelper.WrapAngle(Projectile.rotation);

                Projectile.Center = ownerMountedCenter;

                player.ChangeDir(player.DirectionTo(player.FargoSouls().GetLocalMousePosition(120)).X.NonZeroSign());
                int dir = player.direction;
                float rot = Projectile.rotation;
                if (dir > 0)
                {
                    rot += MathHelper.Pi;
                }

                Vector2 offset = new(dir * ((2 * ChargeLevel - 1.8f) * 12), 16);
                offset *= Projectile.scale;
                Projectile.Center += offset.RotatedBy(rot);

                float sideRot = -MathF.Atan2(offset.X + dir * 8 * Projectile.scale, offset.Y);

                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rot + sideRot);

                if (Charge < MaxCharge)
                {
                    Charge++;
                }

                if (Projectile.owner == Main.myPlayer)
                {
                    if (!Main.mouseLeft && Charge > 25)
                    {
                        FargoSoulsPlayer.SyncLocalMousePosition(-1, Main.myPlayer);
                        Projectile.velocity = Projectile.rotation.ToRotationVector2() * (8f + 15f * ChargeLevel);
                        Projectile.damage = (int)(Projectile.damage * (1f + Utils.GetLerpValue(25f / MaxCharge, 1f, ChargeLevel, true))); //modify this to change damage charge
                        ThrowState = 1;
                        Projectile.tileCollide = true;
                        Projectile.netUpdate = true;
                        Projectile.hide = false;

                        SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Weapons/LeashThrow") with { Variants = [1, 2], Pitch = 0.8f, Volume = 0.8f }, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack, Projectile.Center);
                    }
                }
            }
            else if (ThrowState == 1) // mid air
            {
                Projectile.velocity.Y += 0.1f;
                Projectile.rotation = Projectile.velocity.ToRotation();
                if (Projectile.Distance(player.Center) > 500)
                {
                    ThrowState = 3; // fail
                    Projectile.velocity *= -0.5f;
                }

                Vector2 dir = player.DirectionTo(Projectile.Center);
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, dir.ToRotation() - MathHelper.PiOver2);

            }
            else if (ThrowState == 2 || ThrowState == 4) // impaled a guy | pulling in
            {
                int npcid = (int)ImpaledNPCID;
                if (npcid.IsWithinBounds(Main.maxNPCs))
                {
                    NPC npc = Main.npc[npcid];
                    if (npc.Alive())
                    {
                        Projectile.Center = npc.Center;
                        ImpaledLogic(player, 2, 4);
                    }
                    else
                    {
                        Projectile.Kill();
                        return false;
                    }
                }
                else
                {
                    Projectile.Kill();
                    return false;
                }
            }
            else if (ThrowState == 3) // throw fail
            {
                Projectile.velocity.Y += 0.8f;
                Projectile.rotation = player.DirectionTo(Projectile.Center).ToRotation();
                Projectile.Opacity -= 0.12f;
                if (Projectile.Opacity <= 0f)
                {
                    Projectile.Kill();
                }
            }
            else if (ThrowState == 5 || ThrowState == 6) // hit a tile | pulling to tile
            {
                ImpaledLogic(player, 5, 6, Projectile.width * 3);
                if (FargoSoulsUtil.Distance(player.Hitbox, Projectile.Hitbox, false) < 4)
                {
                    Projectile.Kill();
                    return false;
                }
            }

            return false;
        }
        public int PullTimer;
        private void ImpaledLogic(Player player, int impaledState, int pullState, int collisionCheckOffset = 0)
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = player.DirectionTo(Projectile.Center).ToRotation();
            Projectile.timeLeft = 180;

            Vector2 dir = player.DirectionTo(Projectile.Center);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, dir.ToRotation() - MathHelper.PiOver2);

            if (!Collision.CanHitLine(player.Center, 0, 0, Projectile.Center - Projectile.rotation.ToRotationVector2() * collisionCheckOffset, 0, 0))
            {
                ThrowState = 3;
                Projectile.velocity = -Projectile.rotation.ToRotationVector2() * 12;
                return;
            }

            if (ThrowState == impaledState) // impaled, not pulled
            {
                if (Main.mouseLeft)
                {
                    ThrowState = pullState;
                    player.RefreshExtraJumps();
                }
                else if (Main.mouseRight)
                {
                    ThrowState = 3; // cancel
                    Projectile.velocity = -Projectile.rotation.ToRotationVector2() * 12;
                }
                if (Projectile.Distance(player.Center) > 600)
                {
                    ThrowState = 3; // fail
                    Projectile.velocity = -Projectile.rotation.ToRotationVector2() * 12;
                }
                player.direction = player.DirectionTo(Projectile.Center).X.NonZeroSign();
            }
            else // pulling
            {
                if (PullTimer == 0)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.LeashBreak with { Pitch = 0.3f, Volume = 0.8f}, Projectile.Center);
                }
                if (++PullTimer > 60)
                {
                    Projectile.Kill();
                    return;
                }
                player.velocity += player.DirectionTo(Projectile.Center) * 8;
                player.FargoSouls().FallthroughTimer = 2; // clip through platforms
                player.velocity = player.velocity.ClampLength(0f, 18f);

                player.direction = player.DirectionTo(Projectile.Center).X.NonZeroSign();

                player.controlLeft = false;
                player.controlRight = false;
                player.controlJump = false;
                player.controlDown = false;
                player.controlUseItem = false;
                player.controlUseTile = false;
                player.controlHook = false;
                player.controlMount = false;

                if (player.mount.Active)
                    player.mount.Dismount(player);

                // copied from SoC bonk
                Rectangle rectangle = new Rectangle((int)((double)player.position.X + (double)player.velocity.X * 0.5 - 4.0), (int)((double)player.position.Y + (double)player.velocity.Y * 0.5 - 4.0), player.width + 8, player.height + 8);
                foreach (var nPC in Main.ActiveNPCs)
                {
                    if (!nPC.active || nPC.dontTakeDamage || nPC.friendly || (nPC.aiStyle == NPCAIStyleID.Fairy && !(nPC.ai[2] <= 1f)) || !player.CanNPCBeHitByPlayerOrPlayerProjectile(nPC))
                    {
                        continue;
                    }
                    Rectangle rect = nPC.getRect();
                    if (rectangle.Intersects(rect) && (nPC.noTileCollide || player.CanHit(nPC)))
                    {
                        int num3 = player.direction;
                        if (player.velocity.X < 0f)
                        {
                            num3 = -1;
                        }
                        if (player.velocity.X > 0f)
                        {
                            num3 = 1;
                        }
                        if (player.whoAmI == Main.myPlayer)
                        {
                            player.ApplyDamageToNPC(nPC, (int)(Projectile.damage * 1.3f), Projectile.knockBack, num3, false, DamageClass.Melee);
                        }
                        player.velocity.X = -num3 * 9;
                        player.velocity.Y = -4f;
                        player.GiveImmuneTimeForCollisionAttack(6);

                        Projectile.Kill();
                        return;
                    }
                }
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (ThrowState == 1)
            {
                Projectile.tileCollide = false;
                Projectile.position += oldVelocity;
                ThrowState = 5;
                Projectile.netUpdate = true;
            }
            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item108 with { Pitch = 0.6f, Volume = 0.9f}, Projectile.Center);
            ThrowState = 2;
            ImpaledNPCID = target.whoAmI;
            Projectile.netUpdate = true;
            target.AddBuff(ModContent.BuffType<SkewerBleed>(), 900);
        }

        public override bool? CanDamage()
        {
            return ThrowState == 1 ? base.CanDamage() : false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.numHits > 0)
                Main.player[Projectile.owner].reuseDelay = Main.player[Projectile.owner].itemAnimationMax;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 center = Projectile.Center;
            if (ThrowState == 0)
            {
                center += Main.rand.NextVector2Circular(1f, 1f) * MathF.Pow(ChargeLevel, 2);
            }
            if (ThrowState == 0)
            {
                Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                float opacity = MathHelper.Clamp(ChargeLevel * 5, 0, 1);
                float lineLength = 0.16f * ChargeLevel;
                Color color = Color.Lerp(Color.White, Color.Blue, 0.4f);
                if (ChargeLevel >= 1)
                {
                    color = Color.White;
                }
                Main.EntitySpriteDraw(line.Value, Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), null, color * opacity, Projectile.rotation, new Vector2(0, line.Height() * 0.5f), new Vector2(lineLength, Projectile.scale), SpriteEffects.None);

            }
            if (ThrowState > 0)
            {
                Player player = Main.player[Projectile.owner];
                if (player.Alive() && VerletChain != null)
                {
                    Texture2D chain = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/SkewerChain", AssetRequestMode.ImmediateLoad).Value;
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
                                offset = (emptyspace + height) / height * 13 * Projectile.scale * Vector2.UnitX.RotatedBy(rotation);
                            }
                            scale.Y *= ((emptyspace + height) / height) + .01f;
                        }
                        else
                        {
                            float height = chain.Height * Projectile.scale;
                            float emptyspace = VerletChain[i].Position.Distance(VerletChain[i - 1].Position) - height;
                            scale.Y /= 1.3f;
                            offset = (emptyspace + height) / height * -3 * Projectile.scale * Vector2.UnitX.RotatedBy(rotation);
                            scale.Y *= ((emptyspace + height) / height) + .01f;
                        }

                        Main.EntitySpriteDraw(chain, position + offset - Main.screenPosition, null, light * Projectile.Opacity, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, SpriteEffects.None);
                    }
                }
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: center);
            return false;
        }
    }

    #region bleeding debuff
    public class SkewerBleed : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.BoneJavelin;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            if (npc.TryGetGlobalNPC<SkewerDebuff>(out var buff))
                buff.SkewerBleeding = true;
        }
    }

    public class SkewerDebuff : GlobalNPC
    {
        public bool SkewerBleeding;
        public override bool InstancePerEntity => true;
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (SkewerBleeding)
            {
                foreach (Projectile p in Main.projectile.Where(p => p.Alive() && (p.type == ModContent.ProjectileType<SilverSkewerProj>() || p.type == ModContent.ProjectileType<TungstenSkewerProj>()) && p.ai[1] == npc.whoAmI))
                {
                    if (npc.lifeRegen > 0) //no like why does every debuff have this does this do anything at all
                        npc.lifeRegen = 0;
                    npc.lifeRegen -= 48;
                    if (damage < 4)
                        damage = 4;
                }
            }
        }

        public override void ResetEffects(NPC npc)
        {
            SkewerBleeding = false;
        }
    }
    #endregion

    public class SilverSkewerProj : SkewerProj
    {

    }
    public class TungstenSkewerProj : SkewerProj
    {

    }
}
