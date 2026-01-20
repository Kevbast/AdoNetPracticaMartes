using System;
using System.Collections.Generic;
using System.Text;

namespace AdoNetPracticaMartes.Models
{
    public class DoctoresPlantillaOut
    {
        public List<string> Datos { get; set; }
        public int SumaSalarial { get; set; }
        public int MediaSalarial { get; set; }
        public int Personas { get; set; }

        //DECLARAMOS EL CONSTRUCTOR
        public DoctoresPlantillaOut()
        {
            Datos = new List<string>();
        }

    }
}
