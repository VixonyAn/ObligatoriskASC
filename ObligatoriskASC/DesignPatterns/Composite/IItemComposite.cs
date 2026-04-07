using ObligatoriskASC.Interfaces;

namespace ObligatoriskASC.DesignPatterns.Composite
{
	public interface IItemComposite
	{
		void Add(IWorldObject item);
		void Remove(IWorldObject item);
	}
}