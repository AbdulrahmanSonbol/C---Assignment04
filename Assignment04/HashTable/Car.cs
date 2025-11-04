using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04.HashTable
{
    internal class Car
    {
        #region Atrribute

        public int Code { get; set; }
        public string? Modle { get; set; }
        public decimal? Speed { get; set; }

        #endregion

        #region Para const 

        public Car(int code, string modle, decimal speed)
        {
            Code = code;
            Modle = modle;
            Speed = speed;     
        }
        #endregion

        #region override

        public override string ToString()
        {
            return $"Code: {Code}\tModle: {Modle}\tSpeed: {Speed}";
        }


        #endregion

    }
}
