using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.DesignPatterns.Templates;
using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.Objects
{
	public class Armor : WorldObjectTemplate, IArmor
	{ // DefenseItem = Armor
		public int DefenseValue { get; set; }
		public int Durability { get; set; }

		/// <summary>
		/// Armor constructor
		/// </summary>
		/// <param name="name">Name of the armor, fx. helmet, chestplate, shield</param>
		/// <param name="weight">Used to limit armor inventory. A creature can only carry a certain amount of weight in armor.</param>
		/// <param name="defenseValue">Defense value of the armor, defining how much damage it can negate from an attack.</param>
		/// <param name="durability">Durability of the armor, defining how many hits it can take before it breaks and becomes unusable.</param>
		/// <param name="Xcoord">X coordinate for the object, defining its position in the world.</param>
		/// <param name="Ycoord">Y coordinate for the object, defining its position in the world.</param>
		public Armor(string name, int weight, int defenseValue, int durability, int Xcoord, int Ycoord) : base(name, weight, Xcoord, Ycoord)
		{
			Name = name;
			Weight = weight;
			Lootable = true;
			Removeable = true;
			DefenseValue = defenseValue;
			Durability = durability;
		}

		public int TotalWeight(IArmorComposite comp)
		{
			return comp.TotalWeight();
		}
	}
}
