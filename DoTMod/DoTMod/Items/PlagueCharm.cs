using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using DoTMod.Common;

namespace DoTMod.Items
{
	public class PlagueCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<PlaguePlayer>().plagueActive = true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			TooltipHelper.AddLines(Mod, tooltips,
				"Ranged attacks inflict Withering Venom");
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Stinger, 8)
				.AddIngredient(ItemID.JungleSpores, 6)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
