
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates
{
    public class BigCannonball : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates.BigCannonball.KEY;
        
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 400;
            Projectile.aiStyle = -1;
            Projectile.scale = 0.6f;
            Projectile.tileCollide = false;
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 3000;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            Projectile.hide = true;
            Projectile.penetrate = -1;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            
            Asset<Texture2D> shadow = TextureAssets.Extra[ExtrasID.FairyQueenLance];
            
            Asset<Texture2D> ball = TextureAssets.Projectile[Projectile.type];
            Rectangle source = new(40, 0, shadow.Width() - 40, shadow.Height());
            Vector2 ballPos = Projectile.Center;
            if (Projectile.ai[2] == 0)
            {
                if (bgStart)
                ballPos += FlyingDutchman.BGOffset(1, Projectile.Center);
                ball = FargoTexture.Content.Projectiles.Weapons.NormalCannonball.Asset;
            }
            float opacity = Projectile.Opacity;
            if (Projectile.ai[2] == 2) opacity = Projectile.timeLeft / 40f;
            if (opacity > 1) opacity = 1;
            //no idea why this draws black in multiplayer but here you go you fat little chud
            lightColor = Lighting.GetColor(ballPos.ToTileCoordinates());

            Main.EntitySpriteDraw(ball.Value, ballPos - Main.screenPosition, null, lightColor * opacity, Projectile.rotation, ball.Size()/2, Projectile.scale, SpriteEffects.None);
            if (Projectile.ai[2] == 1)
            {
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Main.EntitySpriteDraw(ball.Value, Projectile.oldPos[i] + Projectile.Size/2 - Main.screenPosition, null, lightColor * opacity * (1- i / (float)Projectile.oldPos.Length) * 0.4f, Projectile.oldRot[i], ball.Size() / 2, Projectile.scale, SpriteEffects.None);
                }
            }


            if (shadowPos != Vector2.Zero && Projectile.ai[2] != 2 && Projectile.ai[1] > 20 && Projectile.Center.Y < shadowPos.Y) {
                //Main.spriteBatch.End();
                //Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                float widthX = (Projectile.ai[1]-20) / 100f;
                widthX = -(MathF.Cos(MathF.PI * widthX) - 1) / 2;

                float l = (Main.time > 50600 || Main.time < 1000) ? 1 : 0;
                if (!Main.dayTime)
                {
                    l = 1;
                }
                else
                {
                    if (Main.time > 50000 && Main.time < 50600) l = ((float)Main.time - 50000) / 600f;
                    if (Main.time > 1000 && Main.time < 1600) l = ((float)Main.time- 1000) / 600f;
                }
                Color shadowcolor = Color.Lerp(new Color(20, 20, 20), new Color(40, 40, 40), l);

                for (int i = 0; i < 20; i++)
                {
                    float widthX2 = i / 20f;
                    //widthX2 = 1 - MathF.Pow(1 - widthX2, 3);
                    widthX2 = widthX2 == 0 ? 0 : MathF.Pow(2, 10 * widthX2 - 10);
                    Main.EntitySpriteDraw(shadow.Value, shadowPos - Main.screenPosition + new Vector2(i*5 , 0), source, shadowcolor * (1-widthX2)*0.8f * (Projectile.ai[1] / 100f), -MathF.PI / 2, new Vector2(2, source.Height / 2), new Vector2(0.5f*(1-widthX2) * widthX, 5 ), SpriteEffects.None, 0f);
                    if (i != 0)
                    Main.EntitySpriteDraw(shadow.Value, shadowPos - Main.screenPosition + new Vector2(i * -5, 0), source, shadowcolor * (1 - widthX2) * 0.8f * (Projectile.ai[1] / 100f), -MathF.PI / 2, new Vector2(2, source.Height / 2), new Vector2(0.5f * (1 - widthX2)*widthX, 5), SpriteEffects.None, 0f);
                }
            }
            
            if (Projectile.ai[2] == 0 && bgStart)
            {

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                //Main.NewText(Main.ColorOfTheSkies);
                shader.Apply();
                Main.EntitySpriteDraw(ball.Value, ballPos - Main.screenPosition, null, Main.ColorOfTheSkies * 0.2f, Projectile.rotation, ball.Size()/2, Projectile.scale, SpriteEffects.None);
                Main.spriteBatch.ResetToDefault();
            }
            
            return false;
        }
        public Vector2 shadowPos = Vector2.Zero;
        public bool bgStart = true;
        public override void OnSpawn(IEntitySource source)
        {
            float offset = Projectile.ai[0];
            
            bgStart = Projectile.ai[1] == 0;
            if (!bgStart)
            {
                Projectile.hide = false;
                Projectile.scale = 1.6f;
            }
            Projectile.ai[1] = 0;
            Vector2 pos = new Vector2(offset, Projectile.ai[2]).ToTileCoordinates().ToWorldCoordinates();
            Projectile.ai[2] = 0;
            bool tileCheck = false;
            int attempts = 100;
            while (!tileCheck && attempts > 0)
            {
                attempts--;
                pos.Y += 16;
                bool noTile = false;
                for (int i = (int)(pos.X) /16-5; i < (int)(pos.X) / 16+5; i++)
                {

                    if (i > 0 && (int)pos.Y / 16 > 0 && !WorldGen.SolidTile2(Main.tile[i, (int)pos.Y / 16]))
                    {
                        noTile = true;
                        break;
                    }
                    
                }
                tileCheck = !noTile;
            }
            shadowPos = pos - new Vector2(0,4);
            Projectile.velocity = new Vector2(0, -14);
            Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PirateExplosion>(), 0, 1, -1, bgStart ? 1 : 2);
            Projectile.netUpdate = true;
            base.OnSpawn(source);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(shadowPos);
            writer.Write(bgStart);
            writer.Write(Projectile.scale);
            writer.Write(Projectile.tileCollide);
            writer.Write7BitEncodedInt(Projectile.width);
            writer.Write7BitEncodedInt(Projectile.timeLeft);
            base.SendExtraAI(writer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            shadowPos = reader.ReadVector2();
            bgStart = reader.ReadBoolean();
            Projectile.scale = reader.ReadSingle();
            Projectile.tileCollide = reader.ReadBoolean();
            int size = reader.Read7BitEncodedInt();
            Projectile.width = size;
            Projectile.height = size;
            //Projectile.Resize(size, size);
            //if (Main.netMode == NetmodeID.MultiplayerClient)
            //    Projectile.position.X -= 40;
            Projectile.timeLeft = reader.Read7BitEncodedInt();
            base.ReceiveExtraAI(reader);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            int debrisType = -1;
            for (int i = (int)Projectile.Top.Y/16; i < (int)Projectile.Bottom.Y/16+2; i++)
            {
                Tile tile = Main.tile[(int)Projectile.Center.X / 16, i];
                if (tile.HasTile && WorldGen.SolidTile(tile))
                {
                    debrisType = tile.TileType;
                }
            }
            
            for (int i = 0; i < 10; i++)
            {
                float x = Main.rand.NextFloat(0, 1f);
                float yvel = MathHelper.Lerp(-5, -10, -MathF.Pow(2 * x - 1, 2) + 1);
                if (debrisType != -1 && i % 3 == 0)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Left + new Vector2(Projectile.width*x), new Vector2(0, yvel).RotateRandom(MathHelper.ToRadians(20)), ModContent.ProjectileType<PirateDebris>(), 0, 1, ai0:debrisType);
            }
            //Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center + new Vector2(0, Projectile.height/2), Vector2.Zero, ModContent.ProjectileType<PirateExplosion>(), FargoSoulsUtil.ScaledProjectileDamage(Projectile.damage), 1);
            Projectile.ai[2] = 2;
            Projectile.velocity = Vector2.Zero;
            Projectile.position.Y += Projectile.height / 2;
            Projectile.timeLeft = 80;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.netUpdate = true;
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (Projectile.ai[2] == 0)
            Projectile.rotation += MathHelper.ToRadians(8);
            if (Projectile.ai[1] > 20) Projectile.hide = true;
            //Main.NewText(Projectile.ai[1] + ", " + shadowPos);
            if (Projectile.ai[1] >= 100 && Projectile.ai[2] == 0 && FargoSoulsUtil.HostCheck)
            {
                float highestPlayerY = shadowPos.Y;
                foreach(Player player in Main.ActivePlayers)
                {
                    if (player.Center.Y < highestPlayerY && Math.Abs(player.Center.X - Projectile.Center.X) < 2000) highestPlayerY = player.Center.Y;
                }
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Projectile.oldPos[i] = Vector2.Zero;
                }
                Projectile.tileCollide = true;
                Projectile.Center = new Vector2(shadowPos.X, highestPlayerY - 1000);
                Projectile.scale = 1;
                Projectile.ai[2] = 1;
                Projectile.velocity = new Vector2(0, 25);
                Projectile.Resize(100, 100);
                Projectile.timeLeft = 1000;
                Projectile.rotation = 0;
                Projectile.netUpdate = true;
            }
            else if (Projectile.ai[2] == 0)
            {
                Projectile.ai[1]++;
            }
            if (Projectile.ai[2] == 2 && Projectile.timeLeft == 79 && Main.netMode != NetmodeID.Server)
            {
                Projectile.tileCollide = false;
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                PunchCameraModifier modifier = new PunchCameraModifier(Projectile.Center, (((float)MathHelper.PiOver2)).ToRotationVector2(), 12f, 6f, 20, 1000f, FullName + Projectile.whoAmI);
                Main.instance.CameraModifiers.Add(modifier);
                for (int i = 0; i < 10; i++)
                {
                    float x = Main.rand.NextFloat(0, 1f);
                    float yvel = MathHelper.Lerp(-5, -10, -MathF.Pow(2 * x - 1, 2) + 1);
                    Gore.NewGoreDirect(Projectile.GetSource_FromAI(), Projectile.Left + new Vector2(Projectile.width * x - 20, 0), new Vector2(0, yvel).RotateRandom(MathHelper.ToRadians(10)), Main.rand.Next(61, 64));
                    Gore.NewGoreDirect(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(0, 40), new Vector2(Main.rand.NextFloat(5, 10) * (i % 2 == 0 ? 1 : -1), 0).RotateRandom(MathHelper.ToRadians(10)), Main.rand.Next(61, 64));
                }
            }
            base.AI();
        }

    }
}
