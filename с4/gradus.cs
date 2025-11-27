using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace с4
{
    class TemperatureArray
    {
        private double[] temperatures = new double[7];

        // Індексатор
        public double this[int day]
        {
            get
            {
                if (day < 0 || day > 6)
                    throw new IndexOutOfRangeException("День має бути у межах 0–6.");

                return temperatures[day];
            }
            set
            {
                if (day < 0 || day > 6)
                    throw new IndexOutOfRangeException("День має бути у межах 0–6.");

                temperatures[day] = value;
            }
        }

        // Метод для середньої температури
        public double GetAverage()
        {
            double sum = 0;
            foreach (var t in temperatures)
                sum += t;

            return sum / temperatures.Length;
        }
    }
}
