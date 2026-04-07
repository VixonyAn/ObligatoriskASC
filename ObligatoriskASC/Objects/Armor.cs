using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.Objects
{
	public class Armor : IArmor
	{ // DefenseItem = Armor
		/// <summary>
		/// Name of the armor, fx. helmet, chestplate, shield
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Defense value of the armor, defining how much damage it can negate from an attack.
		/// </summary>
		public int DefenseValue { get; set; }
		/// <summary>
		/// Durability of the armor, defining how many hits it can take before it breaks and becomes unusable.
		/// </summary>
		public int Durability { get; set; }
		/// <summary>
		/// Used to limit armor inventory. A creature can only carry a certain amount of weight in armor.
		/// </summary>
		public int Weight { get; set; }
		public int TotalWeight(IArmorComposite comp)
		{
			return comp.TotalWeight();
		}
	}
}
