using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace кт8_лхп_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> catalog = new List<Book>();
            Book num1= new Book(1, "1984", "Gorge Orwell");
            Book num2 = new Book(2, "kolobok", "people");
            catalog.Add(num1);
            catalog.Add(num2);
           Dictionary<int, string> issue= new Dictionary<int, string>();
            HashSet<string> user=new HashSet<string>();
            issue.Add(1, "Vell");
            user.Add("Vell");

            Console.WriteLine("all book:");
            foreach (Book book in catalog)
            {
                book.ShowInfo();
            }

            Console.WriteLine("\nissued books:");
            foreach (var pair in issue)
            {
                Console.WriteLine($"book ID: {pair.Key}, user: {pair.Value}");
            }

            Console.WriteLine("\nusers:");
            foreach (string u in user)
            {
                Console.WriteLine(u);
            }


            Console.ReadKey();
        }
    }
    class Book
    {
        private int id;
        private string title;
        private string author;

        public int Id
        {
            get { return id; }
            set
            {
                if (value <= 0) throw new ArgumentException("incorrect ID, please change it.");

                id = value;
            }
        }
        public string Title { get { return title; } set { title = value; } }
        public string Author { get { return author; }  set { author = value; } }

        public Book (int id, string title, string author)
        {
            Id=id;
            Title=title;
            Author=author;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"ID: {id}, title: {title}, author: {author}");
        }

    }
}

   
