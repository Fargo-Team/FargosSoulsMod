using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Mounts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Mounts
{
    public class FlonxMount : ModMount
    {
        public override void SetStaticDefaults()
        {
            MountData.buff = ModContent.BuffType<FlonxMountBuff>();
            MountData.heightBoost = 40;

            MountData.jumpHeight = 10;
            MountData.fallDamage = 0.5f;
            MountData.blockExtraJumps = false;
            MountData.totalFrames = 12;
            MountData.constantJump = true;
            MountData.flightTimeMax = 0;
            MountData.fatigueMax = 0;
            MountData.runSpeed = 6f;
            MountData.dashSpeed = 8f;
            MountData.acceleration = 0.1f;
            MountData.jumpSpeed = 15f;

            MountData.playerYOffsets = Enumerable.Repeat(60, MountData.totalFrames).ToArray();
            MountData.xOffset = 0;
            MountData.yOffset = 0;
            MountData.bodyFrame = 0;
            MountData.playerHeadOffset = 42;

            // Standing
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 12;
            MountData.standingFrameStart = 1;
            // Running
            MountData.runningFrameCount = 8;
            MountData.runningFrameDelay = 45;
            MountData.runningFrameStart = 1;
            // Flying
            MountData.flyingFrameCount = 0;
            MountData.flyingFrameDelay = 0;
            MountData.flyingFrameStart = 0;
            // In-air
            MountData.inAirFrameCount = 3;
            MountData.inAirFrameDelay = 6;
            MountData.inAirFrameStart = 9;
            // Idle
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameStart = 0;
            MountData.idleFrameLoop = true;
            // Swim
            MountData.swimFrameCount = MountData.inAirFrameCount;
            MountData.swimFrameDelay = MountData.inAirFrameDelay;
            MountData.swimFrameStart = MountData.inAirFrameStart;

            if (!Main.dedServ)
            {
                MountData.backTexture = FargoAssets.GetTexture2D("Content/Items/Mounts", "FlonxMount_Back").Asset;
                MountData.frontTexture = FargoAssets.GetTexture2D("Content/Items/Mounts", "FlonxMount_Front").Asset;
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }

        public override void SetMount(Player player, ref bool skipDust)
        {
            SetStaticDefaults();

            base.SetMount(player, ref skipDust);
        }
        public override void UpdateEffects(Player player)
        {
            base.UpdateEffects(player);
        }

        public override bool Draw(List<DrawData> playerDrawData, int drawType, Player drawPlayer, ref Texture2D texture, ref Texture2D glowTexture, ref Vector2 drawPosition, ref Rectangle frame, ref Color drawColor, ref Color glowColor, ref float rotation, ref SpriteEffects spriteEffects, ref Vector2 drawOrigin, ref float drawScale, float shadow)
        {
            spriteEffects = spriteEffects == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            return base.Draw(playerDrawData, drawType, drawPlayer, ref texture, ref glowTexture, ref drawPosition, ref frame, ref drawColor, ref glowColor, ref rotation, ref spriteEffects, ref drawOrigin, ref drawScale, shadow);
        }
    }
}
