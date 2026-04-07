using ObligatoriskASC.Objects;
using ObligatoriskASC.DesignPatterns.Composite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Strategies
{
	public class AttackStrategy : IAttackStrategy
	{
		public int ArmedAttack(int targetDist, WeaponComposite weapons)
		{
			int totalDmg = 0;
			foreach (Weapon weapon in weapons.weaponList)
			{
				if (weapon.Range >= targetDist)
				{
					totalDmg += weapon.AttackValue;
				}
			}
			return totalDmg;
		}

		public int UnarmedAttack(int targetDist, int unarmedAttack)
		{
			if (targetDist == 1)
			{
				return unarmedAttack;
			}
			else
			{
				return 0;
			}
		}
	}
}
