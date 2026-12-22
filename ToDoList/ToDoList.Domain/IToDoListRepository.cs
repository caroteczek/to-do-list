using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;




namespace ToDoList.Domain
{



  
    public interface IToDoListRepository
    {
      public List<ToDoTask> Sort(string? sortBy = null);

        public List<ToDoTask> Get();



        public bool Create(ToDoTask task);


        public ToDoTask Update(ToDoTask task);


        public bool Delete(int id);


        public ToDoTask? GetById(int id);

        public bool DeleteAllTasks();

    



    }
}
