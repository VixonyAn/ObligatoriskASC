using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;

namespace ObligatoriskASC.DesignPatterns.Decorator
{
	public interface IWeaponDecorator
	{
		IWeapon _weapon { get; set; }

		Weapon DamageModifier(int modifier);
	}
}