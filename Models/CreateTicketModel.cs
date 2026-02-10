using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models;

public class CreateTicketModel
{
    [Required(ErrorMessage = "Titel ist erforderlich")]
    [MinLength(5, ErrorMessage = "Titel muss mindestens 5 Zeichen lang sein")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Kategorie ist erforderlich")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Schweregrad ist erforderlich")]
    public string Severity { get; set; } = "";

    [Required(ErrorMessage = "Beschreibung ist erforderlich")]
    [MinLength(10, ErrorMessage = "Beschreibung muss mindestens 10 Zeichen lang sein")]
    public string Description { get; set; } = "";
}
