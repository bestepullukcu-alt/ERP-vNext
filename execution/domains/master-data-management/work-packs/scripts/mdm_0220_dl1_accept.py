#!/usr/bin/env python3
"""
MDM-0220-DL1 — tek koşuluk kabul kanıtı (MOD-0220 §22 AC-T1…AC-T13; talimat MDM-0220-DL1-P v1.6, kart S-83, kule betiği).

Kule yazar; işçi DEĞİŞTİRMEZ, KOPYALAMAZ, yerine başka betik koşmaz. Tek koşu, run_record altında, temiz ağaçta (aynı
dizin iki kez verilir; --base talimatın Expected HEAD'idir):

    DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod PYTHONDONTWRITEBYTECODE=1 python3 scripts/run_record.py run \
        --out docs/records/audits/2026-11/mdm-0220-dl1/accept-run-1 -- \
        python3 execution/domains/master-data-management/work-packs/scripts/mdm_0220_dl1_accept.py \
        --base <EXPECTED_HEAD> --out-dir docs/records/audits/2026-11/mdm-0220-dl1/accept-run-1

Neden: scripts/acceptance_record.py `check` her 'geçti' satırının kanıtını TEK run_record koşusunun artefaktı olarak ister
(CT-FIX-05 F3). Bu betik testleri, sabotajları, Api derlemesini, AC-T5 taramasını, KAPSAM kapısını (AC-T10) ve AC-T4
regresyon dumanını aynı koşuda ölçer ve her birini --out-dir altına yazar (emsal: mdm_fu06_dl1_accept.py). v1.4 betiğinin
yapısı korunur; v1.5 paket revizyonu 0227b308… (§22.3.1, AC-T6…AC-T13) için genişletildi; v1.6 inceleme düzeltmeleri
(PROMPT-REVIEW-MDM-0220-DL1-v1.5.md): mimari bilinen iki kırmızı, M3 Debug çıktısı, tutuş kaydı, --base, theory satır
kümesi, T9c gerekçesi.

--base      talimatın Expected HEAD'i (40 hane commit, zorunlu). Kapsam tabanıdır: HEAD'in atası, HEAD'den farklı,
            taban..HEAD'de birleştirme commit'i yok; betiğin blob'u tabanda ve HEAD'de aynı.

--out-dir   run_record'un --out dizini (aynı yol; run_record onu önceden açar). Depo-göreli, normal yol,
            docs/records/audits/2026-11/mdm-0220-dl1/ altında; içinde yalnız run_record'un stdout.txt / stderr.txt
            dosyaları olabilir.

Projeler (dört): app = Diten.MdmService.Application.Tests, api = Diten.MdmService.Api.Tests, arch =
TenantArchitecture.ArchitectureTests (yalnız AuditTrailStandardTests), py = scripts/tests/test_mdm_legal_entity_approval_
backfill_count.py (`python3 -m unittest discover -v`). Üç dotnet projesinde AYNI süzgeç (FILTER, talimat DOĞRULA 1–3).

Sıra (her dotnet / unittest komutundan önce yük kapısı: 1 dakikalık yük > 12 → 60 sn bekle, yeniden ölç; 15 dakikada
inmezse çıkış 4). Sabotajda kapı dosya değişmeden ÖNCE koşar; çok projeli sabotajda dosya her proje için ayrı değiştirilir
ve geri alınır, bekleme sırasında ağaç sabotajlı kalmaz. Çocuk süreç ortamı: DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod,
PYTHONDONTWRITEBYTECODE=1 (scripts/ altında __pycache__ izlenmeyen dosya bırakmaz).
  0  diff-scope.json · mongod-before.txt
        KAPSAM kapısı (AC-T10) --base..HEAD (`--no-renames`). Kapı: --base HEAD'in atası, HEAD'den farklı, arada
        birleştirme yok; betiğin blob'u --base'de ve HEAD'de aynı; değişen her yol İzinli; yeni
        dosyalar (A) ve değişen dosyalar (M) talimattaki listeyle birebir ve hepsi var; services/Diten.MdmService/tests
        altında yalnız yeni dosya (A); korunan dosyalar (LegalEntity.cs, MdmDocumentClassMaps.cs,
        LegalEntityOperationalStatusMigration.cs, ProductLegalEntityScopeActivationDebt.cs) değişmedi; adı RecoveryRunner
        ile biten yeni dosya yok; AuditTrailStandardTests.cs farkı yalnız eklemedir ve yorum dışı tek eklenen satır
        mdm-sirket-onay-aktarim-makbuzu girdisidir; defter farkı yalnız eklemedir ve tam bir "| mdm-sirket-onay-aktarim-
        makbuzu | c | yazıcı | ILegalEntityApprovalStatusBackfillStore.TransferAsync |" satırı taşır; DependencyInjection.cs
        farkı yalnız eklemedir ve yorum dışı tek eklenen satır deponun kaydıdır; Program.cs farkı yalnız eklemedir ve
        başlangıç çağrısı tam bir kez eklenmiştir; M3 test dosyasında "Release" yolu yok (Debug çıktısı); paket tabanda
        ve HEAD'de sha256 0227b308…; tutuş kaldırma kaydı mdm-mod0220-s22-hold-lift-owner-decision-02.md tabanda var ve
        0227b308'in tam sha256'sını taşır.
  1  tests-<p>.trx/.log · tests-summary.json
        DOĞRULA 1–4 (FILTER, -c Debug; py için unittest). Süzgeç §22'ye daraltılmıştır; her terim `.Sınıf.` biçiminde.
        Başlangıçta adı verilen her dotnet testinin sınıfı süzgeçte mi denetlenir; değilse çıkış 5. Yeşil: çıkış 0,
        sonuç dosyası okundu, derleme hatası yok, Failed yok, NotExecuted (py: skipped) 0, adı verilen her test Passed,
        zorunlu sınıflar koştu ve geçti, theory satırlarının TAM kümesi koştu ve geçti (FULL_ROWS: A1 / H1 dört değer, A2
        beş durum, B1 R01…R10, K1 / K2 altı istek durumu — APPROVED satırları dahil). Mimari (arch): kırmızılar YALNIZ
        ARCH_KNOWN'daki iki kayıtlı satır olabilir (tests/known-failures.tsv:2-3, BL-615); sınıfın geri kalan her testi
        geçer; dotnet çıkışı o yüzden aranmaz, known_failures check çıkış 0 ayrıca istenir. Kırmızı bir koşunun
        günlüğünde OWNED_TEST_MONGO_*, MdmHttpHost.cs mongod iletisi (MONGO_HOST_FAIL, dosyadan birebir) ya da py geri
        izinde pymongo.errors bağlantı hatası görülürse → çıkış 2 "DURUR — kendi mongod'u yok" (talimat durma koşulu; Mongo testleri atlanmaz, kırmızısı ürün kırmızısı sayılmaz).
  1b anchors.json — bütün sabotajların çapaları dosyaya dokunmadan denetlenir; biri tam bir kez değilse çıkış 2
        "DURUR — çapa yok". Çapalar tamamsa ve taban yeşil değilse sabotaj koşmaz: çıkış 1.
  2  sabotage-<S>-<p>.trx|.log · sabotage-summary.json
        Talimattaki sabotaj listesi birebir (S1a…S6 v1.4'ten aynen; T6a…T13b paket §22.4 sabotaj listesinden). Her
        (sabotaj, proje): `git status` yalnız --out-dir; çapa tam bir kez; yük kapısı; değiştir; test; dosyanın önceki
        baytlarına geri al, baytları yeniden okuyarak karşılaştır; `git diff --exit-code -- <dosya>` çıkış 0; `git status
        --porcelain` yalnız --out-dir altı. Tuttu: sonuç dosyası okundu, derleme hatası yok, mongod hatası yok, denetim
        testi (X1 app / X2 api / X3 py; sabotajdan etkilenmez, aynı mongod) Passed,
        toplam = o projenin taban toplamı, adı verilen testler EN AZ Failed kümesinde (fazladan kırmızı yazılır,
        kaldırmaz); satırlı sabotajlarda (S1a, T6a/b/c/d/f, T12) theory satırları satır düzeyinde Failed. Derleme
        hatası ya da sonuç dosyasız koşu kırmızı sayılmaz (o sabotaj tutmadı). Bir sabotaj koşusunda OWNED_TEST_MONGO_*
        görülürse çıkış 2 (kırmızı mongod'dan, sabotajdan değil).
  3  tests-final-<p>.trx/.log · tests-final-summary.json — 1 ile aynı; yeşil ve toplamlar tabanla aynı.
        known-failures-<p>.txt — `python3 scripts/known_failures.py check <son TRX> --suite mdm-app | mdm-api |
        TenantArchitecture.ArchitectureTests` (çıkış 0 beklenir).
  4  build-api.log · ac-t5-grep.txt · ac-t5-summary.json — AC-T5 (ve AC-T10 derleme yarısı): `dotnet build` MdmService
        Api (-c Debug) çıkış 0 ve derleme hatası yok; `git grep -n "LegalEntityLookupDto" -- services/ frontend/ tests/`
        çıktısında tek yapım yeri LegalEntityModels.cs içindeki ToLookupDto.
  5  smoke-<ad>.trx/.log · ac-t4-smoke-summary.json — AC-T4 regresyon dumanı (talimat DOĞRULA 7): "regresyon dumanı;
        uyumluluk kanıtı değildir" — kabul şartı DEĞİL; kırmızısı çıkış kodunu değiştirmez.
  6  mongod-after.txt · summary.json — AC başına sonuç (AC-T1…AC-T13), artefakt ve test / satır; KAPSAM kapısı.

Çıkış kodları:
    0  KABUL KANITI YEŞİL — AC-T1…AC-T13 geçti ve KAPSAM kapısı tuttu
    1  KIRMIZI — ölçülen bir beklenti tutmadı (taban / son koşu yeşil değil, bir sabotaj tutmadı, derleme, AC-T5
       taraması, known_failures, KAPSAM) — adıyla yazılır
    2  DURUR — ölçülemedi: çapa yok (tam bir kez değil), geri alma doğrulanamadı, --out-dir dışında değişiklik,
       OWNED_TEST_MONGO_* (kendi mongod'u yok), dotnet / python başlatılamadı / zaman aşımı, sinyal, beklenmeyen hata
    4  BEKLER — 1 dakikalık yük 15 dakika boyunca 12 üstünde
    5  kullanım ya da ortam eksik (--out-dir, dotnet, mongod, pymongo, DITEN_TEST_MONGOD farklı değerde)
Her yolda (hata, sinyal, erken çıkış) sabotaj geri alınır: try/finally + atexit + SIGTERM/SIGINT/SIGHUP. Çalışan alt
süreç önce SIGTERM alır, süre dolunca SIGKILL. SIGKILL ile öldürülen bu betik geri alamaz: o zaman `git status` elle
ölçülür ve `git checkout -- <dosya>` kule tarafından yapılır.

Çapa biçimleri. "blok" çapası (S1a…S6, v1.4'ten aynen): dosyada bayt bayt tam bir kez geçen çok satırlı metin. "satır"
çapası (T6a…T13b, yeni): baştaki / sondaki boşluk dışında içeriği çapaya EŞİT tek bir satır, dosyada tam bir kez; girinti
serbesttir, değişiklik yalnız o satırın içinde yapılır. Satır çapaları talimat NASIL'daki "çapa satırları"dır (sözleşme);
işçi başka biçimde yazarsa çapa tutmaz ve betik çıkış 2 verir (kule çapayı düzeltir, betik ve sha256 yenilenir).

KIRMIZI TABAN (beklenen): betik kod yazılmadan önce yazıldı. Bugünkü ağaçta (talimat Expected HEAD; kod, yeni dosyalar ve
yeni test sınıfları yok) `--base <Expected HEAD>` ile koşulursa: KAPSAM kapısı tutmaz (--base = HEAD), taban testleri yeşil
değildir (yeni test sınıfları "yok"; py koşusu 0 test), çapa ön denetimi S2…S6'da LegalEntityModels.cs içindeki
ApprovalStatus çapalarını ve T6a…T13b'de yeni dosyaları bulamaz ve betik "DURUR — çapa yok" ile ÇIKIŞ 2 verir; sabotaj,
son koşu, derleme ve duman koşmaz. Kırmızı tabanın beklenen sonucu budur.

Ölçüm sınırı: betik kule tarafından yalnız `python3 -c "import ast; ast.parse(...)"` ile denetlendi; dotnet, unittest ve
betik koşulmadı. TRX `testName` biçimi (Ad.Alanı.Sınıf.Yöntem[(argümanlar)]) xUnit varsayılanıdır; karşılaştırma
Sınıf.Yöntem düzeyindedir, satır denetimi argüman metninde büyük/küçük harf duyarsız sözcük aramasıdır. unittest -v
çıktısı Python 3.9 ("test_x (modül.Sınıf) ... ok") ve 3.11+ ("test_x (modül.Sınıf.test_x) ... ok") biçimlerinde
okunur; sonuç bir docstring satırından sonra gelebilir. Süzgeç §22 dışındaki LegalEntity testlerini bilerek dışarıda
bırakır; onların koşusu PR CI'ındaki tam mdm-app / mdm-api koşusudur. Kayıt, sabotajın kodu ölçtüğünü değil yalnız bu
koşuda bu sonuçların alındığını gösterir (bağımsız inceleme).
"""
from __future__ import annotations

