using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal struct Equation
    {
        double k;
        double b;

        public Equation (double k, double b)
        {
            this.k = k;
            this.b = b;
        }
        public string Root ()
        {
            if (k == 0 && b != 0)
                return "Нет решений";

            if (k == 0 && b == 0)
                return "Любое значение x является решением";

            return $"При k = {k}, b = {b}, x = {-1 * b / k}";
        }
    }
}
