using ObligatoriskASC.DesignPatterns.Strategies;
using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObligatoriskASC.Interfaces;

namespace ObligatoriskASC.DesignPatterns.Templates
{
	public abstract class CreatureTemplate : ICreatureTemplate
	{
		public string Name { get; set; }
		public int HitPoints { get; set; }
		public int XCoordinate { get; set; }
		public int YCoordinate { get; set; }
		public int UnarmedDamage { get; set; }
		public int WeightCapacity { get; set; }
		public List<IWorldObject> Inventory { get; set; }

		protected CreatureTemplate(string name, int hitPoints, int weightCap, int unarmedDmg, int Xcoord, int Ycoord, List<IWorldObject> inventory)
		{
			HitPoints = hitPoints;
			UnarmedDamage = unarmedDmg;
		}

		public abstract int Attack(int targetDist, IAttackStrategy attack);
		public abstract void TakeDamage(int damage, IDamageStrategy defense);
		public abstract void Loot(IWorldObject worldObject);
	}
}
