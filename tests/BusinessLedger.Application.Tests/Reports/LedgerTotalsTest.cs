using System;
using System.Linq;
using BusinessLedger.Application.Reports;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Models;
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace BusinessLedger.Application.Tests.Reports;

[TestSubject(typeof(LedgerTotals))]
public class LedgerTotalsTest
{
    private static TransactionAggregate Row(string type, string effect, decimal amount, int month = 11, int count = 1) => new()
    {
        Year = 2026,
        Month = month,
        TransactionTypeCode = type,
        FinancialEffectCode = effect,
        TransactionCategoryId = Guid.NewGuid(),
        TransactionStatusId = Guid.NewGuid(),
        Amount = amount,
        Count = count
    };

    [Fact]
    public void Summarize_ForTruckSample_SeparatesCashFromOutstanding()
    {
        // Arrange: the Truck 1 sample (Gas, Services, Maintenance paid; Toll Fees pending; Services on credit)
        var rows = new[]
        {
            Row(TransactionTypeCodes.MoneyOut, FinancialEffectCodes.Settled, 10000),
            Row(TransactionTypeCodes.MoneyIn, FinancialEffectCodes.Settled, 15000),
            Row(TransactionTypeCodes.MoneyOut, FinancialEffectCodes.Settled, 30000),
            Row(TransactionTypeCodes.MoneyOut, FinancialEffectCodes.Outstanding, 5000),
            Row(TransactionTypeCodes.MoneyIn, FinancialEffectCodes.Outstanding, 20000)
        };

        // Act
        var summary = LedgerTotals.Summarize(rows);

        // Assert
        summary.MoneyIn.Should().Be(35000);
        summary.MoneyOut.Should().Be(45000);
        summary.NetIncome.Should().Be(-10000);
        summary.CashIn.Should().Be(15000);
        summary.CashOut.Should().Be(40000);
        summary.NetCash.Should().Be(-25000);
        summary.Receivable.Should().Be(20000);
        summary.Payable.Should().Be(5000);
        summary.Outstanding.Should().Be(25000);
        summary.TransactionCount.Should().Be(5);
    }

    [Fact]
    public void Summarize_ForExcludedStatus_LeavesItOutOfEveryTotal()
    {
        var rows = new[]
        {
            Row(TransactionTypeCodes.MoneyIn, FinancialEffectCodes.Settled, 1000),
            Row(TransactionTypeCodes.MoneyIn, FinancialEffectCodes.Excluded, 500)
        };

        var summary = LedgerTotals.Summarize(rows);

        summary.MoneyIn.Should().Be(1000);
        summary.CashIn.Should().Be(1000);
        summary.ExcludedTotal.Should().Be(500);
        summary.TransactionCount.Should().Be(1);
    }

    [Fact]
    public void Summarize_ForStatusWithoutFinancialEffect_TreatsItAsOutstandingNotCash()
    {
        var rows = new[] { Row(TransactionTypeCodes.MoneyOut, string.Empty, 700) };

        var summary = LedgerTotals.Summarize(rows);

        summary.MoneyOut.Should().Be(700);
        summary.CashOut.Should().Be(0);
        summary.Payable.Should().Be(700);
    }

    [Fact]
    public void Period_ForMonth_UsesAbbreviatedMonthLabel()
    {
        var period = LedgerTotals.Period(new[] { Row(TransactionTypeCodes.MoneyIn, FinancialEffectCodes.Settled, 100, month: 3) }.Where(x => x.Month == 3), 2026, 3);

        period.Label.Should().Be("Mar");
        period.MoneyIn.Should().Be(100);
        period.NetIncome.Should().Be(100);
    }
}