import argparse
import atexit
import contextlib
import hashlib
import importlib.util
import json
import os
import posixpath
import re
import shutil
import signal
import subprocess
import sys
import time
import xml.etree.ElementTree as ET
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
SCRIPT = "execution/domains/master-data-management/work-packs/scripts/mdm_0220_dl1_accept.py"
PROMPT = "execution/domains/master-data-management/work-packs/prompts/MDM-0220-DL1-v1.6.md"
PACK = "execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md"
PACK_SHA256 = "0227b308ca69cf80996d68c7ac99975fad88abe4c095569d9d4325d6e5cc11d1"
EVIDENCE_PREFIX = "docs/records/audits/2026-11/mdm-0220-dl1/"
MONGOD = "/opt/homebrew/bin/mongod"
FILTER_CLASSES = (
    # v1.4 (AC-T1…T5)
    "LegalEntityLookupApprovalStatusTests", "LegalEntityReferenceValidationTests", "LegalEntitiesControllerPermissionTests",
    "LegalEntityLookupValidationHttpTests", "LegalEntityLookupConsumerReadFormTests",
    # v1.5 (AC-T6…T13, AC-T10'un değişmeden geçen sözleşme testi, AC-T8 / AC-T13'ün mimari testi)
    "LegalEntityApprovalBackfillTransferTests", "LegalEntityApprovalBackfillNoMaintenanceModeTests",
    "LegalEntityApprovalBackfillOneTimeTests", "LegalEntityApprovalBackfillReceiptTests", "LegalEntityCreateApprovedTests",
    "LegalEntityApprovalBackfillStartupTests", "LegalEntityApprovalBackfillAuditTests", "LegalEntityCreateApprovedHttpTests",
    "ProductLegalEntityScopeWriteAdmissionContractTests", "AuditTrailStandardTests",
    # v1.6 (FU01 F-10 emsali): sabotajdan etkilenmeyen, aynı mongod'u kullanan denetim testleri
    "LegalEntityApprovalBackfillMongoControlTests", "LegalEntityApprovalBackfillHostControlTests",
)
FILTER = "|".join(f"FullyQualifiedName~.{c}." for c in FILTER_CLASSES)   # talimat DOĞRULA 1–3 ile birebir
LOAD_LIMIT = 12.0
DOTNET_TIMEOUT = 2400
PY_TIMEOUT = 1200
CHILD_GRACE = 30
RUN_RECORD_FILES = {"stdout.txt", "stderr.txt"}
BUILD_ERROR = re.compile(r"\b(?:error|hata)\s+(?:CS|MSB|NU|NETSDK)\d+", re.I)
OWNED_MONGO = re.compile(r"OWNED_TEST_MONGO_[A-Z_]+")
# MdmHttpHost.cs kendi mongod'u açılmazsa OWNED_TEST_MONGO_ belirteci üretmez; iletiler dosyadan birebir (MdmHttpHost.cs
# :73, :140, :315, :319, :413, :432-433). Günlükte biri görülürse koşu mongod'dan kırmızıdır → çıkış 2 (v1.6, FU01 F-10).
MONGO_HOST_FAIL = (
    "set DITEN_TEST_MONGOD or install MongoDB.",
    "The throwaway mongod bound the SHARED port 27017. Refusing to run.",
    "The standalone throwaway mongod bound the SHARED port 27017.",
    "The host did not take the throwaway Mongo (port",
    "The host did not take the throwaway database (",
    "MdmHttpHost has not been started.",
)
# py: testin KENDİ pymongo bağlantı hatası (geri izde nitelikli ad). Sayım betiği hatada yalnız çıplak tür adı yazar
# (paket §22.3.1 E), bu yüzden C10'un kasıtlı erişilemeyen sunucusu bu kalıba girmez.
PYMONGO_FAIL = re.compile(r"pymongo\.errors\.(?:ServerSelectionTimeoutError|ConnectionFailure|AutoReconnect|NetworkTimeout)")

MDM = "services/Diten.MdmService"
SRC_PREFIX = f"{MDM}/src/"
TESTS_PREFIX = f"{MDM}/tests/"
LE = f"{MDM}/src/Diten.MdmService.Application/Features/LegalEntity"
MODELS = f"{LE}/LegalEntityModels.cs"
HANDLER = f"{LE}/Handlers/QueryHandlers/ValidateLegalEntityReferenceHandler.cs"
COMMAND = f"{LE}/Commands/BackfillLegacyLegalEntityApprovalStatusCommand.cs"
BF_HANDLER = f"{LE}/Handlers/CommandHandlers/BackfillLegacyLegalEntityApprovalStatusHandler.cs"
STORE_IF = f"{MDM}/src/Diten.MdmService.Domain/Repositories/ILegalEntityApprovalStatusBackfillStore.cs"
STORE = f"{MDM}/src/Diten.MdmService.Persistence/Repositories/LegalEntityApprovalStatusBackfillStore.cs"
PERSIST_DI = f"{MDM}/src/Diten.MdmService.Persistence/DependencyInjection.cs"
RUNNER = f"{MDM}/src/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalStatusBackfillRunner.cs"
PROGRAM = f"{MDM}/src/Diten.MdmService.Api/Program.cs"
COUNT_SCRIPT = "scripts/data-load/mdm_legal_entity_approval_backfill_count.py"
COUNT_TEST = "scripts/tests/test_mdm_legal_entity_approval_backfill_count.py"
LEDGER = "tests/architecture/audit-ledger/Diten.MdmService.md"
ARCH_TEST = "tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs"
API_SRC = f"{MDM}/src/Diten.MdmService.Api/Diten.MdmService.Api.csproj"
PROTECTED_UNCHANGED = (
    f"{MDM}/src/Diten.MdmService.Domain/Entities/LegalEntity.cs",
    f"{MDM}/src/Diten.MdmService.Persistence/Configurations/MdmDocumentClassMaps.cs",
    f"{MDM}/src/Diten.MdmService.Persistence/Configurations/LegalEntityOperationalStatusMigration.cs",
    f"{MDM}/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeActivationDebt.cs",
)
# paket §22.3 İzinli yollar — "(new)" olanlar A, ötekiler M
NEW_FILES = (COMMAND, BF_HANDLER, STORE_IF, STORE, RUNNER, COUNT_SCRIPT, COUNT_TEST)
MODIFIED_FILES = (MODELS, PERSIST_DI, PROGRAM, LEDGER, ARCH_TEST)
ALLOWED_FILES = NEW_FILES + MODIFIED_FILES
ALLOWED_PREFIXES = (TESTS_PREFIX, EVIDENCE_PREFIX)
TRAIL = "mdm-sirket-onay-aktarim-makbuzu"
LEDGER_ROW = f"| {TRAIL} | c | yazıcı | ILegalEntityApprovalStatusBackfillStore.TransferAsync |"

PROJECTS = {
    "app": f"{MDM}/tests/Diten.MdmService.Application.Tests/Diten.MdmService.Application.Tests.csproj",
    "api": f"{MDM}/tests/Diten.MdmService.Api.Tests/Diten.MdmService.Api.Tests.csproj",
    "arch": "tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj",
    "py": COUNT_TEST,
}
DOTNET_PROJECTS = ("app", "api", "arch")
SUITES = {"app": "mdm-app", "api": "mdm-api", "arch": "TenantArchitecture.ArchitectureTests"}
# tests/known-failures.tsv:2-3'teki açık iki satır (BL-615; Sınıf.Yöntem) — mimari projede YALNIZ bunlar kırmızı olabilir;
# parmak izi known_failures check'te (emsal mdm_fu07_dl1_accept.py ARCH_KNOWN). Talimat v1.6 DOĞRULA 3.
ARCH_KNOWN = frozenset({
    "AuditTrailStandardTests.EveryWriteCommand_IsAudited_OrADeclaredException_OrKnownDebt",
    "AuditTrailStandardTests.EveryServiceWithWriteCommands_HasALedger_AndCommandNamesAreUnambiguous",
})
HOLD_LIFT = "docs/records/decisions/2026-11/mdm-mod0220-s22-hold-lift-owner-decision-02.md"   # 0227b308'e bağlı tutuş kaldırma
M3_FILE = f"{MDM}/tests/Diten.MdmService.Application.Tests/LegalEntityApprovalBackfillNoMaintenanceModeTests.cs"
PY_ARGV = ["-m", "unittest", "discover", "-v", "-s", "scripts/tests", "-p", Path(COUNT_TEST).name]

# talimat NASIL — adlar sözleşmedir
APP_NEW = "LegalEntityLookupApprovalStatusTests"
APP_EXISTING = "LegalEntityReferenceValidationTests"
APP_PERM = "LegalEntitiesControllerPermissionTests"
APP_FENCE = "ProductLegalEntityScopeWriteAdmissionContractTests"
API_HTTP = "LegalEntityLookupValidationHttpTests"
API_READ = "LegalEntityLookupConsumerReadFormTests"
T6 = "LegalEntityApprovalBackfillTransferTests"
T7_HOST = "LegalEntityApprovalBackfillStartupTests"
T7_MODE = "LegalEntityApprovalBackfillNoMaintenanceModeTests"
T8 = "LegalEntityApprovalBackfillAuditTests"
T9_STATIC = "CountScriptStaticTests"
T9_LIVE = "CountScriptLiveTests"
T11 = "LegalEntityApprovalBackfillOneTimeTests"
T12_APP = "LegalEntityCreateApprovedTests"
T12_API = "LegalEntityCreateApprovedHttpTests"
T13 = "LegalEntityApprovalBackfillReceiptTests"
ARCH = "AuditTrailStandardTests"
TESTS = {
    # v1.4 — AC-T1…T5
    "A1": ("app", f"{APP_NEW}.Active_entity_returns_approval_status_in_upper_case"),
    "A2": ("app", f"{APP_NEW}.Non_active_entity_is_404_even_when_approved"),
    "A3": ("app", f"{APP_NEW}.Active_rejected_entity_is_200_and_referenceable"),
    "A4": ("app", f"{APP_NEW}.Contract_example_deserializes_unchanged"),
    "E1": ("app", f"{APP_EXISTING}.Active_same_tenant_legal_entity_is_referenceable"),
    "H1": ("api", f"{API_HTTP}.Lookup_validation_carries_approval_status_over_http"),
    "H2": ("api", f"{API_HTTP}.Not_found_answers_are_unchanged_for_missing_deleted_other_tenant_and_non_active_approved"),
    "H3": ("api", f"{API_HTTP}.Active_rejected_is_200_and_referenceable_over_http"),
    "H4": ("api", f"{API_HTTP}.Lookup_validation_json_has_exactly_seven_properties"),
    "H5": ("api", f"{API_HTTP}.Lookup_list_items_have_the_same_seven_properties"),
    "R1": ("api", f"{API_READ}.Lookup_validation_body_reads_in_both_consumer_forms"),
    "R2": ("api", f"{API_READ}.Lookup_list_item_reads_in_both_consumer_forms"),
    # v1.5 — AC-T6
    "B1": ("app", f"{T6}.Transfer_rule_holds_for_each_seed_row"),
    "B2": ("app", f"{T6}.Cross_tenant_command_before_the_run_is_not_applicable_and_changes_nothing"),
    "B3": ("app", f"{T6}.Second_run_changes_nothing_and_each_tenant_has_one_marker"),
    # AC-T7
    "M1": ("api", f"{T7_HOST}.First_answer_after_start_is_approved"),
    "M2": ("api", f"{T7_HOST}.Store_failure_at_start_stops_the_host"),
    "M3": ("app", f"{T7_MODE}.No_maintenance_mode_leaves_the_element_absent"),
    # v1.6 tur 2: AC-T7 testlerinin KENDİ mongod'ları için denetim (T7a / T7b koşusunda Passed olmalı)
    "M4": ("api", f"{T7_HOST}.Derived_host_mongod_answers_ping"),
    "M5": ("app", f"{T7_MODE}.Standalone_mongod_answers_ping"),
    # AC-T8
    "U1": ("api", f"{T8}.Each_transfer_forwards_one_system_audit_record"),
    "U2": ("api", f"{T8}.Not_applicable_call_forwards_nothing"),
    "U3": ("api", f"{T8}.Two_runners_together_forward_once_per_transfer"),
    # AC-T9 (Python)
    "C1": ("py", f"{T9_STATIC}.test_only_read_calls_on_mongo_objects"),
    "C2": ("py", f"{T9_STATIC}.test_no_apply_and_connection_only_from_environment"),
    "C3": ("py", f"{T9_STATIC}.test_client_opened_with_standard_uuid_representation"),
    "C4": ("py", f"{T9_STATIC}.test_filters_equal_the_pack_rule"),
    "C5": ("py", f"{T9_LIVE}.test_dry_run_on_ac_t6_seed"),
    "C6": ("py", f"{T9_LIVE}.test_known_tenant_filter_gives_a_nonzero_count"),
    "C7": ("py", f"{T9_LIVE}.test_verify_after_transfer_and_with_late_rows"),
    "C8": ("py", f"{T9_LIVE}.test_tenantless_row_exits_4"),
    "C9": ("py", f"{T9_LIVE}.test_verify_before_the_runner_exits_3"),
    "C10": ("py", f"{T9_LIVE}.test_connection_string_never_printed"),
    # AC-T10 (var olan sözleşme testi, değişmeden)
    "P1": ("app", f"{APP_FENCE}.Every_recovery_runner_reads_the_fence_or_is_a_named_debt"),
    # AC-T11
    "O1": ("app", f"{T11}.Late_rows_in_a_marked_tenant_keep_their_value_and_read_draft"),
    "O2": ("app", f"{T11}.Interrupted_run_writes_no_marker_and_the_next_run_finishes"),
    "O3": ("app", f"{T11}.Deleted_marker_transfers_the_late_rows_with_two_receipts"),
    "O4": ("app", f"{T11}.Re_transfer_writes_a_second_receipt_and_the_start_goes_on"),
    # AC-T12
    "K1": ("app", f"{T12_APP}.Create_stores_approved_whatever_the_request_sends"),
    "K2": ("api", f"{T12_API}.Post_creates_approved_and_lookup_answers_approved"),
    # AC-T13
    "Q1": ("app", f"{T13}.Each_transfer_has_exactly_one_receipt_with_every_field"),
    "Q2": ("app", f"{T13}.Two_runners_together_write_one_receipt_per_transfer"),
    "Q3": ("app", f"{T13}.Receipt_insert_failure_leaves_the_row_eligible_and_no_marker"),
    "Q4": ("app", f"{T13}.Without_transactions_nothing_is_written_and_the_start_stops"),
    # v1.6 denetim testleri — her sabotaj koşusunda o projede Passed olmalı (yoksa sabotaj "tutmadı")
    "X1": ("app", "LegalEntityApprovalBackfillMongoControlTests.Owned_mongod_answers_and_a_typed_legal_entity_round_trips"),
    "X2": ("api", "LegalEntityApprovalBackfillHostControlTests.Shared_host_serves_health_from_its_own_mongod"),
    "X3": ("py", f"{T9_LIVE}.test_owned_mongod_answers_ping"),
}
CODE_OF = {name: code for code, (_, name) in TESTS.items()}
CONTROL = ("X1", "X2", "X3")   # proje başına sabotaj denetim testi
REQUIRED_CLASSES = {
    "app": (APP_NEW, APP_EXISTING, APP_PERM, APP_FENCE, T6, T7_MODE, T11, T12_APP, T13,
            "LegalEntityApprovalBackfillMongoControlTests"),
    "api": (API_HTTP, API_READ, T7_HOST, T8, T12_API, "LegalEntityApprovalBackfillHostControlTests"),
    "arch": (ARCH,),
    "py": (T9_STATIC, T9_LIVE),
}
NON_APPROVED_ROWS = ("DRAFT", "SUBMITTED", "REJECTED")
T12_ROWS = ("omitted", "null", "DRAFT", "Rejected", "7")   # paket AC-T12 sabotajı: bu beş durum kırmızı; "APPROVED" değil
# Yeşil koşuda theory satırlarının TAM kümesi koşmuş ve geçmiş olmalı (talimat v1.6; R10 ve APPROVED satırları dahil).
FULL_ROWS = {
    "A1": ("DRAFT", "SUBMITTED", "APPROVED", "REJECTED"),
    "A2": ("Draft", "InReview", "Approved", "Suspended", "Archived"),
    "H1": ("DRAFT", "SUBMITTED", "APPROVED", "REJECTED"),
    "B1": tuple(f"R{n:02d}" for n in range(1, 11)),
    "K1": T12_ROWS + ("APPROVED",),
    "K2": T12_ROWS + ("APPROVED",),
}

