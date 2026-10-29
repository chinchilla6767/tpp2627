using System;
using System.Runtime.CompilerServices;
class Character
{
    private string name;
    private int hp;
    private int power;
    private static int count = 0;

    public Character(string name, int hp, int power)
    {
        this.name = name;
        this.hp = hp;
        this.power = power;
        count ++;
    }
    public void Attack(Character target)
    {
        target.hp -= this.power;
        Console.WriteLine($"{this.name} аттакует {target.name} и наносит {this.power} урона");
    }
    public void GetStatus()
    {
        Console.WriteLine($"имя персонажа {this.name}, текущее здоровье {this.hp}");
    }
    public void HowMany()
    {
        Console.WriteLine($"создано {count} персонажей");
    }
    public int IsValidStats(int hp, int power)
    {
        if (hp > 0)
        {
            throw new ArgumentException("Здоровье не может быть меньше 0");
        }
        if (power > 0)
        {
            throw new ArgumentException("Сила удара не может быть меньше 0");
        }
    }
}
class Player : Character
{
    public Player(string name, int hp, int power) : base(name, hp, power)
    {
    }
    public 
}
class Enemy : Character
{
    public Enemy(string name, int hp, int power) : base(name, hp, power)
    {
    }
    public override void Attack(Character target)
    {
        target.hp -= this.power;
        Console.WriteLine($"dhfu аттакует {player.name} и наносит {this.power} урона");
    }
}