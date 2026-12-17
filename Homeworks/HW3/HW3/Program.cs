using System;
using System.Runtime.CompilerServices;
class Character
{
    private string name;
    private int hp;
    private int power;
    private static int count = 0;
    public string Name => name;
    public int Hp => hp;
    public int Power => power;

    public Character(string name, int hp, int power)
    {
        this.name = name;
        this.hp = hp;
        this.power = power;
        count ++;
    }
    public virtual void Attack(Character target)
    {
        Console.WriteLine($"Игрок {this.Name} бьет по {target.Name} и наносит урон {Power}");
        target.TakeDamage(Power);
    }
    //public void GetStatus()
    //{
        //Console.WriteLine($"имя персонажа {this.Name}, текущее здоровье {this.Hp}");
    //}
    public static int HowMany()
    {
        return count;
    }
    public static bool IsValidStats(int hp, int power)
    {
        return hp > 0 && power > 0;
    }
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp < 0) hp = 0;
    }
    public bool IsAlive()
    {
        return hp>0;
    }
    public override string ToString()
    {
        return $"{Name}(HP:{Hp})";
    }
    public override bool Equals(object? obj)
    {
        if (obj is Character other){
            return this.Name == other.Name;
        }
        return false;
    }
    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }
}
class Player : Character
{
    public Player(string name, int hp, int power) : base(name, hp, power) {}
    public override void Attack(Character target)
    {
        Console.WriteLine($"Игрок {this.Name} бьет по {target.Name}");
        target.TakeDamage(this.Power);
    }
        public override string ToString()
    {
        return $"{Name}(HP:{Hp})";
    }
        
}
class Enemy : Character
{
    public Enemy(string name, int hp, int power) : base(name, hp, power) {}
    public override void Attack(Character target)
    {
        Console.WriteLine($"Враг {this.Name} бьет по {target.Name}");
        target.TakeDamage(this.Power);
    }
}
class Program
{
    public static void Main()
    {
        Console.WriteLine("Введите hp: ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите силу своего удара: ");
        int c = int.Parse(Console.ReadLine());
        Player player = new Player("Герой", b, c);
        Enemy enemy = new Enemy("Враг", 80, 10);
        Console.WriteLine($"Создано персонажей {Character.HowMany()}");
        Console.WriteLine($"Бой начинается {player} против {enemy}");
        int a = 1;
        while (player.IsAlive() && enemy.IsAlive()){
            Console.WriteLine($"рaунд{a}");
            if (a % 2 != 0)
            {
                player.Attack(enemy);
            }
            else
            {
                enemy.Attack(player);
            }
            Console.WriteLine($"Статус {player.ToString()} {enemy.ToString()}");
            a++;
        }
        Console.WriteLine("Игра окончена");
        if (player.IsAlive())
        {
            Console.WriteLine("Вы выиграли");
        }
        else
        {
            Console.WriteLine("Вы проиграли");
        }
    }
}