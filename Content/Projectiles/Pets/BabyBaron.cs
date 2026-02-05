using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class BabyBaron : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 6;

            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 6, 5).WithSpriteDirection(-1).WithOffset(new(-15, -6));
        }

        public override void SetDefaults()
        {
            Projectile.width = 58;
            Projectile.height = 42;

            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;

            Projectile.aiStyle = ProjAIStyleID.Pet;
            AIType = ProjectileID.QueenBeePet;
        }

        Player Owner => Main.player[Projectile.owner];

        public override bool PreAI()
        {
            Main.LocalPlayer.petFlagQueenBeePet = false;
            return true;
        }

        public override void AI()
        {
            CheckRoutine(ModContent.BuffType<BabyBaronBuff>());

            if (Projectile.frame == Main.projFrames[Type])
            {
                Projectile.frame = 0;
            }

        }

        private void CheckRoutine(int buffType)
        {
            if (!Owner.Alive() || !Owner.HasBuff(buffType))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            const int maxDistance = 3000;
            if (Projectile.Distance(Owner.Center) > maxDistance)
                Projectile.Center = Owner.Center;
        }
    }
}
