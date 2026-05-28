
using Libreria_de_operabilidad.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria_de_operabilidad.Utilidades
{
    public static class EquipmentValidator
    {
        public static bool ValidateEquipment(FireEquipment equipment)
        {
            if (equipment == null)
                return false;

            if (string.IsNullOrWhiteSpace(equipment.EquipmentName))
                return false;

            if (string.IsNullOrWhiteSpace(equipment.EquipmentType))
                return false;

            if (string.IsNullOrWhiteSpace(equipment.Location))
                return false;

            return true;
        }
    }
}