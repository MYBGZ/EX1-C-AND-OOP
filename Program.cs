using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public enum ItemType
    {
        Novel,
        Magazine,
        TextBook
    }

    public abstract class LibraryItem
    {
        private readonly int id;
        private readonly string title;
        private readonly ItemType itemType;
        
        public int Id { get { return id; } }
        public string Title { get { return title; } }
        public ItemType Type { get { return itemType; } }
        
        public LibraryItem(int id, string title, ItemType itemType)
        {
            this.id = id;
            this.title = title;
            this.itemType = itemType;
        }
        
        public abstract string GetDetails();
    }

    public class Novel : LibraryItem
    {
        private readonly string author;
        
        public string Author { get { return author; } }
        
        public Novel(int id, string title, string author) 
            : base(id, title, ItemType.Novel)
        {
            this.author = author;
        }
        
        public override string GetDetails()
        {
            return $"Novel: {Title} by {Author}";
        }
    }

    public class Magazine : LibraryItem
    {
        private readonly int issueNumber;
        
        public int IssueNumber { get { return issueNumber; } }
        
        public Magazine(int id, string title, int issueNumber) 
            : base(id, title, ItemType.Magazine)
        {
            this.issueNumber = issueNumber;
        }
        
        public override string GetDetails()
        {
            return $"Magazine: {Title} (Issue #{IssueNumber})";
        }
    }

    public class TextBook : LibraryItem
    {
        private readonly string publisher;
        
        public string Publisher { get { return publisher; } }
        
        public TextBook(int id, string title, string publisher) 
            : base(id, title, ItemType.TextBook)
        {
            this.publisher = publisher;
        }
        
        public override string GetDetails()
        {
            return $"TextBook: {Title} published by {Publisher}";
        }
    }

    public class Member
    {
        private readonly string name;
        private readonly List<LibraryItem> borrowedItems;
        
        public string Name { get { return name; } }
        
        public Member(string name)
        {
            this.name = name;
            this.borrowedItems = new List<LibraryItem>();
        }
        
        public void BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
            {
                Console.WriteLine($"{Name} cannot borrow more than 3 items.");
                return;
            }
            
            borrowedItems.Add(item);
            Console.WriteLine($"{Name} has borrowed: {item.GetDetails()}");
        }
        
        public void ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                Console.WriteLine($"{Name} has successfully returned: {item.GetDetails()}");
            }
            else
            {
                Console.WriteLine($"{Name} did not borrow: {item.GetDetails()}");
            }
        }
        
        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }

    public class LibraryManager
    {
        private readonly List<LibraryItem> catalog;
        private readonly List<Member> members;
        
        public LibraryManager()
        {
            catalog = new List<LibraryItem>();
            members = new List<Member>();
        }
        
        public void AddItem(LibraryItem item)
        {
            catalog.Add(item);
        }
        
        public void RegisterMember(Member member)
        {
            members.Add(member);
        }
        
        public void ShowCatalog()
        {
            Console.WriteLine("\n=== Library Catalog ===");
            if (catalog.Count == 0)
            {
                Console.WriteLine("The catalog is empty.");
                return;
            }
            
            foreach (var item in catalog)
            {
                Console.WriteLine(item.GetDetails());
            }
        }
        
        public LibraryItem FindItemById(int id)
        {
            return catalog.Find(i => i.Id == id);
        }
        
        public Member FindMemberByName(string name)
        {
            return members.Find(m => m.Name == name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Library Management System ===");
            
            LibraryManager library = new LibraryManager();
            
            Console.WriteLine("\nAdding items to the library...");
            library.AddItem(new Novel(1, "Harry Potter", "J.K. Rowling"));
            library.AddItem(new Magazine(2, "Time", 543));
            library.AddItem(new TextBook(3, "Python for Beginners", "Addison-Wesley"));
            library.AddItem(new Novel(4, "The Little Prince", "Antoine de Saint-Exupéry"));
            
            Console.WriteLine("Creating members...");
            Member alice = new Member("Alice");
            Member bob = new Member("Bob");
            
            library.RegisterMember(alice);
            library.RegisterMember(bob);
            
            library.ShowCatalog();
            
            Console.WriteLine("\n=== Borrowing Process Simulation ===");
            
            Console.WriteLine("\nAlice borrowing item 1:");
            LibraryItem item1 = library.FindItemById(1);
            if (item1 != null)
            {
                alice.BorrowItem(item1);
            }
            
            Console.WriteLine("\nAlice borrowing item 2:");
            LibraryItem item2 = library.FindItemById(2);
            if (item2 != null)
            {
                alice.BorrowItem(item2);
            }
            
            Console.WriteLine("\nAlice borrowing item 3:");
            LibraryItem item3 = library.FindItemById(3);
            if (item3 != null)
            {
                alice.BorrowItem(item3);
            }
            
            Console.WriteLine("\nAlice trying to borrow item 4:");
            LibraryItem item4 = library.FindItemById(4);
            if (item4 != null)
            {
                alice.BorrowItem(item4);
            }
            
            Console.WriteLine("\n=== Alice's Borrowed Items ===");
            var aliceItems = alice.GetBorrowedItems();
            if (aliceItems.Count == 0)
            {
                Console.WriteLine("No items borrowed");
            }
            else
            {
                foreach (var item in aliceItems)
                {
                    Console.WriteLine(item.GetDetails());
                }
            }
            
            Console.WriteLine("\n=== Alice returning an item ===");
            if (item1 != null)
            {
                alice.ReturnItem(item1);
            }
            
            Console.WriteLine("\nAlice trying to borrow item 4 again:");
            if (item4 != null)
            {
                alice.BorrowItem(item4);
            }
            
            Console.WriteLine("\n=== Bob borrowing an item ===");
            if (item1 != null)
            {
                bob.BorrowItem(item1);
            }
            
            Console.WriteLine("\n=== Program Completed ===");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}