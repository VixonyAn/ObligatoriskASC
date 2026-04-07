using ObligatoriskASC.DesignPatterns.Composite;
using ObligatoriskASC.DesignPatterns.Strategies;
using ObligatoriskASC.DesignPatterns.Templates;
using ObligatoriskASC.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObligatoriskASC.Objects
{
	public class Creature : CreatureTemplate
	{
		public WeaponComposite WeaponComposite { get; set; }
		public ArmorComposite ArmorComposite { get; set; }
		public ItemComposite ItemComposite { get; set; }

		/// <summary>
		/// Creature constructor
		/// </summary>
		/// <param name="name">Name of the creature, fx. goblin, dragon, knight</param>
		/// <param name="hitPoints">Hit points of the creature, defining how much damage it can take before it is defeated.</param>
		/// <param name="weightCap">How much weight the creature can carry in its inventory</param>
		/// <param name="unarmedDmg">How much damage the creatute can do while unarmed</param>
		/// <param name="Xcoord">X coordinate for the object, defining its position in the world.</param>
		/// <param name="Ycoord">Y coordinate for the object, defining its position in the world.</param>
		public Creature(string name, int hitPoints, int weightCap, int unarmedDmg, int Xcoord, int Ycoord) : base(name, hitPoints, weightCap, unarmedDmg, Xcoord, Ycoord)
		{
			Name = name;
			HitPoints = hitPoints;
			WeightCapacity = weightCap;
			UnarmedDamage = unarmedDmg;
			XCoordinate = Xcoord;
			YCoordinate = Ycoord;
			ItemComposite = new ItemComposite();
			WeaponComposite = new WeaponComposite(WeightCapacity);
			ArmorComposite = new ArmorComposite(WeightCapacity);
		}

		/// <summary>
		/// Calculates how much damage the creature can deal when it attacks. Based on creature weapons, or strength if the creature is unarmed.
		/// </summary>
		/// <returns></returns>
		public override int Attack(int targetDist, IAttackStrategy attackStrat)
		{
			int attackDmg;
			if (WeaponComposite.weaponList.Count() > 0)
			{
				attackDmg = attackStrat.ArmedAttack(targetDist, WeaponComposite);
			}
			else
			{
				attackDmg = attackStrat.UnarmedAttack(targetDist, UnarmedDamage);
			}
			return attackDmg;
		}
		/// <summary>
		/// Calculates damage the creature takes from an attack, factoring in armor defense.
		/// </summary>
		/// <param name="damage">Damage taken</param>
		public override void TakeDamage(int damage, IDamageStrategy defenceStrat)
		{
			if (ArmorComposite.armorList.Count() > 0)
			{
				HitPoints = defenceStrat.ReduceDamage(damage, ArmorComposite, HitPoints);
			}
			else
			{
				HitPoints -= damage;
			}
			HitPoints -= damage;
		}
		/// <summary>
		/// Action used to loot items from the world.
		/// </summary>
		/// <param name="worldObject">Item looted</param>
		public override void Loot(IWorldObject worldObject)
		{ // Remember to trace the action in the MyLogger
			if (worldObject.Lootable)
			{
				if ((XCoordinate - worldObject.XCoordinate <= 1 || YCoordinate - worldObject.YCoordinate <= 1))
				{
					if (worldObject.GetType() == typeof(Weapon))
					{
						WeaponComposite.weaponList.Add((Weapon)worldObject);
					}
					else if (worldObject.GetType() == typeof(Armor))
					{
						ArmorComposite.armorList.Add((Armor)worldObject);
					}
					else
					{
						Inventory.Add(worldObject);
					}
				}
			}
		}
	}
}
