using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ASP.NET_EXAM.Models;

public class RentalDetails
{   
    [Key]
    public int RentalDetailId { get; set; }
    public int RentalId { get; set; }
    public int ComicBookId { get; set; }
    public int Quantity { get; set; }
    public decimal PricePerDay { get; set; }
    
    [ForeignKey("RentalId")]
    public virtual Rentals? Rental { get; set; }

    [ForeignKey("ComicBookId")]
    public virtual ComicBooks? ComicBook { get; set; }
}

