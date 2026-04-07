namespace ObligatoriskASC.Interfaces
{
	public interface IWorldObject
	{
		string Name { get; set; }
		int XCoordinate { get; set; }
		int YCoordinate { get; set; }
		bool Lootable { get; set; }
		bool Removable { get; set; }
	}
}