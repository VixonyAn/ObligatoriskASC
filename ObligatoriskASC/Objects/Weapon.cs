using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.DesignPatterns.Decorator;

namespace ObligatoriskASC.Objects
{
	public class Weapon : IWeapon
	{ // AttackItem = Weapon
		/// <summary>
		/// Name of the weapon, fx. sword, bow, staff
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Attack value of the weapon, defining how much damage it can deal.
		/// </summary>
		public int AttackValue { get; set; }
		/// <summary>
		/// Attack range of the weapon, defining how far it can reach to attack a creature.
		/// </summary> 
		public int Range { get; set; }
		/// <summary>
		/// Used to limit weapon inventory. A creature can only carry a certain amount of weight in weapons.
		/// </summary>
		public int Weight  { get; set; }
	}
}
