using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using BusinessLedger.Application.Transactions.Commands.Create;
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

namespace BusinessLedger.Application.Tests.Transactions.Commands.Create;

[TestSubject(typeof(CreateTransactionCommandHandler))]
public class CreateTransactionCommandHandlerTest
{
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IUserContext> _userContextMock = new();
    private readonly Mock<ITransactionsRepository> _repositoryMock = new();
    private readonly Mock<IBusinessRecordsRepository> _recordsRepositoryMock = new();
    private readonly Mock<IDropDownCategoryRepository> _categoryRepositoryMock = new();
    private readonly Mock<ILedgerAuthorizationService> _authorizationMock = new();
    private readonly CreateTransactionCommandHandler _handler;

    private readonly DropDownDetail _moneyIn = new() { DropDownDetailId = Guid.NewGuid(), Code = TransactionTypeCodes.MoneyIn, DisplayValue = "Money In", IsActive = true };
    private readonly DropDownDetail _moneyOut = new() { DropDownDetailId = Guid.NewGuid(), Code = TransactionTypeCodes.MoneyOut, DisplayValue = "Money Out", IsActive = true };
    private readonly DropDownDetail _gas;
    private readonly DropDownDetail _paid = new() { DropDownDetailId = Guid.NewGuid(), Code = "PAID", DisplayValue = "Paid", IsActive = true };

    public CreateTransactionCommandHandlerTest()
    {
        _gas = new DropDownDetail { DropDownDetailId = Guid.NewGuid(), Code = "GAS", DisplayValue = "Gas", ParentDropDownDetailId = _moneyOut.DropDownDetailId, IsActive = true };

        SetupCategory(DropDownCategoryValues.TransactionType, _moneyIn, _moneyOut);
        SetupCategory(DropDownCategoryValues.TransactionCategory, _gas);
        SetupCategory(DropDownCategoryValues.TransactionStatus, _paid);

        _userContextMock.Setup(x => x.GetCurrentUser()).Returns(new CurrentUser("admin-id", "admin@example.com", [UserRoles.SuperAdmin], null));
        _mapperMock.Setup(x => x.Map<Transaction>(It.IsAny<CreateTransactionCommand>())).Returns(() => new Transaction());

        _handler = new CreateTransactionCommandHandler(
            new Mock<ILogger<CreateTransactionCommandHandler>>().Object,
            _mapperMock.Object,
            _userContextMock.Object,
            _repositoryMock.Object,
            _recordsRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _authorizationMock.Object);
    }

    private void SetupCategory(string value, params DropDownDetail[] details)
        => _categoryRepositoryMock.Setup(x => x.GetByValueAsync(value))
            .ReturnsAsync(new BusinessLedger.Domain.Entities.DropDownCategory { Value = value, IsActive = true, DropDownDetails = new List<DropDownDetail>(details) });

    private CreateTransactionCommand Command(Guid typeId, Guid? businessRecordId = null) => new()
    {
        TransactionTypeId = typeId,
        TransactionCategoryId = _gas.DropDownDetailId,
        TransactionStatusId = _paid.DropDownDetailId,
        Amount = 10000,
        TransactionDate = new DateOnly(2026, 11, 3),
        BusinessRecordId = businessRecordId
    };

    [Fact]
    public async Task Handle_ForRecordOfAnotherUser_StoresTheRecordOwnerAsOwner()
    {
        // Arrange: a SuperAdmin records an expense under user1's truck
        var record = new BusinessRecord { BusinessRecordId = Guid.NewGuid(), OwnerId = "user1-id", Name = "Truck 1", IsActive = true };
        _recordsRepositoryMock.Setup(x => x.GetByIdAsync(record.BusinessRecordId)).ReturnsAsync(record);
        _authorizationMock.Setup(x => x.CanAccess("user1-id")).Returns(true);
        Transaction? saved = null;
        _repositoryMock.Setup(x => x.CreateAsync(It.IsAny<Transaction>())).Callback<Transaction>(t => saved = t).ReturnsAsync(Guid.NewGuid());

        // Act
        await _handler.Handle(Command(_moneyOut.DropDownDetailId, record.BusinessRecordId), CancellationToken.None);

        // Assert
        saved!.OwnerId.Should().Be("user1-id");
        saved.CreatedBy.Should().Be("admin@example.com");
    }

    [Fact]
    public async Task Handle_ForGeneralTransaction_StoresTheCallerAsOwner()
    {
        Transaction? saved = null;
        _repositoryMock.Setup(x => x.CreateAsync(It.IsAny<Transaction>())).Callback<Transaction>(t => saved = t).ReturnsAsync(Guid.NewGuid());

        await _handler.Handle(Command(_moneyOut.DropDownDetailId), CancellationToken.None);

        saved!.OwnerId.Should().Be("admin-id");
        saved.BusinessRecordId.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ForCategoryOfTheOtherType_ThrowsBadRequest()
    {
        // Gas is a Money Out category
        var act = () => _handler.Handle(Command(_moneyIn.DropDownDetailId), CancellationToken.None);

        await act.Should().ThrowAsync<BadRequestException>();
        _repositoryMock.Verify(x => x.CreateAsync(It.IsAny<Transaction>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ForRecordTheCallerCannotAccess_ThrowsNotFound()
    {
        var record = new BusinessRecord { BusinessRecordId = Guid.NewGuid(), OwnerId = "user2-id", IsActive = true };
        _recordsRepositoryMock.Setup(x => x.GetByIdAsync(record.BusinessRecordId)).ReturnsAsync(record);
        _authorizationMock.Setup(x => x.CanAccess("user2-id")).Returns(false);

        var act = () => _handler.Handle(Command(_moneyOut.DropDownDetailId, record.BusinessRecordId), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _repositoryMock.Verify(x => x.CreateAsync(It.IsAny<Transaction>()), Times.Never);
    }
}
