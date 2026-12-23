using GymDemo.ViewModels;

namespace GymDemo.Services;

public interface ITrainerService
{
    IEnumerable<TrainerViewModel> GetAllTrainers();                   // list all trainers
    TrainerDetailsViewModel? GetTrainerDetails(int id);               // null when the id doesn't exist
    bool CreateTrainer(CreateTrainerViewModel model);                 // false = email/phone already used
    UpdateTrainerViewModel? GetTrainerForUpdate(int id);              // null = not found
    bool? UpdateTrainer(int id, UpdateTrainerViewModel model);        // null = not found, false = email/phone used
    bool? DeleteTrainer(int id);                                      // null = not found, false = has sessions
}
