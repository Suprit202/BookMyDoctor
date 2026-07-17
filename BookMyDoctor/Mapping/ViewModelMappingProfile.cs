using AutoMapper;
using BookMyDoctor.Models;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.DTOs;

namespace BookMyDoctor.Mapping
{
    public class ViewModelMappingProfile : Profile
    {
        public ViewModelMappingProfile()
        {
            CreateMap<UserDTO, UserViewModel>().ReverseMap();
            CreateMap<BookingRequestViewModel, BookingRequestDTO>().ReverseMap();
            CreateMap<DashboardAppointmentDTO, DashboardAppointmentViewModel>().ReverseMap();
            CreateMap<SlotAvailabilityViewModel, SlotAvailabilityDTO>().ReverseMap();
            CreateMap<DoctorBookingViewModel,DoctorBookingDTO>().ReverseMap();
        }
    }
}
