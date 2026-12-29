using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.entity.Enums;
using entity;

namespace clinicSystem.entity
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DoctorTitle Title { get; set; }
        public decimal yearsOfExperience { get; set; }

        public int clinicId { get; set; }
        [NotMapped]
        public Clinic _clinic { get; set; }
    }
}