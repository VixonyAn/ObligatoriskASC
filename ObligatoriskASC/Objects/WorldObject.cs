using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.Objects
{
	public class WorldObject : IWorldObject
	{ // WorldObject = walls, terrain, loot, etc.

		/// <summary>
		/// Name of the object, fx. wall, chest, potion
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// X coordinate for the object, defining its position in the world.
		/// </summary>
		public int XCoordinate { get; set; }
		/// <summary>
		/// Y coordinate for the object, defining its position in the world.
		/// </summary>
		public int YCoordinate { get; set; }
		/// <summary>
		/// Is this item lootable
		/// </summary>
		public bool Lootable { get; set; }
		/// <summary>
		/// Is this item removable, meaning it can be removed from the world when looted or interacted with.
		/// </summary>
		public bool Removable { get; set; }



	}
}
