using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria_de_operabilidad.Utilidades;
using Libreria_de_operabilidad.Modelos;

namespace Libreria_de_operabilidad.Servicios
{
    public class OperabilityService
    {
        private readonly List<FireEquipment> equipments;
        private readonly List<OperabilityTest> tests;
        public OperabilityService()
        {
            equipments = new List<FireEquipment>();
            tests = new List<OperabilityTest>();
        }
        public void AddEquipment(FireEquipment equipment)
        {
            if (!EquipmentValidator.ValidateEquipment(equipment))
            {
                throw new Exception("Datos del equipo inválidos.");
            }

            equipments.Add(equipment);
        }
        public List<FireEquipment> GetEquipments()
        {
            return equipments;
        }
        public FireEquipment GetEquipmentById(int id)
        {
            return equipments.FirstOrDefault(e => e.Id == id);
        }
        public void RegisterTest(OperabilityTest test)
        {
            FireEquipment equipment = GetEquipmentById(test.EquipmentId);

            if (equipment == null)
            {
                throw new Exception("Equipo no encontrado.");
            }

            equipment.IsOperational = test.Passed;

            tests.Add(test);
        }
        public List<OperabilityTest> GetTests()
        {
            return tests;
        }
        public List<FireEquipment> GetApprovedEquipments()
        {
            return equipments.Where(e => e.IsOperational).ToList();
        }
        public List<FireEquipment> GetRejectedEquipments()
        {
            return equipments.Where(e => !e.IsOperational).ToList();
        }
        public void ShowTestResults()
        {
            foreach (var test in tests)
            {
                Console.WriteLine(
                    $"Prueba #{test.TestId} | " +
                    $"Equipo ID: {test.EquipmentId} | " +
                    $"Inspector: {test.InspectorName} | " +
                    $"Resultado: {test.GetResult()}"
                );
            }
        }
    }
}
