using ToDoNew.Models;
using ToDoNew.Models.DTO;

namespace ToDoNew.Services
{
    public interface IToDoService
    {
        IEnumerable<ToDo> GetUserToDos(string username);
        ToDo? GetToDoById(int id);
        void Create(ToDoDto dto, string username);
        bool Update(int id, ToDo updatedToDo, string username);
        bool Delete(int id, string username);
    }
}
