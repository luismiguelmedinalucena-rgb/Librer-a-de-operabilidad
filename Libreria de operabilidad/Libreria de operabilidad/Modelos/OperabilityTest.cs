using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria_de_operabilidad.Modelos
{
    public class OperabilityTest
    {
        public int TestId { get; set; }

        public int EquipmentId { get; set; }

        public string InspectorName { get; set; }

        public DateTime TestDate { get; set; }

        public bool Passed { get; set; }

        public string Observations { get; set; }

        public OperabilityTest()
        {
            TestDate = DateTime.Now;
        }

        public string GetResult()
        {
            return Passed ? "APROBADO" : "RECHAZADO";
        }
    }
}