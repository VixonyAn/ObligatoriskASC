using ObligatoriskASC.DesignPatterns.Composite;

namespace ObligatoriskASC.DesignPatterns.Strategies
{
	public interface IAttackStrategy
	{
		int ArmedAttack(int targetDist, WeaponComposite weapons);
		int UnarmedAttack(int targetDist, int unarmedAttack);
	}
}