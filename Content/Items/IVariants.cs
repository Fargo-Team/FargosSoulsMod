using Fargowiltas.Content.Items.Tiles;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items;

/// <summary>
/// Interface that handles the implementation of sprite variants for items dropped as loot
/// </summary>
public interface IVariants
{   
    /// <summary>
    /// How many unique sprite variants this item will have.
    /// </summary>
    public virtual int VariantCount => 0;
}

public class VariantGlobalItem : GlobalItem
{
    public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.ModItem is IVariants v && v.VariantCount != 0;
    public override bool InstancePerEntity => true;

    internal int _variant = -1;

    public override void OnSpawn(Item item, IEntitySource source)
    {
        if (item.ModItem is IVariants v && source is EntitySource_Loot)
        {
            if (_variant == -1)
                _variant = Main.rand.Next(v.VariantCount + 1);
        }
    }
    
    public override void OnStack(Item destination, Item source, int numToTransfer)
    {
        source.TryGetGlobalItem<VariantGlobalItem>(out var a);
        destination.TryGetGlobalItem<VariantGlobalItem>(out var b);
        b._variant = a._variant; // absorb source variant
    }

    public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
    {
        if (_variant <= 0)
            return true;

        Asset<Texture2D> texture = ModContent.Request<Texture2D>(item.ModItem.Texture + "Variant" + (_variant).ToString());
        Rectangle frame = texture.Frame();
        Vector2 origin = frame.Size() / 2f;

        Vector2 position = item.position - Main.screenPosition; //- new Vector2(0, origin.Y);
        spriteBatch.Draw(texture.Value, position, frame, lightColor, rotation, origin, scale, SpriteEffects.None, 0);
        return false;
    }
}
