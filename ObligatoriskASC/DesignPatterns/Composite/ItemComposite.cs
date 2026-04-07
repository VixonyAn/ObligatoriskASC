using ObligatoriskASC.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Composite
{
	public class ItemComposite : IItemComposite
	{
		// Make the 'composite' list,add,remove
		// List of items in the inventory
		public List<IWorldObject> itemList;

		public ItemComposite()
		{ // Default constructor initializes the item inventory list
			itemList = new List<IWorldObject>();
		}

		/// <summary>
		/// Adds the item to the item inventory list. No weight limit on item inventory.
		/// </summary>
		/// <param name="item">Item object</param>
		public void Add(IWorldObject item)
		{
			itemList.Add(item);
		}

		/// <summary>
		/// Removes an item from the item inventory list.
		/// </summary>
		/// <param name="item">Item object</param>
		public void Remove(IWorldObject item)
		{
			if (!itemList.Contains(item))
			{
				throw new InvalidOperationException("Cannot remove item: item not found in inventory.");
			}
			itemList.Remove(item);
		}
	}
}
