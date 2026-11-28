using System;
using System.Threading;
using System.Threading.Tasks;
using BusinessLedger.Application.BusinessRecords.Commands.Delete;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;
using FluentAssertions;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BusinessLedger.Application.Tests.BusinessRecords.Commands.Delete;

[TestSubject(typeof(DeleteBusinessRecordCommandHandler))]
public class DeleteBusinessRecordCommandHandlerTest
{
    private readonly Mock<IBusinessRecordsRepository> _repositoryMock = new();
    private readonly Mock<ILedgerAuthorizationService> _authorizationMock = new();
    private readonly DeleteBusinessRecordCommandHandler _handler;

    public DeleteBusinessRecordCommandHandlerTest()
    {
        var userContext = new Mock<IUserContext>();
        userContext.Setup(x => x.GetCurrentUser()).Returns(new CurrentUser("user1-id", "user1@example.com", [UserRoles.User], null));
        _handler = new DeleteBusinessRecordCommandHandler(new Mock<ILogger<DeleteBusinessRecordCommandHandler>>().Object, userContext.Object, _repositoryMock.Object, _authorizationMock.Object);
    }

    [Fact]
    public async Task Handle_ForOwnRecord_SoftDeletesInsteadOfRemoving()
    {
        var record = new BusinessRecord { BusinessRecordId = Guid.NewGuid(), OwnerId = "user1-id", Name = "Truck 1", IsActive = true };
        _repositoryMock.Setup(x => x.GetByIdAsync(record.BusinessRecordId)).ReturnsAsync(record);
        _authorizationMock.Setup(x => x.CanAccess("user1-id")).Returns(true);

        await _handler.Handle(new DeleteBusinessRecordCommand(record.BusinessRecordId), CancellationToken.None);

        record.IsActive.Should().BeFalse();
        record.UpdatedBy.Should().Be("user1@example.com");
        _repositoryMock.Verify(x => x.SaveChanges(), Times.Once);
        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<BusinessRecord>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ForRecordOfAnotherUser_ThrowsNotFound()
    {
        var record = new BusinessRecord { BusinessRecordId = Guid.NewGuid(), OwnerId = "user2-id", IsActive = true };
        _repositoryMock.Setup(x => x.GetByIdAsync(record.BusinessRecordId)).ReturnsAsync(record);
        _authorizationMock.Setup(x => x.CanAccess("user2-id")).Returns(false);

        var act = () => _handler.Handle(new DeleteBusinessRecordCommand(record.BusinessRecordId), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        record.IsActive.Should().BeTrue();
    }
}
