using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using clinicSystem.DTO.clinic;
using clinicSystem.DTO.doctor;
using clinicSystem.entity;
using entity;

namespace clinicSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
            MapDoctor();
        }
        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<ClinicDto, Clinic>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(d => d.clinicName, o => o.MapFrom(s => s.Clinic.Name));
            CreateMap<DoctorDto, Doctor>();
            CreateMap<DoctorModificationDto, Doctor>();
        }
    }
}