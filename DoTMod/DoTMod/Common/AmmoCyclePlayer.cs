using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace DoTMod.Common
{
	// Makes weapons rotate through every valid ammo stack (ammo slots first, then inventory) instead of always using the first.
	public class AmmoCyclePlayer : ModPlayer
	{
		public bool cycleActive;
		private int cycleIndex;

		// True only while the game is updating this player (when shots actually happen).
		// The inventory's ammo counter is calculated while drawing, so it is left alone.
		public bool inUpdate;

		public override void ResetEffects()
		{
			cycleActive = false;
		}

		public override void PreUpdate()
		{
			inUpdate = true;
		}

		public override void PostUpdate()
		{
			inUpdate = false;
		}

		// The ammo stack the next shot should use, or null if there is none
		public Item GetTargetAmmo(Item weapon)
		{
			var valid = new List<Item>();

			for (int i = 54; i < 58; i++)
				Consider(Player.inventory[i], weapon, valid);
			for (int i = 0; i < 54; i++)
				Consider(Player.inventory[i], weapon, valid);

			if (valid.Count == 0)
				return null;

			return valid[cycleIndex % valid.Count];
		}

		private static void Consider(Item item, Item weapon, List<Item> valid)
		{
			if (!item.IsAir && item.stack > 0 && item.ammo == weapon.useAmmo)
				valid.Add(item);
		}

		// Called once per shot: move on to the next ammo stack
		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			if (cycleActive && item.useAmmo != AmmoID.None)
				cycleIndex++;
			return true;
		}
	}
}
