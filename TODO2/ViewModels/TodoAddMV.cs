using System.ComponentModel.DataAnnotations;
using TODO2.Enums;

namespace TODO2.ViewModels
{
    public class TodoAddMV
    {
        [Required(ErrorMessage ="le libelle est obligatoire")]
        public string libelle { get; set;}
        [Required]
        public string description {  get; set;}
        [DataType(DataType.Date)]
        public DateTime DateLimite {  get; set;}
        [Required]
        public state Statut {  get; set;}
    }
}
