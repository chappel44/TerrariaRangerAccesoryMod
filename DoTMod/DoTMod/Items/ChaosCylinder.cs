using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using DoTMod.Common;

namespace DoTMod.Items
{
	// Test version of the Chaos Cylinder
	public class ChaosCylinder : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 8);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetDamage(DamageClass.Ranged) += 0.08f;
			player.GetModPlayer<AmmoCyclePlayer>().cycleActive = true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			TooltipHelper.AddLines(Mod, tooltips,
				"8% increased ranged damage",
				"Weapons cycle through the ammo in your inventory");
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.HallowedBar, 6)
				.AddIngredient(ItemID.SoulofSight, 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
