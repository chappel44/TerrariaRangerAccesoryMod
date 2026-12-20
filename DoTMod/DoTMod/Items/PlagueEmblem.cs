using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using DoTMod.Common;

namespace DoTMod.Items
{
	public class PlagueEmblem : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 8);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			// Ranged-only version of the Avenger Emblem bonus
			player.GetDamage(DamageClass.Ranged) += 0.15f;
			player.GetModPlayer<PlaguePlayer>().plagueActive = true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			TooltipHelper.AddLines(Mod, tooltips,
				"15% increased ranged damage",
				"Ranged attacks inflict Withering Venom");
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient<PlagueCharm>()
				.AddIngredient(ItemID.AvengerEmblem)
				.AddTile(TileID.TinkerersWorkbench)
				.Register();
		}
	}
}
