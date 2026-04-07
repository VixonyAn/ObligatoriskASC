using ObligatoriskASC.Interfaces;

namespace ObligatoriskASC.DesignPatterns.Composite
{
	public interface IArmorComposite
	{
		int WeightCapacity { get; set; }

		void Add(IArmor armor);
		void Remove(IArmor armor);
		int TotalWeight();
	}
}