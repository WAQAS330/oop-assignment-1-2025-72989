public abstract class ToolBase
{
    public string Manufacturer { get; protected set; }
    public string Model { get; protected set; }
    public string ToolType { get; protected set; }

    public abstract void Display();
}