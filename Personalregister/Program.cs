


namespace Personalregister {
    internal class Program {
        
        static Personal createEmployee() {
            Console.WriteLine("\n-- Lägg till anställd --");
            Console.Write("Förnamn: ");
            string first = Console.ReadLine();
            Console.Write("Efternamn: ");
            string last = Console.ReadLine();
            Console.Write("Lön: ");
            int salary;
            int.TryParse(Console.ReadLine(), out salary);

            Personal p = new(first, last, salary);
            return p;
        }

        static void printEmployees(List<Personal> personal) {
            if (personal.Count == 0) {
                return;
            }
            Console.WriteLine("\n-- Personallista --");
            foreach (Personal p in personal) {
                p.Print();
                Console.WriteLine("-------------------");
            }
        }

        static void editEmployee(List<Personal> personal) {
            if(personal.Count == 0) {
                return;
            }
            Console.WriteLine("\n-- Ändra personaluppgifter --");
            printEmployees(personal);

            Console.Write("Skriv in personal ID: ");
            string input = Console.ReadLine();
            if(input != null && personal.Exists(x => x.employeeId == input)) {
                Personal p = personal.Find(x => x.employeeId == input);
                Console.WriteLine($"Ändrar {p.firstName} {p.lastName}");
                Console.Write("Nytt Förnamn: ");
                string first = Console.ReadLine();
                p.firstName = first;

                Console.Write("Nytt Efternamn: ");
                string last = Console.ReadLine();
                p.lastName = last;

                Console.Write("Ny Lön: ");
                int salary;
                int.TryParse(Console.ReadLine(), out salary);
                p.salary = salary;
            }
            else {
                Console.WriteLine("Ingen personal matchar angivet ID");
            }

        }

        static void removeEmployee(List<Personal> personal) {
            if (personal.Count == 0) {
                return;
            }
            Console.WriteLine("\n-- Ta bort anställd --");
            printEmployees(personal);

            Console.Write("Skriv in personal ID att ta bort: ");
            string input = Console.ReadLine();
            if (input != null && personal.Exists(x => x.employeeId == input)) {
                Personal p = personal.Find(x => x.employeeId == input);
                Console.WriteLine($"Tar bort {p.firstName} {p.lastName}");
                personal.Remove(p);
            }
            else {
                Console.WriteLine("Ingen personal matchar angivet ID");
            }

        }

        static void Main() {
            List<Personal> personalLista = new List<Personal>();
            
            Console.WriteLine("-- Personalregister --");
            while (true) {
                Console.WriteLine("Menyval:");
                Console.WriteLine("1. Lägg till anställd");
                Console.WriteLine("2. Skriv ut registret");
                Console.WriteLine("3. Ändra anställd");
                Console.WriteLine("4. Ta bort anställd");
                Console.WriteLine("5. Avsluta programmet");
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
                        editEmployee(personalLista);
                        break;
                    case "4":
                        removeEmployee(personalLista);
                        break;
                    case "5":
                        Console.WriteLine("Avslutar programmet..");
                        return;
                    default:
                        Console.WriteLine("Fel! Skriv in en siffra..");
                        break;
                }
            }
        }
    }
}
