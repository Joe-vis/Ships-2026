using System;
using System.Collections.Generic;
using Godot;

namespace GA.Ships
{
	public partial class Inventory : Node
	{
		private Dictionary<TreasureChest.Loot, uint> _amounts = [];

		public void AddLoot(TreasureChest.Loot loot)
		{
			TreasureChest.Loot knownLoot = TreasureChest.Loot.None;
			TreasureChest.Loot[] allLootTypes = Enum.GetValues<TreasureChest.Loot>();

			foreach(var lootType in allLootTypes)
			{
				if(IsSingleLootType(lootType))
				{
					knownLoot |= loot;
				}
			}

			if((loot & ~knownLoot) != 0)
			{
				throw new ArgumentOutOfRangeException(nameof(loot), loot, "Loot contains unknown flags.");
			}

			foreach (var type in allLootTypes)
			{
				if(IsSingleLootType(type) && (loot & type) != TreasureChest.Loot.None)
				{
					_amounts.TryGetValue(type, out uint amount);
					_amounts[type] = amount + 1;
				}
			}
		}

		public override string ToString()
		{
			System.Text.StringBuilder builder = new("Inventory:");
			foreach (var loot in Enum.GetValues<TreasureChest.Loot>())
			{
				if(IsSingleLootType(loot))
				{
					builder.Append($"\n {loot}: {GetAmount(loot)}");
				}
			}
			return builder.ToString();
		}

		public uint GetAmount(TreasureChest.Loot loot)
		{
			if(!IsSingleLootType(loot) || !Enum.IsDefined(loot))
			{
				throw new ArgumentOutOfRangeException(nameof(loot), loot, "Loot contains unknown flags.");
			}
			return _amounts.TryGetValue(loot, out uint amount) ? amount : 0;
		}

		private static bool IsSingleLootType(TreasureChest.Loot lootType)
		{
			uint value = (uint)lootType;
			return value != 0 && (value & (value - 1)) == 0;
		}
	}
}