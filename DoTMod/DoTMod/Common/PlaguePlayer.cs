using Terraria;
using Terraria.ModLoader;
using DoTMod.Buffs;

namespace DoTMod.Common
{
	public class PlaguePlayer : ModPlayer
	{
		public bool plagueActive;   // Plague Charm / Plague Emblem / Virulent Emblem
		public bool virulentActive; // Virulent Emblem only
		public bool ricochetActive; // Ricochet Cylinder

		public override void ResetEffects()
		{
			plagueActive = false;
			virulentActive = false;
			ricochetActive = false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			OnRangedHit(target, hit);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
		{
			OnRangedHit(target, hit);
		}

		private void OnRangedHit(NPC target, NPC.HitInfo hit)
		{
			// Ranged only: melee, magic and summon hits do nothing
			if (!hit.DamageType.CountsAsClass(DamageClass.Ranged) || target.immortal)
				return;

			if (plagueActive)
				target.AddBuff(ModContent.BuffType<WitheringVenom>(), 60 * 5); // 5 seconds

			if (virulentActive)
				target.GetGlobalNPC<PlagueGlobalNPC>().virulenceTimer = 60 * 5; // refreshed on every ranged hit
		}
	}
}
