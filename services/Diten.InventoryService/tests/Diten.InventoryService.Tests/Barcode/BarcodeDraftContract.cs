using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.InventoryService.Tests.TestInfrastructure;
using Json.Schema;
using Xunit;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// Pack AC-1 — the SCAN-BUNDLE v1 DRAFT (<c>docs/analysis/contracts/drafts/scan-bundle-v1-proposal.md</c>) turned into JSON Schema 2020-12
/// in the test project (the MOD-0181 / MOD-0180 draft-contract pattern; the draft file itself is not changed by tests). Derived member by
/// member from draft §1 (unwrapped success body, the <c>Error</c> envelope, NO JSON null, uuid / date-time formats) and §3.1 – §3.12. Every
/// object is CLOSED and every enum is the draft's list: a member or a value the draft does not name — or a required member that is missing —
/// turns the call red. There is no schema member for a key hash, a pairing-code hash, a PIN, an attempt count or an expected quantity: a
/// production DTO that grew one is a contract violation.
/// </summary>
public static class BarcodeDraftContract
{
    public const string DraftPath = "docs/analysis/contracts/drafts/scan-bundle-v1-proposal.md";

    public const string Error = "Error";
    public const string AuthError = "AuthError";
    public const string Device = "ScanDevice";
    public const string DevicePage = "ScanDevicePage";
    public const string DeviceResult = "ScanDeviceResult";
    public const string Heartbeat = "DeviceHeartbeat";
    public const string ScanResult = "ScanResult";
    public const string ScanEvent = "ScanEventSingle";
    public const string ScanEventPage = "ScanEventPage";
    public const string OverrideResult = "ScanOverrideResult";
    public const string Dashboard = "ScanEventDashboard";
    public const string Settings = "BarcodeSettings";
    public const string SupervisorPin = "SupervisorPin";
    public const string SupervisorPinStatus = "SupervisorPinStatus";
    public const string LabelTemplate = "LabelTemplate";
    public const string LabelTemplatePage = "LabelTemplatePage";
    public const string LabelPrintJob = "LabelPrintJob";
    public const string LabelPrintJobPage = "LabelPrintJobPage";
    public const string LabelPreview = "LabelPreview";

    /// <summary>Draft §4.4 <c>getLabelPrintJobFile</c>: a 200 is <c>application/pdf</c> bytes with <c>X-Content-SHA256</c> (no JSON body).</summary>
    public const string Pdf = "Pdf";

