using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Battle_Simulater
{
    public class Warrior : Character
    {
        public int Armor { get; set; }
        public Warrior(string name, int health, int attackpower,int? armor) : base(name,health,attackpower)
        {
            Armor = armor ?? 2;
        }
        public override void Defend(int damage)
        {
            int reducedDamage = Math.Max(0, damage - Armor);
            this.Health -= reducedDamage;
            Console.WriteLine($"{this.Name} is damaged by {reducedDamage} ");
           
        }

    }
}
