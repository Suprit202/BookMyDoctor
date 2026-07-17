using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Service.DTO;
using Entity = BookMyDoctor.Repository.Entities;

namespace BookMyDoctor.Service.Mapping
{
    public class DTOMappingProfile : Profile
    {
        public DTOMappingProfile()
        {
            CreateMap<User,UserDTO>().ReverseMap();
            CreateMap<Doctor, DoctorDTO>().ReverseMap();
            CreateMap<Appointment, AppointmentDTO>().ReverseMap();
            CreateMap<DoctorLeave, DoctorLeaveDTO>().ReverseMap();
            CreateMap<Hospital, HospitalDTO>().ReverseMap();
            CreateMap<UserDesignation, UserDesignationDTO>().ReverseMap();
            CreateMap<UserHospitalMapping, UserHospitalMappingDTO>().ReverseMap();
            CreateMap<Entity.File, FileDTO>().ReverseMap();
            CreateMap<RoleLookUp, LookupDTO>().ReverseMap();
            CreateMap<StatusLookup, LookupDTO>().ReverseMap();
            CreateMap<SpecializationLookup, LookupDTO>().ReverseMap();
            CreateMap<DepartmentLookup, LookupDTO>().ReverseMap();
            CreateMap<StateLookup, LookupDTO>().ReverseMap();
            CreateMap<CountryLookup, LookupDTO>().ReverseMap();
        }
    }
}