    private const string Defs = """
    {
      "Uuid": { "type": "string", "format": "uuid" },
      "Text": { "type": "string", "minLength": 1 },
      "DateTime": { "type": "string", "format": "date-time", "pattern": "Z$" },
      "Date": { "type": "string", "pattern": "^\\d{4}-\\d{2}-\\d{2}$" },
      "Count": { "type": "integer", "minimum": 0 },
      "ContractVersion": { "const": "v1" },
      "Outcome": { "enum": ["Accepted", "Warning", "Rejected"] },
      "ReasonCode": { "enum": ["UNREADABLE", "UNKNOWN_BARCODE", "WRONG_PRODUCT", "PRODUCT_NOT_VERIFIABLE", "WRONG_LOCATION", "DIFFERENT_LOT", "LOT_EXPIRED",
                               "LOT_RECALLED", "LOT_DATA_MISMATCH", "SERIAL_DUPLICATE", "DEVICE_PENDING", "DEVICE_BLOCKED", "DEVICE_WRONG_WAREHOUSE", "CONTEXT_CLOSED"] },
      "Error": {
        "type": "object", "additionalProperties": false, "required": ["error", "contractVersion"],
        "properties": {
          "error": {
            "type": "object", "additionalProperties": false, "required": ["code", "message", "correlationId"],
            "properties": {
              "code": { "type": "string", "pattern": "^[A-Z][A-Z0-9_]+$" }, "message": { "type": "string", "minLength": 1 },
              "details": { "type": "object" }, "correlationId": { "$ref": "#/$defs/Uuid" }
            }
          },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "AuthError": {
        "type": "object", "additionalProperties": false, "required": ["error", "contractVersion"],
        "properties": {
          "error": {
            "type": "object", "additionalProperties": false,
            "properties": { "code": { "type": "string" }, "message": { "type": "string" }, "details": { "type": "object" }, "correlationId": { "$ref": "#/$defs/Uuid" } }
          },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ScanOverrideAttempt": {
        "type": "object", "additionalProperties": false,
        "required": ["scanId", "deviceId", "deviceNumber", "attemptedBy", "attemptedByName", "supervisorUserId", "supervisorName", "result", "at"],
        "properties": {
          "scanId": { "$ref": "#/$defs/Uuid" }, "deviceId": { "$ref": "#/$defs/Uuid" }, "deviceNumber": { "$ref": "#/$defs/Text" },
          "attemptedBy": { "$ref": "#/$defs/Uuid" }, "attemptedByName": { "$ref": "#/$defs/Text" },
          "supervisorUserId": { "$ref": "#/$defs/Uuid" }, "supervisorName": { "$ref": "#/$defs/Text" },
          "result": { "enum": ["PinInvalid", "LockSet", "Locked"] }, "lockedUntil": { "$ref": "#/$defs/DateTime" }, "at": { "$ref": "#/$defs/DateTime" }
        }
      },
      "ScanDeviceBody": {
        "type": "object",
        "required": ["deviceId", "number", "name", "deviceType", "platform", "installationId", "status", "keySet", "health", "createdBy", "createdByName",
                     "createdAt", "version", "contractVersion"],
        "properties": {
          "deviceId": { "$ref": "#/$defs/Uuid" }, "number": { "type": "string", "pattern": "^[A-Z]{2,5}-DVC-\\d{6,}$" },
          "name": { "type": "string", "minLength": 2, "maxLength": 80 },
          "deviceType": { "enum": ["PhoneCamera", "HandheldScanner", "RfidReader"] }, "platform": { "enum": ["Android", "iOS", "Other"] },
          "installationId": { "type": "string", "pattern": "^[A-Za-z0-9._:-]{8,100}$" },
          "warehouseId": { "$ref": "#/$defs/Uuid" }, "warehouseCode": { "$ref": "#/$defs/Text" },
          "status": { "enum": ["Pending", "Active", "Blocked"] },
          "keySet": { "type": "boolean" }, "pairingExpiresAt": { "$ref": "#/$defs/DateTime" }, "pairedAt": { "$ref": "#/$defs/DateTime" },
          "lastSeenAt": { "$ref": "#/$defs/DateTime" }, "lastUserId": { "$ref": "#/$defs/Uuid" }, "lastUserName": { "$ref": "#/$defs/Text" },
          "appVersion": { "type": "string", "minLength": 1, "maxLength": 40 },
          "batteryPercent": { "type": "integer", "minimum": 0, "maximum": 100 }, "batteryReportedAt": { "$ref": "#/$defs/DateTime" },
          "blockedReason": { "$ref": "#/$defs/Text" }, "blockedAt": { "$ref": "#/$defs/DateTime" }, "blockedBy": { "$ref": "#/$defs/Uuid" },
          "note": { "type": "string", "minLength": 1, "maxLength": 500 },
          "health": {
            "type": "object", "additionalProperties": false, "required": ["silent", "lowBattery", "pinLock"],
            "properties": { "silent": { "type": "boolean" }, "lowBattery": { "type": "boolean" }, "pinLock": { "type": "boolean" } }
          },
          "overrideAttempts": { "type": "array", "items": { "$ref": "#/$defs/ScanOverrideAttempt" } },
          "createdBy": { "$ref": "#/$defs/Uuid" }, "createdByName": { "$ref": "#/$defs/Text" }, "createdAt": { "$ref": "#/$defs/DateTime" },
          "updatedAt": { "$ref": "#/$defs/DateTime" },
          "version": { "type": "integer", "minimum": 1 }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ScanDevice": { "$ref": "#/$defs/ScanDeviceBody", "unevaluatedProperties": false },
      "ScanDeviceInResult": { "$ref": "#/$defs/ScanDeviceBody", "unevaluatedProperties": false, "not": { "required": ["overrideAttempts"] } },
      "ScanDeviceResult": {
        "type": "object", "additionalProperties": false, "required": ["device", "contractVersion"],
        "properties": {
          "device": { "$ref": "#/$defs/ScanDeviceInResult" },
          "deviceKey": { "type": "string", "pattern": "^[A-Za-z0-9_-]{43}$" },
          "deviceKeyNotice": { "const": "BARCODE_DEVICE_KEY_NOT_REPLAYED" },
          "pairing": {
            "type": "object", "additionalProperties": false, "required": ["code", "qrPng", "expiresAt"],
            "properties": {
              "code": { "type": "string", "pattern": "^[A-Za-z0-9_-]{43}$" }, "qrPng": { "type": "string", "minLength": 100 },
              "expiresAt": { "$ref": "#/$defs/DateTime" }
            }
          },
          "pairingCodeNotice": { "const": "BARCODE_PAIRING_CODE_NOT_REPLAYED" },
          "noticeMessage": { "$ref": "#/$defs/Text" },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        },
        "allOf": [
          { "not": { "required": ["deviceKey", "deviceKeyNotice"] } },
          { "not": { "required": ["pairing", "pairingCodeNotice"] } },
          { "not": { "required": ["deviceKey", "pairing"] } }
        ]
      },
      "DeviceHeartbeat": {
        "type": "object", "additionalProperties": false, "required": ["deviceId", "status", "lastSeenAt", "contractVersion"],
        "properties": {
          "deviceId": { "$ref": "#/$defs/Uuid" }, "status": { "enum": ["Pending", "Active", "Blocked"] }, "lastSeenAt": { "$ref": "#/$defs/DateTime" },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "Parsed": {
        "type": "object", "additionalProperties": false, "required": ["kind"],
        "properties": {
          "kind": { "enum": ["Gs1", "Plain"] }, "gtin": { "$ref": "#/$defs/Text" }, "lot": { "$ref": "#/$defs/Text" }, "expiryRaw": { "$ref": "#/$defs/Text" },
          "expiry": { "$ref": "#/$defs/Date" }, "serial": { "$ref": "#/$defs/Text" }, "sscc": { "$ref": "#/$defs/Text" }
        }
      },
      "Resolved": {
        "type": "object", "additionalProperties": false,
        "properties": {
          "locationId": { "$ref": "#/$defs/Uuid" }, "locationCode": { "$ref": "#/$defs/Text" }, "skuId": { "$ref": "#/$defs/Uuid" },
          "itemId": { "$ref": "#/$defs/Uuid" }, "skuLevel": { "$ref": "#/$defs/Text" }, "skuCode": { "$ref": "#/$defs/Text" },
          "skuName": { "$ref": "#/$defs/Text" }, "lotId": { "$ref": "#/$defs/Uuid" }, "lotNumber": { "$ref": "#/$defs/Text" },
          "packageId": { "$ref": "#/$defs/Uuid" }, "packageNumber": { "$ref": "#/$defs/Text" }
        }
      },
      "ScanQuerySummary": {
        "type": "object", "additionalProperties": false, "required": ["kind"],
        "properties": {
          "kind": { "enum": ["Location", "Lot"] }, "expiry": { "$ref": "#/$defs/Date" }, "recalled": { "type": "boolean" },
          "buckets": {
            "type": "array",
            "items": {
              "type": "object", "additionalProperties": false, "required": ["status", "quantity"],
              "properties": {
                "status": { "enum": ["Available", "Quarantine", "Blocked"] }, "quantity": { "type": "string", "pattern": "^\\d+\\.\\d{3}$" },
                "baseUomId": { "$ref": "#/$defs/Text" }
              }
            }
          },
          "quantitiesHidden": { "const": true }, "hiddenReason": { "const": "BLIND_COUNT_OPEN" }
        },
        "oneOf": [ { "required": ["buckets"], "not": { "required": ["quantitiesHidden"] } }, { "required": ["quantitiesHidden", "hiddenReason"], "not": { "required": ["buckets"] } } ]
      },
      "ScanResult": {
        "type": "object", "additionalProperties": false, "required": ["scanId", "outcome", "overridable", "message", "parsed", "resolved", "contractVersion"],
        "properties": {
          "scanId": { "$ref": "#/$defs/Uuid" }, "outcome": { "$ref": "#/$defs/Outcome" }, "reasonCode": { "$ref": "#/$defs/ReasonCode" },
          "overridable": { "type": "boolean" }, "message": { "$ref": "#/$defs/Text" },
          "parsed": { "$ref": "#/$defs/Parsed" }, "resolved": { "$ref": "#/$defs/Resolved" },
          "foundStock": { "const": true }, "query": { "$ref": "#/$defs/ScanQuerySummary" },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "Override": {
        "type": "object", "additionalProperties": false, "required": ["overriddenReasonCode", "supervisorUserId", "supervisorName", "deviceId", "approvedAt"],
        "properties": {
          "overriddenReasonCode": { "$ref": "#/$defs/ReasonCode" }, "supervisorUserId": { "$ref": "#/$defs/Uuid" }, "supervisorName": { "$ref": "#/$defs/Text" },
          "deviceId": { "$ref": "#/$defs/Uuid" }, "approvedAt": { "$ref": "#/$defs/DateTime" }, "note": { "type": "string", "minLength": 1, "maxLength": 500 }
        }
      },
      "ScanEventBody": {
        "type": "object",
        "required": ["scanId", "deviceId", "deviceNumber", "deviceName", "warehouseId", "userId", "userName", "source", "rawValue", "parsed", "resolved", "context",
                     "outcome", "overridable", "receivedAt"],
        "properties": {
          "scanId": { "$ref": "#/$defs/Uuid" }, "sessionId": { "$ref": "#/$defs/Uuid" }, "deviceId": { "$ref": "#/$defs/Uuid" },
          "deviceNumber": { "$ref": "#/$defs/Text" }, "deviceName": { "$ref": "#/$defs/Text" }, "warehouseId": { "$ref": "#/$defs/Uuid" },
          "userId": { "$ref": "#/$defs/Uuid" }, "userName": { "$ref": "#/$defs/Text" },
          "source": { "enum": ["Scanner", "Camera", "Rfid", "Manual"] }, "rawValue": { "type": "string", "minLength": 1, "maxLength": 500 },
          "parsed": { "$ref": "#/$defs/Parsed" }, "resolved": { "$ref": "#/$defs/Resolved" },
          "context": {
            "type": "object", "additionalProperties": false, "required": ["kind", "step"],
            "properties": {
              "kind": { "enum": ["Putaway", "Pick", "Count", "Pack", "Query"] }, "refId": { "$ref": "#/$defs/Uuid" },
              "lineRef": { "type": "string", "minLength": 1, "maxLength": 100 }, "step": { "enum": ["Location", "Product", "Lot", "Serial", "Package"] }
            }
          },
          "outcome": { "$ref": "#/$defs/Outcome" }, "reasonCode": { "$ref": "#/$defs/ReasonCode" }, "overridable": { "type": "boolean" },
          "manual": {
            "type": "object", "additionalProperties": false, "required": ["reasonCode"],
            "properties": {
              "reasonCode": { "enum": ["ScannerFault", "DamagedBarcode", "NoLabel", "NoCameraPermission", "Other"] },
              "note": { "type": "string", "minLength": 1, "maxLength": 500 }
            }
          },
          "receivedAt": { "$ref": "#/$defs/DateTime" }, "capturedAt": { "$ref": "#/$defs/DateTime" },
          "override": { "$ref": "#/$defs/Override" },
          "overrideAttempts": { "type": "array", "items": { "$ref": "#/$defs/ScanOverrideAttempt" } },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ScanEventRow": { "$ref": "#/$defs/ScanEventBody", "unevaluatedProperties": false, "not": { "anyOf": [ { "required": ["overrideAttempts"] }, { "required": ["contractVersion"] } ] } },
      "ScanEventSingle": { "$ref": "#/$defs/ScanEventBody", "unevaluatedProperties": false, "required": ["overrideAttempts", "contractVersion"] },
      "ScanOverrideResult": {
        "type": "object", "additionalProperties": false, "required": ["scanId", "override", "message", "contractVersion"],
        "properties": {
          "scanId": { "$ref": "#/$defs/Uuid" }, "override": { "$ref": "#/$defs/Override" }, "message": { "$ref": "#/$defs/Text" },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "ScanEventDashboard": {
        "type": "object", "additionalProperties": false,
        "required": ["warehouseId", "from", "to", "scanCount", "rejectedCount", "rejectRatePercent", "manualCount", "manualRatePercent", "contractVersion"],
        "properties": {
          "warehouseId": { "$ref": "#/$defs/Uuid" }, "from": { "$ref": "#/$defs/DateTime" }, "to": { "$ref": "#/$defs/DateTime" },
          "scanCount": { "$ref": "#/$defs/Count" }, "rejectedCount": { "$ref": "#/$defs/Count" },
          "rejectRatePercent": { "type": "number", "minimum": 0, "maximum": 100 }, "topRejectReason": { "$ref": "#/$defs/ReasonCode" },
          "manualCount": { "$ref": "#/$defs/Count" }, "manualRatePercent": { "type": "number", "minimum": 0, "maximum": 100 },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "BarcodeSettings": {
        "type": "object", "additionalProperties": false,
        "required": ["silentDeviceHours", "lowBatteryPercent", "pinMaxAttempts", "pinLockMinutes", "pinValidityDays", "scanSessionMaxMinutes",
                     "scanRequiredWarehouseIds", "version", "contractVersion"],
        "properties": {
          "silentDeviceHours": { "type": "integer", "minimum": 1, "maximum": 720 }, "lowBatteryPercent": { "type": "integer", "minimum": 1, "maximum": 90 },
          "pinMaxAttempts": { "type": "integer", "minimum": 1, "maximum": 10 }, "pinLockMinutes": { "type": "integer", "minimum": 1, "maximum": 1440 },
          "pinValidityDays": { "type": "integer", "minimum": 1, "maximum": 365 }, "scanSessionMaxMinutes": { "type": "integer", "minimum": 1, "maximum": 480 },
          "scanRequiredWarehouseIds": { "type": "array", "items": { "$ref": "#/$defs/Uuid" }, "uniqueItems": true, "maxItems": 200 },
          "updatedAt": { "$ref": "#/$defs/DateTime" }, "version": { "type": "integer", "minimum": 0 },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "SupervisorPin": {
        "type": "object", "additionalProperties": false, "required": ["setAt", "expiresAt", "contractVersion"],
        "properties": {
          "setAt": { "$ref": "#/$defs/DateTime" }, "expiresAt": { "$ref": "#/$defs/DateTime" }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      },
      "SupervisorPinStatus": {
        "type": "object", "additionalProperties": false, "required": ["contractVersion"],
        "properties": {
          "setAt": { "$ref": "#/$defs/DateTime" }, "expiresAt": { "$ref": "#/$defs/DateTime" }, "lockedUntil": { "$ref": "#/$defs/DateTime" },
          "lastLockedUntil": { "$ref": "#/$defs/DateTime" }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        },
        "dependentRequired": { "setAt": ["expiresAt"], "expiresAt": ["setAt"], "lockedUntil": ["lastLockedUntil"] }
      },
      "LabelType": { "enum": ["Location", "LotCase", "Sscc"] },
      "LabelSize": { "enum": ["100x150", "100x50", "50x25"] },
      "LabelField": { "enum": ["BinCode", "WarehousePath", "Role", "ProductName", "SkuCode", "Gtin", "Lot", "Expiry", "Sscc", "ShipperCompany",
                               "PackageNumber", "OutboundNumber", "ShipToCity", "ShipToDistrict", "ShipToPostalCode"] },
      "Language": { "enum": ["en", "tr", "fr", "es", "zh", "ar", "ru"] },
      "LabelTemplate": {
        "type": "object", "additionalProperties": false,
        "required": ["templateId", "name", "labelType", "size", "humanReadableFields", "isDefault", "status", "createdBy", "createdByName", "createdAt",
                     "version", "contractVersion"],
        "properties": {
          "templateId": { "$ref": "#/$defs/Uuid" }, "name": { "type": "string", "minLength": 2, "maxLength": 80 },
          "labelType": { "$ref": "#/$defs/LabelType" }, "size": { "$ref": "#/$defs/LabelSize" },
          "humanReadableFields": { "type": "array", "minItems": 1, "maxItems": 8, "uniqueItems": true, "items": { "$ref": "#/$defs/LabelField" } },
          "isDefault": { "type": "boolean" }, "status": { "enum": ["Active", "Inactive"] }, "note": { "type": "string", "minLength": 1, "maxLength": 500 },
          "createdBy": { "$ref": "#/$defs/Uuid" }, "createdByName": { "$ref": "#/$defs/Text" }, "createdAt": { "$ref": "#/$defs/DateTime" },
          "updatedBy": { "$ref": "#/$defs/Uuid" }, "updatedAt": { "$ref": "#/$defs/DateTime" },
          "version": { "type": "integer", "minimum": 1 }, "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        },
        "if": { "properties": { "status": { "const": "Inactive" } } }, "then": { "properties": { "isDefault": { "const": false } } }
      },
      "LabelPrintJob": {
        "type": "object", "additionalProperties": false,
        "required": ["jobId", "number", "labelType", "templateId", "templateVersion", "templateName", "size", "sources", "copies", "labelCount", "language",
                     "pdfLanguage", "isReprint", "fileSha256", "fileSize", "createdBy", "createdByName", "createdAt", "contractVersion"],
        "properties": {
          "jobId": { "$ref": "#/$defs/Uuid" }, "number": { "type": "string", "pattern": "^[A-Z]{2,5}-LBL-\\d{6,}$" },
          "labelType": { "$ref": "#/$defs/LabelType" }, "templateId": { "$ref": "#/$defs/Uuid" }, "templateVersion": { "type": "integer", "minimum": 1 },
          "templateName": { "type": "string", "minLength": 2, "maxLength": 80 }, "size": { "$ref": "#/$defs/LabelSize" },
          "sources": {
            "type": "array", "minItems": 1, "maxItems": 500,
            "items": {
              "type": "object", "additionalProperties": false, "required": ["locationId", "locationCode", "scope", "binCount"],
              "properties": {
                "locationId": { "$ref": "#/$defs/Uuid" }, "locationCode": { "$ref": "#/$defs/Text" }, "scope": { "enum": ["Single", "Below"] },
                "binCount": { "type": "integer", "minimum": 1 }
              }
            }
          },
          "copies": { "type": "integer", "minimum": 1, "maximum": 20 }, "labelCount": { "type": "integer", "minimum": 1, "maximum": 500 },
          "language": { "$ref": "#/$defs/Language" }, "pdfLanguage": { "$ref": "#/$defs/Language" }, "isReprint": { "type": "boolean" },
          "reprintOfJobId": { "$ref": "#/$defs/Uuid" }, "reprintOfNumber": { "type": "string", "pattern": "^[A-Z]{2,5}-LBL-\\d{6,}$" },
          "reprintReasonCode": { "enum": ["Damaged", "Lost", "PrinterError", "Relabel", "Other"] },
          "reprintNote": { "type": "string", "minLength": 1, "maxLength": 500 },
          "fileSha256": { "type": "string", "pattern": "^[0-9a-f]{64}$" }, "fileSize": { "type": "integer", "minimum": 1 },
          "createdBy": { "$ref": "#/$defs/Uuid" }, "createdByName": { "$ref": "#/$defs/Text" }, "createdAt": { "$ref": "#/$defs/DateTime" },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        },
        "if": { "properties": { "isReprint": { "const": true } } },
        "then": { "required": ["reprintOfJobId", "reprintOfNumber", "reprintReasonCode"] },
        "else": { "allOf": [ { "not": { "required": ["reprintOfJobId"] } }, { "not": { "required": ["reprintOfNumber"] } },
                             { "not": { "required": ["reprintReasonCode"] } }, { "not": { "required": ["reprintNote"] } } ] }
      },
      "LabelPreview": {
        "type": "object", "additionalProperties": false,
        "required": ["labelType", "templateId", "templateVersion", "size", "labelCount", "barcodeContent", "imagePng", "fields", "language", "pdfLanguage",
                     "contractVersion"],
        "properties": {
          "labelType": { "$ref": "#/$defs/LabelType" }, "templateId": { "$ref": "#/$defs/Uuid" }, "templateVersion": { "type": "integer", "minimum": 1 },
          "size": { "$ref": "#/$defs/LabelSize" }, "labelCount": { "type": "integer", "minimum": 1, "maximum": 500 },
          "barcodeContent": { "$ref": "#/$defs/Text" }, "imagePng": { "type": "string", "minLength": 100, "pattern": "^iVBORw0KGgo" },
          "fields": {
            "type": "array", "maxItems": 8,
            "items": {
              "type": "object", "additionalProperties": false, "required": ["field", "label", "value"],
              "properties": { "field": { "$ref": "#/$defs/LabelField" }, "label": { "$ref": "#/$defs/Text" }, "value": { "$ref": "#/$defs/Text" } }
            }
          },
          "language": { "$ref": "#/$defs/Language" }, "pdfLanguage": { "$ref": "#/$defs/Language" },
          "contractVersion": { "$ref": "#/$defs/ContractVersion" }
        }
      }
    }
    """;

