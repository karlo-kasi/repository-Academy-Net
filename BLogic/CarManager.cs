using StartAcademy8.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StartAcademy8.BLogic
{
    internal class CarManager
    {
        List<Car> cars = [];
        internal CarManager() { }
        internal CarManager(Car NewCar)
        {
            Console.Clear();
            Console.WriteLine(
                $"ID: {NewCar.Enrollment} - MODELLO: {NewCar.Model} - MOTORE: {NewCar.Engine} - POTENZA: {NewCar.Power}");
        }


        internal bool LoadCar(Car NewCar)
        {
            bool result = false;
            try
            {
                cars.Add(NewCar);
                result = true;
            }
            catch (Exception)
            {

            }

            return result;
        }

        internal void PrintCars()
        {
            foreach (Car NewCar in cars)
            {
                Console.WriteLine(
                    $"MATRICOLA: {NewCar.Enrollment} - MODELLO: {NewCar.Model} - MOTORE: {NewCar.Engine} - POTENZA: {NewCar.Power}");
                foreach (CarOptionals optionals in NewCar.Optionals)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        $"NOME: {optionals.Name} - DESCRIZIONE: {optionals.Description} - QUANTITA: {optionals.Quantity}");
                }
            }
        }

        internal bool DeleteCar(Car car) => cars.Remove(car);

        internal void UpdateCar(Car updatedCar)
        {
            // TO DO7
        }

        internal void CarFind(string enrollment)
        {
            Car? car = cars.Find(c => c.Enrollment == enrollment);
            List<Car> cars2 = cars.FindAll(c => c.Model == "BMW" && c.Power >= 2000);

            if (car != null)
            {
                Console.WriteLine(
                    $"MATRICOLA: {car.Enrollment} - MODELLO: {car.Model} - MOTORE: {car.Engine} - POTENZA: {car.Power}");
                foreach (CarOptionals optionals in car.Optionals)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        $"NOME: {optionals.Name} - DESCRIZIONE: {optionals.Description} - QUANTITA: {optionals.Quantity}");
                }
            }
            else { Console.WriteLine(($"L'Auto con matricola: {enrollment}, non è presente!")); }
        }
    }
}
