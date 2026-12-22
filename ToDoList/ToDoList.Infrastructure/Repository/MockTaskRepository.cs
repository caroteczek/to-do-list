using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain;
using ToDoList.Infrastructure;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;



    


namespace ToDoList.Infrastructure.Repository
{
 public class MockTaskRepository: IToDoListRepository
    {

        List<ToDoTask> _MockTasksList = new List<ToDoTask>();
        public MockTaskRepository (List<ToDoTask> MockTasksList)
        {
            _MockTasksList = MockTasksList;
        }
        public bool Create(ToDoTask task)
        {
            _MockTasksList.Add(task);
            return true;
        }

        public bool Delete(int identyfikator)
        {
            var taskToRemove = _MockTasksList.FirstOrDefault(t => t.Id == identyfikator);
            if (taskToRemove is null)
            {
                return false;
            }

          _MockTasksList.Remove(taskToRemove);
            return true;
        }
        public ToDoTask Update(int id, ToDoTask task)
        {
            return task;
        }
        public List<ToDoTask> Sort(string? sortBy = null)
        {
            return _MockTasksList;
        }

        public List<ToDoTask> Get()
        {
            return _MockTasksList;
        }

        public ToDoTask? GetById(int identyfikator)
        {
            return new ToDoTask(identyfikator, "kupic mleko", true, Priority.Medium);
        }

        

        public ToDoTask Update(ToDoTask task)
        {
            return task;
        }

        public bool DeleteAllTasks()
        {
            return true;
        }

        public List<ToDoTask> Filters(bool? completed = null, string? sortBy = null)
        {
            return _MockTasksList;
        }
    }
}
