using AutoMapper;
using GymDemo.Models;
using GymDemo.Repositories;
using GymDemo.ViewModels;

namespace GymDemo.Services;

// Trainer Management business rules live HERE (not in the controller, not in the repository).
public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
    {
        _trainerRepository = trainerRepository;
        _mapper = mapper;
    }

    // ---- Viewing ----
    public IEnumerable<TrainerViewModel> GetAllTrainers()
        => _mapper.Map<IEnumerable<TrainerViewModel>>(_trainerRepository.GetAll());

    public TrainerDetailsViewModel? GetTrainerDetails(int id)
    {
        var trainer = _trainerRepository.GetById(id);
        return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);   // missing id -> nothing returned
    }

    // ---- Creating ----
    // (the "at least 16 years old" rule is checked by CreateTrainerViewModel.Validate -> ModelState)
    public bool CreateTrainer(CreateTrainerViewModel model)
    {
        if (_trainerRepository.EmailExists(model.Email)) return false;   // email unique across all trainers
        if (_trainerRepository.PhoneExists(model.Phone)) return false;   // phone unique across all trainers

        var trainer = _mapper.Map<Trainer>(model);
        trainer.HireDate  = DateOnly.FromDateTime(DateTime.Today);       // set automatically
        trainer.CreatedAt = DateTime.UtcNow;
        _trainerRepository.Add(trainer);
        return true;
    }

    // ---- Updating ----
    public UpdateTrainerViewModel? GetTrainerForUpdate(int id)
    {
        var trainer = _trainerRepository.GetById(id);
        return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
    }

    public bool? UpdateTrainer(int id, UpdateTrainerViewModel model)
    {
        var trainer = _trainerRepository.GetById(id);                    // the trainer must exist
        if (trainer is null) return null;

        if (_trainerRepository.EmailExists(model.Email, excludeId: id) ||    // unique, ignoring myself
            _trainerRepository.PhoneExists(model.Phone, excludeId: id))
            return false;

        _mapper.Map(model, trainer);                                     // onto the EXISTING entity
        trainer.UpdatedAt = DateTime.UtcNow;                             // set automatically on every update
        _trainerRepository.Update(trainer);
        return true;
    }

    // ---- Deleting ----
    public bool? DeleteTrainer(int id)
    {
        var trainer = _trainerRepository.GetById(id);                    // the trainer must exist
        if (trainer is null) return null;

        if (trainer.Sessions.Any()) return false;                        // any session, past or future -> refused

        _trainerRepository.Delete(trainer);
        return true;
    }
}
