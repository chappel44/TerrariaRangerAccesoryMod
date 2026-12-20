using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DoTMod.Common
{
	public class RicochetGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		private const float RicochetChance = 0.5f;  // 50%
		private const float SearchRange = 500f;     // pixels (~31 tiles)

		// NPCs this bullet has already hit, so it never goes back to them
		private readonly HashSet<int> hitNPCs = new HashSet<int>();

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
		{
			hitNPCs.Add(target.whoAmI);

			// Only the owning client decides (keeps multiplayer in sync)
			if (projectile.owner != Main.myPlayer || !projectile.friendly)
				return;

			// Bullets and arrows only
			if (projectile.aiStyle != ProjAIStyleID.Arrow || !projectile.DamageType.CountsAsClass(DamageClass.Ranged))
				return;

			if (!Main.player[projectile.owner].GetModPlayer<PlaguePlayer>().ricochetActive)
				return;

			if (Main.rand.NextFloat() >= RicochetChance)
				return;

			// Closest valid target that hasn't been hit and is in line of sight
			NPC best = null;
			float bestDist = SearchRange;
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.whoAmI == target.whoAmI || hitNPCs.Contains(npc.whoAmI))
					continue;
				if (!npc.CanBeChasedBy(projectile))
					continue;

				float dist = Vector2.Distance(projectile.Center, npc.Center);
				if (dist >= bestDist)
					continue;
				if (!Collision.CanHitLine(projectile.Center, 1, 1, npc.Center, 1, 1))
					continue;

				best = npc;
				bestDist = dist;
			}

			if (best == null)
				return; // nothing to bounce to: bullet carries on normally

			// Redirect, keeping the bullet's speed
			float speed = projectile.velocity.Length();
			projectile.velocity = Vector2.Normalize(best.Center - projectile.Center) * speed;

			// Survive the hit that just happened (bullets normally have penetrate = 1)
			if (projectile.penetrate > 0)
				projectile.penetrate++;

			// Make already-hit enemies permanently immune to this bullet so it can't pass through them again
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = -1;
			foreach (int id in hitNPCs)
				projectile.localNPCImmunity[id] = -1;

			projectile.netUpdate = true;
		}
	}
}
