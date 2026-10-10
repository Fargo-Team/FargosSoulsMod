using FargowiltasSouls.Core.AccessoryEffectSystem;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace FargowiltasSouls.Core.Toggler
{
    public static class ToggleLoader
    {
        public static Dictionary<AccessoryEffect, Toggle> LoadedToggles
        {
            get;
            set;
        }
        public static HashSet<Header> LoadedHeaders
        {
            get;
            set;
        }

        public static void Unload()
        {
            LoadedToggles?.Clear();
            LoadedHeaders?.Clear();
        }

        public static void RegisterToggle(Toggle toggle)
        {
            LoadedToggles ??= [];
            if (LoadedToggles.ContainsKey(toggle.Effect)) throw new Exception("Toggle of effect " + toggle.Effect.Name + " is already registered");

            LoadedToggles.Add(toggle.Effect, toggle);

        }
        public static void RegisterHeader(Header header)
        {
            LoadedHeaders ??= [];
            LoadedHeaders.Add(header);
        }
    }
}
