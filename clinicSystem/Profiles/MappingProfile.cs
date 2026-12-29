using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using clinicSystem.DTO.clinic;
using entity;

namespace clinicSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
        }
        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<ClinicDto, Clinic>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

        }
    }
}