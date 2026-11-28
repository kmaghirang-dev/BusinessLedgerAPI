using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using BusinessLedger.Application.DropDownCategory.Commands.Toggle;
using BusinessLedger.Application.DropDownCategory.Commands.Update;
using BusinessLedger.Application.DropDownDetails.Commands.Create;
using BusinessLedger.Application.DropDownDetails.Commands.DeleteById;
using BusinessLedger.Application.DropDownDetails.Commands.Toggle;
using BusinessLedger.Application.DropDownDetails.Commands.Update;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BusinessLedger.Application.Tests.DropDownDetails;

// Report calculations read the TransactionType / FinancialEffect codes and the ledger looks its lists up by name,
// so those are locked; dependent lists need a parent value from their parent list.
public class DropDownSystemLockTest
{
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IDropDownCategoryRepository> _categoryRepositoryMock = new();
    private readonly Mock<IDropDownDetailsRepository> _detailsRepositoryMock = new();

    private Domain.Entities.DropDownCategory Category(string value, Guid? parentId = null, params DropDownDetail[] details)
    {
        var category = new Domain.Entities.DropDownCategory { DropDownCategoryId = Guid.NewGuid(), Value = value, ParentDropDownCategoryId = parentId, IsActive = true, DropDownDetails = new List<DropDownDetail>(details) };
        _categoryRepositoryMock.Setup(x => x.GetByIdAsync(category.DropDownCategoryId)).ReturnsAsync(category);
        return category;
    }

    [Fact]
    public async Task UpdateDetail_ChangingTheCodeOfATransactionType_ThrowsBadRequest()
    {
        var moneyIn = new DropDownDetail { DropDownDetailId = Guid.NewGuid(), Code = TransactionTypeCodes.MoneyIn, DisplayValue = "Money In" };
        var category = Category(DropDownCategoryValues.TransactionType, null, moneyIn);
        var handler = new UpdateDropDownDetailsCommandHandler(new Mock<ILogger<UpdateDropDownDetailsCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object, _detailsRepositoryMock.Object);

        var act = () => handler.Handle(new UpdateDropDownDetailsCommand { DropDownCategoryId = category.DropDownCategoryId, DropDownDetailId = moneyIn.DropDownDetailId, Code = "INCOME", DisplayValue = "Income", UpdatedBy = "admin" }, CancellationToken.None);

        await act.Should().ThrowAsync<BadRequestException>();
        _detailsRepositoryMock.Verify(x => x.SaveChanges(), Times.Never);
    }

    [Fact]
    public async Task UpdateDetail_RenamingATransactionType_IsAllowed()
    {
        var moneyIn = new DropDownDetail { DropDownDetailId = Guid.NewGuid(), Code = TransactionTypeCodes.MoneyIn, DisplayValue = "Money In" };
        var category = Category(DropDownCategoryValues.TransactionType, null, moneyIn);
        var handler = new UpdateDropDownDetailsCommandHandler(new Mock<ILogger<UpdateDropDownDetailsCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object, _detailsRepositoryMock.Object);

        await handler.Handle(new UpdateDropDownDetailsCommand { DropDownCategoryId = category.DropDownCategoryId, DropDownDetailId = moneyIn.DropDownDetailId, Code = TransactionTypeCodes.MoneyIn, DisplayValue = "Income", UpdatedBy = "admin" }, CancellationToken.None);

        _detailsRepositoryMock.Verify(x => x.SaveChanges(), Times.Once);
    }

    [Fact]
    public async Task ToggleDetail_DisablingAFinancialEffect_ThrowsBadRequest()
    {
        var settled = new DropDownDetail { DropDownDetailId = Guid.NewGuid(), Code = FinancialEffectCodes.Settled };
        var category = Category(DropDownCategoryValues.FinancialEffect, null, settled);
        var handler = new ToggleDropDownDetailsCommandHandler(new Mock<ILogger<DeleteByIdDropDownDetailsCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object, _detailsRepositoryMock.Object);

        var act = () => handler.Handle(new ToggleDropDownDetailsCommand { DropDownCategoryId = category.DropDownCategoryId, DropDownDetailId = settled.DropDownDetailId, IsActive = false, UpdatedBy = "admin" }, CancellationToken.None);

        await act.Should().ThrowAsync<BadRequestException>();
    }

