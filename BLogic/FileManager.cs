using StartAcademy8.DataModels;
using System.Configuration;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;


namespace StartAcademy8.BLogic
{
    public static class FileManager
    {
        public static void WriteCarsFile(List<Car> cars)
        {
            string outCar = string.Empty;
            string fileName = ConfigurationManager.AppSettings["TxtFileName "];
            string fileName2= "CarsListSB.txt";
            string filePath = Path.Combine(ConfigurationManager.AppSettings["DataFilePath"]);
            StringBuilder strCarsFile = new();

            //Versione 1
            foreach (Car car in cars)
            {
                outCar += $"{car.Enrollment};{car.Model};{car.Engine};{car.Power}\n";
                File.AppendAllText(Path.Combine(filePath,fileName), outCar);
                outCar = string.Empty;
            }


            // Versione 2
            foreach (Car car in cars)
                strCarsFile.AppendLine(car.ToString());

            File.WriteAllText(Path.Combine(filePath, fileName2), strCarsFile.ToString());
        }

        public static List<Car> ReadCarsFile()
        {
            List<Car> list = [];
            
            string fileName2 = "CarsListSB.txt";
            string filePath = "D:\\Temp";

            string[] carsTxt = File.ReadAllLines(Path.Combine(filePath, fileName2));

            string[] carProps = new string[3];


            //foreach (string car in carsTxt)
            //{
            //    carProps = car.Split(';');

            //    list.Add(
            //        new Car
            //        {
            //            Enrollment = carProps[0],
            //            Model = carProps[1],
            //            Engine = carProps[2],
            //            Power = Convert.ToInt16(carProps[3]),
            //        });
            //}

            foreach (string car in carsTxt)
            {
                list.Add(
                    new Car
                    {
                        Enrollment = car.Split(';')[0],
                        Model = car.Split(';')[1],
                        Engine = car.Split(";")[2],
                        Power = Convert.ToInt16(car.Split(";")[3]),
                    });
            }
            return list;
        }

        public static void WriteCarsJson(List<Car> cars)
        {
            string fileName = "CarsListSB.json";
            string filePath = "D:\\Temp";

            string saveCarsJson= string.Empty;

            saveCarsJson = JsonSerializer.Serialize(
                cars, new JsonSerializerOptions { WriteIndented = true}
                );

            File.WriteAllText(Path.Combine(filePath,fileName),saveCarsJson);
        }

        public static void ReadCarsJson(ref List<Car> cars)
        {
            string fileName = "CarsListSB.json";
            string filePath = "D:\\Temp";

            string CarsJson = File.ReadAllText(Path.Combine(filePath,fileName));
            cars =JsonSerializer.Deserialize<List<Car>>(CarsJson);
            
        }

        public static  void WriteCarsXml(List<Car> cars)
        {
            string fileName = "CarsListSB.xml";
            string filePath = "D:\\Temp";

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Car>));
            StreamWriter stream = new(Path.Combine(filePath,fileName));
            xmlSerializer.Serialize(stream, cars);
            stream.Close();
        }

        public static void ReadCarsXml()
        {
            List<Car> cars = [];

            string fileName = "CarsListSB.xml";
            string filePath = "D:\\Temp";

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Car>));
            using (FileStream fileStream = new FileStream(Path.Combine(filePath, fileName),FileMode.Open))
            {
                cars = (List<Car>) xmlSerializer.Deserialize(fileStream);
            }
        }
    }
}
