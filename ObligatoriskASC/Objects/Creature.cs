using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.Objects
{
	public class Creature : ICreature
	{
		/// <summary>
		/// Name of the creature, fx. goblin, dragon, knight
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Hit points of the creature, defining how much damage it can take before it is defeated.
		/// </summary>
		public int HitPoints { get; set; }
		/// <summary>
		/// X coordinate for the object, defining its position in the world.
		/// </summary>
		public int XCoordinate { get; set; }
		/// <summary>
		/// Y coordinate for the object, defining its position in the world.
		/// </summary>
		public int YCoordinate { get; set; }
		/// <summary>
		/// How much weight the creature can carry in its inventory
		/// </summary>
		public int WeightCapacity { get; set; }

		/// <summary>
		/// Calculates how much damage the creature can deal when it attacks. Based on creature weapons, or strength if the creature is unarmed.
		/// </summary>
		/// <returns></returns>
		public int Attack()
		{
			throw new NotImplementedException();
		}
		/// <summary>
		/// Calculates damage the creature takes from an attack, factoring in armor defense.
		/// </summary>
		/// <param name="damage">Damage taken</param>
		public void TakeDamage(int damage)
		{
			HitPoints -= damage;
			// Check if the creature dies
		}
		/// <summary>
		/// Action used to loot items from the world.
		/// </summary>
		/// <param name="worldObject">Item looted</param>
		public void Loot(WorldObject worldObject)
		{
			if (worldObject.Lootable)
			{
				// Here you could add logic to add the item to the creature's inventory
				// Remember to trace the action in the MyLogger
			}
		}
	}
}
