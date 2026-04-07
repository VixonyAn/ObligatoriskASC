namespace ObligatoriskASC.Objects
{
    public class World
    { // World/Arena
		/// <summary>
		/// X coordinate defining the world boundary
		/// </summary>
		public int MaxX { get; set; }
		/// <summary>
		/// Y coordinate defining the world boundary
		/// </summary>
		public int MaxY { get; set; }

		/// <summary>
		/// List of Creatures that can be encountered in the world.
		/// </summary>
		public List<Creature> Creatures { get; set; }
		/// <summary>
		/// List of LootItems that be encoutered in the world.
		/// </summary>
		public List<WorldObject> LootItems { get; set; }
	}
}