# talimat DOĞRULA 7 — AC-T4 regresyon dumanı (değişiklik yok, yalnız koş)
SMOKE = (
    ("manufacturing", "services/Diten.ManufacturingService/tests/Diten.ManufacturingService.Tests/Diten.ManufacturingService.Tests.csproj",
     "FullyQualifiedName~MdmLegalEntityReferenceValidatorTests"),
    ("supplychain", "services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Diten.SupplyChainService.Tests.csproj",
     "FullyQualifiedName~LegalEntityScopeValidatorTests"),
    ("planning", "services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/Diten.PlanningService.Cycles.Tests.csproj",
     "FullyQualifiedName~MrpUpstreamReaderTests|FullyQualifiedName~LiveHistoryImportReferencesTests"),
    ("web", "frontend/Diten.Web.Tests/Diten.Web.Tests.csproj", "FullyQualifiedName~CompanySelectionTests"),
)
SMOKE_NOT_RUN = {
    "Platform MdmLegalEntityReferenceValidatorTests": "koşmadı — §22.6a Platform sahibinin (§22.4 AC-T4 listesinde yok)",
    "Platform MdmLegalEntityShortCodeReader (okuma noktası 14)": "koşmadı — Platform sahibinin (Beste, FU-RCS-15); "
        "docs/records/decisions/2026-11/mdm-0220-dl1-platform-reader-owner-decision-01.md",
    "CRM (parser testi yok), Inventory, HCM, SafetyStock": "koşmadı — §22.6a sahibinin",
    "MdmService tam mdm-app / mdm-api": "yerelde koşmadı — PR CI'ında",
}


@dataclass(frozen=True)
class Edit:
    path: str
    anchor: str     # blok: dosyada bayt bayt tam bir kez · satır: içeriği (strip) buna eşit tek satır, dosyada tam bir kez
    old: str        # çapada tam bir kez
    new: str
    line: bool = False


@dataclass(frozen=True)
class Sabotage:
    key: str
    what: str
    edits: tuple
    projects: tuple
    expected: tuple          # TESTS kodları — en az Failed kümesinde
    rows: tuple = ()         # ((kod, (satır sözcüğü, …)), …) — theory satırları en az Failed
    acs: tuple = ()
    controls: tuple = ()     # ek denetim testleri (TESTS kodları) — o projede Passed olmalı (sabotajdan etkilenmez)


# ── çapalar ─────────────────────────────────────────────────────────────────────────────────────────────────────────
# Blok çapaları (v1.4, aynen): ValidateLegalEntityReferenceHandler.cs:20 (bugün var); LegalEntityModels.cs çapaları talimat
# NE (1)'deki değişiklikten sonraki hâldir (bugün yok — kırmızı taban).
HANDLER_LINE = "        if (entity is null || entity.OperationalStatus != LegalEntityOperationalStatus.Active)\n"
DTO_HEAD = "public sealed record LegalEntityLookupDto(\n    Guid LegalEntityId,\n    string Code,\n"
DTO_TAIL = "    bool Referenceable,\n    string ApprovalStatus);\n"
MAP_TAIL = "            e.IsReferenceable,\n            e.ApprovalStatus.ToString().ToUpperInvariant());\n"
# Satır çapaları (v1.5) — talimat NASIL "çapa satırları"; hepsi bugün yok (kırmızı taban).
L_APPLY = "entity.ApprovalStatus = LegalEntityApprovalStatus.Approved;"
L_NOT_DELETED = "Builders<LegalEntity>.Filter.Eq(x => x.IsDeleted, false),"
L_ABSENT = "Builders<LegalEntity>.Filter.Exists(x => x.ApprovalStatus, false),"
L_DRAFT = "Builders<LegalEntity>.Filter.Eq(x => x.ApprovalStatus, LegalEntityApprovalStatus.Draft)));"
L_WRITE = ("var writeFilter = Builders<LegalEntity>.Filter.And(Builders<LegalEntity>.Filter.Eq(x => x.TenantId, tenantId), "
           "Builders<LegalEntity>.Filter.Eq(x => x.Id, legalEntityId), EligibleFilter());")
L_RECEIPT_ID = 'var receiptId = $"{tenantId:D}:{legalEntityId:D}:{Guid.NewGuid():D}";'
L_RECEIPT_INSERT = "await InsertReceiptAsync(session, receipt, cancellationToken);"
L_MARKER = "if (await store.MarkerExistsAsync(tenantId, cancellationToken))"
L_GATE = "if (apiStartupExecutionMode.RunStartupMaintenance)"
L_CALL = ("await app.Services.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>()"
          ".RunAsync(app.Lifetime.ApplicationStopping);")
L_MARKERS = "IAuditTenantProvider, IAuditSystemActor, IAuditFailureRepeatFilter"
L_REPEAT = ('public bool ShouldAuditFailure(string? refusalCode) => '
            '!string.Equals(refusalCode, "LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE", StringComparison.Ordinal);')
L_CLIENT = 'client = pymongo.MongoClient(uri, uuidRepresentation="standard")'
L_TENANT = "tenant = uuid.UUID(args.tenant) if args.tenant else None"
STATUS_IN_456 = ("Builders<LegalEntity>.Filter.In(x => x.OperationalStatus, new[] { LegalEntityOperationalStatus.Active, "
                 "LegalEntityOperationalStatus.Suspended, LegalEntityOperationalStatus.Archived }),")
SEED = tuple(f"R{n:02d}" for n in range(1, 11))


def ln(path: str, anchor: str, old: str, new: str) -> Edit:
    return Edit(path, anchor, old, new, line=True)


