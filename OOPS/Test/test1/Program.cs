using System;
using System.Collections.Generic;

class Book
{
    public int Id { get; set; }
    public string Book_Name { get; set; }
}

class Member
{
    public int Id { get; set; }
    public string Member_Name { get; set; }
    public string Department { get; set; }
    public string IssueDate { get; set; }
    public string IssueBook { get; set; }
}

class Library
{
    public List<Book> Books = new List<Book>();
    public List<Member> Members = new List<Member>();

    public List<Book> TotalBooks(Book b)
    {
        Books.Add(b);
        return Books;
    }

    public List<Member> TotalMembers(Member m)
    {
        Members.Add(m);
        return Members;
    }
}

class Program
{
    static void Main(string[] args)
    {
        int b_id;
        string b_name;
        int m_id;
        string m_name;
        string dpt;
        string issue_date;
        string book_name;
        bool result = false;

        Console.Write("Enter Book Id: ");
        b_id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Book Name: ");
        b_name = Console.ReadLine();

        Book b = new Book();
        b.Id = b_id;
        b.Book_Name = b_name;

        Console.WriteLine();

        Member m = new Member();

        Console.Write("Enter Member Id: ");
        m_id = Convert.ToInt32(Console.ReadLine());
        m.Id = m_id;

        Console.Write("Enter Member Name: ");
        m_name = Console.ReadLine();
        m.Member_Name = m_name;

        Console.Write("Enter Member Department: ");
        dpt = Console.ReadLine();
        m.Department = dpt;

        Console.Write("Enter Issue Date: ");
        issue_date = Console.ReadLine();
        m.IssueDate = issue_date;

        Console.Write("Enter Required Book Name: ");
        book_name = Console.ReadLine();

        Library li = new Library();

        // Add this book to library
        List<Book> Books = li.TotalBooks(b);

        Console.WriteLine("\nAvailable Books in the Library:");
        foreach (var book in Books)
        {
            Console.WriteLine("\nBook Id: " + book.Id);
            Console.WriteLine("Book Name: " + book.Book_Name);
        }

        // Book availability check
        foreach (var book in Books)
        {
            if (book.Book_Name == book_name)
            {
                m.IssueBook = book.Book_Name;
                result = true;
                break;
            }
        }


        
        List <Member> Members = new List<Member>();
        if (!result)
        {
        
            Console.WriteLine("\nBook is NOT available in the Library.");

        
        }
        else
        {
            Console.WriteLine($"\nBook '{m.IssueBook}' issued successfully to {m.Member_Name}");
            Members = li.TotalMembers(m);
            foreach (var member in Members)
            {
                Console.WriteLine("Member Id:"+member.Id);
                Console.WriteLine("Member Name:"+member.Member_Name);
                Console.WriteLine("Member Department:"+member.Department);
                Console.WriteLine("Member's Issued Book:"+member.IssueBook);
                Console.WriteLine("Member's Book Issued Date:"+member.IssueDate);

                
            }

        }
    }
}
