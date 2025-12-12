using System.ComponentModel.DataAnnotations;
using TODO2.Enums;

namespace TODO2.Models
{
    public class Todo
    {
        public string libelle { get; set; }
        public string description { get; set; }
        public DateTime DateLimite { get; set; }
        public state Statut { get; set; }
    }
}
