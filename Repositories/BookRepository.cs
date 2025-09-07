using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> books = new List<Book>();
        private int nextId = 1;

        public void Add(Book book)
        {
            book.Id = nextId++;
            books.Add(book);
        }

        public IEnumerable<Book> GetAll() => books;
        public Book GetById(int id) => books.FirstOrDefault(b => b.Id == id);
    }
}