    private static readonly object Gate = new();
    private static readonly ConcurrentDictionary<string, JsonSchema> Compiled = new();

    private static readonly Lazy<JsonObject> AllDefs = new(() =>
    {
        var defs = JsonNode.Parse(Defs)!.AsObject();
        defs[DevicePage] = Page("ScanDeviceInResult");
        defs[ScanEventPage] = Page("ScanEventRow");
        defs[LabelTemplatePage] = Page(LabelTemplate);
        defs[LabelPrintJobPage] = Page(LabelPrintJob);
        return defs;
    });

    /// <summary>How many answers were validated per operation + status.</summary>
    public static readonly ConcurrentDictionary<string, int> Validated = new();

    private static JsonObject Page(string item) => new()
    {
        ["type"] = "object", ["additionalProperties"] = false, ["required"] = new JsonArray("items", "total", "page", "pageSize", "contractVersion"),
        ["properties"] = new JsonObject
        {
            ["items"] = new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["$ref"] = $"#/$defs/{item}" } },
            ["total"] = new JsonObject { ["type"] = "integer", ["minimum"] = 0 },
            ["page"] = new JsonObject { ["type"] = "integer", ["minimum"] = 1 },
            ["pageSize"] = new JsonObject { ["type"] = "integer", ["minimum"] = 1, ["maximum"] = 200 },
            ["contractVersion"] = new JsonObject { ["$ref"] = "#/$defs/ContractVersion" }
        }
    };

    private static JsonSchema Schema(string name)
        => Compiled.GetOrAdd(name, n => JsonSchema.FromText(new JsonObject
        {
            ["$schema"] = "https://json-schema.org/draft/2020-12/schema",
            ["$id"] = $"https://contracts.diten.test/scan-bundle-draft/v1/{n}",
            ["$defs"] = AllDefs.Value.DeepClone(),
            ["$ref"] = $"#/$defs/{n}"
        }.ToJsonString()));

    /// <summary>The draft's verdict on one body (empty = valid).</summary>
    public static IReadOnlyList<string> Validate(string schemaName, string body)
    {
        JsonNode? instance;
        try
        {
            instance = JsonNode.Parse(body);
        }
        catch (Exception ex)
        {
            return [$"body is not JSON: {ex.Message}"];
        }

        EvaluationResults result;
        lock (Gate)
        {
            result = Schema(schemaName).Evaluate(instance, new EvaluationOptions { OutputFormat = OutputFormat.List, RequireFormatValidation = true });
        }

        return result.IsValid
            ? []
            : (result.Details ?? []).Where(d => d.Errors is { Count: > 0 })
                .SelectMany(d => d.Errors!.Select(e => $"{d.InstanceLocation}: {e.Key} — {e.Value}"))
                .DefaultIfEmpty("invalid (no detail)").ToList();
    }

    internal sealed record Operation(string Method, string Template, string OperationId, Regex Path, string Success);

    private static Operation Op(string method, string template, string operationId, string success)
        => new(method, template, operationId,
            new Regex("^/api/warehouse/" + Regex.Replace(Regex.Escape(template), @"\\\{[a-zA-Z]+}", "[^/]+") + "/?$", RegexOptions.Compiled), success);

    /// <summary>Draft §4.1 + §4.3 + §4.4 — the 16 DL-1 operations, the DL-2 one and the 11 of DL-4 (fixed segments first so a path parameter never shadows them).</summary>
    internal static readonly Operation[] Operations =
    [
        Op("POST", "barcode/scans", "recordScan", ScanResult),
        Op("POST", "barcode/scans/{scanId}/override", "overrideScan", OverrideResult),
        Op("GET", "barcode/scan-events", "listScanEvents", ScanEventPage),
        Op("GET", "barcode/scan-events/dashboard", "getScanEventDashboard", Dashboard),
        Op("GET", "barcode/scan-events/{scanId}", "getScanEvent", ScanEvent),
        Op("GET", "barcode/devices", "listScanDevices", DevicePage),
        Op("POST", "barcode/devices", "registerScanDevice", DeviceResult),
        Op("POST", "barcode/devices/pair", "pairScanDevice", DeviceResult),
        Op("GET", "barcode/devices/{deviceId}", "getScanDevice", Device),
        Op("POST", "barcode/devices/{deviceId}/update", "updateScanDevice", DeviceResult),
        Op("POST", "barcode/devices/{deviceId}/activate", "activateScanDevice", DeviceResult),
        Op("POST", "barcode/devices/{deviceId}/deactivate", "deactivateScanDevice", DeviceResult),
        Op("POST", "barcode/devices/{deviceId}/heartbeat", "recordDeviceHeartbeat", Heartbeat),
        Op("GET", "barcode/settings", "getBarcodeSettings", Settings),
        Op("POST", "barcode/settings/update", "updateBarcodeSettings", Settings),
        Op("POST", "barcode/supervisor-pin", "setSupervisorPin", SupervisorPin),
        Op("GET", "barcode/supervisor-pin", "getSupervisorPinStatus", SupervisorPinStatus),
        Op("GET", "barcode/label-templates", "listLabelTemplates", LabelTemplatePage),
        Op("POST", "barcode/label-templates", "createLabelTemplate", LabelTemplate),
        Op("GET", "barcode/label-templates/{templateId}", "getLabelTemplate", LabelTemplate),
        Op("POST", "barcode/label-templates/{templateId}/update", "updateLabelTemplate", LabelTemplate),
        Op("POST", "barcode/label-templates/{templateId}/activate", "activateLabelTemplate", LabelTemplate),
        Op("POST", "barcode/label-templates/{templateId}/deactivate", "deactivateLabelTemplate", LabelTemplate),
        Op("POST", "barcode/label-previews", "previewLabel", LabelPreview),
        Op("GET", "barcode/label-prints", "listLabelPrintJobs", LabelPrintJobPage),
        Op("POST", "barcode/label-prints", "createLabelPrintJob", LabelPrintJob),
        Op("GET", "barcode/label-prints/{jobId}", "getLabelPrintJob", LabelPrintJob),
        Op("GET", "barcode/label-prints/{jobId}/file", "getLabelPrintJobFile", Pdf)
    ];

    /// <summary>
    /// The operation rows of the draft FILE: (method, path, operationId, x-permission, binding) — read, never hand-copied. Binding = the
    /// row stands in §4.1 (DL-1), §4.3 (DL-2) or §4.4 (DL-4) — anything after §4.3's heading; §4.2 is the preliminary table of the later slices.
    /// </summary>
    internal static IReadOnlyList<(string Method, string Path, string OperationId, string Permission, bool Binding)> DraftRows()
    {
        var text = File.ReadAllText(System.IO.Path.Combine(RepoPaths.Root, DraftPath.Replace('/', System.IO.Path.DirectorySeparatorChar)));
        var binding = text.IndexOf("### 4.1", StringComparison.Ordinal);
        var preliminary = text.IndexOf("### 4.2", StringComparison.Ordinal);
        var dl2 = text.IndexOf("### 4.3", StringComparison.Ordinal);
        var end = text.IndexOf("## 5.", StringComparison.Ordinal);
        Assert.True(binding > 0 && preliminary > binding && dl2 > preliminary && end > dl2, "the draft's §4.1 / §4.2 / §4.3 / §5 headings moved");
        return Regex.Matches(text, @"^\| `(GET|POST|PUT|DELETE|PATCH) (/[^`]+)` \| `([A-Za-z]+)` \| `([a-z.\-]+)` \|", RegexOptions.Multiline)
            .Where(m => m.Index > binding && m.Index < end)
            .Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value, m.Groups[4].Value, m.Index < preliminary || m.Index > dl2)).ToList();
    }
}