SABOTAGES = (
    # ── v1.4, aynen (talimat v1.5 Sabotajlar S1a…S6) ──
    Sabotage("S1a", "ValidateLegalEntityReferenceHandler.cs:20 — koşula `|| entity.ApprovalStatus != LegalEntityApprovalStatus.Approved`",
             (Edit(HANDLER, HANDLER_LINE, "LegalEntityOperationalStatus.Active)",
                   "LegalEntityOperationalStatus.Active || entity.ApprovalStatus != LegalEntityApprovalStatus.Approved)"),),
             ("app", "api"), ("A1", "A3", "E1", "H1", "H3"),
             rows=(("A1", NON_APPROVED_ROWS), ("H1", NON_APPROVED_ROWS)), acs=("AC-T2",)),
    Sabotage("S1b", "ValidateLegalEntityReferenceHandler.cs:20 — `entity is null || (OperationalStatus != Active && "
                    "ApprovalStatus != Approved)`",
             (Edit(HANDLER, HANDLER_LINE, "entity is null || entity.OperationalStatus != LegalEntityOperationalStatus.Active",
                   "entity is null || (entity.OperationalStatus != LegalEntityOperationalStatus.Active && "
                   "entity.ApprovalStatus != LegalEntityApprovalStatus.Approved)"),),
             ("app", "api"), ("A2", "H2"), acs=("AC-T2",)),
    Sabotage("S2", "LegalEntityModels.cs — ApprovalStatus üyesi ve eşlemesi çıkarıldı (yalnız Api)",
             (Edit(MODELS, DTO_TAIL, ",\n    string ApprovalStatus);", ");"),
              Edit(MODELS, MAP_TAIL, ",\n            e.ApprovalStatus.ToString().ToUpperInvariant());", ");")),
             ("api",), ("H4", "H5", "H1", "R1", "R2"), acs=("AC-T3",)),
    Sabotage("S3", "LegalEntityModels.cs — üyeye `[property: JsonPropertyName(\"approvalState\")]`",
             (Edit(MODELS, DTO_TAIL, "    string ApprovalStatus);",
                   '    [property: System.Text.Json.Serialization.JsonPropertyName("approvalState")] string ApprovalStatus);'),),
             ("app", "api"), ("H4", "H5", "H1", "A4", "R1", "R2"), acs=("AC-T3",)),
    Sabotage("S4", "LegalEntityModels.cs — ApprovalStatus eşlemesinde ToUpperInvariant kaldırıldı",
             (Edit(MODELS, MAP_TAIL, "e.ApprovalStatus.ToString().ToUpperInvariant());", "e.ApprovalStatus.ToString());"),),
             ("app", "api"), ("A1", "H1"), acs=("AC-T1",)),
    Sabotage("S5", "LegalEntityModels.cs — `string Code` → `string EntityCode` (konumsal; eşleme aynı; yalnız Api)",
             (Edit(MODELS, DTO_HEAD, "    string Code,\n", "    string EntityCode,\n"),),
             ("api",), ("R1", "R2", "H4", "H5"), acs=("AC-T3", "AC-T4")),
    Sabotage("S6", "LegalEntityModels.cs — `bool Referenceable` → `string Referenceable`, eşleme "
                   "`e.IsReferenceable ? \"true\" : \"false\"` (yalnız Api)",
             (Edit(MODELS, DTO_TAIL, "bool Referenceable,", "string Referenceable,"),
              Edit(MODELS, MAP_TAIL, "e.IsReferenceable,", 'e.IsReferenceable ? "true" : "false",')),
             ("api",), ("R1", "R2", "H4", "H5"), acs=("AC-T3", "AC-T4")),
    # ── v1.5, paket §22.4 sabotaj listesi birebir ──
    Sabotage("T6a", "AC-T6 (a) — uygunluk süzgecinin yok-alan dalı `$exists: false` yerine `Eq(ApprovalStatus, Draft)`",
             (ln(STORE, L_ABSENT, "Exists(x => x.ApprovalStatus, false)",
                 "Eq(x => x.ApprovalStatus, LegalEntityApprovalStatus.Draft)"),),
             ("app",), ("B1",), rows=(("B1", ("R01", "R02", "R03", "R04")),), acs=("AC-T6",)),
    Sabotage("T6b", "AC-T6 (b) — uygunluk süzgecinin `Draft` dalı kaldırıldı (Or'un iki kolu da yok-alan)",
             (ln(STORE, L_DRAFT, "Eq(x => x.ApprovalStatus, LegalEntityApprovalStatus.Draft)",
                 "Exists(x => x.ApprovalStatus, false)"),),
             ("app",), ("B1",), rows=(("B1", ("R05", "R06")),), acs=("AC-T6",)),
    Sabotage("T6c", "AC-T6 (c) — süzgeç `ApprovalStatus ≠ 3` olarak genişletildi",
             (ln(STORE, L_ABSENT, "Exists(x => x.ApprovalStatus, false)",
                 "Ne(x => x.ApprovalStatus, LegalEntityApprovalStatus.Approved)"),),
             ("app",), ("B1",), rows=(("B1", ("R07", "R08")),), acs=("AC-T6",)),
    Sabotage("T6d", "AC-T6 (d) — `IsDeleted == false` kaldırıldı",
             (ln(STORE, L_NOT_DELETED, "Builders<LegalEntity>.Filter.Eq(x => x.IsDeleted, false),",
                 "Builders<LegalEntity>.Filter.Empty,"),),
             ("app",), ("B1",), rows=(("B1", ("R09",)),), acs=("AC-T6",)),
    Sabotage("T6e", "AC-T6 (e) — yazım süzgecinden kiracı koşulu kaldırıldı",
             (ln(STORE, L_WRITE, "Builders<LegalEntity>.Filter.Eq(x => x.TenantId, tenantId), ", ""),),
             ("app",), ("B2",), acs=("AC-T6",)),
    Sabotage("T6f", "AC-T6 (f) — `OperationalStatus ∈ {4, 5, 6}` koşulu geri eklendi (yerine geçilen kural)",
             (ln(STORE, L_NOT_DELETED, "Builders<LegalEntity>.Filter.Eq(x => x.IsDeleted, false),",
                 "Builders<LegalEntity>.Filter.Eq(x => x.IsDeleted, false), " + STATUS_IN_456),),
             ("app",), ("B1",), rows=(("B1", ("R04", "R06")),), acs=("AC-T6",)),
    Sabotage("T7a", "AC-T7 — Program.cs başlangıç çağrısı kaldırıldı",
             (ln(PROGRAM, L_CALL, L_CALL, "await Task.CompletedTask;"),),
             ("api",), ("M1", "M2"), acs=("AC-T7",), controls=("M4",)),
    Sabotage("T7b", "AC-T7 — Program.cs `RunStartupMaintenance` kapısı ters çevrildi",
             (ln(PROGRAM, L_GATE, "(apiStartupExecutionMode.", "(!apiStartupExecutionMode."),),
             ("app", "api"), ("M3", "M1"), acs=("AC-T7",), controls=("M4", "M5")),
    Sabotage("T8a", "AC-T8 (a) — komuttan `IAuditSystemActor` kaldırıldı",
             (ln(COMMAND, L_MARKERS, "IAuditSystemActor, ", ""),),
             ("api",), ("U1",), acs=("AC-T8",)),
    Sabotage("T8b", "AC-T8 (b) — `ShouldAuditFailure` uygulanamaz kod için de true",
             (ln(COMMAND, L_REPEAT,
                 '!string.Equals(refusalCode, "LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE", StringComparison.Ordinal)',
                 "true"),),
             ("api",), ("U2",), acs=("AC-T8",)),
    Sabotage("T9a", "AC-T9 (a) — sayım betiğine bir `update_one` çağrısı eklendi (hiç yürümeyen dal; yalnız durağan test)",
             (ln(COUNT_SCRIPT, L_CLIENT, L_CLIENT,
                 L_CLIENT + '; _ = None if True else client.none.none.update_one({}, {"$set": {"x": 1}})'),),
             ("py",), ("C1",), acs=("AC-T9",)),
    Sabotage("T9b", "AC-T9 (b) — `--tenant` değeri UUID yerine metin olarak geçirildi",
             (ln(COUNT_SCRIPT, L_TENANT, "uuid.UUID(args.tenant)", "str(uuid.UUID(args.tenant))"),),
             ("py",), ("C6",), acs=("AC-T9",)),
    Sabotage("T9c", "AC-T9 (c) — `uuidRepresentation` kaldırıldı (pymongo 4 UNSPECIFIED temsilde uuid.UUID süzgecini "
                    "kodlayamaz → betik çıkış 2; bilinen kiracı süzgeci testi C6 çıkış 0 ve sayı 1 beklediği için yine kırmızı; "
                    "durağan C3 de kırmızı)",
             (ln(COUNT_SCRIPT, L_CLIENT, ', uuidRepresentation="standard")', ")"),),
             ("py",), ("C6", "C3"), acs=("AC-T9",)),
    Sabotage("T11a", "AC-T11 (a) — çalıştırıcı tamamlanma işaretini yok sayar",
             (ln(RUNNER, L_MARKER, "store.MarkerExistsAsync(tenantId, cancellationToken))",
                 "store.MarkerExistsAsync(tenantId, cancellationToken) && tenantId == Guid.Empty)"),),
             ("app",), ("O1",), acs=("AC-T11",)),
    Sabotage("T11b", "AC-T11 (b) — makbuz `_id` yeniden `t:id`",
             (ln(STORE, L_RECEIPT_ID, ":{Guid.NewGuid():D}\";", "\";"),),
             ("app",), ("O4",), acs=("AC-T11",)),
    Sabotage("T12", "AC-T12 — `Apply` yeniden `ParseEnum(r.ApprovalStatus, LegalEntityApprovalStatus.Draft)`",
             (ln(MODELS, L_APPLY, "LegalEntityApprovalStatus.Approved;",
                 "ParseEnum(r.ApprovalStatus, LegalEntityApprovalStatus.Draft);"),),
             ("app", "api"), ("K1", "K2"), rows=(("K1", T12_ROWS), ("K2", T12_ROWS)), acs=("AC-T12",)),
    Sabotage("T13a", "AC-T13 (a) — işlem içindeki makbuz eklemesi kaldırıldı",
             (ln(STORE, L_RECEIPT_INSERT, L_RECEIPT_INSERT, "await Task.CompletedTask;"),),
             ("app",), ("Q1",), acs=("AC-T13",)),
    Sabotage("T13b", "AC-T13 (b) — makbuz işlemin dışında, beklenmeden yazılır (satır işlemle kesinleşir, makbuz hatası onu "
                     "geri almaz)",
             (ln(STORE, L_RECEIPT_INSERT, L_RECEIPT_INSERT, "_ = InsertReceiptAsync(null, receipt, cancellationToken);"),),
             ("app",), ("Q3",), acs=("AC-T13",)),
)


class Stop(Exception):
    """A planned stop with an exit code and a verdict line."""

    def __init__(self, code: int, verdict: str):
        super().__init__(verdict)
        self.code = code
        self.verdict = verdict


# ── state ──────────────────────────────────────────────────────────────────────────────────────────────────────────
OUT = ""                        # repo-relative --out-dir
OUT_ABS = ROOT
STATE: dict = {"signal": None, "loads": []}
PENDING: dict = {}              # path → bytes before the sabotage (geri alma bekleyen)
CHILD: list = [None]            # the running child process (dotnet / python)


def emit(line: str) -> None:
    print(line, flush=True)


def rel(name: str) -> str:
    return f"{OUT}/{name}"


