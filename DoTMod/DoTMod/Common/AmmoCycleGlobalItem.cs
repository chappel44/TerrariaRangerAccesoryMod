using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DoTMod.Common
{
	public class AmmoCycleGlobalItem : GlobalItem
	{
		// Only the current stack in the rotation may be chosen as ammo.
		// Returning null means "no opinion", so the game's normal rules apply.
		public override bool? CanChooseAmmo(Item weapon, Item ammo, Player player)
		{
			var cycle = player.GetModPlayer<AmmoCyclePlayer>();
			if (!cycle.cycleActive || !cycle.inUpdate || weapon.useAmmo == AmmoID.None)
				return null;

			Item target = cycle.GetTargetAmmo(weapon);
			if (target == null)
				return null;

			return ReferenceEquals(ammo, target);
		}
	}
}
