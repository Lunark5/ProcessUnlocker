namespace ProcessUnlocker.Models;

public class ProcessInfo
{
    public string Name { get; set; }
    public string Path { get; set; }
    public uint Id { get; set; }

    public override string ToString()
    {
        return $"{Id} {Name} {Path}";
    }
}