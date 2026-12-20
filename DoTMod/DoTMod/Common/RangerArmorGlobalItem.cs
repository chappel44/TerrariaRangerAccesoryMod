using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DoTMod.Common
{
	// Adds the dash to the vanilla Vortex armor set bonus
	public class RangerArmorGlobalItem : GlobalItem
	{
		private const string RangerDashSet = "DoTMod:RangerDash";

		public override string IsArmorSet(Item head, Item body, Item legs)
		{
			// Vortex
			if (head.type == ItemID.VortexHelmet && body.type == ItemID.VortexBreastplate && legs.type == ItemID.VortexLeggings)
				return RangerDashSet;

			return "";
		}

		public override void UpdateArmorSet(Player player, string set)
		{
			if (set == RangerDashSet)
			{
				// Appended to the vanilla set bonus text
				player.setBonus += "\n" + "Double tap left/right to teleport";
				player.GetModPlayer<RangerDashPlayer>().dashEquipped = true;
			}
		}
	}
}
