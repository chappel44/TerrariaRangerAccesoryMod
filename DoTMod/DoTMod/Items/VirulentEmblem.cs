using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using DoTMod.Common;

namespace DoTMod.Items
{
	public class VirulentEmblem : ModItem
	{
		public override string Texture => "Terraria/Images/Item_" + ItemID.RangerEmblem;

		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Lime;
			Item.value = Item.sellPrice(gold: 15);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			// Everything the Plague Emblem does...
			player.GetDamage(DamageClass.Ranged) += 0.15f;
			var mp = player.GetModPlayer<PlaguePlayer>();
			mp.plagueActive = true;

			// ...plus the damage-over-time amplifier
			mp.virulentActive = true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			TooltipHelper.AddLines(Mod, tooltips,
				"15% increased ranged damage",
				"Ranged attacks inflict Withering Venom",
				"Enemies you hit take 75% more damage from all damage over time");
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient<PlagueEmblem>()
				.AddIngredient(ItemID.ChlorophyteBar, 8)
				.AddIngredient(ItemID.SpiderFang, 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
