using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var bookRepo = new BookRepository();
			var memberRepo = new MemberRepository();
			var library = new Library(bookRepo, memberRepo);

			while(true)
			{

				Console.WriteLine("\n== Library Management System ==");
                Console.WriteLine("1. Tambah Buku");
                Console.WriteLine("2. Daftar Buku");
                Console.WriteLine("3. Tambah Member");
                Console.WriteLine("4. Daftar Member");
                Console.WriteLine("5. Pinjam Buku");
                Console.WriteLine("6. Kembalikan Buku");
                Console.WriteLine("7. Cari Buku");
				Console.WriteLine("8. Keluar");
                Console.WriteLine("Pilih menu: ");

				string choice = Console.ReadLine();
				
				switch(choice)
				{
					case "1":
                        Console.Write("Judul: ");
						string title = Console.ReadLine();
						Console.Write("Penulis: ");
						string author = Console.ReadLine();
						library.AddBook(title, author);
						break;

					case "2":
						library.ListBooks();
						break;

					case "3":
						Console.Write("Nama Member: ");
						string name = Console.ReadLine();
						library.AddMember(name);
						break;

					case "4":
						library.ListMembers();
						break;

					case "5":
						library.ListMembers();
						Console.Write("Pilih ID Member: ");
						int memberId = int.Parse(Console.ReadLine());
						library.ListBooks();
						Console.Write("Pilih ID Buku: ");
						int bookId = int.Parse(Console.ReadLine());
						library.BorrowBook(memberId, bookId);
						break;

					case "6":
						library.ListMembers();
						Console.Write("Pilih ID Member: ");
						int mid = int.Parse(Console.ReadLine());
						library.ListBooks();
						Console.Write("Pilih ID Buku: ");
						int bid = int.Parse(Console.ReadLine());
						library.ReturnBook(mid, bid);
						break;

					case "7":
						Console.Write("Masukkan kata kunci (judul/penulis): ");
						string keyword = Console.ReadLine();
						library.SearchBook(keyword);
						break;

					case "8":
						return;

					default:
                        Console.WriteLine("Pilihan tidak valid!");
						break;
                }

            }
		}
	}
}
