using StartAcademy8.BLogic;
using StartAcademy8.DataModels;
using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace StartAcademy8
{
    internal class Program
    {
        
        static string LineSeparator = ConfigurationManager.AppSettings["LineSeparator"];
        static void Main(string[] args)
        {
          
            {
                SqlDbHandler sqlDbHandler = new(ConfigurationManager.AppSettings["SqlConnectionString"]);
                if (sqlDbHandler.IsDbConnected)
                {
                    //sqlDbHandler.GetEmployeeByID("P001");
                    //Console.WriteLine("");
                    //int count = sqlDbHandler.GetTotalEmployees();
                    //Console.WriteLine($"Il conto totale dei dipendenti è di: {count}");
                    //sqlDbHandler.GetEmployees();
                    sqlDbHandler.spDelete("P001");
                    //sqlDbHandler.GetEmployeeDepartmentByEnrollment("P001");

                }
                else
                {
                    Console.WriteLine("Impossibile connettersi al database.");
                }
                
            }

            return;
            
            OOP.Khane khane = new("Cane", 3);
            khane.AnimalSound();
            khane.AnimalMovement();

            OOP.Gallina gallina = new("Giggia", 5);
            gallina.AnimalSound(); gallina.AnimalMovement();gallina.AnimalLand();
            return;
            List<Employee> employees1 = LoadEmployeesData.Get();
            ArrayListOperations arrayListOperations = new();
            arrayListOperations.Run(employees1);


            return;

            Console.WriteLine("SHOW EMPLOYEE CARD");
            Console.WriteLine(LineSeparator);
            
            Employee emp1 = new()
            {
                Enrollment = "A001",
                FullName = "Mario Rossi",
                Role = "Developer",
                Department = "IT",
                Age = 30,
                Address = "Via Roma 1",
                City = "Milano",
                Province = "MI",
                Cap = "20100",
                Phone = "1234567890"
            };
            emp1.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 1), TotalHours = 8 });
            emp1.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 2), TotalHours = 7 });
            emp1.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 3), TotalHours = 6 });
            emp1.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 4), TotalHours = 5 });
            
            Employee emp2 = new()
            {
                Enrollment = "B002",
                FullName = "Luigi Bianchi",
                Role = "Manager",
                Department = "Sales",
                Age = 40,
                Address = "Via Milano 2",
                City = "Roma",
                Province = "RM",
                Cap = "00100",
                Phone = "0987654321"
            };
            emp2.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 1), TotalHours = 9 });
            emp2.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 2), TotalHours = 8 });
            emp2.WorkDays.Add(new WorkDay { ActivityDate = new DateTime(2024, 10, 3), TotalHours = 7 });
            
            List<Employee> employees = [emp1, emp2];
            EmployeeCard employeeCard = new();
            var emp1Card = employeeCard.Get(employees, "A001");
            
            if (emp1Card != null)
            {
                Console.WriteLine($"Enrollment: {emp1Card.Item1}");
                Console.WriteLine($"Full Name: {emp1Card.Item2}");
                Console.WriteLine($"Role: {emp1Card.Item3}");
                Console.WriteLine($"Days of Attendance: {emp1Card.Item4}");
                Console.WriteLine($"Total Hours Worked: {emp1Card.Item5}");
                Console.WriteLine($"Last Day Worked: {emp1Card.Item6?.ToString("yyyy-MM-dd") ?? "N/A"}");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }

            return;

            RecordSamples DbConfig = new("SqlServerOne", "AdventureWorks", "Customers");
            RecordSamples DbConfig2 = new("SqlServerTwo", "AdventureWorks", "Customers");

            Console.WriteLine($"DbCOnfig uguale a DbConfig2: {DbConfig == DbConfig2}");
            (string server, string db, string tbl) = DbConfig;

            Console.WriteLine($"Server destrutturato: {server}");
            Console.WriteLine($"Server destrutturato: {db}");
            Console.WriteLine($"Server destrutturato: {tbl}");

            Console.WriteLine(LineSeparator);

            Car car1 = new()
            {
                Enrollment = "A1",
                Model = "Mercedes"
            };

            Car car3 = new()
            {
                Enrollment = "A12",
                Model = "Mercedes"
            };


            // lavora per riferimento
            Car car4 = car1;

            Console.WriteLine($"Car1 uguale a Car3: {car1 == car3}");
            Console.WriteLine(LineSeparator);
            Console.WriteLine($"Car1 uguale a Car3: {Object.ReferenceEquals(car1,car3)}");
            Console.WriteLine(LineSeparator);
            Console.WriteLine($"Car1 uguale a Car4 (Attenzione: BY REFERENCE: {Object.ReferenceEquals(car1, car4)}");
            Console.WriteLine(LineSeparator);
            Console.WriteLine($"Uguaglianza classi car1 e car3, con override su equals: {car1.Equals(car3)}");

            

            DictionarySamples dictionarySamples = new();
            dictionarySamples.MyFirstDictionary();
            return;

            FileManager.ReadCarsXml();
            List<Car> cars = [];

            FileManager.ReadCarsJson(ref cars);
            FileManager.WriteCarsXml(cars);
            return;

            cars=FileManager.ReadCarsFile();
            FileManager.WriteCarsJson(cars);
            //MenuManager.MainMenu();
           

            int myEngine = 3;

            MainEnumerators.CarModel CarModel = MainEnumerators.CarModel.BMW;
            Car carEnum = new()
            {
                Enrollment = "opiuoiu98oui",
                Model = "Aston Martin",
                Engine = "Gasolin",
                ModelEnum = MainEnumerators.CarModel.Lamborghini,
                Power = 3000
            };

            CarOptionals carOptionals1 = new();
            carOptionals1.Id = 1;
            carOptionals1.CarEnrollment = "opiuoiu98oui";
            carOptionals1.Description = "RUnning";
            carOptionals1.Quantity = 3;
            carEnum.Optionals.Add(carOptionals1);

            List<Car> fileTxtCars = [];

            fileTxtCars.Add(carEnum);
            fileTxtCars.Add(carEnum); 
            fileTxtCars.Add(carEnum);

            FileManager.WriteCarsJson(fileTxtCars);
            FileManager.WriteCarsFile(fileTxtCars);
            return;


            Console.WriteLine(carEnum.ToString());
            Console.WriteLine(
                $"Model ENUM: {carEnum.ModelEnum}\n" +
                $"Valore Enum MOdel: {(int)carEnum.ModelEnum}\n" +
                $"La mia auto: {(MainEnumerators.CarModel)myEngine}"
                );

            return;
            int[] myNUmbers = new int[10];
            List<int> list = [];

            myNUmbers[0] = 1;
            list.Add(1);

            int[] myNUmbers2 = {1,2,3,4};
            List<int> list2 = [1,2,3,4];

            List<DateTime> list3 = new List<DateTime>();

            DateTime toDay = DateTime.Now;
            DateTime yesterDay = new(2025, 09, 30);

            Console.WriteLine($"TRa ieri e ora sono passati: {(int)(toDay - yesterDay).TotalMinutes}");


            //CarManager carManager = new();
            //CarManager carManager2 = new(car);

            CarManager carManager3 = new
                   (new Car { Enrollment = "2", Model = "KIA", Engine = "FULL HIBRYD", Power = 141 });
            
            Car car = new()
            {
                Enrollment = "1",
                Model = "BMW",
                Engine = "Gasoline",    
                Power = 205
            };

            CarOptionals carOptionals = new()
            {
                Id = 1,
                CarEnrollment = "1",
                Description = "Camoscio",
                Name = "Rivestimento Interni",
                Quantity = 1
            };

            car.Optionals.Add(carOptionals);

            var contextValidation = new ValidationContext(car, null, null);
            var validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(car, contextValidation, validationResults, true);

            if (isValid)
            {
                carManager3.LoadCar(car);
            }
            else
            {
                Console.WriteLine("ATTENZIONE: Dati errati in uno o più modelli auto");
                foreach (var validationRsult in validationResults)
                {
                    Console.WriteLine(validationRsult.ErrorMessage);
                }
            }



            carManager3.LoadCar(car);
            Car car2 = new()
            {
                Enrollment = "1",
                Model = "PORSCHE",
                Engine = "Gasoline",
                Power = 550
            };

            carManager3.LoadCar(car2);
            Console.Write("Cerca Auto (x Matricola): ");
            carManager3.CarFind(Console.ReadLine());

            //carManager3.PrintCars();

            FirstDay.Welcome(); 
            FirstDay.RUnMultiply();

            //try
            //{
            //    Console.Write("Inserire Numero 1: ");
            //    n1 = Convert.ToInt16(Console.ReadLine());
            //    Console.Write("Inserire Numero 2: ");
            //    n2 = Convert.ToInt16(Console.ReadLine());
            //    Console.WriteLine(FirstDay.ComputeSquare(n1, n2));
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"E' stato inserito un numero non valido. Decrizione Errore {ex.Message}");
            //    Console.WriteLine("Operazione annullata, programma chiuso");
            //    return;
            //}
            //finally
            //{
            //    Console.WriteLine("Eseguito finally");
            //}
         }
    }
}
