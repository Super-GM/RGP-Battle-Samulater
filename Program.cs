namespace RPG_Battle_Simulater
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<Character> characters = new List<Character>
            //{
            //    new Warrior("mohamed",200,25,30),
            //    new Knight("JOJO",100,20,30,20)
            //};
            Warrior warrior1 = new Warrior("mohamed", 50, 25, 5);
            Knight knight1 = new Knight("JOJO", 50, 20, 5, 3);
            bool warriorturn = true;
            while(warrior1.Health >0 && knight1.Health >0)
            {
                if (warriorturn)
                {
                    warrior1.Attack(knight1);
                }
                else 
                {
                    knight1.Attack(warrior1);
                }
                Console.WriteLine($"{warrior1.Name} : {warrior1.Health} HP\n");
                Console.WriteLine($"{knight1.Name} : {knight1.Health} HP\n");
                warriorturn = !warriorturn;
                Thread.Sleep(2000);
            }
            Console.WriteLine("----------Battle Over----------\n");
            if (warrior1.Health > 0)
                Console.WriteLine($"{warrior1.Name} Wins!");
            else
                Console.WriteLine($"{knight1.Name} Wins!");
        }
    }
}
