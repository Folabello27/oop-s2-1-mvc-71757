using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace oop_s2_1_mvc_71757.ViewModels;

public class LoanCreateViewModel
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int BookId { get; set; }

    [Required]
    public DateTime LoanDate { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    public List<SelectListItem> Members { get; set; } = new();
    public List<SelectListItem> Books { get; set; } = new();
}
