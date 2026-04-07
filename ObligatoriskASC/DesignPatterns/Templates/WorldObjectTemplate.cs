using ObligatoriskASC.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.DesignPatterns.Templates
{
	public abstract class WorldObjectTemplate : IWorldObjectTemplate
	{
		public string Name { get; set; }
		public bool Lootable { get; set; }
		public bool Removeable { get; set; }
		public int? LocationX { get; set; }
		public int? LocationY { get; set; }
		public int? Weight { get; set; }

		protected WorldObjectTemplate(string name, int weight, int Xcoord, int Ycoord)
		{
			if (!Lootable)
			{
				Weight = null;
			}
			else
			{
				Weight = weight;
			}
		}
	}
}