def write_json(name: str, obj) -> str:
    (OUT_ABS / name).write_text(json.dumps(obj, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")
    return rel(name)


def write_text(name: str, text: str) -> str:
    (OUT_ABS / name).write_text(text, encoding="utf-8")
    return rel(name)


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def artefact(stem: str, pkey: str) -> str:
    """Sonuç dosyasının adı: dotnet → TRX, py → unittest günlüğü."""
    return f"{stem}-{pkey}.log" if pkey == "py" else f"{stem}-{pkey}.trx"


# ── small tools ───────────────────────────────────────────────────────────────────────────────────────────────────
def run(argv: list, timeout: int = 120) -> tuple:
    done = subprocess.run(argv, cwd=ROOT, capture_output=True, text=True, timeout=timeout,
                          env=dict(os.environ, GIT_OPTIONAL_LOCKS="0"))
    return done.returncode, (done.stdout or ""), (done.stderr or "")


def git(*args: str) -> str:
    code, out, _ = run(["git", "-C", str(ROOT), *args])
    if code != 0:
        raise Stop(2, f"DURUR — git {' '.join(args[:2])} çıkış {code}")
    return out


def git_code(*args: str) -> int:
    return run(["git", "-C", str(ROOT), *args])[0]


def load_1min() -> float:
    code, out, _ = run(["uptime"], timeout=10)
    m = re.search(r"load averages?:\s*([0-9]+[.,][0-9]+)", out)
    if code == 0 and m:
        return float(m.group(1).replace(",", "."))
    return os.getloadavg()[0]


def load_gate(where: str) -> float:
    # Talimat: eşik üstünde 60 sn bekle ve yeniden ölç; 15 dakika boyunca inmezse dur.
    for attempt in range(16):
        load = load_1min()
        emit(f"yük ({where}): 1 dakikalık {load:.2f} (eşik {LOAD_LIMIT:.0f})")
        if load <= LOAD_LIMIT:
            STATE["loads"].append({"adım": where, "yük_1dk": round(load, 2)})
            return load
        if attempt < 15:
            time.sleep(60)
    raise Stop(4, f"BEKLER — 1 dakikalık yük 15 dakika boyunca {LOAD_LIMIT:.0f} üstünde ({where})")


def status_paths() -> list:
    """`git status --porcelain=v1 -z --untracked-files=all` paths (run_record.status_paths ile aynı okuma)."""
    items, paths, i = git("status", "--porcelain=v1", "-z", "--untracked-files=all").split("\0"), [], 0
    while i < len(items):
        item = items[i]
        if len(item) > 3:
            paths.append(item[3:])
            if item[0] in "RC":
                i += 1
                if i < len(items) and items[i]:
                    paths.append(items[i])
        i += 1
    return paths


def outside_out() -> list:
    return [p for p in status_paths() if not (p == OUT or p.startswith(OUT + "/"))]


def mongod_snapshot(name: str) -> None:
    code, out, _ = run(["ps", "-axo", "pid,lstart,command"], timeout=30)
    lines = [l for l in out.splitlines() if "mongod" in l and "grep" not in l] if code == 0 else []
    write_text(name, "".join(l + "\n" for l in lines) if lines else f"(mongod süreci yok · ps çıkış {code})\n")


def stop_child(grace: int) -> None:
    proc = CHILD[0]
    if proc is None or proc.poll() is not None:
        return
    proc.terminate()
    try:
        proc.wait(timeout=grace)
    except subprocess.TimeoutExpired:
        proc.kill()
        proc.wait()
    emit(f"alt süreç durduruldu: PID {proc.pid} çıkış {proc.returncode}")


def run_child(label: str, argv: list, env: dict, log_path: Path, timeout: int, grace: int) -> int:
    with open(log_path, "wb") as out:
        try:
            CHILD[0] = subprocess.Popen(argv, cwd=ROOT, env=env, stdout=out, stderr=subprocess.STDOUT,
                                        stdin=subprocess.DEVNULL)
        except OSError as exc:
            raise Stop(2, f"DURUR — {label}: {argv[0]} başlatılamadı ({type(exc).__name__})")
        try:
            return CHILD[0].wait(timeout=timeout)
        except subprocess.TimeoutExpired:
            stop_child(grace)
            raise Stop(2, f"DURUR — {label}: {timeout} sn içinde bitmedi")
        except BaseException:
            stop_child(grace)
            raise
        finally:
            CHILD[0] = None


def child_env() -> dict:
    env = dict(os.environ)
    env["DITEN_TEST_MONGOD"] = MONGOD
    env["PYTHONDONTWRITEBYTECODE"] = "1"
    return env


# ── TRX / unittest ──────────────────────────────────────────────────────────────────────────────────────────────────
def short_name(test_name: str) -> str:
    """Ad.Alanı.Sınıf.Yöntem(argümanlar) → Sınıf.Yöntem"""
    return ".".join(test_name.split("(", 1)[0].strip().split(".")[-2:])


def args_of(test_name: str) -> str:
    return test_name.split("(", 1)[1] if "(" in test_name else ""


def parse_trx(path: Path) -> dict | None:
    if not path.is_file():
        return None
    try:
        tree = ET.parse(str(path))
    except (ET.ParseError, OSError):
        return None
    results, counters = [], {}
    for el in tree.iter():
        tag = el.tag.rsplit("}", 1)[-1]
        if tag == "UnitTestResult":
            results.append({"ad": el.get("testName", ""), "sonuç": el.get("outcome", "")})
        elif tag == "Counters" and not counters:
            counters = {k: el.get(k) for k in ("total", "executed", "passed", "failed", "notExecuted")}
    results.sort(key=lambda r: r["ad"])
    return {"tests": results, "counters": counters}


UT_HEAD = re.compile(r"^(test\w*) \(([\w.]+)\)")
UT_RESULT = re.compile(r" \.\.\. (ok|FAIL|ERROR|skipped\b.*|expected failure|unexpected success)\s*$")
UT_RAN = re.compile(r"^Ran (\d+) tests? in ")


def parse_unittest(text: str) -> dict | None:
    """`python3 -m unittest -v` çıktısı → {"tests": [{"ad": "modül.Sınıf.yöntem", "sonuç": …}], "counters": …}."""
    results, current, ran = [], None, None
    for line in text.splitlines():
        head = UT_HEAD.match(line)
        if head:
            method, dotted = head.group(1), head.group(2).split(".")
            if dotted and dotted[-1] == method:          # 3.11+: (modül.Sınıf.yöntem)
                dotted = dotted[:-1]
            current = ".".join(dotted + [method])
        if current is not None:
            res = UT_RESULT.search(line)
            if res:
                word = res.group(1)
                outcome = ("Passed" if word == "ok" else "NotExecuted" if word.startswith("skipped") else "Failed")
                results.append({"ad": current, "sonuç": outcome, "ham": word[:200]})
                current = None
        m = UT_RAN.match(line)
        if m:
            ran = int(m.group(1))
    if ran is None or ran != len(results):
        return None
    results.sort(key=lambda r: r["ad"])
    return {"tests": results, "counters": {"ran": ran}}


def outcome_of(results: list, name: str) -> str:
    """Passed only when every result of that Sınıf.Yöntem passed; 'yok' when the test did not run."""
    outs = [r["sonuç"] for r in results if short_name(r["ad"]) == name]
    if not outs:
        return "yok"
    return "Passed" if all(o == "Passed" for o in outs) else "Failed"


def summarize(label: str, shown: list, code: int, started: float, out_name: str, log: Path, parsed: dict | None,
              result_file: str | None) -> dict:
    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    results = parsed["tests"] if parsed else []
    failed = sorted({short_name(r["ad"]) for r in results if r["sonuç"] not in ("Passed", "NotExecuted")})
    summary = {
        "komut": shown,
        "çıkış": code,
        "süre_sn": round(time.time() - started, 1),
        "trx": result_file,
        "günlük": rel(log.name),
        "trx_okundu": parsed is not None,
        "derleme_hatası": bool(BUILD_ERROR.search(text)),
        "owned_test_mongo": sorted(set(OWNED_MONGO.findall(text)) | {m for m in MONGO_HOST_FAIL if m in text}
                                   | set(PYMONGO_FAIL.findall(text))),
        "toplam": len(results),
        "geçen": sum(1 for r in results if r["sonuç"] == "Passed"),
        "not_executed": sum(1 for r in results if r["sonuç"] == "NotExecuted"),
        "kalan": failed,
        "trx_sayaçları": parsed["counters"] if parsed else {},
        "testler": results,
    }
    emit(f"  {label}: çıkış {code} · {summary['geçen']} / {summary['toplam']} geçti · NotExecuted "
         f"{summary['not_executed']} · kalan: {', '.join(CODE_OF.get(n, n) for n in failed) or 'yok'}"
         + (" · DERLEME HATASI" if summary["derleme_hatası"] else "") + ("" if parsed else " · SONUÇ DOSYASI YOK")
         + (f" · {', '.join(summary['owned_test_mongo'])}" if summary["owned_test_mongo"] else ""))
    return summary


def run_dotnet(label: str, argv_tail: list, trx_name: str) -> dict:
    """dotnet test <argv_tail> --logger trx → summary (no project-specific checks)."""
    trx = OUT_ABS / trx_name
    log = OUT_ABS / (trx_name[:-len(".trx")] + ".log")
    if trx.exists() or log.exists():
        raise Stop(2, f"DURUR — {rel(trx_name)} zaten var; her koşu yeni dosyaya yazar")
    argv = ["dotnet", "test", *argv_tail, "--logger", f"trx;LogFileName={trx}"]
    shown = ["DITEN_TEST_MONGOD=" + MONGOD, "dotnet", "test", *argv_tail, "--logger", f"trx;LogFileName={rel(trx_name)}"]
    emit(f"dotnet test ({label}) → {rel(trx_name)}")
    started = time.time()
    code = run_child(f"dotnet test ({label})", argv, child_env(), log, DOTNET_TIMEOUT, CHILD_GRACE)
    summary = summarize(label, shown, code, started, trx_name, log, parse_trx(trx), rel(trx_name) if trx.exists() else None)
    summary["dotnet_çıkış"] = code
    return summary


def run_unittest(label: str, log_name: str) -> dict:
    """python3 -m unittest discover -v (yalnız AC-T9 test dosyası) → summary."""
    log = OUT_ABS / log_name
    if log.exists():
        raise Stop(2, f"DURUR — {rel(log_name)} zaten var; her koşu yeni dosyaya yazar")
    argv = [sys.executable, *PY_ARGV]
    shown = ["DITEN_TEST_MONGOD=" + MONGOD, "PYTHONDONTWRITEBYTECODE=1", "python3", *PY_ARGV]
    emit(f"unittest ({label}) → {rel(log_name)}")
    started = time.time()
    code = run_child(f"unittest ({label})", argv, child_env(), log, PY_TIMEOUT, CHILD_GRACE)
    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    return summarize(label, shown, code, started, log_name, log, parse_unittest(text), None)


def run_project(pkey: str, label: str, stem: str) -> dict:
    name = artefact(stem, pkey)
    if pkey == "py":
        return run_unittest(label, name)
    return run_dotnet(label, [PROJECTS[pkey], "-c", "Debug", "--filter", FILTER], name)


def project_test(pkey: str, label: str, stem: str) -> dict:
    summary = run_project(pkey, label, stem)
    results = summary["testler"]
    summary["proje"] = PROJECTS[pkey]
    summary["süzgeç"] = FILTER if pkey in DOTNET_PROJECTS else " ".join(PY_ARGV)
    summary["adlandırılmış"] = {c: {"test": n, "sonuç": outcome_of(results, n)} for c, (p, n) in TESTS.items() if p == pkey}
    classes = {}
    for cls in REQUIRED_CLASSES[pkey]:
        rows = [r for r in results if short_name(r["ad"]).split(".")[0] == cls]
        # mimari: kayıtlı iki bilinen kırmızı (ARCH_KNOWN) dışarıda; sınıfın GERİ KALAN her testi geçmeli
        judged = [r for r in rows if not (pkey == "arch" and short_name(r["ad"]) in ARCH_KNOWN)]
        classes[cls] = {"satır": len(rows), "yöntemler": sorted({short_name(r["ad"]).split(".", 1)[1] for r in rows}),
                        "hepsi_geçti": bool(judged) and all(r["sonuç"] == "Passed" for r in judged)}
    summary["zorunlu_sınıflar"] = classes
    if pkey == "arch":
        summary["mimari"] = {"bilinen_kırmızı_izinli": sorted(ARCH_KNOWN),
                             "bilinen_dışı_kırmızı": sorted(set(summary["kalan"]) - ARCH_KNOWN)}
    rows_check = {}
    for code, tokens in FULL_ROWS.items():
        if TESTS[code][0] != pkey:
            continue
        name = TESTS[code][1]
        passed_args = [args_of(r["ad"]) for r in results if short_name(r["ad"]) == name and r["sonuç"] == "Passed"]
        missing = [t for t in tokens if not any(re.search(rf"\b{re.escape(t)}\b", a, re.I) for a in passed_args)]
        rows_check[code] = {"test": name, "beklenen_satırlar": list(tokens), "geçen_satır": len(passed_args),
                            "eksik": missing}
    summary["theory_satırları"] = rows_check
    return summary


def green(s: dict | None, base_total: int | None = None, pkey: str = "") -> bool:
    """Yeşil: sonuç dosyası okundu, derleme hatası yok, NotExecuted 0, OWNED_TEST_MONGO_* yok, adı verilen her test ve zorunlu
    sınıfların her testi geçti, theory satırlarının TAM kümesi koştu ve geçti (FULL_ROWS), toplam tabanla aynı. Mimari
    (arch): kırmızılar yalnız ARCH_KNOWN içinde olabilir (dotnet çıkışı o yüzden aranmaz; known_failures check ayrıca)."""
    if not (s and s["trx_okundu"] and not s["derleme_hatası"] and s["toplam"] > 0 and s["not_executed"] == 0
            and not s["owned_test_mongo"]
            and all(v["sonuç"] == "Passed" for v in s["adlandırılmış"].values())
            and all(v["hepsi_geçti"] for v in s["zorunlu_sınıflar"].values())
            and all(not v["eksik"] for v in s.get("theory_satırları", {}).values())
            and (base_total is None or s["toplam"] == base_total)):
        return False
    if pkey == "arch":
        return not s["mimari"]["bilinen_dışı_kırmızı"]
    return s["çıkış"] == 0 and not s["kalan"]


def test_step(key: str, label: str, prefix: str) -> bool:
    out = {}
    STATE[key] = out
    base = STATE.get("tests") if key != "tests" else None
    try:
        for p in PROJECTS:
            load = load_gate(f"{label} {p}")
            s = project_test(p, f"{label} {p}", prefix)
            s["yük_1dk"] = round(load, 2)
            s["yeşil"] = green(s, base[p]["toplam"] if base else None, p)
            out[p] = s
            emit(f"  {label} {p}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'}")
            if not s["yeşil"] and s["owned_test_mongo"]:
                raise Stop(2, f"DURUR — kendi mongod'u yok ({label} {p}: {', '.join(s['owned_test_mongo'])}); Mongo testleri "
                              "koşmadı, kırmızı ürün kırmızısı sayılmaz")
    finally:
        write_json(f"{prefix}-summary.json", {"süzgeç": FILTER, "py": " ".join(PY_ARGV), "projeler": out,
                                              "yeşil": len(out) == len(PROJECTS) and all(s["yeşil"] for s in out.values())})
    return all(s["yeşil"] for s in out.values())


# ── sabotage ──────────────────────────────────────────────────────────────────────────────────────────────────────
def find_line(text: str, anchor: str) -> list:
    return [i for i, l in enumerate(text.splitlines(keepends=True)) if l.strip() == anchor]


def plan_edits(sab: Sabotage) -> tuple:
    """Every anchor is checked before any byte is written: a missing anchor stops with nothing changed."""
    originals, texts, notes = {}, {}, []
    for e in sab.edits:
        if e.path not in texts:
            try:
                raw = (ROOT / e.path).read_bytes()
            except OSError:
                raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, {e.path} dosyası yok")
            try:
                texts[e.path] = raw.decode("utf-8")
            except UnicodeDecodeError:
                raise Stop(2, f"DURUR — sabotaj {sab.key}: {e.path} UTF-8 değil")
            originals[e.path] = raw
        original_text = originals[e.path].decode("utf-8")
        current = texts[e.path]
        if e.anchor.count(e.old) != 1:
            raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, değişen metin çapada {e.anchor.count(e.old)} kez (tam 1)")
        if e.line:
            for where, text in (("dosyada", original_text), ("önceki değişiklikten sonra", current)):
                n = len(find_line(text, e.anchor))
                if n != 1:
                    raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, {e.path} {where} {n} satır "
                                  f"(tam 1 olmalı): {e.anchor[:90]!r}")
            index = find_line(current, e.anchor)[0]
            lines = current.splitlines(keepends=True)
            if lines[index].count(e.old) != 1:
                raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, değişen metin satırda {lines[index].count(e.old)} kez")
            lines[index] = lines[index].replace(e.old, e.new, 1)
            texts[e.path] = "".join(lines)
            line = find_line(original_text, e.anchor)[0] + 1
        else:
            for where, text in (("dosyada", original_text), ("önceki değişiklikten sonra", current)):
                n = text.count(e.anchor)
                if n != 1:
                    raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, {e.path} {where} {n} kez "
                                  f"(tam 1 olmalı): {e.anchor.strip()[:90]!r}")
            line = original_text.count("\n", 0, original_text.index(e.anchor)) + 1
            texts[e.path] = current.replace(e.anchor, e.anchor.replace(e.old, e.new, 1), 1)
        notes.append({"dosya": e.path, "çapa_türü": "satır" if e.line else "blok", "çapa_satırı": line,
                      "çapa": e.anchor.rstrip("\n"), "değişiklik": {"eski": e.old, "yeni": e.new}})
    modified = {p: t.encode("utf-8") for p, t in texts.items()}
    for p in modified:
        if modified[p] == originals[p]:
            raise Stop(2, f"DURUR — sabotaj {sab.key}: {p} değişmedi")
    return originals, modified, notes


def anchor_preflight() -> None:
    entries, problems = [], []
    for sab in SABOTAGES:
        try:
            _, modified, notes = plan_edits(sab)
            entries.append({"sabotaj": sab.key, "çapa": "tam bir kez", "değişiklikler": notes})
        except Stop as stop:
            entries.append({"sabotaj": sab.key, "çapa": "YOK", "neden": stop.verdict})
            problems.append(stop.verdict)
    write_json("anchors.json", {"ölçülen": len(entries), "tamam": not problems, "sabotajlar": entries})
    emit(f"çapa ön denetimi: {len(SABOTAGES) - len(problems)} / {len(SABOTAGES)} tamam")
    if problems:
        raise Stop(2, problems[0] + (f" (+{len(problems) - 1} sabotajda daha; anchors.json)" if len(problems) > 1 else ""))


