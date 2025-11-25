using System;


public class PowerTool : ToolBase, IPrice, IBorrowable
{
    public string SerialNumber { get; private set; }
    public double Price { get; private set; }
    public bool Borrowed { get; private set; }

    public PowerTool(string manufacturer, string model, string toolType,
                     string serialNumber, double price, bool borrowed)
    {
        ValidateString(manufacturer, "Manufacturer");
        ValidateString(model, "Model");
        ValidateString(toolType, "Tool Type");
        ValidateString(serialNumber, "Serial Number");
        ValidatePrice(price);

        Manufacturer = manufacturer;
        Model = model;
        ToolType = toolType;
        SerialNumber = serialNumber;
        Price = price;
        Borrowed = borrowed;
    }


    public PowerTool(string manufacturer, string model, string toolType)
    {
        ValidateString(manufacturer, "Manufacturer");
        ValidateString(model, "Model");
        ValidateString(toolType, "Tool Type");

        Manufacturer = manufacturer;
        Model = model;
        ToolType = toolType;
        SerialNumber = "UNKNOWN";
        Price = 0;
        Borrowed = false;
    }

    public PowerTool(string model)
    {
        ValidateString(model, "Model");

        Manufacturer = "UNSPECIFIED";
        Model = model;
        ToolType = "GENERAL";
        SerialNumber = "UNKNOWN";
        Price = 0;
        Borrowed = false;
    }

    private void ValidateString(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} cannot be empty.");
    }

    private void ValidatePrice(double price)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");
    }

    public void Borrow()
    {
        if (!Borrowed)
            Borrowed = true;
        else
            Console.WriteLine("Error: Tool is already on loan.");
    }

    public void ReturnTool() => Borrowed = false;

    public bool CheckBorrowed() => Borrowed;

  
    public void ChangePrice(double price)
    {
        ValidatePrice(price);
        Price = price;
    }

    public double CheckPrice() => Price;

 
    public override void Display()
    {
        Console.WriteLine("\n--- Power Tool Details ---");
        Console.WriteLine($"Manufacturer : {Manufacturer}");
        Console.WriteLine($"Model        : {Model}");
        Console.WriteLine($"Tool Type    : {ToolType}");
        Console.WriteLine($"Serial No.   : {SerialNumber}");
        Console.WriteLine($"Price        : ${Price:F2}");
        Console.WriteLine($"Borrowed     : {(Borrowed ? "Yes" : "No")}");
        Console.WriteLine("----------------------------\n");
    }
}