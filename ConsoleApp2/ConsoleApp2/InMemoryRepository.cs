using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        public List <T> _items=new List<T>();


        public void Add(T item)
        {
            _items.Add(item);
        }
        public List<T> GetAll()
        {
            return _items;
        }

        public void Remove(T item)
        {
            _items.Remove(item);
        }

       
    }
}
