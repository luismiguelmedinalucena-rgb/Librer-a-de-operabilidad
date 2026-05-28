using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria_de_operabilidad.Modelos
{
    public class FireEquipment
    {
        public int Id { get; set; }

        public string EquipmentName { get; set; }

        public string EquipmentType { get; set; }

        public string Location { get; set; }

        public bool IsOperational { get; set; }

        public DateTime RegistrationDate { get; set; }

        public FireEquipment()
        {
            RegistrationDate = DateTime.Now;
            IsOperational = true;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Equipo: {EquipmentName} | Tipo: {EquipmentType} | Ubicación: {Location} | Operativo: {IsOperational}";
        }
    }
}