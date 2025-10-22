using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StartAcademy8.DataModels
{
    public static class MainEnumerators
    {

        public enum CarModel
        {
            None,
            BMW,
            Porsche,
            SAAB,
            Lamborghini
        }

        public enum  EngineType
        {
            None=10000,
            Gasoline,
            Hydrogen,
            FullHybrid = 30000
        }

        public enum MenuiItems
        {
            LoadCar = 1,
            FindCar,
            DeleteCar,
            ExitProgram = 9
        }
    }
}
