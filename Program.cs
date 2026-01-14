// See https://aka.ms/new-console-template for more information
var m = new Mammalila(Color.WHITE,Size.HUGE,4);
m.Run();
m.Eat();
m.Sound();

var d = new Dog(Color.BALCK, Size.SMALL, 3, true);
d.Run();
d.Eat();
d.Sound();
d.bite();

var t = new ThaiRedgeBack(Color.DARK_BROWN, Size.LARGE, 2, true, "Thailand");
Console.WriteLine(t);

var a = new Aves(Color.GREY, Size.MEDIUM);
a.fly();
a.Eat();
a.Sound();
Console.WriteLine(a);

var b = new Bird(Color.WHITE, Size.SMALL, "egg");
b.fly();
b.Eat();
b.Sound();
Console.WriteLine(b);


var h = new HumminngBrid(Color.BALCK, Size.MEDIUM, "egg");
h.Eat();
h.fly();
Console.WriteLine(h);

var O = new Osteicthyes(Color.DARK_BROWN, Size.HUGE);
O.Swimming();
Console.WriteLine(O);


var f = new Fish(Color.DARK_BROWN, Size.SMALL, "water");

Console.WriteLine(f);

var an = new AngleFish(Color.BROWN,Size.MEDIUM,"water","Home");
Console.WriteLine(an);


public enum Color
{ 
    BALCK, WHITE, GREY, BROWN, DARK_BROWN, BLACK_STRIPES, WHITE_STRIPES
}
public enum Size
{
    SMALL, MEDIUM, LARGE, HUGE
}


abstract class Animal
{
    protected Color color;
    protected Size size;

public Animal(Color color, Size size)
{
        this.color = color;
        this.size = size;
    }
    public abstract void Sound();
    public abstract void Eat();
}
class Mammalila : Animal
{
    protected int number_Babies;

    public Mammalila(Color color, Size size, int number_Babies) : base(color, size)
    {
        this.number_Babies = number_Babies;
    }
    public override void Sound()
    {
        Console.WriteLine("Mammalila Sound");
    }
    public override void Eat()
    {
        Console.WriteLine("Mammalila Eat");
    }
    public void Run()
    {
        Console.WriteLine("mamalia run");
    }
}
//1.2 sealed class Dog
 sealed class Dog : Mammalila
    {
        protected bool fierce;

        public Dog(Color color, Size size, int number_Babies, bool fierce) : base(color, size, number_Babies)
        {
            this.fierce = fierce;
        }

        public override void Sound()
        {
            Console.WriteLine("Dog Bark");
        }
        public override void Eat()
        {
            Console.WriteLine("Dog Eat");
        }
        public void bark()
        {
            Console.WriteLine("Woof Woof");
        }
        public void bite()
        { 
            Console.WriteLine("Dog Bite");

        }

    }
class ThaiRedgeBack : Dog 
    {
        protected string origin;

        public ThaiRedgeBack(Color color, Size size, int number_Babies, bool fierce, string origin) : base(color, size, number_Babies, fierce)
        {
            this.origin = origin;


        }
        public override void Sound()
        {
            Console.WriteLine("ThaiRedgeBack Sound");
        }
        public override void Eat()
        {
            Console.WriteLine("ThaiRedgeBack Eat");
        }
    }
class Aves : Animal
{
    public Aves(Color color, Size size) : base(color, size) { }
    

    public override void Sound()
    {
        Console.WriteLine("Aves sound");
    }
    public override void Eat()
    {
        Console.WriteLine("Aves eat");
    }
    public void fly() 
    {
        Console.WriteLine("Fly!!");    
    }

}
class Bird : Aves
{
    protected string egg;

    public Bird(Color color, Size size, string egg) : base(color, size) {
        this.egg = egg;
    }
    public override void Sound()
    {
        Console.WriteLine("crib");
    }
    public override void Eat()
    {
        Console.WriteLine("brid eat");
    }
}
//ในภาษา C# ไม่มี final class เเต่ใช่เป็น sealed class เเทนครับ 
//เเละ ไมาสามารถสืบทอดจาก sealed class ได้
sealed class HumminngBrid : Bird
{
    public HumminngBrid(Color color, Size size, string egg) : base(color, size, egg) { }
    
    
}
class Osteicthyes : Animal
{   
    public Osteicthyes(Color color, Size size) : base(color, size) { }

    public override void Sound()
    {
        Console.WriteLine("Osteicthyes Sound");
    }

    public override void Eat()
    {
        Console.WriteLine("Osteicthyes Eat");
    }

    public void Swimming()
    {
        Console.WriteLine("jump");
    }
}
class Fish : Osteicthyes
{
    protected string waterGroup;

    public Fish(Color color, Size size, string waterGroup) : base(color, size) { this.waterGroup = waterGroup; }

    public override void Sound()
    {
        Console.WriteLine("jab");
    }
    public override void Eat()
    {
        Console.WriteLine("eat fish");

    }
}
class AngleFish : Fish
{
    protected string location;

    public AngleFish(Color color, Size size, string waterGroup, string location) : base(color, size, waterGroup)
    {
        this.location = location;
    }

    public override void Eat()
    {
        Console.WriteLine("ka");
    }
    public override void Sound()
    {
        Console.WriteLine("jiii");
    }
}