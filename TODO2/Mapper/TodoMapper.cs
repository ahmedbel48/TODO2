using TODO2.Models;
using TODO2.ViewModels;

namespace TODO2.Mapper
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddMV(TodoAddMV vm)
        {
            return new Todo
            {
                libelle = vm.libelle,
                description = vm.description,
                Statut = vm.Statut,
                DateLimite = vm.DateLimite,
            };
        }
    }
}
