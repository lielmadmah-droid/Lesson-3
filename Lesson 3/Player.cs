
using System.Runtime.InteropServices;

namespace Lesson_3
{
    internal class Player
    {
        public string Name { get; init; }
        public int Strength { get; private set; }
        public int HealingPoints { get; private set; } 
        public Player(string name) { 
            this.Name = name;
            HealingPoints = 10;
            Strength = 100;

        }
        public void Attack(Player p2) {
            Console.WriteLine("Heee-Yaaa");
            p2.HealingPoints -= 1;
        }   


    }
}
