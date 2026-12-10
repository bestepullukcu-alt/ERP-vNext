using System.Globalization;
using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Application.Features.Contract.Validators;

/// <summary>
/// Ortak Contract validation yardımcıları (MOD-0144 §12). Tarih alanları ISO date string (yyyy-MM-dd); geçersiz →
/// reddedilir. EffectiveTo ≥ EffectiveFrom kuralı burada tekilleştirilir (validator + handler paylaşır).
/// </summary>
internal static class ContractValidationRules
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>ISO tarih (yyyy-MM-dd) parse edilebilir mi.</summary>
    public static bool IsValidDate(string? value)
        => !string.IsNullOrWhiteSpace(value)
           && DateOnly.TryParseExact(value!.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    public static bool TryParseDate(string? value, out DateOnly parsed)
        => DateOnly.TryParseExact((value ?? string.Empty).Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);

    /// <summary>EffectiveTo verilmemişse geçerli; verilmişse ikisi de parse edilebilmeli ve to ≥ from olmalı.</summary>
    public static bool IsEffectiveRangeValid(string? effectiveFrom, string? effectiveTo)
    {
        if (string.IsNullOrWhiteSpace(effectiveTo))
        {
            return true;
        }
        return TryParseDate(effectiveFrom, out var from)
               && TryParseDate(effectiveTo, out var to)
               && to >= from;
    }

    /// <summary>
    /// MOD-0144 DL-6 (sahip kararı M-4): para birimi zorunlu — yok, boş metin ya da yalnız boşluk değil. HANDLER yardımcısıdır:
    /// pipeline doğrulayıcısına yazılmaz (doğrulayıcı hatası 400 döner; kural 422 ister — pack §8 Revizyon 3).
    /// </summary>
    public static bool HasCurrency(string? currency) => !string.IsNullOrWhiteSpace(currency);

    /// <summary>
    /// MOD-0144 DL-6 (düzeltme planı D-02; sahip kararı J-4): sözleşme yalnız durumu <c>Awarded</c> olan ve ödülü
    /// (<c>Award.AwardedSupplierId</c> — kazanan teklifin tedarikçi kodu) <paramref name="supplierId"/>'ye giden RFx'e
    /// bağlanır. Draft / Published / Evaluating / Cancelled / Closed (ödülden sonra kapanmış olsa da) → false. Kesin eşitlik.
    /// </summary>
    public static bool IsAwardedTo(RfxEvent rfx, string supplierId)
        => rfx.Status == RfxStatus.Awarded
           && rfx.Award is not null
           && string.Equals(rfx.Award.AwardedSupplierId, supplierId, StringComparison.Ordinal);
}
