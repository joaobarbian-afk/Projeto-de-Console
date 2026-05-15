using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_de_console
{
    public class Triangulo
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public double CalcularArea()
        {
            double P = (A + B + C) / 2;
            double RaizTriangulo = (P * (P - A) * (P - B) * (P - C));
            double Raiz = Math.Sqrt(RaizTriangulo);
            return Raiz;
        }
    }
}