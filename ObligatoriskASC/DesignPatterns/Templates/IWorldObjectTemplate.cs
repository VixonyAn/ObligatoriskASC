namespace ObligatoriskASC.DesignPatterns.Templates
{
	public interface IWorldObjectTemplate
	{
		int? LocationX { get; set; }
		int? LocationY { get; set; }
		bool Lootable { get; set; }
		string Name { get; set; }
		bool Removeable { get; set; }
		int? Weight { get; set; }
	}
}