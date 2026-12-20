using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using DoTMod.Items;

namespace DoTMod.Common
{
	public class DoTRecipeGroups : ModSystem
	{
		public const string ChaosCylinderGroup = "DoTMod:ChaosCylinder";

		public override void AddRecipeGroups()
		{
			// Our own Chaos Cylinder is always accepted
			var ids = new List<int> { ModContent.ItemType<ChaosCylinder>() };

			// Also accept the vanilla Chaos Cylinder variants if this version of the game has them
			for (int i = 1; i < ItemID.Count; i++)
			{
				if (Lang.GetItemNameValue(i).Contains("Chaos Cylinder"))
					ids.Add(i);
			}

			RecipeGroup.RegisterGroup(ChaosCylinderGroup, new RecipeGroup(() => "Any Chaos Cylinder", ids.ToArray()));
		}
	}
}
