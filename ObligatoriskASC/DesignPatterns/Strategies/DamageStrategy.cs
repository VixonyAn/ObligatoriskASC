using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Strategies
{
	public class DamageStrategy : IDamageStrategy
	{
		public int ReduceDamage(int damage, ArmorComposite armors, int health)
		{
			int defense = 0;
			foreach (Armor armor in armors.armorList)
			{
				if (armor.Durability > 0)
				{
					defense += armor.DefenseValue;
					armor.Durability -= 1;
				}
			}
			health -= damage - defense;
			return health;
		}
	}
}
