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
    public class FoodServiceTests
    {
        private readonly Mock<IFoodRepository> _repositoryMock;
        private readonly FoodService _service;

        public FoodServiceTests()
        {
            _repositoryMock = new Mock<IFoodRepository>();
            _service = new FoodService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetAllFoodsForUserAsync_ShouldReturnMappedDTOs()
        {
            // Arrange
            var userId = "user-123";
            var foods = new List<Food>
            {
                new Food { Id = 1, Name = "Яблоко", EngName = "apple", Calories = 52, Protein = 0.3, Fat = 0.2, Carbs = 14, UserId = userId },
                new Food { Id = 2, Name = "Курица", EngName = "chicken", Calories = 165, Protein = 31, Fat = 3.6, Carbs = 0, UserId = userId }
            };

            _repositoryMock
                .Setup(r => r.GetAllFoodsForUserAsync(userId))
                .ReturnsAsync(foods);

            // Act
            var result = await _service.GetAllFoodsForUserAsync(userId);

            // Assert
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);

            Assert.Equal(foods[0].Id, resultList[0].Id);
            Assert.Equal(foods[0].Name, resultList[0].Name);
            Assert.Equal(foods[0].Calories, resultList[0].Calories);

            Assert.Equal(foods[1].Id, resultList[1].Id);
            Assert.Equal(foods[1].Name, resultList[1].Name);
            Assert.Equal(foods[1].Calories, resultList[1].Calories);

            _repositoryMock.Verify(r => r.GetAllFoodsForUserAsync(userId), Times.Once);
        }

        [Fact]
        public async Task GetAllFoodsForUserAsync_WhenNoFoods_ShouldReturnEmptyCollection()
        {
            // Arrange
            var userId = "user-123";

            _repositoryMock
                .Setup(r => r.GetAllFoodsForUserAsync(userId))
                .ReturnsAsync(new List<Food>());

            // Act
            var result = await _service.GetAllFoodsForUserAsync(userId);

            // Assert
            Assert.Empty(result);
            _repositoryMock.Verify(r => r.GetAllFoodsForUserAsync(userId), Times.Once);
        }

        [Fact]
        public async Task AddFoodAsync_ShouldCreateEntityAndReturnMappedDTO()
        {
            // Arrange
            var createDto = new CreateFoodDTO
            {
                Name = "Банан",
                EngName = "banana",
                Calories = 89,
                Protein = 1.1,
                Fat = 0.3,
                Carbs = 22.8,
                UserId = "user-123"
            };

            // Ппри добавлении возвращаем Task.CompletedTask
            _repositoryMock
                .Setup(r => r.AddFoodAsync(It.IsAny<Food>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.AddFoodAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createDto.Name, result.Name);
            Assert.Equal(createDto.EngName, result.EngName);
            Assert.Equal(createDto.Calories, result.Calories);
            Assert.Equal(createDto.Protein, result.Protein);
            Assert.Equal(createDto.Fat, result.Fat);
            Assert.Equal(createDto.Carbs, result.Carbs);

            // Проверяем, что в репозиторий ушла сущность с правильными данными
            _repositoryMock.Verify(r => r.AddFoodAsync(It.Is<Food>(f =>
                f.Name == createDto.Name &&
                f.EngName == createDto.EngName &&
                f.Calories == createDto.Calories &&
                f.Protein == createDto.Protein &&
                f.Fat == createDto.Fat &&
                f.Carbs == createDto.Carbs &&
                f.UserId == createDto.UserId
            )), Times.Once);
        }

        [Fact]
        public async Task AddFoodAsync_ShouldMapEntityToDTOCorrectly()
        {
            // Arrange
            var createDto = new CreateFoodDTO
            {
                Name = "Овсянка",
                EngName = "oatmeal",
                Calories = 68,
                Protein = 2.4,
                Fat = 1.4,
                Carbs = 12,
                UserId = "user-456"
            };

            // Захватываем сущность, которую сервис передаст в репозиторий, чтобы потом проверить, как из нее создался DTO
            Food capturedEntity = null;
            _repositoryMock
                .Setup(r => r.AddFoodAsync(It.IsAny<Food>()))
                .Callback<Food>(f => capturedEntity = f)
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.AddFoodAsync(createDto);

            // Assert
            Assert.NotNull(capturedEntity);
            Assert.NotNull(result);

            // Проверяем, что DTO создан именно из capturedEntitys
            Assert.Equal(capturedEntity.Name, result.Name);
            Assert.Equal(capturedEntity.Calories, result.Calories);
        }
    }
}