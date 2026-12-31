using System.ComponentModel.DataAnnotations;

namespace BlazorServerAplikace.Data;

public class StlModel
{
    public int Id { get; set; }

    [Required]
    public string Nazev { get; set; } = string.Empty; // např. "trion.stl"

    [Required]
    public string Pripona { get; set; } = string.Empty; // např. ".stl", ".png"

    [Required]
    public string BlobUrl { get; set; } = string.Empty; // celá URL z Azure

    public long VelikostBytu { get; set; }

    public DateTime Nahrano { get; set; } = DateTime.UtcNow;
}
