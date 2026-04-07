using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.DesignPatterns.Decorator;
using ObligatoriskASC.DesignPatterns.Templates;
using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.Objects
{
	public class Weapon : WorldObjectTemplate, IWeapon
	{ // AttackItem = Weapon
		public int AttackValue { get; set; }
		public int Range { get; set; }

		/// <summary>
		/// Weapon constructor
		/// </summary>
		/// <param name="name">Name of the weapon, fx. sword, bow, staff</param>
		/// <param name="weight">Used to limit weapon inventory. A creature can only carry a certain amount of weight in weapons.</param>
		/// <param name="Xcoord">X coordinate for the object, defining its position in the world.</param>
		/// <param name="Ycoord">Y coordinate for the object, defining its position in the world.</param>
		/// <param name="attackValue">Attack value of the weapon, defining how much damage it can deal.</param>
		/// <param name="range">Attack range of the weapon, defining how far it can reach to attack a creature.</param>
		public Weapon(string name, int weight, int Xcoord, int Ycoord, int attackValue, int range) : base(name, weight, Xcoord, Ycoord)
		{
			Name = name;
			Weight = weight;
			Lootable = true;
			Removeable = true;
			AttackValue = attackValue;
			Range = range;
		}
	}
}
