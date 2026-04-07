using ObligatoriskASC.Objects;

namespace ObligatoriskASC.Interfaces
{
	public interface ICreature
	{
		string Name { get; set; }
		int HitPoints { get; set; }
		int XCoordinate { get; set; }
		int YCoordinate { get; set; }
		int WeightCapacity { get; set; }

		int Attack();
		void TakeDamage(int damage);
		void Loot(IWorldObject worldObject);
	}
}