using System.Reflection.Emit;
using System.Xml.Linq;
using static project2.GameCharacter;

namespace project2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            GameCharacter G1 = new GameCharacter("Conan", 120, 50);
            GameCharacter G2 = new GameCharacter("Merlin", 100, 60);
            GameCharacter G3 = new GameCharacter("Robin", 80, 40);

            Skill skill = new Skill();
            skill.Name = "Fireball";
            skill.ManaCost = 30;

            Items items = new Items();
            items.Name = "Sword";
            items.Power = 20;
            items.ItemType = Items.Type.Weapon;

            List<GameCharacter> characters = new List<GameCharacter> { G1, G2, G3 };
            foreach (var character in characters)
            {
                character.DisplayInfo();
                character.Attack();
                character.Attack(skill);
                character.Attack(items);
                Console.WriteLine($"{character.Name} takes 15 damage and has {character.TakeDamage(15)} health left.");
                Console.WriteLine();

            }
        }
    }
}
