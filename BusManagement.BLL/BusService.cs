using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusManagement.DAL;
using BusManagement.Entity;

namespace BusManagement.BLL
{
    public class BusService
    {
        BusRepository repo = new BusRepository();

        // CREATE
        public void AddBus(Bus bus)
        {
            ValidateBus(bus);
            repo.AddBus(bus);
        }

        // READ
        public DataTable GetAllBuses()
        {
            return repo.GetAllBuses();
        }

        // UPDATE
        public void UpdateBus(Bus bus)
        {
            if (bus.BusId <= 0)
                throw new Exception("Invalid Bus Selected");

            ValidateBus(bus);
            repo.UpdateBus(bus);
        }

        // DELETE
        public void DeleteBus(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Bus Selected");

            repo.DeleteBus(id);
        }

        // COMMON VALIDATION (OOP concept)
        private void ValidateBus(Bus bus)
        {
            if (string.IsNullOrEmpty(bus.BusNumber))
                throw new Exception("Bus Number Required");

            if (bus.Capacity <= 0)
                throw new Exception("Capacity must be greater than 0");

            if (string.IsNullOrEmpty(bus.BusType))
                throw new Exception("Bus Type Required");
        }
    }
}
