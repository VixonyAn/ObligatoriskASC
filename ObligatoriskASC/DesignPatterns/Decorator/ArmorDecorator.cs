using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Decorator
{
	public class ArmorDecorator : IArmorDecorator
	{ // Armor defense modifier
		public IArmor _armor { get; set; }
		public ArmorDecorator(IArmor armor)
		{
			_armor = armor;
		}
		public Armor DamageModifier(int modifier)
		{
			if (modifier != 0)
			{ // If the modifier is not 0, multiply the defense by the modifier
				_armor.DefenseValue *= modifier;
				return (Armor)_armor;
			}
			else
			{ // If the modifier is 0, return the armor without modifying the defense
				_armor.DefenseValue *= 1;
				return (Armor)_armor;
			}
		}
	}
}
