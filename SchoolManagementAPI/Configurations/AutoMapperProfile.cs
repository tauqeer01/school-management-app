using AutoMapper;
using SchoolManagementAPI.DTOs;
using SchoolManagementAPI.Models;

namespace SchoolManagementAPI.Configurations
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Student mappings
            CreateMap<Student, StudentResponse>()
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name));

            CreateMap<CreateStudentRequest, Student>();
            CreateMap<UpdateStudentRequest, Student>();

            // Teacher mappings
            CreateMap<Teacher, TeacherResponse>();
            CreateMap<CreateTeacherRequest, Teacher>();
            CreateMap<UpdateTeacherRequest, Teacher>();

            // Class mappings
            CreateMap<Class, ClassResponse>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.Name));

            CreateMap<CreateClassRequest, Class>();
            CreateMap<UpdateClassRequest, Class>();

            // Attendance mappings
            CreateMap<Attendance, AttendanceResponse>()
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name))
                .ForMember(dest => dest.RollNumber, opt => opt.MapFrom(src => src.Student.RollNumber));

            // Timetable mappings
            CreateMap<Timetable, TimetableResponse>()
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.Name));

            CreateMap<CreateTimetableRequest, Timetable>();
            CreateMap<UpdateTimetableRequest, Timetable>();

            // ApplicationUser mappings
            CreateMap<ApplicationUser, AuthResponse>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));
        }
    }
}
