using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FargowiltasSouls.Common.Graphics.Layering
{
    public enum DrawLayer
    {
        /// <summary>
        /// Elements will be drawn before all tiles are drawn.
        /// </summary>
        BeforeTiles,
        /// <summary>
        /// Elements will be drawn before all walls.
        /// </summary>
        BeforeTiles_Walls,
        /// <summary>
        /// Elements will be drawn before all non-solid tiles are drawn.
        /// </summary>
        BeforeTiles_NonSolid,
        /// <summary>
        /// Elements will be drawn before solid tiles but after non-solid tiles.
        /// </summary>
        BeforeTiles_Solid,
        /// <summary>
        /// Elements will be drawn before all NPCs.
        /// </summary>
        BeforeNPCs,
        /// <summary>
        /// Elmments will be drawn after all NPCs.
        /// </summary>
        AfterNPCs,
        /// <summary>
        /// Elmments will be drawn before all Projectiles.
        /// </summary>
        BeforeProjectiles,
        /// <summary>
        /// Elmments will be drawn after all Projectiles.
        /// </summary>
        AfterProjectiles,
        /// <summary>
        /// Elmments will be drawn after all Players.
        /// </summary>
        AfterPlayers,
        /// <summary>
        /// Elmments will be drawn after all Dusts.
        /// </summary>
        AfterDusts,
        /// <summary>
        /// Elmments will be drawn after all other specified layers <br/>
        /// Specifically, this happens after <i><c><see cref="Terraria.Main.DrawInfernoRings"/>.</c></i>
        /// </summary>
        AfterEverything,
    }
}
