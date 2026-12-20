using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DoTMod.Buffs
{
	public class WitheringVenom : ModBuff
	{
		// Borrows the vanilla On Fire icon so no PNG is needed. Replace with your own art later.
		public override string Texture => "Terraria/Images/Buff_" + BuffID.OnFire;

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.pvpBuff[Type] = true;
		}
		// The actual damage is applied in PlagueGlobalNPC.UpdateLifeRegen
	}
}