/// <summary>
/// Every <c>/api/warehouse/barcode/*</c> answer a barcode test receives is checked against <see cref="BarcodeDraftContract"/>: the success body
/// against its operation's schema, every other status against <c>Error</c>, plus the <c>X-Correlation-Id</c> header. A violation throws (the
/// test turns red).
/// </summary>
public sealed class BarcodeDraftContractHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);
        var path = request.RequestUri!.AbsolutePath;
        var operation = BarcodeDraftContract.Operations.FirstOrDefault(o => o.Method == request.Method.Method && o.Path.IsMatch(path));
        if (operation is null) return response;

        var status = (int)response.StatusCode;
        if (operation.Success == BarcodeDraftContract.Pdf && status == 200)
        {
            // the PDF passes through untouched (a binary body is never turned into a string): its type, its hash header, its correlation id
            if (response.Content.Headers.ContentType?.MediaType != "application/pdf")
                throw new ContractViolationException($"{operation.OperationId} 200 is not application/pdf.");
            if (!response.Headers.TryGetValues("X-Content-SHA256", out var sha) || !System.Text.RegularExpressions.Regex.IsMatch(sha.Single(), "^[0-9a-f]{64}$"))
                throw new ContractViolationException($"{operation.OperationId} 200 carries no X-Content-SHA256 header.");
            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            if (bytes.Length < 5 || System.Text.Encoding.ASCII.GetString(bytes, 0, 5) != "%PDF-")
                throw new ContractViolationException($"{operation.OperationId} 200 body is not a PDF.");
            if (!response.Headers.TryGetValues("X-Correlation-Id", out var pdfCorrelation) || !Guid.TryParse(pdfCorrelation.Single(), out _))
                throw new ContractViolationException($"{operation.OperationId} {status} carries no UUID X-Correlation-Id header.");
            BarcodeDraftContract.Validated.AddOrUpdate($"{operation.OperationId} {status}", 1, (_, n) => n + 1);
            return response;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        // 401 / 500 and the permission 403 come from the service-wide auth and exception middleware (no MOD-0182 code there)
        var isBarcodeError = body.Contains("\"BARCODE_", StringComparison.Ordinal);
        var schema = status is 200 or 201 ? operation.Success
            : status is 401 or 500 || (status == 403 && !isBarcodeError) ? BarcodeDraftContract.AuthError
            : BarcodeDraftContract.Error;
        var key = operation.OperationId;
        // an EMPTY 404 is the router's: a path id that is not a uuid matches no operation (draft §1 rule 14) — no MOD-0182 code ran
        if (status == 404 && body.Length == 0) return response;
        if (status != 401 || body.Length > 0)
        {
            var errors = BarcodeDraftContract.Validate(schema, body);
            if (errors.Count > 0)
                throw new ContractViolationException($"{key} {status} body does not match the SCAN-BUNDLE draft '{schema}':\n  {string.Join("\n  ", errors)}\nBody: {body}");
        }

        if (!response.Headers.TryGetValues("X-Correlation-Id", out var correlation) || !Guid.TryParse(correlation.Single(), out _))
            throw new ContractViolationException($"{key} {status} carries no UUID X-Correlation-Id header.");

        BarcodeDraftContract.Validated.AddOrUpdate($"{key} {status}", 1, (_, n) => n + 1);
        var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        foreach (var header in response.Content.Headers)
        {
            content.Headers.Remove(header.Key);
            content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        response.Content = content;
        return response;
    }
}
