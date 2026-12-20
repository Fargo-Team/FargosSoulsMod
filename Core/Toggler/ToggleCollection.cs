using System.Collections.Generic;

namespace FargowiltasSouls.Core.Toggler
{
    /// <summary>
    /// Deprecated.
    /// </summary>
    public abstract class ToggleCollection
    {
        public abstract string Mod { get; }
        public abstract string SortCategory { get; }
        public abstract float Priority { get; }

        public abstract bool Active
        {
            get;
        }


        public List<Toggle> Load()
        {
            return [];
        }
    }
}
