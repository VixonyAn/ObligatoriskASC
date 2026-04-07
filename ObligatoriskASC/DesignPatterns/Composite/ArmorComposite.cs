using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Composite
{
	public class ArmorComposite : IArmorComposite
	{
		// Make the 'composite' list,add,remove
		// List of armor in the inventory
		private List<IArmor> armorList;
		// Max weight in armor that creatures can carry
		public int WeightCapacity { get; set; }

		public ArmorComposite(int capacity)
		{ // Default constructor initializes the armor inventory list
			armorList = new List<IArmor>();
			WeightCapacity = capacity;
		}

		/// <summary>
		/// Checks if the new armor would exceed the weight capacity of the creature
		/// before adding it to the armor list. If it would exceed the limit, an exception is thrown.
		/// </summary>
		/// <param name="armor">Armor object</param>
		/// <exception cref="InvalidOperationException">Exception when weight limit is exceeded</exception>
		public void Add(IArmor armor)
		{
			if (TotalWeight() + armor.Weight > WeightCapacity)
			{
				throw new InvalidOperationException("Cannot add armor: weight limit exceeded.");
			}
			armorList.Add(armor);
		}

		/// <summary>
		/// Removes a armor from the armor inventory list.
		/// </summary>
		/// <param name="armor">Armor object</param>
		public void Remove(IArmor armor)
		{
			if (!armorList.Contains(armor))
			{
				throw new InvalidOperationException("Cannot remove armor: armor not found in inventory.");
			}
			armorList.Remove(armor);
		}

		/// <summary>
		/// Calculates the total weight of all weapons in the inventory list.
		/// </summary>
		/// <returns>The sum of all weapons weights. Returns 0 if the inventory list is empty.</returns>
		public int TotalWeight()
		{
			return (int)armorList.Sum(x => x.Weight != null ? x.Weight : 0);
		}
	}
}
