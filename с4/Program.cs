namespace с4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // # 1

            //TemperatureArray week = new TemperatureArray();

            //week[0] = 5.2;
            //week[1] = 6.1;
            //week[2] = 4.8;
            //week[3] = 3.9;
            //week[4] = 2.0;
            //week[5] = 1.5;
            //week[6] = 0.5;

            //Console.WriteLine("Температура у середу: " + week[2]);
            //Console.WriteLine("Середня температура за тиждень: " + week.GetAverage());

            // # 2

            Product p1 = new Product("Телефон", 10, 15000);
            Product p2 = new Product("Планшет", 5, 15000);

            p1 = p1 + 3; // Збільшити кількість
            p2 = p2 - 2; // Зменшити кількість

            Console.WriteLine($"{p1.Name}: {p1.Quantity} шт, {p1.Price} грн");
            Console.WriteLine($"{p2.Name}: {p2.Quantity} шт, {p2.Price} грн");

            Console.WriteLine("Однакова ціна: " + (p1 == p2));
            Console.WriteLine("p1 > p2 за кількістю: " + (p1 > p2));
        }
    }
}
