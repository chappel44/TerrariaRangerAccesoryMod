using System;
using Terraria;
using Terraria.ModLoader;
using DoTMod.Buffs;

namespace DoTMod.Common
{
	public class PlagueGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		// Ticks remaining where this NPC takes amplified damage-over-time
		public int virulenceTimer;

		public override void PostAI(NPC npc)
		{
			if (virulenceTimer > 0)
				virulenceTimer--;
		}

		public override void UpdateLifeRegen(NPC npc, ref int damage)
		{
			if (npc.HasBuff(ModContent.BuffType<WitheringVenom>()))
			{
				if (npc.lifeRegen > 0)
					npc.lifeRegen = 0;

				// lifeRegen is in half-HP per second: -40 = 20 damage per second
				npc.lifeRegen -= 40;

				if (damage < 5)
					damage = 5;
			}

			// Virulent Emblem: +75% to ALL damage over time (vanilla, modded, and ours)
			// on enemies that were recently hit by the wearer's ranged attacks.
			if (virulenceTimer > 0 && npc.lifeRegen < 0)
			{
				npc.lifeRegen = (int)Math.Floor(npc.lifeRegen * 1.75f);
				damage = (int)Math.Ceiling(damage * 1.75f);
			}
		}
	}
}
