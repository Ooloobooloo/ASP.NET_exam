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
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "Price per day must be a positive value.")]
    public decimal PricePerDay { get; set; }
    
    [ForeignKey("RentalId")]
    public virtual Rentals? Rental { get; set; }

    [ForeignKey("ComicBookId")]
    public virtual ComicBooks? ComicBook { get; set; }
}

