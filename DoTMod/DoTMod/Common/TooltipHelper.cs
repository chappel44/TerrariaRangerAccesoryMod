using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace DoTMod.Common
{
	public static class TooltipHelper
	{
		// Adds description lines to an item's tooltip (placed just above the price line).
		public static void AddLines(Mod mod, List<TooltipLine> tooltips, params string[] lines)
		{
			int index = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name == "Price");
			if (index < 0)
				index = tooltips.Count;

			for (int i = 0; i < lines.Length; i++)
				tooltips.Insert(index + i, new TooltipLine(mod, "DoTMod:Effect" + i, lines[i]));
		}
	}
}
