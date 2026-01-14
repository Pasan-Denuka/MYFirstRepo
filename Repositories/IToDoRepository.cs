using ToDoNew.Models;

namespace ToDoNew.Repositories
{
    public interface IToDoRepository
    {
        IEnumerable<ToDo> GetByUser(string username);
        ToDo? GetById(int id);
        void Add(ToDo toDo);
        void Update(ToDo toDo);
        void Delete(ToDo toDo);
        void Save();

    }
}