def restore_all() -> list:
    """Write every pending file back to its bytes before the sabotage and read them back. Idempotent."""
    problems = []
    for path, original in list(PENDING.items()):
        try:
            (ROOT / path).write_bytes(original)
            ok = (ROOT / path).read_bytes() == original
        except OSError:
            ok = False
        if ok:
            del PENDING[path]
            emit(f"  geri alındı: {path} (sha256 {sha256(original)[:12]}, bayt eşit)")
        else:
            problems.append(path)
            emit(f"UYARI: geri alınamadı: {path} — kule elle `git checkout -- {path}` yapar")
    return problems


def sabotage_project(sab: Sabotage, pkey: str) -> dict:
    stray = outside_out()
    if stray:
        raise Stop(2, f"DURUR — sabotaj {sab.key} {pkey} öncesi --out-dir dışında değişiklik: {stray[0][:80]}")
    originals, modified, notes = plan_edits(sab)
    load = load_gate(f"sabotaj {sab.key} {pkey}")
    entry = {"proje": PROJECTS[pkey], "değişiklikler": notes, "yük_1dk": round(load, 2),
             "dosyalar": {p: {"önce_sha256": sha256(originals[p]), "sabotajlı_sha256": sha256(modified[p])} for p in modified}}
    try:
        for path, data in modified.items():
            PENDING[path] = originals[path]
            (ROOT / path).write_bytes(data)
        result = run_project(pkey, f"sabotaj {sab.key} {pkey}", f"sabotage-{sab.key}")
    finally:
        left = restore_all()
    if left:
        raise Stop(2, f"DURUR — sabotaj {sab.key} {pkey}: geri alma doğrulanamadı ({', '.join(left)})")
    diffs = {p: git_code("diff", "--quiet", "--exit-code", "--", p) for p in modified}
    stray = outside_out()
    entry["geri_alma"] = {"bayt_eşit": True, "git_diff_exit_code": diffs, "git_status_out_dir_dışı": stray}
    if stray or any(diffs.values()):
        raise Stop(2, f"DURUR — sabotaj {sab.key} {pkey} geri alındıktan sonra fark var: "
                      f"{(stray or [p for p, c in diffs.items() if c])[0][:80]}")
    if result["owned_test_mongo"]:
        raise Stop(2, f"DURUR — sabotaj {sab.key} {pkey}: kendi mongod'u yok ({', '.join(result['owned_test_mongo'])}); "
                      "kırmızı mongod'dan, sabotajdan değil")
    base_total = STATE["tests"][pkey]["toplam"]
    expected = sorted(TESTS[c][1] for c in sab.expected if TESTS[c][0] == pkey)
    seen = result["kalan"]
    valid = result["trx_okundu"] and not result["derleme_hatası"] and result["toplam"] == base_total
    missing = sorted(set(expected) - set(seen))
    missing_rows = []
    for code, tokens in sab.rows:
        if TESTS[code][0] != pkey:
            continue
        name = TESTS[code][1]
        failed_args = [args_of(r["ad"]) for r in result["testler"]
                       if short_name(r["ad"]) == name and r["sonuç"] not in ("Passed", "NotExecuted")]
        for tok in tokens:
            if not any(re.search(rf"\b{re.escape(tok)}\b", a, re.I) for a in failed_args):
                missing_rows.append(f"{name}[{tok}]")
    control = next((c for c, (p, _) in TESTS.items() if c in CONTROL and p == pkey), None)
    control_outcome = outcome_of(result["testler"], TESTS[control][1]) if control else "yok"
    extra = {TESTS[c][1]: outcome_of(result["testler"], TESTS[c][1]) for c in sab.controls if TESTS[c][0] == pkey}
    held = bool(valid and expected and not missing and not missing_rows and control_outcome == "Passed"
                and all(o == "Passed" for o in extra.values()))
    entry.update({
        "trx": result["trx"], "günlük": result["günlük"], "çıkış": result["çıkış"],
        "derleme_hatası": result["derleme_hatası"], "trx_okundu": result["trx_okundu"],
        "geçen": result["geçen"], "toplam": result["toplam"], "taban_toplamı": base_total,
        "beklenen_testler": expected, "görülen_testler": seen,
        "eksik": missing, "eksik_satırlar": missing_rows, "fazladan_kırmızı": sorted(set(seen) - set(expected)),
        "ek_denetim_testleri": extra,
        "denetim_testi": {"test": TESTS[control][1] if control else None, "sonuç": control_outcome,
                          "ölçüt": "sabotajdan etkilenmeyen, aynı mongod'u kullanan test Passed; değilse sabotaj tutmadı"},
        "tuttu": held,
    })
    if not valid:
        entry["not"] = "derleme hatası, sonuç dosyasız koşu ya da toplam taban toplamından farklı — kırmızı sayılmaz"
    emit(f"  sabotaj {sab.key} {pkey}: beklenen {', '.join(CODE_OF[n] for n in expected)} · görülen "
         f"{', '.join(CODE_OF.get(n, n) for n in seen) or 'yok'} · {result['geçen']} / {result['toplam']} · "
         f"{'TUTTU' if held else 'TUTMADI'}")
    return entry


def sabotage_step() -> None:
    entries = []
    STATE["sabotage"] = entries
    try:
        for sab in SABOTAGES:
            emit(f"== sabotaj {sab.key}: {sab.what}")
            entry = {"sabotaj": sab.key, "tanım": sab.what, "ac": list(sab.acs),
                     "beklenen": [TESTS[c][1] for c in sab.expected],
                     "beklenen_satırlar": {TESTS[c][1]: list(t) for c, t in sab.rows}, "projeler": {}}
            entries.append(entry)
            for p in sab.projects:
                entry["projeler"][p] = sabotage_project(sab, p)
            entry["tuttu"] = all(v["tuttu"] for v in entry["projeler"].values()) and len(entry["projeler"]) == len(sab.projects)
    finally:
        write_json("sabotage-summary.json", {
            "kaynak": f"{PROMPT} Sabotajlar (S1a…S6, T6a…T13b) · paket {PACK} §22.4",
            "süzgeç": FILTER, "py": " ".join(PY_ARGV),
            "ölçüt": "adı verilen testler en az Failed kümesinde; toplam = taban toplamı; derleme hatası ve "
                     "OWNED_TEST_MONGO_* kırmızı sayılmaz",
            "ölçülen": sum(1 for e in entries if "tuttu" in e), "tanımlı": len(SABOTAGES),
            "hepsi_tuttu": len(entries) == len(SABOTAGES) and all(e.get("tuttu") for e in entries),
            "sabotajlar": entries,
        })


# ── scope (KAPSAM, AC-T10) ─────────────────────────────────────────────────────────────────────────────────────────
def allowed(path: str) -> bool:
    return path in ALLOWED_FILES or path.startswith(ALLOWED_PREFIXES)


def diff_lines(base: str, path: str) -> tuple:
    """(eklenen satırlar, silinen satır sayısı) — `git diff -U0 base HEAD -- path`."""
    added, removed = [], 0
    for l in git("diff", "-U0", "--no-color", base, "HEAD", "--", path).splitlines():
        if l.startswith("+++") or l.startswith("---"):
            continue
        if l.startswith("+"):
            added.append(l[1:])
        elif l.startswith("-"):
            removed += 1
    return added, removed


def code_lines(lines: list) -> list:
    return [l for l in lines if l.strip() and not l.strip().startswith("//")]


def file_checks(base: str) -> dict:
    checks = {}
    added, removed = diff_lines(base, ARCH_TEST)
    real = code_lines(added)
    checks["AuditTrailStandardTests.cs"] = {
        "silinen_satır": removed, "yorum_dışı_eklenen": real,
        "geçti": removed == 0 and len(real) == 1 and f'"{TRAIL}"' in real[0] and '"Diten.MdmService"' in real[0]}
    added, removed = diff_lines(base, LEDGER)
    rows = [l for l in added if l.strip().startswith(f"| {TRAIL} |")]
    checks["Diten.MdmService.md"] = {
        "silinen_satır": removed, "iz_satırları": rows,
        "geçti": removed == 0 and len(rows) == 1 and rows[0].strip() == LEDGER_ROW}
    added, removed = diff_lines(base, PERSIST_DI)
    real = code_lines(added)
    checks["DependencyInjection.cs"] = {
        "silinen_satır": removed, "yorum_dışı_eklenen": real,
        "geçti": removed == 0 and len(real) == 1 and "ILegalEntityApprovalStatusBackfillStore" in real[0]
                 and "AddScoped" in real[0]}
    added, removed = diff_lines(base, PROGRAM)
    calls = [l for l in added if l.strip() == L_CALL]
    checks["Program.cs"] = {
        "silinen_satır": removed, "başlangıç_çağrısı": len(calls),
        "geçti": removed == 0 and len(calls) == 1}
    # AC-T7 M3: alt süreç testin KENDİ yapılandırmasındaki (Debug) Api çıktısını koşar; "Release" yolu yasak (talimat v1.6;
    # ApiStartupExecutionModeTests.cs:331-337 emsali bu yönüyle alınmaz — sabotaj Debug'a derlenir, Release'e girmez).
    m3 = cat_blob("HEAD", M3_FILE)
    m3_text = m3.decode("utf-8", errors="replace") if m3 is not None else ""
    release = [l.strip() for l in m3_text.splitlines() if '"Release"' in l]
    checks["LegalEntityApprovalBackfillNoMaintenanceModeTests.cs"] = {
        "var": m3 is not None, "release_satırları": release, "geçti": m3 is not None and not release}
    return checks


def cat_blob(rev: str, path: str) -> bytes | None:
    done = subprocess.run(["git", "-C", str(ROOT), "cat-file", "blob", f"{rev}:{path}"], cwd=ROOT,
                          capture_output=True, timeout=120, env=dict(os.environ, GIT_OPTIONAL_LOCKS="0"))
    return done.stdout if done.returncode == 0 else None


def blob_id(rev: str, path: str) -> str | None:
    code, out, _ = run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--quiet", f"{rev}:{path}"])
    return out.strip() if code == 0 and out.strip() else None


def scope_step(base_arg: str) -> None:
    # Taban talimatın Expected HEAD'idir (--base, zorunlu; emsal mdm_fu07_dl1_accept.py / mdm_0220_fu01_dl1_accept.py);
    # betik tabanı kendisi türetmez.
    head = git("rev-parse", "HEAD").strip()
    code, out, _ = run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--quiet", f"{base_arg}^{{commit}}"])
    base = out.strip() if code == 0 else ""
    base_is_ancestor = bool(base) and git_code("merge-base", "--is-ancestor", base, "HEAD") == 0
    merges = ([l for l in git("rev-list", "--merges", f"{base}..HEAD").splitlines() if l] if base_is_ancestor else [])
    base_ok = base_is_ancestor and base != head and not merges
    names, status, commits, checks = [], {}, [], {}
    script_blob_base = script_blob_head = None
    pack_ok = hold_ok = False
    if base_ok:
        for l in git("diff", "--no-renames", "--name-status", base, "HEAD").splitlines():
            parts = l.split("\t")
            if len(parts) >= 2:
                status[parts[-1]] = parts[0][:1]
                names.append(parts[-1])
        commits = [l for l in git("log", "--format=%H %s", f"{base}..HEAD").splitlines() if l]
        script_blob_base, script_blob_head = blob_id(base, SCRIPT), blob_id("HEAD", SCRIPT)
        pack_base = cat_blob(base, PACK)
        pack_ok = (pack_base is not None and sha256(pack_base) == PACK_SHA256
                   and sha256((ROOT / PACK).read_bytes()) == PACK_SHA256)
        hold = cat_blob(base, HOLD_LIFT)
        hold_ok = hold is not None and PACK_SHA256.encode("ascii") in hold
        checks = file_checks(base)
    script_same = script_blob_base is not None and script_blob_base == script_blob_head
    outside = [p for p in names if not allowed(p)]
    wrong_kind = sorted([p for p in NEW_FILES if p in status and status[p] != "A"]
                        + [p for p in MODIFIED_FILES if p in status and status[p] != "M"]
                        + [p for p in names if p.startswith(TESTS_PREFIX) and status.get(p) != "A"])
    missing = [p for p in ALLOWED_FILES if p not in status]
    protected = [p for p in PROTECTED_UNCHANGED if p in status]
    recovery = [p for p in names if p.startswith(SRC_PREFIX) and p.endswith("RecoveryRunner.cs")]
    ok = (base_ok and not outside and not wrong_kind and not missing and not protected and not recovery
          and script_same and pack_ok and hold_ok and bool(checks) and all(c["geçti"] for c in checks.values()))
    scope = {
        "head": head, "taban_argümanı": base_arg, "taban": base or None,
        "taban_kuralı": "--base = talimatın Expected HEAD'i; HEAD'in atası, HEAD'den farklı, taban..HEAD'de birleştirme yok",
        "taban_ata": base_is_ancestor, "birleştirmeler": merges,
        "commitler": commits, "değişen_yollar": {p: status[p] for p in names},
        "izinli": {"yeni_dosyalar_A": list(NEW_FILES), "değişen_dosyalar_M": list(MODIFIED_FILES),
                   "önekler": list(ALLOWED_PREFIXES), "tests_altında": "yalnız A"},
        "izinli_dışı": outside, "yanlış_tür": wrong_kind, "eksik_izinli_dosya": missing,
        "korunan_değişen": protected, "recovery_runner_adlı": recovery,
        "dosya_denetimleri": checks,
        "paket_sha256": {"beklenen": PACK_SHA256, "tabanda_ve_headde": pack_ok},
        "tutuş_kaldırma_kaydı": {"yol": HOLD_LIFT, "tabanda_ve_0227b308e_bağlı": hold_ok},
        "betik_blob": {"taban": script_blob_base, "head": script_blob_head, "aynı": script_same},
        "geçti": ok,
    }
    STATE["scope"] = scope
    write_json("diff-scope.json", scope)
    emit(f"kapsam: taban {base[:12] or 'YOK'} (ata {base_is_ancestor}, birleştirme {len(merges)}) · {len(names)} yol · "
         f"izinli dışı {len(outside)} · yanlış tür {len(wrong_kind)} · eksik {len(missing)} · dosya denetimi "
         f"{sum(1 for c in checks.values() if c['geçti'])}/{len(checks)} · {'TUTTU' if ok else 'TUTMADI'}")


