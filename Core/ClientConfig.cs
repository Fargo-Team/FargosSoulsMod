using System.ComponentModel;
using System.Runtime.Serialization;
using Terraria;
using Terraria.ModLoader.Config;

namespace FargowiltasSouls.Core
{
    class ClientConfig : ModConfig
    {
        public static ClientConfig Instance;

        private const float max4kX = 3840f;
        private const float max4kY = 2160f;
        private const int maxParticles = 10000;
        private const string ModName = "FargowiltasSouls";

        public override ConfigScope Mode => ConfigScope.ClientSide;

        public override void OnLoaded()
        {
            Instance = this;
        }

        #region Graphics
        [Header("Graphics")]
        [DefaultValue(false)]
        public bool PhotosensitivityMode;

        [Slider]
        [Range(0, maxParticles)]
        [DefaultValue(maxParticles / 2)]
        public int ParticleLimit;

        [Slider]
        [Range(0f, 1f)]
        [DefaultValue(1f)]
        public float ScreenshakeStrength;

        [DefaultValue(true)]
        public bool AllowCameraEffects;
        #endregion

        #region UI 
        [Header("UI")]
        [DefaultValue(true)]
        public bool ItemDisabledTooltip;

        [DefaultValue(true)]
        public bool ItemBalanceTooltip;

        [DefaultValue(true)]
        public bool CooldownBars;

        [DefaultValue(CooldownInformationStyle.Ticks)]
        public CooldownInformationStyle CooldownBarInformationStyle;

        [Increment(1f)]
        [Range(0f, max4kX)]
        [DefaultValue(40f)]
        public float CooldownBarsX;

        [Increment(1f)]
        [Range(0f, max4kY)]
        [DefaultValue(400f)]
        public float CooldownBarsY;

        [Increment(1f)]
        [Range(0, max4kX)]
        [DefaultValue(0f)] // Set in ActiveSkillMenu.cs
        public float ActiveSkillMenuX; // From the right of the screen

        [Increment(1f)]
        [Range(0f, max4kY)]
        [DefaultValue(0f)] // Set in ActiveSkillMenu.cs
        public float ActiveSkillMenuY;

        [Increment(1f)]
        [Range(0f, max4kX)]
        [DefaultValue(580f)]
        public float EternityMutantX;

        [Increment(1f)]
        [Range(0f, max4kY)]
        [DefaultValue(240f)]
        public float EternityMutantY;
        #endregion

        #region Eternity Mode
        [Header("Maso")]
        [Increment(1)]
        [Range(0, 100)]
        [DefaultValue(50)]
        public int RainbowHealThreshold;

        [DefaultValue(true)]
        public bool PrecisionSealIsHold;
        #endregion

        #region Misc
        [Header("Misc")]
        [DefaultValue(true)]
        public bool WikiNotification;
        #endregion

        [OnDeserialized]
        internal void OnDeserializedMethod(StreamingContext context)
        {
            EternityMutantX = Utils.Clamp(EternityMutantX, 0, max4kX);
            EternityMutantY = Utils.Clamp(EternityMutantY, 0, max4kY);
        }
    }
}
