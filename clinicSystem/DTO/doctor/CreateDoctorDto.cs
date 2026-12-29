using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.entity.Enums;

namespace clinicSystem.DTO.doctor
{
    public class DoctorModificationDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DoctorTitle Title { get; set; }
        public decimal yearsOfExperience { get; set; }
        public int clinicId { get; set; }
    }
}