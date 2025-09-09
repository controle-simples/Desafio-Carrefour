using CarlosAOliveira.Developer.Domain.Entities;
using CarlosAOliveira.Developer.Tests.Builders;
using FluentAssertions;

namespace CarlosAOliveira.Developer.Tests.Domain.Entities
{
    /// <summary>
    /// Unit tests for DailySummary entity
    /// </summary>
    public class DailySummaryTests
    {
        [Fact]
        public void Constructor_WithValidData_ShouldCreateDailySummary()
        {
            // Arrange
            var merchantId = Guid.NewGuid();
            var date = DateTime.Today;

            // Act
            var summary = new DailySummary(merchantId, date);

            // Assert
            summary.Should().NotBeNull();
            summary.MerchantId.Should().Be(merchantId);
            summary.Date.Should().Be(date.Date);
            summary.TotalCredits.Should().Be(0);
            summary.TotalDebits.Should().Be(0);
            summary.NetAmount.Should().Be(0);
            summary.TransactionCount.Should().Be(0);
            summary.Id.Should().NotBeEmpty();
        }

        [Fact]
        public void AddTransaction_WithCreditTransaction_ShouldUpdateTotals()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var transaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsCredit()
                .WithAmount(100m)
                .Build();

            // Act
            summary.AddTransaction(transaction);

            // Assert
            summary.TotalCredits.Should().Be(100);
            summary.TotalDebits.Should().Be(0);
            summary.NetAmount.Should().Be(100);
            summary.TransactionCount.Should().Be(1);
        }

        [Fact]
        public void AddTransaction_WithDebitTransaction_ShouldUpdateTotals()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var transaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsDebit()
                .WithAmount(50m)
                .Build();

            // Act
            summary.AddTransaction(transaction);

            // Assert
            summary.TotalCredits.Should().Be(0);
            summary.TotalDebits.Should().Be(50);
            summary.NetAmount.Should().Be(-50);
            summary.TransactionCount.Should().Be(1);
        }

        [Fact]
        public void AddTransaction_WithMultipleTransactions_ShouldAccumulateTotals()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var creditTransaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsCredit()
                .WithAmount(100m)
                .Build();
            var debitTransaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsDebit()
                .WithAmount(30m)
                .Build();

            // Act
            summary.AddTransaction(creditTransaction);
            summary.AddTransaction(debitTransaction);

            // Assert
            summary.TotalCredits.Should().Be(100);
            summary.TotalDebits.Should().Be(30);
            summary.NetAmount.Should().Be(70);
            summary.TransactionCount.Should().Be(2);
        }

        [Fact]
        public void AddTransaction_WithWrongMerchantId_ShouldThrowException()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var transaction = TransactionBuilder.Create()
                .WithMerchantId(Guid.NewGuid()) // Different merchant ID
                .Build();

            // Act & Assert
            var action = () => summary.AddTransaction(transaction);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Transaction merchant ID does not match summary merchant ID");
        }

        [Fact]
        public void AddTransaction_WithWrongDate_ShouldThrowException()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().WithDate(DateTime.Today).Build();
            var transaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .Build();

            // Act & Assert
            var action = () => summary.AddTransaction(transaction);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Transaction date does not match summary date");
        }

        [Fact]
        public void HasPositiveBalance_WhenNetAmountIsPositive_ShouldReturnTrue()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var transaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsCredit()
                .WithAmount(100m)
                .Build();

            // Act
            summary.AddTransaction(transaction);

            // Assert
            summary.HasPositiveBalance.Should().BeTrue();
            summary.HasNegativeBalance.Should().BeFalse();
            summary.IsBalanced.Should().BeFalse();
        }

        [Fact]
        public void HasNegativeBalance_WhenNetAmountIsNegative_ShouldReturnTrue()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var transaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsDebit()
                .WithAmount(100m)
                .Build();

            // Act
            summary.AddTransaction(transaction);

            // Assert
            summary.HasNegativeBalance.Should().BeTrue();
            summary.HasPositiveBalance.Should().BeFalse();
            summary.IsBalanced.Should().BeFalse();
        }

        [Fact]
        public void IsBalanced_WhenNetAmountIsZero_ShouldReturnTrue()
        {
            // Arrange
            var summary = DailySummaryBuilder.Create().Build();
            var creditTransaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsCredit()
                .WithAmount(100m)
                .Build();
            var debitTransaction = TransactionBuilder.Create()
                .WithMerchantId(summary.MerchantId)
                .AsDebit()
                .WithAmount(100m)
                .Build();

            // Act
            summary.AddTransaction(creditTransaction);
            summary.AddTransaction(debitTransaction);

            // Assert
            summary.IsBalanced.Should().BeTrue();
            summary.HasPositiveBalance.Should().BeFalse();
            summary.HasNegativeBalance.Should().BeFalse();
        }

        [Fact]
        public void Constructor_WithDate_ShouldNormalizeToDateOnly()
        {
            // Arrange
            var merchantId = Guid.NewGuid();
            var dateTime = new DateTime(2024, 1, 15, 14, 30, 45);

            // Act
            var summary = new DailySummary(merchantId, dateTime);

            // Assert
            summary.Date.Should().Be(new DateTime(2024, 1, 15));
        }
    }
}
