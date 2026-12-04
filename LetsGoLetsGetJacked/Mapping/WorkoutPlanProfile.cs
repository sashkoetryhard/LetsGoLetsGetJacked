using AutoMapper;
using LetsGoLetsGetJacked.Models;
using LetsGoLetsGetJacked.ViewModels;
namespace LetsGoLetsGetJacked.Mapping
{
    public class WorkoutPlanProfile : Profile
    {
        public WorkoutPlanProfile()
        {
            CreateMap<WorkoutPlan, WorkoutPlanViewModel>().ReverseMap();
        }
    }
}
