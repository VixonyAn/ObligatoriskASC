using ObligatoriskASC.DesignPatterns.Composite;

namespace ObligatoriskASC.DesignPatterns.Strategies
{
	public interface IDamageStrategy
	{
		int ReduceDamage(int damage, ArmorComposite armors, int health);
	}
}