// // // Task 1
// // // интерфейс это контракт. Он описывает какие члены должен иметь класс, но не определяет, как они работают.


// // // Task 2
// //     Статический класс обьявлает ключевым словом static. Его нельзя создать и нельзя от него наследовать а все его члены должны быть статическим.
// // // Task 3
// //     Generics позволяет писать классы, методы и интерфейсы с параметром типа T которые указывается при использованию.
// // // Task 4
// // // Это тип значение задаюший набор именованних целочисленных констант.




// Task 5
// public class Program
// {
//     public static void Main()
//     {
//         Console.WriteLine("Сколько чисел добавить в стек?");
//         int n = int.Parse(Console.ReadLine());

//         Stack<int> intStack = new Stack<int>();

//         for (int i = 0; i < n; i++)
//         {
//             int number = int.Parse(Console.ReadLine());
//             intStack.Push(number);
//         }

//         Console.WriteLine("Peek: " + intStack.Peek());

//         for (int i = 0; i <= n; i++)
//         {
//             if (intStack.Count == 0)
//             {
//                 Console.WriteLine("Стек пуст.");
//             }
//             else
//             {
//                 Console.WriteLine("Pop: " + intStack.Pop());
//             }
//         }

//         Stack<string> stringStack = new Stack<string>();

//         stringStack.Push("Привет");
//         stringStack.Push("Мир");

//         Console.WriteLine("Peek: " + stringStack.Peek());

//         while (stringStack.Count > 0)
//         {
//             Console.WriteLine("Pop: " + stringStack.Pop());
//         }

//         Console.WriteLine("Стек пуст.");
//     }
// }

// Task6
class Program
{
    static void Main()
    {
        Library library = new Library();

        while (true)
        {
            Console.WriteLine("\n1 Add\n2 Show all\n3 Update\n4 Delete\n5 Search by title\n6 Search by author\n7 Exit");
            string choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    Book b = new Book();
                    Console.Write("Id: ");
                    b.Id = int.Parse(Console.ReadLine());
                    Console.Write("Title: ");
                    b.Title = Console.ReadLine();
                    Console.Write("Author: ");
                    b.Author = Console.ReadLine();
                    library.AddBook(b);
                }
                else if (choice == "2")
                {
                    library.DisplayBooks();
                }
                else if (choice == "3")
                {
                    Console.Write("Id: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("New title: ");
                    string title = Console.ReadLine();
                    Console.Write("New author: ");
                    string author = Console.ReadLine();
                    library.UpdateBook(id, title, author);
                }
                else if (choice == "4")
                {
                    Console.Write("Id: ");
                    library.DeleteBook(int.Parse(Console.ReadLine()));
                }
                else if (choice == "5")
                {
                    Console.Write("Title: ");
                    Book b = library.SearchByTitle(Console.ReadLine());
                    if (b == null)
                        Console.WriteLine("Not found");
                    else
                        Console.WriteLine(b.Id + " " + b.Title + " " + b.Author);
                }
                else if (choice == "6")
                {
                    Console.Write("Author: ");
                    List<Book> list = library.SearchByAuthor(Console.ReadLine());
                    foreach (Book b in list)
                        Console.WriteLine(b.Id + " " + b.Title + " " + b.Author);
                }
                else if (choice == "7")
                {
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}