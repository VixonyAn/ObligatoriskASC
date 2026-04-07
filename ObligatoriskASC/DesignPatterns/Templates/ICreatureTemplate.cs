using ObligatoriskASC.DesignPatterns.Strategies;
using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;

namespace ObligatoriskASC.DesignPatterns.Templates
{
	public interface ICreatureTemplate
	{
		int HitPoints { get; set; }
		List<IWorldObject> Inventory { get; set; }
		string Name { get; set; }
		int UnarmedDamage { get; set; }
		int WeightCapacity { get; set; }
		int XCoordinate { get; set; }
		int YCoordinate { get; set; }

		int Attack(int targetDist, IAttackStrategy attack);
		void TakeDamage(int damage, IDamageStrategy defense);
		void Loot(IWorldObject worldObject);
	}
}