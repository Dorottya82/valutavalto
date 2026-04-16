using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace converter
{
    internal class Class1
    {
        public double FtoE(double f)
        {
            return f * 0.0027;
        }

        public double FtoD(double f)
        {
            return f * 0.0032;
        }

        public double EtoF(double e)
        {
            return e * 364.47;
        }

        public double EtoD(double e)
        {
            return e * 1.18;
        }

        public double DtoF(double d)
        {
            return d * 309.35 ;
        }

        public double DtoE(double d)
        {
            return d * 0.85;
        }



    }
}
