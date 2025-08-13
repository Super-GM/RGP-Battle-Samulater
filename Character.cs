using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Battle_Simulater
{
    public  class Character
    {
        public string? Name { get; set; }
        public int Health { get; set; }
        public int AttackPower { get; set; }
        public int Damage { get; set; }
        public Character(string name,int health, int attackpower)
        {
            Name = name;
            Health = health;
            AttackPower = attackpower;
        }
        public virtual void Attack(Character target)
        {
            Console.WriteLine($"{this.Name} Attack on {target.Name}");
            Random damage = new Random();
            Damage = damage.Next(10,this.AttackPower +1);
            Console.WriteLine($"{target.Name} try to defend\n");
            target.Defend(Damage);
        }
        public virtual void Defend(int damage)
        {
            this.Health -= damage;
            Console.WriteLine($"{this.Name} is damaged by {damage} ");
        }

    }
}
