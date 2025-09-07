using LibraryManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
	public class Library
	{
		private readonly IBookRepository bookRepo;
		private readonly IMemberRepository memberRepo;

		public Library(IBookRepository bookRepo, IMemberRepository memberRepo)
		{
			this.bookRepo = bookRepo;
			this.memberRepo = memberRepo;
		}

		public void AddBook(string title, string author)
		{
			bookRepo.Add(new Entities.Book { Title = title, Author = author });
            Console.WriteLine("Buku berhasil ditambahkan!");
        }

		public void ListBooks()
		{
			var books = bookRepo.GetAll();
			foreach (var book in books)
			{
				Console.WriteLine(book);
			}
		}

		public void AddMember(string name)
		{
			memberRepo.Add(new Entities.Member { Name = name });
            Console.WriteLine("Member berhasil ditambahkan!");
        }

		public void ListMembers()
		{
			var members = memberRepo.GetAll();
			foreach (var member in members)
			{
                Console.WriteLine(member);
            }
		}

		public void BorrowBook(int memberId, int bookId)
		{
			var member = memberRepo.GetById(memberId);
			var book = bookRepo.GetById(bookId);

			if (member == null || book == null)
			{
                Console.WriteLine("Member atau Buku tidak ditemukan!");
				return;
            }

			if (book.IsBorrowed)
			{
                Console.WriteLine("Buku sedang dipinjam!");
				return;
            }

			book.IsBorrowed = true;
			member.BorrowedBooks.Add(book);
            Console.WriteLine($"{member.Name} berhasil meminjam {book.Title}");
        }

		public void ReturnBook (int memberId, int bookId)
		{
			var member = memberRepo.GetById(memberId);
			var book = bookRepo.GetById(bookId);


			if (member == null || book == null)
			{
				Console.WriteLine("Member atau Buku tidak ditemukan!");
				return;
			}

			if (!book.IsBorrowed || !member.BorrowedBooks.Contains(book))
			{
				Console.WriteLine("Buku ini tidak sedang dipinjam oleh member tersebut!");
				return;
			}

			book.IsBorrowed = false;
			member.BorrowedBooks.Remove(book);
			Console.WriteLine($"{member.Name} berhasil mengembalikan {book.Title}");
		}

		public void SearchBook(string keyword)
		{
			var results = bookRepo.GetAll().Where(b => b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) || b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine("Hasil pencarian:");
			foreach (var book in results)
			{
                Console.WriteLine(book);
            }
        }

	}
}
