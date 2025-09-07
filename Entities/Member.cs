using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();

        public override string ToString()
        {
            return $"{Id}. {Name} (Pinjam: {BorrowedBooks.Count} buku)";
        }
    }
}