# ── known failures ─────────────────────────────────────────────────────────────────────────────────────────────────
def known_failures_step() -> None:
    out = {}
    STATE["known_failures"] = out
    for p, suite in SUITES.items():
        trx = (STATE.get("final") or {}).get(p, {}).get("trx")
        name = f"known-failures-{p}.txt"
        if not trx:
            out[p] = {"suite": suite, "çıkış": None, "çıktı": None, "not": "son TRX yok"}
            continue
        argv = [sys.executable, "scripts/known_failures.py", "check", trx, "--suite", suite]
        code, so, se = run(argv, timeout=600)
        write_text(name, so + (("\n--- stderr ---\n" + se) if se else ""))
        out[p] = {"komut": ["python3", "scripts/known_failures.py", "check", trx, "--suite", suite],
                  "suite": suite, "çıkış": code, "çıktı": rel(name)}
        emit(f"known_failures {suite}: çıkış {code}")


# ── AC-T5 ─────────────────────────────────────────────────────────────────────────────────────────────────────────
NEW_TYPED = re.compile(r"\bnew\s+LegalEntityLookupDto\b")
NEW_TARGET = re.compile(r"\bnew\s*\(")
RETURNS = re.compile(r"\bLegalEntityLookupDto\s+(\w+)\s*\(")
GREP_LINE = re.compile(r"^(.*?):(\d+):(.*)$")


def scan_constructions(lines: list) -> list:
    sites, cache = [], {}
    for raw in lines:
        m = GREP_LINE.match(raw)
        if not m:
            continue
        path, n, text = m.group(1), int(m.group(2)), m.group(3)
        kind, method = None, None
        if NEW_TYPED.search(text):
            kind = "new LegalEntityLookupDto(...)"
        elif NEW_TARGET.search(text):
            kind = "aynı satırda hedef türlü new(...)"
        else:
            r = RETURNS.search(text)
            if r:
                if path not in cache:
                    cache[path] = (ROOT / path).read_text(encoding="utf-8", errors="replace").splitlines()
                follow = cache[path][n:n + 2]
                if any(NEW_TARGET.search(f) or NEW_TYPED.search(f) for f in follow):
                    kind, method = "DTO döndüren yöntem → new(...)", r.group(1)
        if kind:
            sites.append({"dosya": path, "satır": n, "tür": kind, "yöntem": method, "metin": text.strip()})
    return sites


def ac_t5_step() -> None:
    load = load_gate("AC-T5 derleme")
    log = OUT_ABS / "build-api.log"
    if log.exists():
        raise Stop(2, f"DURUR — {rel('build-api.log')} zaten var")
    argv = ["dotnet", "build", API_SRC, "-c", "Debug"]
    emit(f"dotnet build → {rel('build-api.log')}")
    started = time.time()
    code = run_child("dotnet build", argv, child_env(), log, DOTNET_TIMEOUT, CHILD_GRACE)
    text = log.read_text(encoding="utf-8", errors="replace")
    build = {"komut": argv, "çıkış": code, "süre_sn": round(time.time() - started, 1), "yük_1dk": round(load, 2),
             "günlük": rel("build-api.log"), "derleme_hatası": bool(BUILD_ERROR.search(text))}
    build["geçti"] = code == 0 and not build["derleme_hatası"]
    gcode, gout, _ = run(["git", "-C", str(ROOT), "grep", "-n", "LegalEntityLookupDto", "--", "services/", "frontend/", "tests/"])
    write_text("ac-t5-grep.txt", gout)
    lines = [l for l in gout.splitlines() if l]
    sites = scan_constructions(lines)
    scan_ok = (gcode == 0 and len(sites) == 1 and sites[0]["dosya"] == MODELS and sites[0]["yöntem"] == "ToLookupDto")
    summary = {"derleme": build,
               "tarama": {"komut": 'git grep -n "LegalEntityLookupDto" -- services/ frontend/ tests/', "çıkış": gcode,
                          "çıktı": rel("ac-t5-grep.txt"), "satır_sayısı": len(lines), "yapım_yerleri": sites,
                          "beklenen": f"tek yapım yeri {MODELS} ToLookupDto", "geçti": scan_ok}}
    summary["geçti"] = build["geçti"] and scan_ok
    STATE["ac_t5"] = summary
    write_json("ac-t5-summary.json", summary)
    where = ", ".join(s["dosya"].rsplit("/", 1)[-1] + ":" + str(s["satır"]) for s in sites) or "yok"
    emit(f"AC-T5: derleme çıkış {code}{' · DERLEME HATASI' if build['derleme_hatası'] else ''} · yapım yeri "
         f"{len(sites)} ({where}) · {'GEÇTİ' if summary['geçti'] else 'KALDI'}")


# ── AC-T4 regresyon dumanı ─────────────────────────────────────────────────────────────────────────────────────────
def smoke_step() -> None:
    runs = {}
    STATE["smoke"] = runs
    try:
        for name, project, flt in SMOKE:
            load = load_gate(f"duman {name}")
            s = run_dotnet(f"duman {name}", [project, "--filter", flt], f"smoke-{name}.trx")
            s["yük_1dk"] = round(load, 2)
            s["proje"], s["süzgeç"] = project, flt
            s["yeşil"] = (s["çıkış"] == 0 and s["trx_okundu"] and not s["derleme_hatası"] and s["toplam"] > 0
                          and not s["kalan"])
            runs[name] = s
    finally:
        write_json("ac-t4-smoke-summary.json", {
            "başlık": "AC-T4 (MDM WP kısmı) — regresyon dumanı; uyumluluk kanıtı değildir",
            "not": "Bu testler kendi gövdelerini kurar, MdmService'i çağırmaz; DTO bozulsa da yeşil kalır. Kabul şartı "
                   "değildir (kabul şartı LegalEntityLookupConsumerReadFormTests ve S5 / S6). Test dosyası değişmeden koşuldu.",
            "koşular": runs, "hepsi_yeşil": len(runs) == len(SMOKE) and all(s["yeşil"] for s in runs.values()),
            "koşmayanlar": SMOKE_NOT_RUN,
        })


# ── AC summary ────────────────────────────────────────────────────────────────────────────────────────────────────
def verdict_of(measured: bool, ok: bool) -> str:
    return "geçti" if measured and ok else ("kaldı" if measured else "ölçülmedi")


RUNS = (("tests", "tests"), ("final", "tests-final"))


def tests_part(codes: tuple) -> tuple:
    measured = all(STATE.get(k) and len(STATE[k]) == len(PROJECTS) for k, _ in RUNS)
    ok = measured and all(STATE[k][TESTS[c][0]]["yeşil"] and STATE[k][TESTS[c][0]]["adlandırılmış"][c]["sonuç"] == "Passed"
                          for k, _ in RUNS for c in codes)
    evidence = [{"artefakt": rel(artefact(prefix, TESTS[c][0])), "test": TESTS[c][1], "özet": rel(f"{prefix}-summary.json")}
                for _, prefix in RUNS for c in codes]
    return measured, ok, evidence


def project_part(pkey: str) -> tuple:
    """Bir projenin taban ve son koşusu yeşil (zorunlu sınıflar koştu ve geçti)."""
    measured = all(STATE.get(k) and pkey in STATE[k] for k, _ in RUNS)
    ok = measured and all(STATE[k][pkey]["yeşil"] for k, _ in RUNS)
    evidence = [{"artefakt": rel(artefact(prefix, pkey)), "satır": f"zorunlu_sınıflar ({', '.join(REQUIRED_CLASSES[pkey])})",
                 "özet": rel(f"{prefix}-summary.json")} for _, prefix in RUNS]
    return measured, ok, evidence


def sabotage_part(ac: str) -> tuple:
    keys = [s.key for s in SABOTAGES if ac in s.acs]
    if not keys:
        return True, True, []
    entries = {e["sabotaj"]: e for e in (STATE.get("sabotage") or []) if "tuttu" in e}
    measured = all(k in entries for k in keys)
    ok = measured and all(entries[k]["tuttu"] for k in keys)
    evidence = [{"artefakt": rel("sabotage-summary.json"), "satır": f"sabotajlar[{', '.join(keys)}].tuttu"}]
    for s in SABOTAGES:
        if s.key in keys:
            evidence += [{"artefakt": rel(artefact(f"sabotage-{s.key}", p)), "test": "outcome=Failed: " + ", ".join(
                TESTS[c][1] for c in s.expected if TESTS[c][0] == p)} for p in s.projects]
    return measured, ok, evidence


def combine(*parts: tuple) -> tuple:
    return (all(p[0] for p in parts), all(p[1] for p in parts), [e for p in parts for e in p[2]])


def ac_entry(ac: str, criterion: str, codes: tuple, *extra: tuple) -> dict:
    measured, ok, ev = combine(tests_part(codes), sabotage_part(ac), *extra)
    return {"ölçüt": criterion, "sonuç": verdict_of(measured, ok), "kanıt": ev}


def scope_part() -> tuple:
    scope = STATE.get("scope")
    return scope is not None, bool(scope and scope["geçti"]), [{"artefakt": rel("diff-scope.json"), "satır": "geçti"}]


def build_part() -> tuple:
    t5 = STATE.get("ac_t5")
    return (t5 is not None, bool(t5 and t5["derleme"]["geçti"]),
            [{"artefakt": rel("build-api.log"), "satır": "çıkış (ac-t5-summary.json derleme.çıkış)"}])


