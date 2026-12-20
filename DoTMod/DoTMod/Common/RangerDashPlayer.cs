using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DoTMod.Common
{
	// Vortex set bonus: double-tap left/right to teleport 15 blocks, if the landing spot is clear.
	public class RangerDashPlayer : ModPlayer
	{
		public const int DashRight = 2;
		public const int DashLeft = 3;

		private const int TeleportTiles = 15;       // how far the teleport goes
		private const int SquareWidthTiles = 2;     // landing area checked around the destination (tiles)
		private const int SquareHeightTiles = 3;    // 2 wide x 3 tall roughly matches the player's size
		private const int Cooldown = 50;            // ticks between teleports (60 ticks = 1 second)
		private const int InvulnTicks = 15;         // invincibility frames after teleporting
		private const int AfterimageTicks = 10;

		public bool dashEquipped; // set by the Vortex set bonus (RangerArmorGlobalItem)
		private int dashDir = -1;
		private int cooldownTimer;
		private int afterimageTimer;

		public override void ResetEffects()
		{
			dashEquipped = false;

			// Double-tap detection (same pattern vanilla dashes use)
			if (Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[DashRight] < 15)
				dashDir = DashRight;
			else if (Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[DashLeft] < 15)
				dashDir = DashLeft;
			else
				dashDir = -1;
		}

		public override void PreUpdateMovement()
		{
			// Don't stack with a vanilla dash or while mounted
			bool canTeleport = dashEquipped && Player.dashType == 0 && !Player.mount.Active && !Player.dead;

			if (canTeleport && Player.whoAmI == Main.myPlayer && dashDir != -1 && cooldownTimer == 0)
			{
				int dir = dashDir == DashRight ? 1 : -1;
				TryTeleport(dir);
			}

			if (cooldownTimer > 0)
				cooldownTimer--;

			if (afterimageTimer > 0)
			{
				Player.armorEffectDrawShadow = true;
				afterimageTimer--;
			}
		}

		private void TryTeleport(int dir)
		{
			Vector2 offset = new Vector2(dir * TeleportTiles * 16f, 0f);
			Vector2 newPos = Player.position + offset;

			// Stay inside the world
			int destTileX = (int)((newPos.X + Player.width / 2f) / 16f);
			if (destTileX < 10 || destTileX > Main.maxTilesX - 10)
				return;

			// Landing area: SquareWidth x SquareHeight tiles, centered on the destination horizontally,
			// with its bottom at the player's feet. A single solid block anywhere inside cancels the teleport.
			float centerX = newPos.X + Player.width / 2f;
			float feetY = newPos.Y + Player.height;
			Vector2 areaPos = new Vector2(centerX - SquareWidthTiles * 8f, feetY - SquareHeightTiles * 16f);

			if (Collision.SolidCollision(areaPos, SquareWidthTiles * 16, SquareHeightTiles * 16))
				return; // blocked: no teleport, no cooldown

			Vector2 oldCenter = Player.Center;

			// Teleport
			Player.position = newPos;
			Player.oldPosition = newPos;   // avoids the game treating this as a huge one-frame movement
			Player.fallStart = (int)(Player.position.Y / 16f); // no fall damage from the jump
			Player.direction = dir;

			cooldownTimer = Cooldown;
			afterimageTimer = AfterimageTicks;

			if (Player.immuneTime < InvulnTicks)
				Player.SetImmuneTimeForAllTypes(InvulnTicks);
			Player.immuneNoBlink = true;

			// Teleport sound: quieter, with the pitch dropping at the start point and rising at the end point
			// so it reads as "out and in" rather than one loud blast. Tweak Volume / Pitch to taste.
			SoundStyle departSound = SoundID.Item6 with { Volume = 0.3f, Pitch = -0.45f, PitchVariance = 0.1f };
			SoundStyle arriveSound = SoundID.Item6 with { Volume = 0.25f, Pitch = 0.35f, PitchVariance = 0.1f };
			SoundEngine.PlaySound(departSound, oldCenter);
			SoundEngine.PlaySound(arriveSound, Player.Center);

			// Vortex-colored dust at both ends
			SpawnBurst(oldCenter);
			SpawnBurst(Player.Center);

			// Sync the new position to other players in multiplayer
			if (Main.netMode == NetmodeID.MultiplayerClient)
				NetMessage.SendData(MessageID.SyncPlayer, -1, -1, null, Player.whoAmI);
		}

		private static void SpawnBurst(Vector2 center)
		{
			for (int i = 0; i < 25; i++)
			{
				Dust d = Dust.NewDustDirect(center - new Vector2(10, 21), 20, 42, DustID.Vortex, 0f, 0f, 100, default, 1.4f);
				d.noGravity = true;
				d.velocity = Main.rand.NextVector2Circular(4f, 4f);
			}
		}
	}
}
