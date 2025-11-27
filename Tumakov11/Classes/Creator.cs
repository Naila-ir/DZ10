using System.Collections;

namespace Tumakov11.Classes
{
    public class Creator
    {
        private static readonly Hashtable Buildings = new Hashtable();
        private Creator()
        {
        }
        public static int CreateBuild()
        {
            return AddBuilding(new Building(30, 10, 2, 80));
        }
        public static int CreateBuild(double height, int floors)
        {
            return AddBuilding(new Building(height, floors, 1, floors * 4));
        }
        public static int CreateBuild(double height, int floors, int entrances, int apartments)
        {
            return AddBuilding(new Building(height, floors, entrances, apartments));
        }
        private static int AddBuilding(Building building)
        {
            Buildings[building.Number] = building;
            return building.Number;
        }
        public static bool Remove(int number)
        {
            if (Buildings.ContainsKey(number))
            {
                Buildings.Remove(number);
                return true;
            }
            return false;
        }
        public static Building? GetBuilding(int number)
        {
            return Buildings[number] as Building;
        }
    }
}