    [Fact]
    public async Task ToggleCategory_DisablingASystemList_ThrowsBadRequest()
    {
        var category = Category(DropDownCategoryValues.TransactionStatus);
        var handler = new ToggleDropDownCategoryCommandHandler(new Mock<ILogger<ToggleDropDownCategoryCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object);

        var act = () => handler.Handle(new ToggleDropDownCategoryCommand { DropDownCategoryId = category.DropDownCategoryId, IsActive = false, UpdatedBy = "admin" }, CancellationToken.None);

        await act.Should().ThrowAsync<BadRequestException>();
    }

    [Fact]
    public async Task UpdateCategory_RenamingASystemList_ThrowsBadRequest()
    {
        var category = Category(DropDownCategoryValues.BusinessCategory);
        var handler = new UpdateDropDownCategoryCommandHandler(new Mock<ILogger<BusinessLedger.Application.DropDownCategory.Commands.Create.CreateDropDownCategoryCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object);

        var act = () => handler.Handle(new UpdateDropDownCategoryCommand { DropDownCategoryId = category.DropDownCategoryId, Value = "Assets", UpdatedBy = "admin" }, CancellationToken.None);

        await act.Should().ThrowAsync<BadRequestException>();
    }

    [Fact]
    public async Task CreateDetail_InADependentListWithoutParentValue_ThrowsBadRequest()
    {
        var types = Category(DropDownCategoryValues.TransactionType);
        var categories = Category(DropDownCategoryValues.TransactionCategory, types.DropDownCategoryId);
        var handler = new CreateDropDownDetailsCommandHandler(new Mock<ILogger<CreateDropDownDetailsCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object, _detailsRepositoryMock.Object);

        var act = () => handler.Handle(new CreateDropDownDetailsCommand { DropDownCategoryId = categories.DropDownCategoryId, Code = "FERRY", DisplayValue = "Ferry Fees", CreatedBy = "admin" }, CancellationToken.None);

        await act.Should().ThrowAsync<BadRequestException>();
    }

    [Fact]
    public async Task CreateDetail_WithParentValueFromTheParentList_IsCreated()
    {
        var moneyOut = new DropDownDetail { DropDownDetailId = Guid.NewGuid(), Code = TransactionTypeCodes.MoneyOut };
        var types = Category(DropDownCategoryValues.TransactionType, null, moneyOut);
        moneyOut.DropDownCategoryId = types.DropDownCategoryId;
        var categories = Category(DropDownCategoryValues.TransactionCategory, types.DropDownCategoryId);
        _detailsRepositoryMock.Setup(x => x.GetByIdAsync(moneyOut.DropDownDetailId)).ReturnsAsync(moneyOut);
        _mapperMock.Setup(x => x.Map<DropDownDetail>(It.IsAny<CreateDropDownDetailsCommand>())).Returns(new DropDownDetail());
        var handler = new CreateDropDownDetailsCommandHandler(new Mock<ILogger<CreateDropDownDetailsCommandHandler>>().Object, _mapperMock.Object, _categoryRepositoryMock.Object, _detailsRepositoryMock.Object);

        await handler.Handle(new CreateDropDownDetailsCommand { DropDownCategoryId = categories.DropDownCategoryId, ParentDropDownDetailId = moneyOut.DropDownDetailId, Code = "FERRY", DisplayValue = "Ferry Fees", CreatedBy = "admin" }, CancellationToken.None);

        _detailsRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<DropDownDetail>()), Times.Once);
    }
}
