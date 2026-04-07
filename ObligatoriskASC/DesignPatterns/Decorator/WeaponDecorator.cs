using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Decorator
{
	public class WeaponDecorator : IWeaponDecorator
	{ // Weapon damage modifier
		public IWeapon _weapon { get; set; }
		public WeaponDecorator(IWeapon weapon)
		{
			_weapon = weapon;
		}
		public Weapon DamageModifier(int modifier)
		{
			if (modifier != 0)
			{ // If the modifier is not 0, multiply the damage by the modifier
				_weapon.AttackValue *= modifier;
				return (Weapon)_weapon;
			}
			else
			{ // If the modifier is 0, return the weapon without modifying the damage
				_weapon.AttackValue *= 1;
				return (Weapon)_weapon;
			}
		}
	}
}
