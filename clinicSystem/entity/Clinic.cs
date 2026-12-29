using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.entity;

namespace entity
{
    public class Clinic : BaseEntity
    {
        public string Name { get; set; }
        public string Specialty { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<Doctor> doctors { get; set; }
    }
}