using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Models.CreateDTOs;
using Application.Models.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;

namespace Tests.ApplicationTests
{
    public class FoodEntryServiceTests
    {
        private readonly Mock<IFoodEntryRepository> _repositoryMock;
        private readonly FoodEntryService _service;

        public FoodEntryServiceTests()
        {
            _repositoryMock = new Mock<IFoodEntryRepository>();
            _service = new FoodEntryService(_repositoryMock.Object);
        }

        #region GetUserFoodEntriesByDateAsync

        [Fact]
        public async Task GetUserFoodEntriesByDateAsync_ShouldReturnMappedDTOs()
        {
            // Arrange
            var userId = "user-123";
            var date = new DateTime(2024, 5, 20);
            var entries = new List<FoodEntry>
            {
                new FoodEntry { Id = 1, UserId = userId, Date = date, Weight = 100, FoodId = 10, MealTypeId = 1 },
                new FoodEntry { Id = 2, UserId = userId, Date = date, Weight = 250, FoodId = 11, MealTypeId = 2 }
            };

            _repositoryMock
                .Setup(r => r.GetUserFoodEntriesByDateAsync(userId, date))
                .ReturnsAsync(entries);

            // Act
            var result = await _service.GetUserFoodEntriesByDateAsync(userId, date);

            // Assert
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
            Assert.Equal(entries[0].Id, resultList[0].Id);
            Assert.Equal(entries[0].Weight, resultList[0].Weight);
            Assert.Equal(entries[1].Id, resultList[1].Id);

            _repositoryMock.Verify(r => r.GetUserFoodEntriesByDateAsync(userId, date), Times.Once);
        }

        [Fact]
        public async Task GetUserFoodEntriesByDateAsync_WhenNoEntries_ShouldReturnEmptyCollection()
        {
            // Arrange
            var userId = "user-123";
            var date = new DateTime(2024, 5, 20);

            _repositoryMock
                .Setup(r => r.GetUserFoodEntriesByDateAsync(userId, date))
                .ReturnsAsync(new List<FoodEntry>());

            // Act
            var result = await _service.GetUserFoodEntriesByDateAsync(userId, date);

            // Assert
            Assert.Empty(result);
            _repositoryMock.Verify(r => r.GetUserFoodEntriesByDateAsync(userId, date), Times.Once);
        }

        #endregion

        #region AddFoodEntryAsync

        [Fact]
        public async Task AddFoodEntryAsync_ShouldCreateEntryAndReturnMappedDTO()
        {
            // Arrange
            var createDto = new CreateFoodEntryDTO
            {
                Date = new DateTime(2024, 5, 20),
                Weight = 150,
                FoodId = 5,
                MealTypeId = 1,
                UserId = "user-123"
            };

            var createdEntity = new FoodEntry
            {
                Id = 99, // Имитируем, что БД присвоила ID
                Date = createDto.Date,
                Weight = createDto.Weight,
                FoodId = createDto.FoodId,
                MealTypeId = createDto.MealTypeId,
                UserId = createDto.UserId
            };

            // Настраиваем мок: при добавлении возвращаем Task.CompletedTask
            _repositoryMock.Setup(r => r.AddFoodEntryAsync(It.IsAny<FoodEntry>()))
                .Callback<FoodEntry>(entry => entry.Id = 99)
                .Returns(Task.CompletedTask);

            // Настраиваем мок: при запросе по ID (который мы "присвоили") возвращаем сущность
            _repositoryMock
                .Setup(r => r.GetFoodEntryByIdAsync(99))
                .ReturnsAsync(createdEntity);

            // Act
            var result = await _service.AddFoodEntryAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(99, result.Id);
            Assert.Equal(createDto.Weight, result.Weight);
            Assert.Equal(createDto.FoodId, result.FoodId);

            // Проверяем, что репозиторий вызывался с правильными данными
            _repositoryMock.Verify(r => r.AddFoodEntryAsync(It.Is<FoodEntry>(e =>
                e.UserId == createDto.UserId &&
                e.Weight == createDto.Weight &&
                e.FoodId == createDto.FoodId &&
                e.MealTypeId == createDto.MealTypeId &&
                e.Date == createDto.Date
            )), Times.Once);

            _repositoryMock.Verify(r => r.GetFoodEntryByIdAsync(99), Times.Once);
        }

        #endregion

        #region DeleteFoodEntryAsync

        [Fact]
        public async Task DeleteFoodEntryAsync_ShouldCallRepositoryDelete()
        {
            // Arrange
            var entryId = 42;

            _repositoryMock
                .Setup(r => r.DeleteFoodEntryAsync(entryId))
                .Returns(Task.CompletedTask);

            // Act
            await _service.DeleteFoodEntryAsync(entryId);

            // Assert
            _repositoryMock.Verify(r => r.DeleteFoodEntryAsync(entryId), Times.Once);
        }

        #endregion
    }
}