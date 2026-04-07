using ObligatoriskASC.DesignPatterns.Composite;

namespace ObligatoriskASC.Interfaces
{
	public interface IArmor
	{
		string Name { get; set; }
		int DefenseValue { get; set; }
		int Durability { get; set; }
		int? Weight { get; set; }
		public int TotalWeight(IArmorComposite comp);
	}
}