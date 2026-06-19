using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_EXAM.Models;

public class ComicBooks
{
    [Key]
    public int ComicBookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; } 
    
    public virtual ICollection<RentalDetails> RentalDetails { get; set; } =  new Collection<RentalDetails>();
    
}