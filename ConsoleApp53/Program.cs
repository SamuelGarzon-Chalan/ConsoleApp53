class Program
{
    static void Main()
    {
        SimpleStack history = new SimpleStack();

        history.Push("Move Forward");
        history.Push("Open Chest");
        history.Push("Drink Potion");

        Console.WriteLine(history.Pop());
        Console.WriteLine(history.Pop());
        Console.WriteLine(history.Pop());
    }
}
class SimpleStack
{
    private string[] items = new string[10];
    private int count = 0;

   
    public void Push(string item)
    {
        items[count] = item;
        count++;
    }

    
    public string Pop()
    {
        count--;
        return items[count];
    }
}

   