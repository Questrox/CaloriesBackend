using Application.Models;
using Application.Models.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

/// <summary>
/// Сервис для управления пользователями
/// </summary>
public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly IDictionariesRepository _dictionariesRepository;

    public UserService(IUserRepository userRepository, IDictionariesRepository dictionariesRepository)
    {
        _userRepository = userRepository;
        _dictionariesRepository = dictionariesRepository;
    }
    /// <summary>
    /// Получает пользователя по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор пользователя</param>
    /// <returns>Пользователь или null, если не найден</returns>
    public async Task<UserDTO?> GetUserByIdAsync(string id)
    {
        var user = await _userRepository.GetUserByIdAsync(id);
        if (user == null)
            return null;
        return new UserDTO(user);
    }
    /// <summary>
    /// Обновляет данные пользователя
    /// </summary>
    /// <param name="userDTO">Обновляемый пользователь</param>
    /// <returns>Обновленный пользователь или null, если не найден</returns>
    public async Task<UserDTO?> UpdateUserAsync(UserDTO userDTO)
    {
        var existingUser = await _userRepository.GetUserByIdAsync(userDTO.Id);

        existingUser.FullName = userDTO.FullName;
        existingUser.MealPlanId = userDTO.MealPlanId;
        existingUser.MealPlanStart = userDTO.MealPlanStart;

        await _userRepository.UpdateUserAsync(existingUser);

        return new UserDTO(existingUser); // Возвращаем обновленный объект
    }
    public async Task<UserDTO?> UpdateCalorieProfileAsync(string userId, UpdateCalorieProfileDTO dto)
    {
        var user = await _userRepository.GetUserByIdAsync(userId);

        if (user == null)
            return null;

        // Проверка входных данных
        if (dto.BirthDate.Date > DateTime.Today)
            throw new ArgumentException("Дата рождения не может быть в будущем.");

        if (dto.Height <= 0)
            throw new ArgumentException("Рост должен быть больше нуля.");

        if (dto.Weight <= 0)
            throw new ArgumentException("Вес должен быть больше нуля.");

        // Получаем выбранные справочники
        var activityLevel =
            await _dictionariesRepository.GetActivityLevelByIdAsync(dto.ActivityLevelId);

        var gender = await _dictionariesRepository.GetGenderByIdAsync(dto.GenderId);

        var weightGoal = await _dictionariesRepository.GetWeightGoalByIdAsync(dto.WeightGoalId);

        if (activityLevel == null)
            throw new ArgumentException("Уровень активности не найден.");

        if (gender == null)
            throw new ArgumentException("Пол не найден.");

        if (weightGoal == null)
            throw new ArgumentException("Цель не найдена.");

        int age = CalculateAge(dto.BirthDate);

        // Рассчитываем основной обмен веществ
        double bmr = gender.Id switch
        {
            (int)GenderEnum.Male =>
                10 * (double)dto.Weight +
                6.25 * dto.Height -
                5 * age + 5,

            (int)GenderEnum.Female =>
                10 * (double)dto.Weight +
                6.25 * dto.Height -
                5 * age - 161,

            _ => throw new ArgumentException("Некорректный пол.")
        };

        // Физическая активность
        double tdee = bmr * activityLevel.Coefficient;

        // Поправка на цель
        double calorieGoal = weightGoal.Id switch
        {
            (int)WeightGoalEnum.Loss => tdee - 500,

            (int)WeightGoalEnum.Maintain => tdee,

            (int)WeightGoalEnum.Gain => tdee + 300,

            _ => throw new ArgumentException("Некорректная цель.")
        };

        int calculatedCalories = (int)Math.Round(calorieGoal);

        // Обновляем параметры пользователя
        user.BirthDate = dto.BirthDate;
        user.Height = dto.Height;
        user.Weight = dto.Weight;

        user.WeightGoalId = dto.WeightGoalId;
        user.ActivityLevelId = dto.ActivityLevelId;
        user.GenderId = dto.GenderId;

        user.WeightGoal = weightGoal;
        user.ActivityLevel = activityLevel;
        user.Gender = gender;

        user.CalorieGoal = calculatedCalories;

        await _userRepository.UpdateUserAsync(user);

        return new UserDTO(user);
    }

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;

        int age = today.Year - birthDate.Year;

        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
    }
    public async Task<UserDTO?> GetCurrentUserAsync(string userId)
    {
        var result = await _userRepository.GetUserByIdAsync(userId);

        return new UserDTO(result);
    }
}
