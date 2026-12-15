

namespace Personalregister {
    internal class Program {
        
        static Personal createEmployee() {
            Console.WriteLine("\n-- Lägg till anställd --");
            Console.Write("Förnamn: ");
            string first = Console.ReadLine();
            Console.Write("Efternamn: ");
            string last = Console.ReadLine();
            Console.Write("Lön: ");
            string salary = Console.ReadLine();

            int sal;
            int.TryParse(salary, out sal);
            Personal p = new(first, last, sal);
            return p;
        }

        static void printEmployees(List<Personal> personal) {
            Console.WriteLine("\n-- Personallista --");
            foreach (Personal p in personal) {
                p.Print();
                Console.WriteLine("-------------------");
            }
        }

        static void Main() {
            List<Personal> personalLista = new List<Personal>();
            
            Console.WriteLine("-- Personalregister --");
            while (true) {
                Console.WriteLine("Menyval:");
                Console.WriteLine("1. Lägg till anställd");
                Console.WriteLine("2. Skriv ut registret");
                Console.WriteLine("3. Avsluta programmet");
                Console.Write("Val: ");

                string input = Console.ReadLine();
                switch (input) {
                    case "1":
                        personalLista.Add(createEmployee());
                        break;
                    case "2":
                        printEmployees(personalLista);
                        break;
                    case "3":
                        Console.WriteLine("Avslutar programmet...");
                        return;
                    default:
                        Console.WriteLine("Fel! Skriv in en siffra..");
                        break;
                }
            }
        }
    }
}
