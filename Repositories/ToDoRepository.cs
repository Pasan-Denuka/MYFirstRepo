using ToDoNew.Data;
using ToDoNew.Models;

namespace ToDoNew.Repositories
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly ApplicationDbContext _context;
        public ToDoRepository(ApplicationDbContext context) 
        {
            _context = context;
        }
        public IEnumerable<ToDo> GetByUser(string username)
        {
            return _context.ToDos
                .Where(t => t.CreatedBy == username)
                .ToList();
        }
        public ToDo? GetById(int id)
        { 
            return _context.ToDos.FirstOrDefault(t=>t.Id == id);
        }
        public void Add(ToDo toDo)
        {
            _context.ToDos.Add(toDo);
        }
        public void Update(ToDo toDo)
        {
            _context.ToDos.Update(toDo);
        }
        public void Delete(ToDo toDo)
        {
            _context.ToDos.Remove(toDo);
        }
        public void Save()
        {
            _context.SaveChanges();
        }


    }
}
