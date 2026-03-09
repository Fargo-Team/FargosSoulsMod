using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public static class AdvisorCategoryManager
    {
        private static bool _setup = false;
        public struct AdvisorCategory
        {
            public string? categoryIconPath;
            string categoryLocalPath;
            public DamageClass? damageClass;

            public AdvisorCategory(string localPath, DamageClass? damageClass = null, string? categoryIconPath = null)
            {
                this.categoryLocalPath = localPath;
                this.damageClass = damageClass;
                this.categoryIconPath = categoryIconPath;
            }

            public string GetText() => Language.GetTextValue(categoryLocalPath);
        }

        private static Dictionary<string, AdvisorCategory> _categories = new Dictionary<string, AdvisorCategory>();
        public static IReadOnlyDictionary<string, AdvisorCategory> Categories => _categories;
        private static List<DamageClass> _damageClasses = [DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon];
        public static List<DamageClass> DamageClasses => _damageClasses;

        internal static void SetupCategories()
        {
            if (_setup) return;
            _categories = new Dictionary<string, AdvisorCategory>();
            InitCategory("Movement", null);
            InitCategory("Combat", null);
            InitCategory("Melee", DamageClass.Melee);
            InitCategory("Ranged", DamageClass.Ranged);
            InitCategory("Magic", DamageClass.Magic);
            InitCategory("Summon", DamageClass.Summon);
            _setup = true;
        }

        public static bool IsCategory(string name) => _categories.ContainsKey(name);

        private static void InitCategory(string name, DamageClass? damageClass)
        {
            string path = "Mods.FargowiltasSouls.UI.Categories";
            if (!IsCategory(name))
            {
                var cat = new AdvisorCategory($"{path}.{name}", damageClass, $"Fargowiltas/Assets/Textures/UI/{name}_Icon");
                _categories.Add(name, cat);
            }
        }

        public static void AddCategory(string name, string localPath, DamageClass? damageClass = null, string? iconPath = null)
        {
            if (!_setup) return;
            if (!IsCategory(name))
            {
                if (damageClass != null)
                    _damageClasses.Add(damageClass);

                var cat = new AdvisorCategory($"{localPath}.{name}", damageClass, iconPath);
                _categories.Add(name, cat);
            }
        }

        public static IReadOnlyList<string> GetCategoryNames() => [.. _categories.Keys];

        public static bool TryGetCategory(string name, out AdvisorCategory category) => _categories.TryGetValue(name, out category);
    }
}
