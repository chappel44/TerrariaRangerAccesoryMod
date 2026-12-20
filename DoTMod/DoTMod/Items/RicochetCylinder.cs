using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using DoTMod.Common;

namespace DoTMod.Items
{
	public class RicochetCylinder : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Lime;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetDamage(DamageClass.Ranged) += 0.08f; // matches the Chaos Cylinder's bonus
			player.GetModPlayer<PlaguePlayer>().ricochetActive = true;
			player.GetModPlayer<AmmoCyclePlayer>().cycleActive = true; // keeps the Chaos Cylinder's ammo cycling
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			TooltipHelper.AddLines(Mod, tooltips,
				"8% increased ranged damage",
				"Weapons cycle through the ammo in your inventory",
				"Bullets have a 50% chance to ricochet to a nearby enemy");
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddRecipeGroup(DoTRecipeGroups.ChaosCylinderGroup)
				.AddIngredient(ItemID.HallowedBar, 8)
				.AddIngredient(ItemID.SoulofSight, 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
