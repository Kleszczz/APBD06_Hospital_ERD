namespace APBD05_Hospital_ERD.Models;

public class BedType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    
    public ICollection<Bed> Beds { get; set; } = new List<Bed>();
}