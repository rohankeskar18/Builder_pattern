using System;

class Pizza
{
    public string Size;
    public string Topping;

    public void Show()
    {
        Console.WriteLine($"Size: {Size}");
        Console.WriteLine($"Topping: {Topping}");
    }
}

class PizzaBuilder
{
    private Pizza pizza = new Pizza();

    public PizzaBuilder SetSize(string size)
    {
        pizza.Size = size;
        return this;
    }

    public PizzaBuilder SetTopping(string topping)
    {
        pizza.Topping = topping;
        return this;
    }

    public Pizza Build()
    {
        return pizza;
    }
}

class Program
{
    static void Main()
    {
        Pizza pizza = new PizzaBuilder()
                        .SetSize("Large")
                        .SetTopping("Cheese")
                        .Build();

        pizza.Show();
    }
}