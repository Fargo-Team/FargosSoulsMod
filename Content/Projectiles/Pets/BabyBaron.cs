
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class BabyBaron : ModProjectile
    {
        #region Variables
        public enum Emotes
        {
            Bubble,
            Heart,
            Angry,
            Alert,
            Thursty,
            Baron
        }

        public static Asset<Texture2D> EmoteTexture;
        public int EmoteType;
        public float EmoteFrame;
        public bool PlayingEmote;

        Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.localAI[0];
        #endregion

        #region Defaults
        public override string Texture => FargoTexture.Content.Projectiles.Pets.BabyBaron.KEY;

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 6, 5).WithSpriteDirection(-1).WithOffset(new(-15, -6));

            if (!Main.dedServ)
            {
                EmoteTexture = ModContent.Request<Texture2D>(Texture + "_Emotes");
            }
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
        #endregion

        #region AI
        public override bool PreAI()
        {
            Main.LocalPlayer.petFlagQueenBeePet = false;
            return true;
        }

        public override void AI()
        {
            CheckRoutine(ModContent.BuffType<BabyBaronBuff>());

            if (Projectile.frame == Main.projFrames[Type])
                Projectile.frame = 0;

            if (!Projectile.wet && Main.rand.NextBool(10))
            {
                var d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water);
                d.velocity += Projectile.velocity * 0.5f;
            }

            HandleEmotePlaying();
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

        private void HandleEmotePlaying()
        {
            if (!PlayingEmote)
                return;

            EmoteFrame += 0.1f;
            if (EmoteFrame > 2)
                EmoteFrame = 0;

            int maxTime = 180;
            if (++Timer > maxTime)
            {
                Timer = 0;
                EmoteType = 0;
                EmoteFrame = 0;
                PlayingEmote = false;
            }
        }
        #endregion

        public override void OnSpawn(IEntitySource source) => PlayEmote(Projectile, Emotes.Heart);

        public static void PlayEmote(Projectile projectile, Emotes emote)
        {
            var p = projectile.ModProjectile as BabyBaron;
            if (p.PlayingEmote)
                return;

            p.EmoteType = (int)emote;
            p.PlayingEmote = true;
        }

        public override void PostDraw(Color lightColor) => DrawEmotes();

        private void DrawEmotes()
        {
            if (!PlayingEmote)
                return;

            var spriteBatch = Main.spriteBatch;
            var texture = EmoteTexture.Value;
            var frame = texture.Frame(2, 6, EmoteFrame < 1 ? 0 : 1, EmoteType);
            Vector2 origin = frame.Size() * 0.5f;

            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 posOffset = new(-TextureAssets.Projectile[Type].Value.Width * 0.75f * Projectile.direction, Projectile.gfxOffY - 15);
            var effects = Projectile.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            bool start = Timer < 10;
            spriteBatch.Draw(texture, position + posOffset, frame with { Y = 0, X = start ? 0 : frame.Width }, Color.White, Projectile.rotation, origin, 1, effects, 0);

            if (!start)
            {
                spriteBatch.Draw(texture, position + posOffset, frame, Color.White, Projectile.rotation, origin, 1, effects, 0);
            }
        }
    }

    internal class BabyBaronGlobalNPC : GlobalNPC
    {
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!npc.boss)
                return;

            bool baronReal = npc.type == ModContent.NPCType<BanishedBaron>();

            var activeProjectiles = GetActiveBaronets();
            if (activeProjectiles == null)
                return;

            foreach (var projectile in activeProjectiles)
            {
                BabyBaron.PlayEmote(projectile, baronReal ? BabyBaron.Emotes.Baron : BabyBaron.Emotes.Angry);
            }
        }

        public override void OnKill(NPC npc)
        {
            if (!npc.boss)
                return;

            bool baronReal = npc.type == ModContent.NPCType<BanishedBaron>();

            var activeProjectiles = GetActiveBaronets();
            if (activeProjectiles == null)
                return;

            foreach (var projectile in activeProjectiles)
            {
                BabyBaron.PlayEmote(projectile, baronReal ? BabyBaron.Emotes.Thursty : BabyBaron.Emotes.Alert);
            }
        }

        private static List<Projectile>? GetActiveBaronets()
        {
            var result = Main.projectile.Where(match => match.active && match.type == ModContent.ProjectileType<BabyBaron>()).ToList();
            if (result.Count <= 0)
                return null;

            return result;
        }
    }
}