namespace Tumakov11.Classes
{
    public class Building
    {
        private static int _nextNumber = 1;
        public int Number { get; }
        public int Floors { get; }
        public int Entrances { get; }
        public int Apartments { get; }
        public double Height { get; }
        internal Building(double height, int floors, int entrances, int apartments)
        {
            if (floors <= 0 || entrances <= 0 || apartments <= 0 || height <= 0)
            {
                throw new ArgumentException("Неверные параметры здания");
            }
            Number = _nextNumber++;
            Height = height;
            Floors = floors;
            Entrances = entrances;
            Apartments = apartments;
        }
        public double FloorHeight()
        {
            return Math.Round(Height / Floors, 2);
        }
        public int ApartmentsPerEntrance()
        {
            return Apartments / Entrances;
        }
        public int ApartmentsPerFloor()
        {
            return ApartmentsPerEntrance() / Floors;
        }
        public override string ToString()
        {
            return $"Дом №{Number}: {Floors} этажей, подъездов {Entrances}, квартир {Apartments}, высота {Height}";
        }
    }
}

