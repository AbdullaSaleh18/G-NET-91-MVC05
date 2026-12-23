using System.ComponentModel.DataAnnotations;

namespace GymDemo.Models;

// Values match the dropdown in your Trainer pages (0 = General Fitness, 1..6 = the rest)
public enum Specialty
{
    [Display(Name = "General Fitness")]  GeneralFitness = 0,
    [Display(Name = "Strength Training")] StrengthTraining = 1,
    Yoga = 2,
    Pilates = 3,
    CrossFit = 4,
    Boxing = 5,
    Cardio = 6
}