def ac_table() -> dict:
    acs = {
        "AC-T1": ac_entry("AC-T1", "Active varlıkta approvalStatus = ApprovalStatus büyük harfle, dört değer (işleyici + "
                                   "HTTP); S4 kırmızı", ("A1", "H1")),
        "AC-T2": ac_entry("AC-T2", "404 aynen (kayıt yok, silinmiş, başka kiracı, beş Active-dışı × Approved); Active + "
                                   "Rejected 200 ve referenceable; var olan LegalEntityReferenceValidationTests değişmeden "
                                   "geçer; S1a / S1b kırmızı", ("A2", "A3", "E1", "H2", "H3")),
        "AC-T3": ac_entry("AC-T3", "200 JSON yedi özellik (ad, tür), /lookup öğeleri aynı; sözleşme örneği okunur; tüketici "
                                   "okuma biçimi testi; S2 / S3 / S5 / S6 kırmızı", ("A4", "H4", "H5", "R1", "R2")),
    }
    kf = STATE.get("known_failures") or {}
    kf_measured = len(kf) == len(SUITES) and all(v.get("çıkış") is not None for v in kf.values())
    kf_ok = kf_measured and all(v["çıkış"] == 0 for v in kf.values())
    kf_ev = [{"artefakt": v["çıktı"], "satır": "ÖZET"} for v in kf.values() if v.get("çıktı")]
    # v1.6 tur 2: AC-T8 / AC-T13 mimari kf sonucuna da bağlı (iki bilinen kırmızı yalnız known_failures check 0 ile kabul)
    kfa = kf.get("arch") or {}
    kf_arch = (kfa.get("çıkış") is not None, kfa.get("çıkış") == 0,
               [{"artefakt": kfa["çıktı"], "satır": "ÖZET (suite TenantArchitecture.ArchitectureTests)"}] if kfa.get("çıktı") else [])
    acs["AC-T4"] = ac_entry("AC-T4", "MDM WP kısmı (kabul şartı): LegalEntityLookupConsumerReadFormTests yeşil ve S5 / S6 "
                                     "kırmızı; var olan MdmService testleri süzgeçte değişmeden geçer (taban ve son koşu "
                                     "yeşil, LegalEntityReferenceValidationTests ve LegalEntitiesControllerPermissionTests "
                                     "koştu ve geçti); known_failures check mdm-app / mdm-api / mimari çıkış 0",
                            ("R1", "R2"), (kf_measured, kf_ok, kf_ev))
    t5 = STATE.get("ac_t5")
    acs["AC-T5"] = {"ölçüt": "dotnet build MdmService Api çıkış 0; git grep LegalEntityLookupDto taramasında tek yapım "
                             "yeri ToLookupDto",
                    "sonuç": verdict_of(t5 is not None, bool(t5 and t5["geçti"])),
                    "kanıt": [{"artefakt": rel("build-api.log"), "satır": "çıkış (ac-t5-summary.json derleme.çıkış)"},
                              {"artefakt": rel("ac-t5-grep.txt"), "satır": "tümü"},
                              {"artefakt": rel("ac-t5-summary.json"), "satır": "tarama.yapım_yerleri"}]}
    acs["AC-T6"] = ac_entry("AC-T6", "aktarım kuralı (kapsam kararı-02) gerçek mongod'da, on tohum satırı; kiracılar arası "
                                     "komut 409 ve satır 10 değişmez; ikinci koşu 0 satır, kiracı başına bir işaret; "
                                     "T6a…T6f kırmızı", ("B1", "B2", "B3"))
    acs["AC-T7"] = ac_entry("AC-T7", "DRAFT penceresi yok (gönderilen host, ilk yanıt APPROVED); başlangıçta depo hatası → "
                                     "host açılmaz; bakım kapalı Development kipi alanı yok bırakır; T7a / T7b kırmızı",
                            ("M1", "M2", "M3"))
    acs["AC-T8"] = ac_entry("AC-T8", "gerçek MediatR hattında aktarım başına bir sistem denetim iletimi; uygulanamaz çağrıda "
                                     "iletim yok; iki çalıştırıcı (bilgi); AuditTrailStandardTests geçer; T8a / T8b kırmızı",
                            ("U1", "U2", "U3"), project_part("arch"), kf_arch)
    acs["AC-T9"] = ac_entry("AC-T9", "sayım betiği salt-okunur ve doğru (durağan AST testi, tek kullanımlık mongod'da "
                                     "--dry-run / --verify / --tenant, çıkış 0 / 2 / 3 / 4, dbHash eşit, parola sızmaz); "
                                     "T9a…T9c kırmızı", tuple(f"C{n}" for n in range(1, 11)))
    acs["AC-T10"] = ac_entry("AC-T10", "KAPSAM kapısı (yalnız §22.3 İzinli yollar, korunan dosyalar ve var olan test "
                                       "dosyaları değişmedi, tek AcceptedTrails girdisi, RecoveryRunner adı yok); "
                                       "ProductLegalEntityScopeWriteAdmissionContractTests değişmeden geçer; MdmService "
                                       "derlemesi yeşil", ("P1",), scope_part(), build_part())
    acs["AC-T11"] = ac_entry("AC-T11", "kiracı başına tek seferlik aktarım: işaretli kiracıda geç satırlar DRAFT kalır, "
                                       "yarıda kalan koşu işaret yazmaz, silinen işaret yeniden aktarır, yeniden aktarım "
                                       "ikinci makbuz yazar; T11a / T11b kırmızı", ("O1", "O2", "O3", "O4"))
    acs["AC-T12"] = ac_entry("AC-T12", "oluşturma her zaman APPROVED (işleyici ve POST; altı istek durumu, 201, öğe 3, "
                                       "etkinleştirme sonrası lookup APPROVED); T12 kırmızı (omitted, null, DRAFT, "
                                       "Rejected, 7)", ("K1", "K2"))
    acs["AC-T13"] = ac_entry("AC-T13", "aynı işlemde kalıcı makbuz: aktarım başına tam bir makbuz, makbuz hatası satırı "
                                       "uygun bırakır, işlem yoksa hiçbir şey yazılmaz; AuditTrailStandardTests geçer; "
                                       "T13a / T13b kırmızı", ("Q1", "Q2", "Q3", "Q4"), project_part("arch"),
                             kf_arch)
    return acs


# ── main ──────────────────────────────────────────────────────────────────────────────────────────────────────────
def usage_problem(out: str, base: str) -> str | None:
    if not re.fullmatch(r"[0-9a-f]{40}", base or ""):
        return "--base talimatın Expected HEAD'i olmalı (40 küçük onaltılık hane)"
    if (not out or out.startswith("/") or "\\" in out or posixpath.normpath(out) != out or ".." in out.split("/")
            or not out.startswith(EVIDENCE_PREFIX) or out.rstrip("/") == EVIDENCE_PREFIX.rstrip("/")):
        return f"--out-dir {EVIDENCE_PREFIX} altında normal, depo-göreli bir koşu dizini olmalı (run_record --out)"
    parts = out.split("/")
    for n in range(1, len(parts) + 1):
        if ROOT.joinpath(*parts[:n]).is_symlink():
            return f"--out-dir yolunda sembolik bağ: {'/'.join(parts[:n])}"
    if not (ROOT / out).is_dir():
        return "--out-dir var olan bir dizin olmalı (run_record onu açar)"
    extra = sorted(p.name for p in (ROOT / out).iterdir() if p.name not in RUN_RECORD_FILES)
    if extra:
        return f"--out-dir yeni değil (içinde {extra[0]}) — her koşu yeni bir dizine yazar"
    needed = ({TESTS[c][1].split(".")[0] for s in SABOTAGES for c in s.expected if TESTS[c][0] in DOTNET_PROJECTS}
              | {n.split(".")[0] for p, n in TESTS.values() if p in DOTNET_PROJECTS}
              | {c for p, cs in REQUIRED_CLASSES.items() if p in DOTNET_PROJECTS for c in cs})
    uncovered = sorted(c for c in needed if f"FullyQualifiedName~.{c}." not in FILTER.split("|"))
    if uncovered:
        return "süzgeç şu sınıfları seçmiyor: " + ", ".join(uncovered)
    if os.environ.get("DITEN_TEST_MONGOD") not in (None, "", MONGOD):
        return f"DITEN_TEST_MONGOD {MONGOD} değil"
    if shutil.which("dotnet") is None:
        return "dotnet bulunamadı"
    if not os.access(MONGOD, os.X_OK):
        return f"{MONGOD} yok ya da çalıştırılamıyor"
    if importlib.util.find_spec("pymongo") is None:
        return f"pymongo bu python'da yok ({sys.executable}) — AC-T9 canlı testleri koşamaz (paket F: AC-T9 'koşmadı')"
    return None


def on_signal(signum, _frame):
    if STATE["signal"] is not None:
        return
    STATE["signal"] = signum
    raise Stop(2, f"DURUR — sinyal {signum}")


def main() -> int:
    global OUT, OUT_ABS
    ap = argparse.ArgumentParser(prog="mdm_0220_dl1_accept.py",
                                 description="MDM-0220-DL1 tek koşuluk kabul kanıtı (MOD-0220 §22 AC-T1…AC-T13; talimat v1.6)")
    ap.add_argument("--base", required=True, help="talimatın Expected HEAD'i (kapsam tabanı)")
    ap.add_argument("--out-dir", required=True)
    args = ap.parse_args()

    problem = usage_problem(args.out_dir, args.base)
    if problem:
        emit("SONUÇ: kullanım — " + problem)
        return 5
    OUT = args.out_dir
    OUT_ABS = (ROOT / OUT).resolve()

    atexit.register(restore_all)
    for sig in (signal.SIGTERM, signal.SIGINT, signal.SIGHUP):
        signal.signal(sig, on_signal)

    code, verdict = 0, ""
    script_sha = sha256((ROOT / SCRIPT).read_bytes())
    try:
        emit(f"MDM-0220-DL1 kabul kanıtı (talimat v1.6) · betik {SCRIPT} (sha256 {script_sha}) · repo HEAD "
             + git("rev-parse", "HEAD").strip() + " · --base " + args.base + " · --out-dir " + OUT)
        stray = outside_out()
        if stray:
            raise Stop(2, f"DURUR — başlangıçta --out-dir dışında değişiklik ({len(stray)} yol, ilk: {stray[0][:80]})")
        mongod_snapshot("mongod-before.txt")
        scope_step(args.base)
        emit("== testler (taban)")
        base_green = test_step("tests", "taban", "tests")
        anchor_preflight()
        if not base_green:
            raise Stop(1, "KIRMIZI — taban koşusu yeşil değil; sabotaj, son koşu, derleme ve duman koşulmadı")
        sabotage_step()
        emit("== testler (son)")
        test_step("final", "son", "tests-final")
        known_failures_step()
        emit("== AC-T5")
        ac_t5_step()
        emit("== AC-T4 regresyon dumanı (uyumluluk kanıtı değildir)")
        smoke_step()
    except Stop as stop:
        code, verdict = stop.code, stop.verdict
    except Exception as exc:  # noqa: BLE001 — any unexpected failure is a stop, never a pass
        code, verdict = 2, f"DURUR — beklenmeyen hata: {type(exc).__name__}"
    finally:
        for sig in (signal.SIGTERM, signal.SIGINT, signal.SIGHUP):
            signal.signal(sig, signal.SIG_IGN)       # geri alma bir sinyalle yarıda kalmaz
        left = restore_all()
    if left:
        code, verdict = 2, (verdict + " · " if verdict else "") + "DURUR — geri alınamadı: " + ", ".join(left)
    with contextlib.suppress(Exception):
        mongod_snapshot("mongod-after.txt")
    acs = ac_table()
    scope = STATE.get("scope")
    gates = {"KAPSAM": {"ölçüt": "--base (Expected HEAD) HEAD'in atası, HEAD'den farklı, aradaki birleştirme yok; taban..HEAD "
                                 "yalnız §22.3 İzinli yollar (yeni A / değişen M birebir), tests altında yalnız yeni dosya, "
                                 "korunan dosyalar değişmedi, dosya denetimleri (tek AcceptedTrails girdisi, tek defter "
                                 "satırı, tek depo kaydı, tek başlangıç çağrısı, M3 testinde Release yolu yok), paket "
                                 "0227b308… ve 0227b308'e bağlı tutuş kaldırma kaydı tabanda, betik blob'u taban ve HEAD'de aynı",
                        "sonuç": verdict_of(scope is not None, bool(scope and scope["geçti"])),
                        "kanıt": [{"artefakt": rel("diff-scope.json"), "satır": "geçti"}]}}
    failed = [k for k, v in list(acs.items()) + list(gates.items()) if v["sonuç"] != "geçti"]
    if code == 0 and failed:
        code, verdict = 1, "KIRMIZI — " + ", ".join(f"{k} {dict(acs, **gates)[k]['sonuç']}" for k in failed)
    verdict = verdict or "KABUL KANITI YEŞİL — AC-T1…AC-T13"
    smoke = STATE.get("smoke")
    write_json("summary.json", {
        "betik": SCRIPT, "betik_sha256": script_sha, "talimat": PROMPT, "paket_sha256": PACK_SHA256,
        "base": args.base, "head": (scope or {}).get("head"),
        "out_dir": OUT, "çıkış": code, "sonuç": verdict,
        "yük": STATE["loads"],
        "adımlar": {
            "kapsam": rel("diff-scope.json") if scope else None,
            "taban": ({"özet": rel("tests-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["tests"].items()}}
                      if STATE.get("tests") else None),
            "çapa_ön_denetimi": rel("anchors.json") if (OUT_ABS / "anchors.json").exists() else None,
            "sabotaj": ({"özet": rel("sabotage-summary.json"),
                         "ölçülen": sum(1 for e in STATE["sabotage"] if "tuttu" in e),
                         "tuttu": sum(1 for e in STATE["sabotage"] if e.get("tuttu")),
                         "tanımlı": len(SABOTAGES)}
                        if STATE.get("sabotage") is not None else None),
            "son": ({"özet": rel("tests-final-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["final"].items()}}
                    if STATE.get("final") else None),
            "known_failures": STATE.get("known_failures"),
            "ac_t5": rel("ac-t5-summary.json") if STATE.get("ac_t5") else None,
            "mongod": {"önce": rel("mongod-before.txt"), "sonra": rel("mongod-after.txt")},
        },
        "ac": acs,
        "kapılar": gates,
        "ac_t4_regresyon_dumanı": {
            "not": "regresyon dumanı; uyumluluk kanıtı değildir — kabul şartı değil, çıkış kodunu değiştirmez",
            "özet": rel("ac-t4-smoke-summary.json") if smoke is not None else None,
            "sonuç": ("ölçülmedi" if smoke is None else
                      {n: ("yeşil" if s["yeşil"] else "kırmızı") for n, s in smoke.items()}),
        },
        "kapsam_dışı": "canlı / sürüm adımları (§22.5 sürüm sırası 1–8: işlem ön kontrolü, --dry-run / --verify sayımı, "
                       "kısa dondurma, işaret silme çaresi) bu koşunun ve işçinin işi değildir",
        "sınır": "Kayıt yalnız bu koşuda bu sonuçların alındığını gösterir; sabotajın ölçütü ölçtüğünü ya da çapaların "
                 "talimatın tarif ettiği değişikliği seçtiğini kanıtlamaz (bağımsız inceleme).",
    })
    emit("ÖZET: " + ", ".join(f"{k}={'GEÇTİ' if v['sonuç'] == 'geçti' else v['sonuç'].upper()}"
                              for k, v in list(acs.items()) + list(gates.items())))
    emit("SONUÇ: " + verdict)
    return code


if __name__ == "__main__":
    sys.exit(main())
