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
            CreateMap<WorkoutPlanExercise, WorkoutPlanExerciseViewModel>()
                .ForMember(em => em.ExerciseName, mf => mf.MapFrom(en => en.Exercise.Name));
        }
    }
}
