using ObligatoriskASC.DesignPatterns.Composite;
using System.ComponentModel;

namespace ObligatoriskASC.Interfaces
{
	public interface IWeapon
	{
		string Name { get; set; }
		int AttackValue { get; set; }
		int Range { get; set; }
		int? Weight { get; set; }
	}
}