using StartAcademy8.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StartAcademy8.BLogic
{
    public static class MenuManager
    {
        public static void MainMenu()
        {
            Console.Clear();
            Console.WriteLine("TITOLO");
            Console.WriteLine("Menu funzionalità");
            Console.Write("Scegli la funzionalità: ");
            string scelta = Console.ReadLine();
            
            switch (scelta.ToUpper())
            {
                case "A":
                    break;
                case "B":
                    break;
                default:
                    break;
            }

            int sceltaEnum = Convert.ToInt16(scelta);
            switch ((MainEnumerators.MenuiItems)sceltaEnum)
            {
                case MainEnumerators.MenuiItems.LoadCar:
                    break;
                case MainEnumerators.MenuiItems.FindCar:
                    break;
                case MainEnumerators.MenuiItems.DeleteCar:
                    break;
                case MainEnumerators.MenuiItems.ExitProgram:
                    break;
                default:
                    break;
            }
        }
    }
}
