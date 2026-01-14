using NuGet.Protocol.Core.Types;
using System.Net.WebSockets;
using ToDoNew.Models;
using ToDoNew.Models.DTO;
using ToDoNew.Repositories;

namespace ToDoNew.Services
{
    public class ToDoService : IToDoService
    {
        private readonly IToDoRepository _toDoRepository;
        public ToDoService(IToDoRepository toDoRepository)
        {
            _toDoRepository = toDoRepository;
        }
        public void Create(ToDoDto dto, string username)
        {
            var todo = new ToDo
            {
                Title = dto.Title,
                Details = dto.Details,
                Date = dto.Date,
                IsDone = dto.IsDone,
                CreatedBy = username,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            _toDoRepository.Add(todo);
            _toDoRepository.Save();
        }

        public bool Delete(int id, string username)
        {
            var existingToDo = _toDoRepository.GetById(id);
            if (existingToDo == null || existingToDo.CreatedBy != username)
            {
                return false;
            }
            _toDoRepository.Delete(existingToDo);
            _toDoRepository.Save();

            return true;
        }

        public ToDo? GetToDoById(int id)
        {
            return _toDoRepository.GetById(id);
        }

        public IEnumerable<ToDo> GetUserToDos(string username)
        {
            return _toDoRepository.GetByUser(username);
        }

        public bool Update(int id, ToDo updatedToDo, string username)
        {
            var existingToDo = _toDoRepository.GetById(id);
            if (existingToDo == null || existingToDo.CreatedBy != username)
            {
                return false;
            }
            existingToDo.Title = updatedToDo.Title;
            existingToDo.Details = updatedToDo.Details;
            existingToDo.Date = updatedToDo.Date;
            existingToDo.IsDone = updatedToDo.IsDone;
            existingToDo.UpdatedAt = DateTime.Now;

            _toDoRepository.Update(existingToDo);
            _toDoRepository.Save();

            return true;
        }
    }
}
