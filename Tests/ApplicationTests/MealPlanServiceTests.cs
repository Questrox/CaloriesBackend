using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Models.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;

namespace Tests.ApplicationTests
{
    public class MealPlanServiceTests
    {
        private readonly Mock<IMealPlanRepository> _repositoryMock;
        private readonly MealPlanService _service;

        public MealPlanServiceTests()
        {
            _repositoryMock = new Mock<IMealPlanRepository>();
            _service = new MealPlanService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetMealPlansAsync_ShouldReturnMappedDTOs()
        {
            // Arrange
            var plans = new List<MealPlan>
            {
                new MealPlan { Id = 1, Title = "План на массу" },
                new MealPlan { Id = 2, Title = "План на сушку" }
            };

            _repositoryMock
                .Setup(r => r.GetMealPlansAsync())
                .ReturnsAsync(plans);

            // Act
            var result = await _service.GetMealPlansAsync();

            // Assert
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);

            Assert.Equal(plans[0].Id, resultList[0].Id);
            Assert.Equal(plans[0].Title, resultList[0].Title);

            Assert.Equal(plans[1].Id, resultList[1].Id);
            Assert.Equal(plans[1].Title, resultList[1].Title);

            _repositoryMock.Verify(r => r.GetMealPlansAsync(), Times.Once);
        }

        [Fact]
        public async Task GetMealPlansAsync_WhenNoPlans_ShouldReturnEmptyCollection()
        {
            // Arrange
            _repositoryMock
                .Setup(r => r.GetMealPlansAsync())
                .ReturnsAsync(new List<MealPlan>());

            // Act
            var result = await _service.GetMealPlansAsync();

            // Assert
            Assert.Empty(result);
            _repositoryMock.Verify(r => r.GetMealPlansAsync(), Times.Once);
        }

        [Fact]
        public async Task GetMealPlanAsync_ShouldReturnMappedDTO()
        {
            // Arrange
            var planId = 5;
            var plan = new MealPlan
            {
                Id = planId,
                Title = "Сбалансированное питание",
            };

            _repositoryMock
                .Setup(r => r.GetMealPlanAsync(planId))
                .ReturnsAsync(plan);

            // Act
            var result = await _service.GetMealPlanAsync(planId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(plan.Id, result.Id);
            Assert.Equal(plan.Title, result.Title);

            _repositoryMock.Verify(r => r.GetMealPlanAsync(planId), Times.Once);
        }
    }
}