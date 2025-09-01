using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using Ambev.DeveloperEvaluation.Unit.Domain.Specifications.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Specifications
{
    public class ActiveUserSpecificationTests
    {
        [Fact]
        public void ActiveUserSpecification_ShouldBeConfiguredCorrectly()
        {
            // Arrange
            var specification = new ActiveUserSpecification();

            // Act & Assert
            specification.Criteria.Should().NotBeNull();
            specification.Includes.Should().BeEmpty();
            specification.OrderBy.Should().NotBeNull();
            specification.IsPagingEnabled.Should().BeFalse();
        }

        [Fact]
        public void ActiveUserSpecification_ShouldFilterActiveUsers()
        {
            // Arrange
            var specification = new ActiveUserSpecification();
            var activeUser = ActiveUserSpecificationTestData.GenerateUser(UserStatus.Active);
            var inactiveUser = ActiveUserSpecificationTestData.GenerateUser(UserStatus.Inactive);

            // Act
            var activeUserResult = specification.Criteria!.Compile()(activeUser);
            var inactiveUserResult = specification.Criteria!.Compile()(inactiveUser);

            // Assert
            activeUserResult.Should().BeTrue();
            inactiveUserResult.Should().BeFalse();
        }
    }
}
