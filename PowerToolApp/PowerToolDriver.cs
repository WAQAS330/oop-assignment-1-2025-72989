

public class PowerToolDriver
{
    public static void Main(string[] args)
    {
        PowerTool t1 = new PowerTool("Makita", "XFD131", "Drill", "MKT123", 29.99, false);
        PowerTool t2 = new PowerTool("DeWalt", "DWE575", "Saw", "DWT456", 49.99, false);
        PowerTool t3 = new PowerTool("Bosch", "ROS20VSC", "Sander");
        PowerTool t4 = new PowerTool("RyobiXYZ");

        PowerTool[] tools = { t1, t2, t3, t4 };

        Console.WriteLine("Displaying Tool Details...\n");
        foreach (var tool in tools)
        {
            tool.Display();
        }

        Console.WriteLine("Borrowing Tool 1...");
        t1.Borrow();
        Console.WriteLine($"Tool 1 Borrowed? {t1.CheckBorrowed()}");

        Console.WriteLine("Returning Tool 1...");
        t1.ReturnTool();
        Console.WriteLine($"Tool 1 Borrowed? {t1.CheckBorrowed()}");

        Console.WriteLine("Changing Tool 2 Price...");
        t2.ChangePrice(59.99);
        Console.WriteLine($"New Price: {t2.CheckPrice()}");

        Console.WriteLine("Attempting to borrow Tool 1 twice...");
        t1.Borrow();
        t1.Borrow(); 

        Console.WriteLine("\nEnd of Driver.");
    }
}