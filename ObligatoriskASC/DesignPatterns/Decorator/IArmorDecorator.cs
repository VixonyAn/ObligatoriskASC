using ObligatoriskASC.Interfaces;
using ObligatoriskASC.Objects;

namespace ObligatoriskASC.DesignPatterns.Decorator
{
	public interface IArmorDecorator
	{
		IArmor _armor { get; set; }

		Armor DamageModifier(int modifier);
	}
}