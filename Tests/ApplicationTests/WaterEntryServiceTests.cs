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
    public class WaterEntryServiceTests
    {
        private readonly Mock<IWaterEntryRepository> _repositoryMock;
        private readonly WaterEntryService _service;

        public WaterEntryServiceTests()
        {
            _repositoryMock = new Mock<IWaterEntryRepository>();
            _service = new WaterEntryService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetUserWaterEntriesByDateAsync_ShouldReturnMappedDTOs()
        {
            // Arrange
            var userId = "user-123";
            var date = new DateTime(2024, 5, 20);
            var entries = new List<WaterEntry>
            {
                new WaterEntry { Id = 1, UserId = userId, Date = date, Amount = 250 },
                new WaterEntry { Id = 2, UserId = userId, Date = date, Amount = 500 }
            };

            _repositoryMock
                .Setup(r => r.GetUserWaterEntriesByDateAsync(userId, date))
                .ReturnsAsync(entries);

            // Act
            var result = await _service.GetUserWaterEntriesByDateAsync(userId, date);

            // Assert
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);

            Assert.Equal(entries[0].Id, resultList[0].Id);
            Assert.Equal(entries[0].Amount, resultList[0].Amount);
            Assert.Equal(entries[0].Date, resultList[0].Date);

            Assert.Equal(entries[1].Id, resultList[1].Id);
            Assert.Equal(entries[1].Amount, resultList[1].Amount);

            _repositoryMock.Verify(r => r.GetUserWaterEntriesByDateAsync(userId, date), Times.Once);
        }

        [Fact]
        public async Task GetUserWaterEntriesByDateAsync_WhenNoEntries_ShouldReturnEmptyCollection()
        {
            // Arrange
            var userId = "user-123";
            var date = new DateTime(2024, 5, 20);

            _repositoryMock
                .Setup(r => r.GetUserWaterEntriesByDateAsync(userId, date))
                .ReturnsAsync(new List<WaterEntry>());

            // Act
            var result = await _service.GetUserWaterEntriesByDateAsync(userId, date);

            // Assert
            Assert.Empty(result);
            _repositoryMock.Verify(r => r.GetUserWaterEntriesByDateAsync(userId, date), Times.Once);
        }

        [Fact]
        public async Task AddWaterEntryAsync_ShouldCreateEntityAndReturnMappedDTO()
        {
            // Arrange
            var createDto = new CreateWaterEntryDTO
            {
                Date = new DateTime(2024, 5, 20),
                Amount = 300,
                UserId = "user-123"
            };

            _repositoryMock
                .Setup(r => r.AddWaterEntryAsync(It.IsAny<WaterEntry>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.AddWaterEntryAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createDto.Date, result.Date);
            Assert.Equal(createDto.Amount, result.Amount);
            Assert.Equal(createDto.UserId, result.UserId);

            // Проверяем, что в репозиторий ушла сущность с правильными данными
            _repositoryMock.Verify(r => r.AddWaterEntryAsync(It.Is<WaterEntry>(w =>
                w.Date == createDto.Date &&
                w.Amount == createDto.Amount &&
                w.UserId == createDto.UserId
            )), Times.Once);
        }

        [Fact]
        public async Task DeleteFoodEntryAsync_ShouldCallRepositoryDelete()
        {
            // Arrange
            var entryId = 42;

            _repositoryMock
                .Setup(r => r.DeleteWaterEntryAsync(entryId))
                .Returns(Task.CompletedTask);

            // Act
            await _service.DeleteWaterEntryAsync(entryId);

            // Assert
            _repositoryMock.Verify(r => r.DeleteWaterEntryAsync(entryId), Times.Once);
        }
    }
}