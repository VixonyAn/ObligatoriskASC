using ObligatoriskASC.Interfaces;

namespace ObligatoriskASC.DesignPatterns.Composite
{
	public interface IWeaponComposite
	{
		int WeightCapacity { get; set; }

		void Add(IWeapon weapon);
		void Remove(IWeapon weapon);
		int TotalWeight();
	}
}