using Diten.ProcurementService.Api.Tests.Suppliers.Contract;
using Diten.ProcurementService.Application.Features.Supplier;
using Diten.ProcurementService.Application.Features.Supplier.Store;
using Diten.ProcurementService.Domain.Entities;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Suppliers.Dl6;

/// <summary>
/// MOD-0140 DL-6, AC-DL6-4 (§8, §17): the "no new transaction" rule lives in one place and gives the same set as the
/// eligibility rule — for a supplier with a relationship, refused ⇔ <c>eligibleForTransactions == false</c> — and the five
/// create handlers call it without naming a status themselves.
/// </summary>
public sealed class SupplierTransactionGuardRuleTests
{
    private static readonly string Features = Path.Combine(SupplierContractChecks.RepoRoot, "services", "Diten.ProcurementService", "src",
        "Diten.ProcurementService.Application", "Features");

    public static readonly TheoryData<string> FiveHandlers = new()
    {
        Path.Combine("PurchaseOrder", "Handlers", "CommandHandlers", "CreatePurchaseOrderHandler.cs"),
        Path.Combine("InvoiceMatch", "Handlers", "CommandHandlers", "CaptureInvoiceHandler.cs"),
        Path.Combine("Sourcing", "Handlers", "CommandHandlers", "CreateRfxEventHandler.cs"),
        Path.Combine("Sourcing", "Handlers", "CommandHandlers", "SubmitBidHandler.cs"),
        Path.Combine("Contract", "Handlers", "CommandHandlers", "CreateContractHandler.cs")
    };

    [Theory]
    [InlineData(SupplierStatus.Active, false)]
    [InlineData(SupplierStatus.OnHold, true)]
    [InlineData(SupplierStatus.Blocked, true)]
    [InlineData(SupplierStatus.Inactive, true)]
    public void Refused_exactly_when_the_eligibility_rule_says_not_eligible(SupplierStatus status, bool refused)
    {
        Assert.Equal(refused, !SupplierTransactionGuard.IsTransactable(new Supplier { SupplierId = "SUP-1", Status = status }));

        // S-1: onboarding approval and purchasingEnabled enter neither rule — every combination keeps the two rules equal
        foreach (var onboarding in Enum.GetValues<OnboardingStatus>())
        {
            foreach (var purchasing in new[] { true, false })
            {
                var snapshot = new SupplierSnapshot { SupplierId = "SUP-1", Status = status, OnboardingStatus = onboarding, PurchasingEnabled = purchasing };
                var supplier = new Supplier { SupplierId = "SUP-1", Status = status, OnboardingStatus = onboarding };
                Assert.Equal(!SupplierEligibilityRule.IsEligible(snapshot), !SupplierTransactionGuard.IsTransactable(supplier));
            }
        }
    }

    [Fact]
    public void Every_status_value_and_any_later_one_maps_the_same_way_and_only_Active_passes()
    {
        foreach (var status in Enum.GetValues<SupplierStatus>().Append((SupplierStatus)99))
        {
            var refused = !SupplierTransactionGuard.IsTransactable(new Supplier { Status = status });
            Assert.Equal(!SupplierEligibilityRule.IsEligible(new SupplierSnapshot { Status = status }), refused);
            Assert.Equal(status != SupplierStatus.Active, refused);
        }
    }

    [Fact]
    public void The_refusal_is_422_SUPPLIER_NOT_TRANSACTABLE_for_the_whole_set_when_any_record_is_closed()
    {
        var active = new Supplier { SupplierId = "SUP-A", Status = SupplierStatus.Active };
        var blocked = new Supplier { SupplierId = "SUP-B", Status = SupplierStatus.Blocked };

        Assert.Null(SupplierTransactionGuard.RejectIfAnyNotTransactable<string>([active]));
        Assert.Null(SupplierTransactionGuard.RejectIfAnyNotTransactable<string>([]));

        var refusal = SupplierTransactionGuard.RejectIfAnyNotTransactable<string>([active, blocked]);
        Assert.NotNull(refusal);
        Assert.False(refusal!.IsSuccessful);
        Assert.Equal(422, refusal.StatusCode);
        Assert.Equal("SUPPLIER_NOT_TRANSACTABLE", Assert.Single(refusal.Errors));
    }

    [Theory]
    [MemberData(nameof(FiveHandlers))]
    public void Each_of_the_five_handlers_calls_the_single_rule_once_and_names_no_status(string relativePath)
    {
        var source = File.ReadAllText(Path.Combine(Features, relativePath));

        Assert.Equal(1, Occurrences(source, "SupplierTransactionGuard.RejectIfAnyNotTransactable<"));
        foreach (var word in new[] { "SupplierStatus", "OnHold", "Blocked", "Inactive", "SUPPLIER_NOT_TRANSACTABLE" })
        {
            Assert.DoesNotContain(word, source, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void The_refusal_code_is_written_in_one_place_in_the_service_source()
    {
        var src = Path.Combine(SupplierContractChecks.RepoRoot, "services", "Diten.ProcurementService", "src");
        var files = Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                        && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(f => File.ReadAllText(f).Contains("\"SUPPLIER_NOT_TRANSACTABLE\"", StringComparison.Ordinal))
            .Select(Path.GetFileName)
            .ToList();

        Assert.Equal(["SupplierTransactionGuard.cs"], files);
    }

    private static int Occurrences(string text, string value)
    {
        var count = 0;
        for (var i = text.IndexOf(value, StringComparison.Ordinal); i >= 0; i = text.IndexOf(value, i + value.Length, StringComparison.Ordinal))
        {
            count++;
        }

        return count;
    }
}
