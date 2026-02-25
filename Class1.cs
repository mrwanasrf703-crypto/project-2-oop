using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace project2
{
    using System;
    using System.Collections.Generic;

    class GameCharacter
    {
        private string name;
        private int health;
        private int level;

        public static int UniqueIDCounter = 0;

        public static int GetUniqueID()
        {
            return ++UniqueIDCounter;
        }

        List<string> inventory = new List<string>();

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Health
        {
            get { return health; }
            set { health = value; }
        }

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public GameCharacter(string name, int health, int level)
        {
            this.name = name;
            this.health = health;
            this.level = level;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Health: {Health}, Level: {Level}");
        }

        public virtual void Attack()
        {
            Console.WriteLine("attacks with basic strike!");
        }

        public int TakeDamage(int damage)
        {
            health -= damage;
            if (health < 0) health = 0;
            return health;
        }

        public void Attack(Skill skill)
        {
            Console.WriteLine($"uses {skill.Name} skill!");
        }

        public void Attack(Items item)
        {
            Console.WriteLine($"attacks with {item.Name}!");
        }

        // ================= Derived Classes =================

        public class Warrior : GameCharacter
        {
            public Warrior(string name, int health, int level)
                : base(name, health, level) { }

            public override void Attack()
            {
                Console.WriteLine("attacks with a powerful slash!");
            }
        }

        public class Mage : GameCharacter
        {
            public Mage(string name, int health, int level)
                : base(name, health, level) { }

            public override void Attack()
            {
                Console.WriteLine("casts a fireball!");
            }

            public new void DisplayInfo()
            {
                Console.WriteLine($"Name: {Name}, Health: {Health}, Level: {Level}");
            }
        }

        public class Archer : GameCharacter
        {
            public Archer(string name, int health, int level)
                : base(name, health, level) { }

            public override void Attack()
            {
                Console.WriteLine("shoots an arrow!");
            }
        }
    }

    class Items
    {
        public string Name { get; set; }
        public int Power { get; set; }

        public enum Type
        {
            Weapon,
            Armor,
            Potion
        }

        public Type ItemType { get; set; }
    }

    struct Skill
    {
        public string Name { get; set; }
        public int ManaCost { get; set; }

        public Skill(string name, int manaCost)
        {
            Name = name;
            ManaCost = manaCost;
        }

        public enum Effect
        {
            Damage,
            Heal,
            Buff
        }
    }


}
