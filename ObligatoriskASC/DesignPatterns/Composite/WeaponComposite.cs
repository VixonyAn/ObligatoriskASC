using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Composite
{
	public class WeaponComposite : IWeaponComposite
	{
		// Make the 'composite' list,add,remove
		// List of weapons in the inventory
		private List<IWeapon> weaponList;
		// Max weight in weapons that creatures can carry
		public int WeightCapacity { get; set; }

		public WeaponComposite(int capacity)
		{ // Default constructor initializes the weapon inventory list
			weaponList = new List<IWeapon>();
			WeightCapacity = capacity;
		}

		/// <summary>
		/// Checks if the new weapon would exceed the weight capacity of the creature
		/// before adding it to the weapon list. If it would exceed the limit, an exception is thrown.
		/// </summary>
		/// <param name="weapon">Weapon object</param>
		/// <exception cref="InvalidOperationException">Exception when weight limit is exceeded</exception>
		public void Add(IWeapon weapon)
		{
			if (TotalWeight() + weapon.Weight > WeightCapacity)
			{
				throw new InvalidOperationException("Cannot add weapon: weight limit exceeded.");
			}
			weaponList.Add(weapon);
		}

		/// <summary>
		/// Removes a weapon from the weapon inventory list.
		/// </summary>
		/// <param name="weapon">Weapon object</param>
		public void Remove(IWeapon weapon)
		{
			if (!weaponList.Contains(weapon))
			{
				throw new InvalidOperationException("Cannot remove weapon: weapon not found in inventory.");
			}
			weaponList.Remove(weapon);
		}

		/// <summary>
		/// Calculates the total weight of all weapons in the inventory list.
		/// </summary>
		/// <returns>The sum of all weapons weights. Returns 0 if the inventory list is empty.</returns>
		public int TotalWeight()
		{
			return (int)weaponList.Sum(x => x.Weight != null ? x.Weight : 0);
		}
	}
}
