using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Battle_Simulater
{
    public class Knight : Warrior
    {
        public int ShieldStrength { get; set; }
        public int MaxHealth { get; }

        public Knight(string name,int health, int attackpower,int? armor,int? shieldstrength) : base(name,health,attackpower,armor)
        {
            ShieldStrength = shieldstrength ?? 30;
            MaxHealth = health;
        }
        public override void Defend(int damage)
        {
            int reducedDamage = Math.Max(0, damage - (Armor + ShieldStrength));
            this.Health -= reducedDamage;
            Console.WriteLine($"{this.Name} is damaged by {reducedDamage}");
            
        }
        public override void Attack(Character target)
        {
            if (Health <= MaxHealth/2)
            {
                Console.WriteLine($"{this.Name} enter in a rage mode his attack power increased\n ");
                this.AttackPower += 5;
            }
            
            Console.WriteLine($"{this.Name} Attack on {target.Name}\n");
            Random damage = new Random();
            Damage = damage.Next(10, this.AttackPower + 1);
            target.Defend(Damage);
        }
    }
}
