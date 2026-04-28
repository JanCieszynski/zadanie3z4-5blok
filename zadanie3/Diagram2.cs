public abstract class Animal
{
    public string Name { get; set; }
    public abstract void MakeSound();
}
public class Cat : Animal
{
    public override void MakeSound() { Console.WriteLine("ssss"); }
}

public class Dog : Animal
{
    public override void MakeSound() { Console.WriteLine("wrrrrr"); }
}