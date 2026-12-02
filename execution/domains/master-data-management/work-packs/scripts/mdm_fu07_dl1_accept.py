#!/usr/bin/env python3
"""
MDM-FU07-DL1 — tek koşuluk kabul kanıtı (MOD-0290-FU07 §17 DL-1: AC-1…AC-10, AC-15…AC-18, AC-20; talimat
MDM-FU07-DL1-P v1.3, kart S-83, kule betiği; talimat incelemesi B2, B5–B8, tur 2 B9–B13 düzeltmeleri; paket rev 7: fikstür yolları,
CONTRACT_LINE_ABSENT izinli atlaması, sözleşme–fikstür eşitleme denetimi).

Kule yazar; işçi DEĞİŞTİRMEZ, KOPYALAMAZ, yerine başka betik koşmaz. Tek koşu, run_record altında, temiz ağaçta (aynı
dizin iki kez verilir; --base talimatın Expected HEAD'idir):

    LC_ALL=en_US.UTF-8 DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod python3 scripts/run_record.py run \
        --out docs/records/audits/2026-11/mdm-fu07-dl1/accept-run-1 -- \
        python3 execution/domains/master-data-management/work-packs/scripts/mdm_fu07_dl1_accept.py \
        --base <EXPECTED_HEAD> --out-dir docs/records/audits/2026-11/mdm-fu07-dl1/accept-run-1

Neden: scripts/acceptance_record.py `check` her 'geçti' satırının kanıtını TEK run_record koşusunun artefaktı olarak ister
(CT-FIX-05 F3). Bu betik kapsamı, statik denetimi, testleri, on dört sabotajı ve known_failures denetimini aynı koşuda
ölçer ve her birini --out-dir altına yazar (emsal: mdm_0220_dl1_accept.py, mdm_fu06_dl1_accept.py).

--base      talimatın Expected HEAD'i (40 hane commit). Kapsam tabanıdır (B2): HEAD'in atası ve HEAD'den farklı olmalı;
            betiğin blob'u tabanda ve HEAD'de aynı olmalı.
--out-dir   run_record'un --out dizini (aynı yol; run_record onu önceden açar). Depo-göreli, normal yol,
            docs/records/audits/2026-11/mdm-fu07-dl1/ altında; içinde yalnız run_record'un stdout.txt / stderr.txt
            dosyaları olabilir.

Sıra (her dotnet komutundan önce yük kapısı: 1 dakikalık yük > 12 → 60 sn bekle, yeniden ölç; 15 dakika boyunca inmezse
çıkış 4). Sabotajda kapı dosya değişmeden ÖNCE koşar; iki projeli sabotajda dosya her proje için ayrı değiştirilir ve
geri alınır, bekleme sırasında ağaç sabotajlı kalmaz.
  0  diff-scope.json · static.json · mongod-before.txt
        Kapsam farkı --base..HEAD (`git diff --no-renames`; yeniden adlandırma silme + ekleme sayılır, B7). Kapı:
        --base HEAD'in atası ve HEAD'den farklı; değişen her yol İzinli (ALLOWED_FILES, ALLOWED_PREFIXES); silinen yol
        yok; tests altında değişen (M) yalnız MODIFIABLE_TESTS; MDM-0220-DL1'in dosyalarından (OVERLAP_0220) hiçbiri yok;
        sabotaj planı farkta; betiğin blob'u --base'de ve HEAD'de aynı (B2); paket onaylı sürüm; sözleşme YAML'ı
        tam bir commit'te, o commit yalnız onu değiştirir ve ilk MDM kod commit'inden önce gelir (B10 b).
        Statik (B8: tırnaklı arama, alt dizge eşleşmesi sayılmaz): services/Diten.MdmService/src altında altı olay adı,
        sistem aktörü, dört izin anahtarı ve paket §12 / §13 neden kodları `"<değer>"` biçiminde en az birer kez
        (git grep -F); ModuleRegistration altında `"mdm.product-identifiers.` / `"mdm.gs1-company-prefixes.` yok (DL-1'de
        beyan yok); ProductLegalEntityScopeWriteAdmissionContractTests.cs dört yeni komut adını `"<ad>"` olarak, 30'luk
        test yöntemini `<ad>(` olarak ve `Assert.Equal(30,` taşır; göç koşucusu dosyası var. Sözleşme–fikstür eşitlemesi
        (paket rev 7 AC-8, talimat DOĞRULA 5b): fikstür YAML = sözleşme YAML (bayt); JSON fikstürü = ruby ile YAML'dan
        üretilmiş hâli (bayt; ruby yoksa çıkış 2, tek yol); V11YamlSha256 /
        V11JsonSha256 = iki fikstürün sha256'sı; ProductMasterContractFixtureTests.cs:62 sözleşmenin info.version'ını
        taşır; SOURCE.txt'te tek "v1.1 copied at: <sürüm>, <sözleşme depo yolu> <commit>" satırı, kanban-preview yok;
        worktree: / v1.1: / v1.0: satırları tabandakiyle aynı; v1.0 sözleşme ve fikstürleri değişmedi.
  1  anchors.json — sabotaj planı (PLAN) ön denetimi, dosyaya dokunmadan: anahtarlar tam S1…S14; her sabotajda 1–4
        düzenleme; yol yalnız SAB_DEFS'te o sabotaja izinli üretim dosyası; çapa dosyada (ve önceki düzenlemeden sonra)
        tam bir kez, en çok 40 satır; `old` çapada tam bir kez; `new` farklı; S14 iki dosyayı da düzenler. Tutmazsa
        çıkış 2 "DURUR — sabotaj planı".
  2  tests-<app|api|arch>.trx/.log · tests-summary.json — taban. app / api süzgeci FILTER (talimat DOĞRULA 1–2 ile
        birebir, iki projede aynı); arch süzgeci ARCH_FILTER (DOĞRULA 3). Yeşil (app / api): dotnet çıkış 0, TRX okundu,
        derleme hatası yok, Failed yok, NotExecuted 0, o projenin adı verilen her testi Passed, zorunlu sınıflar koştu
        ve geçti. Tek izinli atlama (paket rev 7 AC-8; scripts/ci-skip-allowlist.tsv:12 emsali, en çok 1): api'de
        ProductMasterContractFixtureTests.S4_Fixture_v11_is_the_contract_lines_current_file, NotExecuted ve sonuç metninde
        CONTRACT_LINE_ABSENT; sayılmaz, yeşil de sayılmaz; o test Passed / Failed ise ya da başka bir test atlanırsa api
        yeşil değildir. Yeşil (arch): TRX okundu, derleme hatası yok, NotExecuted 0, AuditTrailStandardTests koştu, kırmızılar
        yalnız ARCH_KNOWN (tests/known-failures.tsv'deki iki açık satır; parmak izi adım 5'te). Bir test günlüğünde ya da
        TRX'inde OWNED_TEST_MONGO_ görülürse çıkış 2. Taban yeşil değilse sabotaj koşmaz: çıkış 1.
  3  sabotage-<S>-<app|api>.trx/.log · sabotage-summary.json — talimat 8–21 birebir (tanım, proje(ler), beklenen kırmızı);
        düzenleme PLAN'dan. Her (sabotaj, proje): `git status` yalnız --out-dir; çapa tam bir kez; yük kapısı; değiştir;
        test; dosyanın önceki baytlarına geri al, baytları yeniden okuyarak karşılaştır; `git diff --exit-code -- <dosya>`
        çıkış 0; `git status --porcelain` yalnız --out-dir altı. Tuttu: TRX okundu, derleme hatası yok, toplam = o
        projenin taban toplamı, adı verilen testler Failed kümesinde ve fazladan kırmızılar YALNIZ adı verilen
        testlerin sınıflarında (B5: sınıf dışına taşan kırmızı = sabotaj en küçük değil → tutmadı). Düzenlemenin kule
        tanımını gerçekleştirdiğini kule anchors.json / sabotage-summary.json'dan okur (talimat kabul adımı). Her
        koşuda o projenin denetim testi (CONTROL; aynı mongod, sabotajlardan etkilenmez) Passed olmalı, değilse
        tutmadı. MdmHttpHost'un belirteçsiz mongod iletileri (HOST_MONGO_MARKERS) ya da OWNED_TEST_MONGO_* → çıkış 2.
  4  tests-final-<app|api|arch>.trx/.log · tests-final-summary.json — 2 ile aynı süzgeçler; yeşil ve toplamlar tabanla
        aynı.
  5  known-failures-<app|api|arch>.txt — `python3 scripts/known_failures.py check <son TRX> --suite mdm-app | mdm-api |
        TenantArchitecture.ArchitectureTests` (çıkış 0 beklenir).
  6  mongod-after.txt · summary.json — AC başına sonuç, artefakt ve test / satır; KAPSAM, STATİK, KNOWN_FAILURES
        kapıları. AC-11…AC-14 ve AC-19 DL-2'dir, bu betikte yoktur.

Çıkış kodları:
    0  KABUL KANITI YEŞİL — DL-1 AC'leri geçti, KAPSAM / STATİK / KNOWN_FAILURES kapıları tuttu
    1  KIRMIZI — ölçülen bir beklenti tutmadı (taban / son koşu yeşil değil, bir sabotaj tutmadı, known_failures, KAPSAM,
       STATİK) — adıyla yazılır
    2  DURUR — ölçülemedi: sabotaj planı yok / geçersiz, çapa tam bir kez değil, geri alma doğrulanamadı, --out-dir
       dışında değişiklik, OWNED_TEST_MONGO_*, dotnet başlatılamadı / zaman aşımı, sinyal, beklenmeyen hata
    4  BEKLER — 1 dakikalık yük 15 dakika boyunca 12 üstünde
    5  kullanım ya da ortam eksik (--out-dir, dotnet, mongod, DITEN_TEST_MONGOD farklı değerde)
Her yolda (hata, sinyal, erken çıkış) sabotaj geri alınır: try/finally + atexit + SIGTERM/SIGINT/SIGHUP. Çalışan alt
süreç önce SIGTERM alır, süre dolunca SIGKILL. SIGKILL ile öldürülen bu betik geri alamaz: o zaman `git status` elle
ölçülür ve `git checkout -- <dosya>` kule tarafından yapılır.

KIRMIZI TABAN (beklenen): betik kod yazılmadan önce yazıldı. Bugünkü ağaçta (talimat Expected HEAD; kod, yeni testler ve
sabotaj planı yok) `--base <Expected HEAD>` ile koşulursa: KAPSAM kapısı tutmaz (--base = HEAD), STATİK tutmaz (olay adları, kodlar,
30'luk test adı yok), sabotaj planı ön denetimi PLAN'ı bulamaz ve betik "DURUR — sabotaj planı" ile ÇIKIŞ 2 verir;
testler, sabotaj ve known_failures koşmaz. Kırmızı tabanın beklenen sonucu budur.

Ölçüm sınırı: betik kule tarafından yalnız `ast.parse` ile denetlendi; dotnet ve betik koşulmadı. Üretim kodu bugün
olmadığı için sabotaj düzenlemelerini (çapa, eski, yeni) işçi PLAN'da yazar; kule her sabotajın tanımını, izinli
dosyalarını, projesini ve kırmızı olması gereken adlı testi sabitler. Düzenlemenin tanımı gerçekleştirdiğini betik
ölçmez: anchors.json ve sabotage-summary.json her satırda kulenin tanımını ve işçinin düzenlemesini yan yana yazar,
bağımsız inceleme okur. Test adları talimattaki sözleşme adlarıdır; TRX `testName` biçimi (Ad.Alanı.Sınıf.Yöntem
[(argümanlar)]) xUnit varsayılanıdır; karşılaştırma Sınıf.Yöntem düzeyindedir. Mimari projede yalnız
AuditTrailStandardTests koşar; tests/known-failures.tsv'deki iki açık satırı kırmızı kalabilir, parmak izini
known_failures check ölçer. Süzgeç ürün dışı MDM testlerini bilerek dışarıda bırakır; tam mdm-app / mdm-api koşusu PR
CI'ındadır. Kayıt, sabotajın kodu ölçtüğünü değil yalnız bu koşuda bu sonuçların alındığını gösterir.
"""
from __future__ import annotations

import argparse
import atexit
import contextlib
import hashlib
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
SCRIPT = "execution/domains/master-data-management/work-packs/scripts/mdm_fu07_dl1_accept.py"
PROMPT = "execution/domains/master-data-management/work-packs/prompts/MDM-FU07-DL1-v1.3.md"
PACK = "execution/domains/master-data-management/module-packs/MOD-0290-FU07-product-identifiers-gtin.md"
PACK_SHA256 = "6237e54fb59d6602e3657b0708dfe245368583f9ee1ba51304376cfcd4945e3c"   # paket rev 7
EVIDENCE_PREFIX = "docs/records/audits/2026-11/mdm-fu07-dl1/"
PLAN = EVIDENCE_PREFIX + "sabotage-plan.json"
WP = "MDM-FU07-DL1"
MONGOD = "/opt/homebrew/bin/mongod"
LOAD_LIMIT = 12.0
DOTNET_TIMEOUT = 2400
DOTNET_GRACE = 30
RUN_RECORD_FILES = {"stdout.txt", "stderr.txt"}
BUILD_ERROR = re.compile(r"\b(?:error|hata)\s+(?:CS|MSB|NU|NETSDK)\d+", re.I)
OWNED_MONGO = "OWNED_TEST_MONGO_"   # MdmTestMongo.cs (Application.Tests)
# MdmHttpHost.cs (Api.Tests) belirteçsiz fırlatır; iletiler dosyadan birebir (satır 73, 140, 315, 319, 413, 432–433).
# Ana makine açılmazsa HTTP testleri topluca kırmızı olur; bu kırmızı sabotaj ölçümü değildir → çıkış 2.
HOST_MONGO_MARKERS = (
    "The standalone throwaway mongod bound the SHARED port 27017.",
    "The throwaway mongod bound the SHARED port 27017. Refusing to run.",
    "The host did not take the throwaway Mongo (port ",
    "The host did not take the throwaway database (",
    "MdmHttpHost has not been started.",
    "set DITEN_TEST_MONGOD or install MongoDB.",
)
# Her sabotaj koşusunda Passed olması şart denetim testi: aynı projede, aynı mongod'u kullanır (Application:
# MdmTestMongo fikstürü; Api: MdmHttpHost), hiçbir FU07 sabotajının dosyasına dayanmaz. Kırmızıysa koşu ölçüm değildir.
CONTROL = {
    "app": "ProductLegalEntityScopeIntegrationTests."
           "A_rollout_written_before_the_fence_and_the_lease_slot_existed_admits_writers_the_slot_and_a_fence",
    "api": "ProductMasterS4HttpTests.S4_GetItem_answers_an_item_and_404_UNKNOWN_ITEM_for_a_global_product",
}
# Talimat DOĞRULA 5b — JSON fikstürü YAML'dan SOURCE.txt'teki komutla üretilir; tek yol ruby (makinede ölçüldü:
# /usr/bin/ruby 2.6.10, 2026-11-30; python3'te yaml modülü yok). ruby yoksa adım atlanmaz: çıkış 2.
# B11: kodlama sabit (-E UTF-8:UTF-8, LC_ALL=en_US.UTF-8); çıktı bayt olarak karşılaştırılır (metin çözümü yok).
RUBY_RENDER = ("-E", "UTF-8:UTF-8", "-ryaml", "-rjson", "-e", "puts JSON.pretty_generate(YAML.load(File.read(ARGV[0])))")
RUBY_LOCALE = "en_US.UTF-8"
MAX_ANCHOR_LINES = 40
MAX_EDITS = 4

# ── yollar ────────────────────────────────────────────────────────────────────────────────────────────────────────
MDM = "services/Diten.MdmService"
SRC_PREFIX = f"{MDM}/src/"
TESTS_PREFIX = f"{MDM}/tests/"
DOM = f"{MDM}/src/Diten.MdmService.Domain"
PERS = f"{MDM}/src/Diten.MdmService.Persistence/Repositories"
APPF = f"{MDM}/src/Diten.MdmService.Application/Features"
API = f"{MDM}/src/Diten.MdmService.Api"
APP_T = f"{MDM}/tests/Diten.MdmService.Application.Tests"
API_T = f"{MDM}/tests/Diten.MdmService.Api.Tests"

PI_FEATURE = f"{APPF}/ProductItemSkuMaster/ProductIdentifiers/"
GS1_FEATURE = f"{APPF}/Gs1CompanyPrefixes/"
PI_REPO = f"{PERS}/ProductIdentifierRepository.cs"
GS1_REPO = f"{PERS}/Gs1CompanyPrefixRepository.cs"
FG_REPO = f"{PERS}/FinishedGoodRepository.cs"
LSKU_REPO = f"{PERS}/LskuRepository.cs"
PSB_REPO = f"{PERS}/ProductStockBehaviourRepository.cs"
READ_STORE = f"{PERS}/ProductMasterReadStore.cs"
GS1_RULES = f"{DOM}/ValueObjects/Gs1Rules.cs"
ASSIGN_HANDLER = PI_FEATURE + "Handlers/CommandHandlers/AssignProductIdentifierHandler.cs"
MIGRATE_HANDLER = PI_FEATURE + "Handlers/CommandHandlers/MigrateFinishedGoodGtinsHandler.cs"
STOCK_HANDLERS = f"{APPF}/ProductItemSkuMaster/StockBehaviour/StockBehaviourHandlers.cs"
CANCEL_FG_HANDLER = f"{APPF}/ProductItemSkuMaster/Lifecycle/Handlers/CommandHandlers/CancelFinishedGoodDraftHandler.cs"
CANCEL_LSKU_HANDLER = f"{APPF}/ProductItemSkuMaster/Lifecycle/Handlers/CommandHandlers/CancelLskuDraftHandler.cs"
# paket §15 denetim tablosu (satır 303–304, AC-9): bu üç komut "değişir" — ek alan için yalnız IAuditDetailsProvider; §21 N-7 dosya listesinde eksikti (talimat v1.6, işçi durma bildirimi 2026-12-02)
STOCK_MODELS = f"{APPF}/ProductItemSkuMaster/StockBehaviour/StockBehaviourModels.cs"
CANCEL_FG_MODELS = f"{APPF}/ProductItemSkuMaster/Lifecycle/FinishedGoodDraftCancellationModels.cs"
CANCEL_LSKU_COMMAND = f"{APPF}/ProductItemSkuMaster/Lifecycle/Commands/CancelLskuDraftCommand.cs"
# var olan bekçi MdmDocumentClassMapsTests.Every_document_type_the_repositories_store_is_covered: kalıcı kök türleri tek kayıtta — yalnız Roots listesine ProductIdentifier ve Gs1CompanyPrefix (talimat v1.7, işçi durma bildirimi 2026-12-02)
CLASS_MAPS = "services/Diten.MdmService/src/Diten.MdmService.Persistence/Configurations/MdmDocumentClassMaps.cs"
PM_CONTRACT = f"{APPF}/ProductMaster/ProductMasterContract.cs"
INITIALIZER = f"{API}/Services/ProductIdentifiers/ProductIdentifierIndexInitializer.cs"
RUNNER = f"{API}/Services/ProductIdentifiers/ProductIdentifierMigrationRunner.cs"
MODULE_REGISTRATION = f"{API}/ModuleRegistration"
SCOPE_CONTRACT_TESTS = f"{APP_T}/ProductLegalEntityScopeWriteAdmissionContractTests.cs"
STOCK_MONGO_TESTS = f"{APP_T}/StockBehaviourMongoTests.cs"
# paket rev 6/7 §21 N-7 "Değişen" — DL-1 test destek yolları (sözleşmenin sabit kopyası ve pin'leri)
CONTRACT_YAML = "docs/analysis/contracts/product-master-bundle.openapi.yaml"
FIXTURES = f"{API_T}/Fixtures/ProductMasterBundle"
FIXTURE_YAML = f"{FIXTURES}/product-master-bundle.openapi.yaml"
FIXTURE_JSON = f"{FIXTURES}/product-master-bundle.openapi.json"
FIXTURE_SOURCE = f"{FIXTURES}/SOURCE.txt"
FIXTURE_TESTS = f"{API_T}/ProductMasterContractFixtureTests.cs"
CONTRACT_SCHEMA = f"{API_T}/ProductMasterContractSchema.cs"
FIXTURE_PATHS = (FIXTURE_YAML, FIXTURE_JSON, FIXTURE_SOURCE, FIXTURE_TESTS, CONTRACT_SCHEMA)
# değişmeyen v1.0 parçaları
FROZEN_V10 = (f"{FIXTURES}/product-master-bundle.v1.0.openapi.yaml", f"{FIXTURES}/product-master-bundle.v1.0.openapi.json",
              "docs/analysis/contracts/product-master-bundle.v1.0.openapi.yaml")
SOURCE_LOCATOR_PREFIXES = ("worktree:", "v1.1:", "v1.0:")   # ContractLine.Locate bunları Single ile okur

# talimat İzinli yollar (paket §21 N-7, DL-1 satırları) — kod commit'inin taban..HEAD farkı bunun dışına çıkmaz
ALLOWED_FILES = frozenset({
    f"{DOM}/Entities/ProductIdentifier.cs", f"{DOM}/Entities/Gs1CompanyPrefix.cs",
    f"{DOM}/Repositories/IProductIdentifierRepository.cs", f"{DOM}/Repositories/IGs1CompanyPrefixRepository.cs",
    GS1_RULES, PI_REPO, GS1_REPO, FG_REPO, LSKU_REPO, PSB_REPO, READ_STORE,
    STOCK_HANDLERS, CANCEL_FG_HANDLER, CANCEL_LSKU_HANDLER, PM_CONTRACT,
    STOCK_MODELS, CANCEL_FG_MODELS, CANCEL_LSKU_COMMAND, CLASS_MAPS,
    f"{API}/Controllers/ProductIdentifiersController.cs", f"{API}/Controllers/Gs1CompanyPrefixesController.cs",
    f"{API}/Controllers/ProductMasterController.cs", INITIALIZER, RUNNER, f"{API}/Program.cs",
    f"{APP_T}/Gs1RulesTests.cs", f"{APP_T}/FinishedGoodGtinRegistryTransactionTests.cs",
    f"{APP_T}/ProductIdentifierMigrationTests.cs", f"{APP_T}/ProductIdentifierIndexReadinessTests.cs",
    STOCK_MONGO_TESTS, SCOPE_CONTRACT_TESTS,
    f"{API_T}/ProductIdentifierHttpTests.cs", f"{API_T}/ProductMasterIdentifierContractTests.cs",
    f"{API_T}/ProductIdentifierAuditTests.cs",
    CONTRACT_YAML, *FIXTURE_PATHS,
})
ALLOWED_PREFIXES = (PI_FEATURE, GS1_FEATURE, EVIDENCE_PREFIX)
MODIFIABLE_TESTS = frozenset({STOCK_MONGO_TESTS, SCOPE_CONTRACT_TESTS, *FIXTURE_PATHS})
# MDM-0220-DL1 (talimat v1.4) işçisinin yazdığı dosyalar — bu işin farkında hiçbiri olmamalı (paralel iş, talimat NEDEN)
OVERLAP_0220 = (
    f"{APPF}/LegalEntity/LegalEntityModels.cs",
    f"{APP_T}/LegalEntityLookupApprovalStatusTests.cs",
    f"{API_T}/LegalEntityLookupValidationHttpTests.cs",
    f"{API_T}/LegalEntityLookupConsumerReadFormTests.cs",
    "docs/records/audits/2026-11/mdm-0220-dl1/",
)

# ── testler ───────────────────────────────────────────────────────────────────────────────────────────────────────
FILTER_CLASSES = (
    "Gs1RulesTests", "StockBehaviourMongoTests", "StockBehaviourRuleTests", "FinishedGoodGtinRegistryTransactionTests",
    "ProductIdentifierMigrationTests", "ProductIdentifierIndexReadinessTests", "ProductLegalEntityScopeWriteAdmissionContractTests",
    "ProductIdentifierHttpTests", "ProductMasterIdentifierContractTests", "ProductIdentifierAuditTests",
    "StockBehaviourHttpTests", "ProductMasterS4HttpTests",
    # B6 — değişen akışları (FG ucu, FG / LSKU iptali, kapsam, okuma sözleşmesi) koşan var olan testler. Sınıf adları
    # ölçüldü: FgFix1bHttpTests.cs / FgFix2HttpTests.cs `partial class FgFix1HttpTests`, LskuFix4HttpTests.cs
    # `partial class LskuFix3HttpTests`, ProductMasterS4Fix1–4HttpTests.cs `partial class ProductMasterS4HttpTests`
    # dosyalarıdır; süzgeç sınıf adıyla seçer, bu dosyaların testleri aşağıdaki sınıflarla gelir.
    "FinishedGoodApiContractTests", "LskuFix1ScopeTests", "ProductLegalEntityScopeIntegrationTests",
    "ProductLegalEntityScopeIntFix1Tests", "FgFix1HttpTests", "LskuFix2HttpTests", "LskuFix3HttpTests",
    # paket rev 7 AC-8: pin sabitleri ve sürüm satırı yenilenir; tek izinli atlama ALLOWED_SKIP
    "ProductMasterContractFixtureTests",
)
FILTER = "|".join(f"FullyQualifiedName~.{c}." for c in FILTER_CLASSES)   # talimat DOĞRULA 1–2 ile birebir
ARCH_CLASS = "AuditTrailStandardTests"
ARCH_FILTER = f"FullyQualifiedName~.{ARCH_CLASS}."                     # talimat DOĞRULA 3 ile birebir
PROJECTS = {
    "app": f"{APP_T}/Diten.MdmService.Application.Tests.csproj",
    "api": f"{API_T}/Diten.MdmService.Api.Tests.csproj",
    "arch": "tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj",
}
FILTERS = {"app": FILTER, "api": FILTER, "arch": ARCH_FILTER}
SUITES = {"app": "mdm-app", "api": "mdm-api", "arch": "TenantArchitecture.ArchitectureTests"}
# tests/known-failures.tsv'deki açık iki satır (Sınıf.Yöntem); parmak izi known_failures check'te
ARCH_KNOWN = frozenset({
    f"{ARCH_CLASS}.EveryWriteCommand_IsAudited_OrADeclaredException_OrKnownDebt",
    f"{ARCH_CLASS}.EveryServiceWithWriteCommands_HasALedger_AndCommandNamesAreUnambiguous",
})

# talimat NASIL "Sözleşme testleri" — adlar sözleşmedir
G, M, T, N, I, W = ("Gs1RulesTests", "StockBehaviourMongoTests", "FinishedGoodGtinRegistryTransactionTests",
                    "ProductIdentifierMigrationTests", "ProductIdentifierIndexReadinessTests",
                    "ProductLegalEntityScopeWriteAdmissionContractTests")
H, C, A = "ProductIdentifierHttpTests", "ProductMasterIdentifierContractTests", "ProductIdentifierAuditTests"
W1_NAME = "Mutation_inventory_is_exactly_the_frozen_30_commands_and_has_no_unclassified_thirty_first_writer"
TESTS = {
    "G1": ("app", f"{G}.Eight_twelve_and_thirteen_digit_gtins_are_left_padded_to_fourteen"),
    "G2": ("app", f"{G}.A_wrong_check_digit_fifteen_digits_or_a_letter_is_invalid"),
    "G3": ("app", f"{G}.Own_needs_an_active_prefix_and_gtin8_is_never_own"),
    "G4": ("app", f"{G}.A_prefix_that_extends_or_is_extended_by_an_active_prefix_conflicts"),
    "M1": ("app", f"{M}.A_gtin_with_a_wrong_check_digit_is_refused_by_name"),
    "M2": ("app", f"{M}.A_gtin_held_by_another_live_finished_good_is_refused_and_a_retired_ones_is_free"),
    "M3": ("app", f"{M}.The_unique_index_refuses_a_gtin_race_the_pre_check_cannot_see_and_null_gtins_never_collide"),
    "M4": ("app", f"{M}.A_cancelled_draft_gives_its_gtin_back_and_a_new_finished_good_takes_it"),
    "M5": ("app", f"{M}.A_gtin_held_on_a_case_level_row_is_refused_with_fg_gtin_conflict"),
    "T1": ("app", f"{T}.A_draft_change_from_a_to_b_withdraws_a_and_writes_b_active"),
    "T2": ("app", f"{T}.A_failure_inside_the_finished_good_gtin_transaction_changes_neither_collection"),
    "T3": ("app", f"{T}.The_same_idempotency_key_and_body_answers_the_same_result_without_a_second_write"),
    "T4": ("app", f"{T}.Cancelling_a_finished_good_draft_withdraws_its_sales_box_case_and_pallet_rows"),
    "T5": ("app", f"{T}.Cancelling_an_lsku_draft_withdraws_its_row"),
    "T6": ("app", f"{T}.A_failure_inside_the_finished_good_draft_cancel_transaction_changes_nothing"),
    "T7": ("app", f"{T}.A_failure_inside_the_lsku_draft_cancel_transaction_changes_neither_the_lsku_nor_its_row"),
    "N1": ("app", f"{N}.A_conflict_gives_the_live_finished_good_an_active_row_and_reports_the_retired_ones"),
    "N2": ("app", f"{N}.With_only_retired_holders_the_most_recently_retired_finished_good_gets_a_retired_row"),
    "N3": ("app", f"{N}.A_second_run_changes_nothing"),
    "N4": ("app", f"{N}.A_tenant_whose_fence_is_closed_is_skipped_and_reported"),
    "N5": ("app", f"{N}.A_failing_migration_never_stops_startup"),
    "I1": ("app", f"{I}.Without_the_gtin_index_ledger_writes_are_503_and_change_nothing_then_succeed_once_it_is_ready"),
    "I2": ("app", f"{I}.Without_the_gtin_index_the_migration_skips_the_tenant"),
    "W1": ("app", f"{W}.{W1_NAME}"),
    "H1": ("api", f"{H}.Each_level_assignment_is_201_and_stores_the_padded_gtin14"),
    "H2": ("api", f"{H}.A_wrong_check_digit_is_422_gtin_invalid_and_nothing_is_written"),
    "H3": ("api", f"{H}.The_same_gtin_on_another_level_target_or_a_retired_row_is_409_gtin_conflict"),
    "H4": ("api", f"{H}.Two_concurrent_assignments_of_one_gtin_let_exactly_one_succeed"),
    "H5": ("api", f"{H}.The_gtin_index_keeps_retired_rows_so_a_direct_second_insert_is_refused"),
    "H6": ("api", f"{H}.Another_tenants_identifier_target_and_gtin_are_404_and_its_gtin_does_not_block"),
    "H7": ("api", f"{H}.Retirement_needs_a_reason_and_a_retired_gtin_resolves_with_status_retired"),
    "H8": ("api", f"{H}.Every_cell_of_the_target_status_matrix_answers_as_section_12"),
    "H9": ("api", f"{H}.Own_origin_and_prefix_rules_answer_422_and_409"),
    "H10": ("api", f"{H}.Out_of_scope_finished_good_and_lsku_targets_are_404_on_every_door_and_absent_from_the_list"),
    "H11": ("api", f"{H}.Item_rows_are_visible_whatever_the_legal_entity_scope"),
    "H12": ("api", f"{H}.Sales_box_rows_are_422_on_the_ledger_doors"),
    "H13": ("api", f"{H}.Own_assignment_under_a_retired_prefix_is_422_gtin_prefix_mismatch"),
    "H14": ("api", f"{H}.The_same_idempotency_key_on_prefix_commands_writes_once"),
    "C1": ("api", f"{C}.Resolution_identifiers_and_prefix_reads_match_the_contract_schema"),
    "C2": ("api", f"{C}.Lsku_gtin_stays_null_while_its_gtin_is_in_identifiers"),
    "A1": ("api", f"{A}.Every_ledger_and_prefix_write_produces_one_path_b_audit_record_with_the_table_event_name"),
    "A2": ("api", f"{A}.The_migration_runner_sends_the_command_through_mediatr_and_each_row_is_audited_with_the_system_actor"),
}
CODE_OF = {name: code for code, (_, name) in TESTS.items()}
REQUIRED_CLASSES = {
    "app": (G, M, "StockBehaviourRuleTests", T, N, I, W, "FinishedGoodApiContractTests", "LskuFix1ScopeTests",
            "ProductLegalEntityScopeIntegrationTests", "ProductLegalEntityScopeIntFix1Tests"),
    "api": (H, C, A, "StockBehaviourHttpTests", "ProductMasterS4HttpTests", "FgFix1HttpTests", "LskuFix2HttpTests",
            "LskuFix3HttpTests", "ProductMasterContractFixtureTests"),
}
# Tek izinli atlama (paket rev 7 AC-8; scripts/ci-skip-allowlist.tsv:12 emsali: mdm-api CONTRACT_LINE_ABSENT, en çok 1).
# Test bu adla, bu proje(api)de, NotExecuted ve sonucunda CONTRACT_LINE_ABSENT metniyle görünmeli; Passed da sayılmaz
# (kabul koşusu kanban-preview çalışma ağacı olan makinede yapılmaz). Başka her NotExecuted yeşili bozar.
ALLOWED_SKIP = {"api": ("ProductMasterContractFixtureTests.S4_Fixture_v11_is_the_contract_lines_current_file",
                        "CONTRACT_LINE_ABSENT")}
ALLOWED_SKIP_MAX = 1


# ── statik denetim (paket §12, §13, §14, §15; talimat DOĞRULA 4) ───────────────────────────────────────────────────
EVENT_NAMES = ("product-identifier.assigned", "product-identifier.retired", "product-identifier.withdrawn",
               "gs1-company-prefix.added", "gs1-company-prefix.retired", "product-identifier.migrated")
SYSTEM_ACTOR = "system:mdm-gtin-migration"
PERMISSION_KEYS = ("mdm.product-identifiers.read", "mdm.product-identifiers.assign", "mdm.product-identifiers.retire",
                   "mdm.gs1-company-prefixes.manage")
REASON_CODES = ("GTIN_INVALID", "GTIN_CONFLICT", "GTIN_LEVEL_USE_FINISHED_GOOD_ENDPOINT", "TARGET_NOT_FOUND",
                "GTIN_LEVEL_TARGET_MISMATCH", "TARGET_RETIRED", "TARGET_DRAFT_CANCELLED", "GTIN_LEVEL_OCCUPIED",
                "GTIN_PREFIX_MISMATCH", "GTIN_WITHDRAW_NOT_DRAFT", "GS1_PREFIX_INVALID", "GS1_PREFIX_CONFLICT",
                "PRODUCT_IDENTIFIER_STORE_UNAVAILABLE", "UNKNOWN_GTIN")
NEW_FENCED_COMMANDS = ("AssignProductIdentifierCommand", "RetireProductIdentifierCommand",
                       "WithdrawProductIdentifierCommand", "MigrateFinishedGoodGtinsCommand")
UNDECLARED_PREFIXES = ("mdm.product-identifiers", "mdm.gs1-company-prefixes")


@dataclass(frozen=True)
class SabDef:
    key: str
    what: str            # paket §18 satır 370 birebir + talimat açıklaması
    files: tuple         # PLAN düzenlemelerinin girebileceği üretim dosyaları
    projects: tuple
    expected: tuple      # TESTS kodları — en az Failed kümesinde
    acs: tuple
    must_touch: tuple = ()


# talimat Sabotajlar 8–21 (paket §18 satır 370: (1)…(14))
SAB_DEFS = (
    SabDef("S1", "(1) tekil dizinden `Retired`'ı çıkar → AC-2 (kısmi süzgeç yalnız Active)",
           (PI_REPO, INITIALIZER), ("api",), ("H5",), ("AC-2",)),
    SabDef("S2", "(2) kiracı süzgecini kaldır → AC-3 (defter deposunun bir okumasında TenantId koşulu)",
           (PI_REPO,), ("api",), ("H6",), ("AC-3",)),
    SabDef("S3", "(3) atama işleyicisinden kapsam korumasını kaldır → AC-15",
           (ASSIGN_HANDLER,), ("api",), ("H10",), ("AC-15",)),
    SabDef("S4", "(4) tamamlamayı kaldır → AC-1",
           (GS1_RULES,), ("app", "api"), ("G1", "H1"), ("AC-1",)),
    SabDef("S5", "(5) FG ucunda defter denetimini kaldır → AC-6 koli satırı — en küçük gerçekleşme (B4): defter ön "
                 "denetimi VE defter dizin çakışmasının FG_GTIN_CONFLICT'e eşlenmesi birlikte kaldırılır",
           (STOCK_HANDLERS, FG_REPO, PSB_REPO, PI_REPO), ("app",), ("M5",), ("AC-6",)),
    SabDef("S6", "(6) FG ucunda emekli GTIN'i serbest say → AC-6 emekli satırı — en küçük gerçekleşme (B4, B9): GTIN'i "
                 "tutan satırın hedefi emekli FG ise (targetLifecycleStatus Retired; satırın Status'u ne olursa olsun) satır "
                 "aynı işlemde geri çekilir ve atamaya izin verilir",
           (STOCK_HANDLERS, FG_REPO, PSB_REPO, PI_REPO), ("app",), ("M2",), ("AC-6",)),
    SabDef("S7", "(7) FG ucunda işlemi iki ayrı yazıma böl → AC-6 atomiklik",
           (STOCK_HANDLERS, FG_REPO, PSB_REPO, PI_REPO), ("app",), ("T2",), ("AC-6",)),
    SabDef("S8", "(8) göçte \"en son emekli\" seçimini kaldır → AC-7",
           (MIGRATE_HANDLER, PI_REPO), ("app",), ("N2",), ("AC-7",)),
    SabDef("S9", "(9) LSKU `gtin`'ini defterden doldur → AC-8",
           (READ_STORE, PM_CONTRACT), ("api",), ("C2",), ("AC-8",)),
    SabDef("S10", "(10) FG taslak iptalinde yalnız satış kutusu satırını geri çek → AC-17",
           (FG_REPO, PI_REPO), ("app",), ("T4",), ("AC-17",)),
    SabDef("S11", "(11) önek denetiminde emekli önekleri say → AC-18",
           (ASSIGN_HANDLER, GS1_REPO, GS1_RULES, PI_REPO), ("api",), ("H13",), ("AC-18",)),
    SabDef("S12", "(12) defter deposunda dizin hazırlık denetimini kaldır → AC-20",
           (PI_REPO, FG_REPO, LSKU_REPO, PSB_REPO), ("app",), ("I1",), ("AC-20",)),
    SabDef("S13", "(13) göçte satırı MediatR'sız doğrudan yaz → AC-9 (`AuditTrailStandardTests` / `ProductIdentifierAuditTests`)",
           (RUNNER,), ("api",), ("A2",), ("AC-9",)),
    SabDef("S14", "(14) LSKU iptalinde geri çekmeyi işleyiciye, işlem dışına taşı → AC-17 atomiklik — en küçük "
                  "gerçekleşme (B4): geri çekme LskuRepository.CancelDraftAsync işleminden çıkarılır ve "
                  "CancelLskuDraftHandler'da depo çağrısından ÖNCE, ayrı yazımla yapılır",
           (LSKU_REPO, CANCEL_LSKU_HANDLER), ("app",), ("T7",), ("AC-17",), must_touch=(LSKU_REPO, CANCEL_LSKU_HANDLER)),
)
SAB_BY_KEY = {s.key: s for s in SAB_DEFS}


@dataclass(frozen=True)
class Edit:
    path: str
    anchor: str     # dosyada tam bir kez
    old: str        # çapada tam bir kez
    new: str


@dataclass(frozen=True)
class Sabotage:
    key: str
    what: str
    note: str
    edits: tuple
    projects: tuple
    expected: tuple
    acs: tuple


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
CHILD: list = [None]            # the running child process (dotnet)
SABOTAGES: list = []            # PLAN'dan, ön denetimden sonra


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
    return env


# ── TRX ─────────────────────────────────────────────────────────────────────────────────────────────────────────────
def short_name(test_name: str) -> str:
    """Ad.Alanı.Sınıf.Yöntem(argümanlar) → Sınıf.Yöntem"""
    return ".".join(test_name.split("(", 1)[0].strip().split(".")[-2:])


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
            row = {"ad": el.get("testName", ""), "sonuç": el.get("outcome", "")}
            if row["sonuç"] == "NotExecuted":
                row["metin"] = " ".join("".join(el.itertext()).split())[:500]   # atlama nedeni
            results.append(row)
        elif tag == "Counters" and not counters:
            counters = {k: el.get(k) for k in ("total", "executed", "passed", "failed", "notExecuted")}
    results.sort(key=lambda r: r["ad"])
    return {"tests": results, "counters": counters}


def outcome_of(results: list, name: str) -> str:
    """Passed only when every result of that Sınıf.Yöntem passed; 'yok' when the test did not run."""
    outs = [r["sonuç"] for r in results if short_name(r["ad"]) == name]
    if not outs:
        return "yok"
    return "Passed" if all(o == "Passed" for o in outs) else "Failed"


def run_dotnet(label: str, pkey: str, trx_name: str) -> dict:
    """dotnet test <project> -c Debug --filter <süzgeç> --logger trx → summary (no project-specific checks)."""
    trx = OUT_ABS / trx_name
    log = OUT_ABS / (trx_name[:-len(".trx")] + ".log")
    if trx.exists() or log.exists():
        raise Stop(2, f"DURUR — {rel(trx_name)} zaten var; her koşu yeni dosyaya yazar")
    tail = [PROJECTS[pkey], "-c", "Debug", "--filter", FILTERS[pkey]]
    argv = ["dotnet", "test", *tail, "--logger", f"trx;LogFileName={trx}"]
    shown = ["DITEN_TEST_MONGOD=" + MONGOD, "dotnet", "test", *tail, "--logger", f"trx;LogFileName={rel(trx_name)}"]
    emit(f"dotnet test ({label}) → {rel(trx_name)}")
    started = time.time()
    code = run_child(f"dotnet test ({label})", argv, child_env(), log, DOTNET_TIMEOUT, DOTNET_GRACE)
    parsed = parse_trx(trx)
    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    trx_text = trx.read_text(encoding="utf-8", errors="replace") if trx.is_file() else ""
    if OWNED_MONGO in text or OWNED_MONGO in trx_text:
        raise Stop(2, f"DURUR — {label}: Mongo testleri kendi mongod'unu açamadı ({OWNED_MONGO}* · {rel(log.name)})")
    host_hit = next((mk for mk in HOST_MONGO_MARKERS if mk in text or mk in trx_text), None)
    if host_hit:
        raise Stop(2, f"DURUR — {label}: MdmHttpHost kendi mongod'unu açamadı ({host_hit!r} · {rel(log.name)})")
    results = parsed["tests"] if parsed else []
    failed = sorted({short_name(r["ad"]) for r in results if r["sonuç"] not in ("Passed", "NotExecuted")})
    summary = {
        "komut": shown,
        "proje": PROJECTS[pkey],
        "süzgeç": FILTERS[pkey],
        "dotnet_çıkış": code,
        "süre_sn": round(time.time() - started, 1),
        "trx": rel(trx_name) if trx.exists() else None,
        "günlük": rel(log.name),
        "trx_okundu": parsed is not None,
        "derleme_hatası": bool(BUILD_ERROR.search(text)),
        "toplam": len(results),
        "geçen": sum(1 for r in results if r["sonuç"] == "Passed"),
        "not_executed": sum(1 for r in results if r["sonuç"] == "NotExecuted"),
        "izinli_atlama": [],
        "kalan": failed,
        "trx_sayaçları": parsed["counters"] if parsed else {},
        "testler": results,
    }
    emit(f"  {label}: dotnet çıkış {code} · {summary['geçen']} / {summary['toplam']} geçti · NotExecuted "
         f"{summary['not_executed']} · kalan: {', '.join(CODE_OF.get(n, n) for n in failed) or 'yok'}"
         + (" · DERLEME HATASI" if summary["derleme_hatası"] else "") + ("" if parsed else " · TRX yok"))
    return summary


def class_rows(results: list, cls: str) -> list:
    return [r for r in results if short_name(r["ad"]).split(".")[0] == cls]


def project_test(pkey: str, label: str, trx_name: str) -> dict:
    summary = run_dotnet(label, pkey, trx_name)
    results = summary["testler"]
    summary["adlandırılmış"] = {c: {"test": n, "sonuç": outcome_of(results, n)} for c, (p, n) in TESTS.items() if p == pkey}
    skip_rows = allowed_skip_rows(pkey, results)
    summary["izinli_atlama"] = [{"test": r["ad"], "neden": r.get("metin", "")} for r in skip_rows]
    summary["not_executed"] = sum(1 for r in results if r["sonuç"] == "NotExecuted" and r not in skip_rows)
    summary["izinli_atlama_durumu"] = skip_state(pkey, results, skip_rows)
    classes = {}
    for cls in REQUIRED_CLASSES.get(pkey, ()):
        rows = class_rows(results, cls)
        classes[cls] = {"satır": len(rows), "yöntemler": sorted({short_name(r["ad"]).split(".", 1)[1] for r in rows}),
                        "hepsi_geçti": bool(rows) and all(r["sonuç"] == "Passed" or r in skip_rows for r in rows)}
    summary["zorunlu_sınıflar"] = classes
    if pkey == "arch":
        rows = class_rows(results, ARCH_CLASS)
        summary["mimari"] = {"satır": len(rows), "bilinen_kırmızı_izinli": sorted(ARCH_KNOWN),
                             "bilinen_dışı_kırmızı": sorted(set(summary["kalan"]) - ARCH_KNOWN)}
    return summary


def allowed_skip_rows(pkey: str, results: list) -> list:
    """The one allowed skip: the named test, NotExecuted, its result text naming the code (at most ALLOWED_SKIP_MAX)."""
    if pkey not in ALLOWED_SKIP:
        return []
    name, code = ALLOWED_SKIP[pkey]
    rows = [r for r in results if short_name(r["ad"]) == name and r["sonuç"] == "NotExecuted" and code in r.get("metin", "")]
    return rows[:ALLOWED_SKIP_MAX]


def skip_state(pkey: str, results: list, skip_rows: list) -> str:
    """'atlandı' when the allowed test is skipped by its code; otherwise what was seen (never green)."""
    if pkey not in ALLOWED_SKIP:
        return "yok"
    name, code = ALLOWED_SKIP[pkey]
    rows = [r for r in results if short_name(r["ad"]) == name]
    if not rows:
        return "yok"          # test seçilmedi ya da yok
    if len(rows) == len(skip_rows):
        return "atlandı"
    return "atlanmadı: " + ", ".join(sorted({r["sonuç"] for r in rows if r not in skip_rows}))


def green(pkey: str, s: dict | None, base_total: int | None = None) -> bool:
    if not s or not s["trx_okundu"] or s["derleme_hatası"] or s["toplam"] == 0 or s["not_executed"] != 0:
        return False
    if pkey in ALLOWED_SKIP and s.get("izinli_atlama_durumu") != "atlandı":
        return False          # CONTRACT_LINE_ABSENT ile atlanmalı; Passed / Failed / yok yeşil değil (paket rev 7 AC-8)
    if base_total is not None and s["toplam"] != base_total:
        return False
    if pkey == "arch":
        return s["mimari"]["satır"] > 0 and not s["mimari"]["bilinen_dışı_kırmızı"]
    return (s["dotnet_çıkış"] == 0 and not s["kalan"]
            and all(v["sonuç"] == "Passed" for v in s["adlandırılmış"].values())
            and all(v["hepsi_geçti"] for v in s["zorunlu_sınıflar"].values()))


def test_step(key: str, label: str, prefix: str) -> bool:
    out = {}
    STATE[key] = out
    base = STATE.get("tests") if key != "tests" else None
    try:
        for p in PROJECTS:
            load = load_gate(f"{label} {p}")
            s = project_test(p, f"{label} {p}", f"{prefix}-{p}.trx")
            s["yük_1dk"] = round(load, 2)
            s["yeşil"] = green(p, s, base[p]["toplam"] if base else None)
            out[p] = s
            emit(f"  {label} {p}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'}")
    finally:
        write_json(f"{prefix}-summary.json", {"süzgeçler": FILTERS, "projeler": out,
                                              "yeşil": len(out) == len(PROJECTS) and all(s["yeşil"] for s in out.values())})
    return all(s["yeşil"] for s in out.values())


# ── sabotage plan ─────────────────────────────────────────────────────────────────────────────────────────────────
def plan_edits(sab: Sabotage) -> tuple:
    """Every anchor is checked before any byte is written: a missing anchor stops with nothing changed."""
    originals, texts, notes = {}, {}, []
    for e in sab.edits:
        if e.path not in texts:
            raw = (ROOT / e.path).read_bytes()
            try:
                texts[e.path] = raw.decode("utf-8")
            except UnicodeDecodeError:
                raise Stop(2, f"DURUR — sabotaj {sab.key}: {e.path} UTF-8 değil")
            originals[e.path] = raw
        original_text = originals[e.path].decode("utf-8")
        current = texts[e.path]
        for where, text in (("dosyada", original_text), ("önceki düzenlemeden sonra", current)):
            n = text.count(e.anchor)
            if n != 1:
                raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, {e.path} {where} {n} kez "
                              f"(tam 1 olmalı): {e.anchor.strip()[:90]!r}")
        if e.anchor.count(e.old) != 1:
            raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, değişen metin çapada {e.anchor.count(e.old)} kez (tam 1)")
        line = original_text.count("\n", 0, original_text.index(e.anchor)) + 1
        texts[e.path] = current.replace(e.anchor, e.anchor.replace(e.old, e.new, 1), 1)
        notes.append({"dosya": e.path, "çapa_satırı": line, "çapa": e.anchor.rstrip("\n"),
                      "değişiklik": {"eski": e.old, "yeni": e.new}})
    modified = {p: t.encode("utf-8") for p, t in texts.items()}
    for p in modified:
        if modified[p] == originals[p]:
            raise Stop(2, f"DURUR — sabotaj {sab.key}: {p} değişmedi")
    return originals, modified, notes


def plan_problem(raw) -> str | None:
    """Shape of the plan; None when every sabotage is S1…S14 with 1–4 well-formed edits on its own files."""
    if not isinstance(raw, dict) or raw.get("wp") != WP or not isinstance(raw.get("sabotages"), list):
        return f"kök nesne {{\"wp\": \"{WP}\", \"sabotages\": [...]}} değil"
    keys = [s.get("key") if isinstance(s, dict) else None for s in raw["sabotages"]]
    if sorted(map(str, keys)) != sorted(SAB_BY_KEY) or len(keys) != len(SAB_BY_KEY):
        return f"anahtarlar tam S1…S14 değil: {keys}"
    for s in raw["sabotages"]:
        d = SAB_BY_KEY[s["key"]]
        edits = s.get("edits")
        if not isinstance(edits, list) or not 1 <= len(edits) <= MAX_EDITS:
            return f"{d.key}: düzenleme sayısı 1–{MAX_EDITS} değil"
        for e in edits:
            if not isinstance(e, dict) or not all(isinstance(e.get(k), str) for k in ("path", "anchor", "old", "new")):
                return f"{d.key}: düzenleme path / anchor / old / new metinleri değil"
            if e["path"] not in d.files:
                return f"{d.key}: {e['path']} bu sabotaja izinli dosya değil ({', '.join(f.rsplit('/', 1)[-1] for f in d.files)})"
            if not e["old"] or e["old"] == e["new"] or not e["anchor"].strip():
                return f"{d.key}: boş çapa / eski metin ya da eski = yeni"
            if e["anchor"].count("\n") + 1 > MAX_ANCHOR_LINES:
                return f"{d.key}: çapa {MAX_ANCHOR_LINES} satırdan uzun"
            if not (ROOT / e["path"]).is_file() or git_code("ls-files", "--error-unmatch", "--", e["path"]) != 0:
                return f"{d.key}: {e['path']} HEAD'de izlenen dosya değil"
        touched = {e["path"] for e in edits}
        if d.must_touch and not set(d.must_touch) <= touched:
            return f"{d.key}: şu dosyaların hepsini düzenlemeli: {', '.join(d.must_touch)}"
    return None


def plan_preflight() -> None:
    entries, problems, plan_sha = [], [], None
    try:
        if git_code("ls-files", "--error-unmatch", "--", PLAN) != 0 or not (ROOT / PLAN).is_file():
            raise Stop(2, f"DURUR — sabotaj planı: {PLAN} HEAD'de izlenen dosya değil")
        data = (ROOT / PLAN).read_bytes()
        plan_sha = sha256(data)
        try:
            raw = json.loads(data.decode("utf-8"))
        except (UnicodeDecodeError, json.JSONDecodeError) as exc:
            raise Stop(2, f"DURUR — sabotaj planı: JSON okunamadı ({type(exc).__name__})")
        problem = plan_problem(raw)
        if problem:
            raise Stop(2, f"DURUR — sabotaj planı: {problem}")
        by_key = {s["key"]: s for s in raw["sabotages"]}
        for d in SAB_DEFS:
            s = by_key[d.key]
            sab = Sabotage(d.key, d.what, str(s.get("note", "")),
                           tuple(Edit(e["path"], e["anchor"], e["old"], e["new"]) for e in s["edits"]),
                           d.projects, d.expected, d.acs)
            try:
                _, _, notes = plan_edits(sab)
                entries.append({"sabotaj": d.key, "kule_tanımı": d.what, "işçi_notu": sab.note,
                                "projeler": list(d.projects), "beklenen": [TESTS[c][1] for c in d.expected],
                                "çapa": "tam bir kez", "düzenlemeler": notes})
                SABOTAGES.append(sab)
            except Stop as stop:
                entries.append({"sabotaj": d.key, "kule_tanımı": d.what, "çapa": "YOK", "neden": stop.verdict})
                problems.append(stop.verdict)
    except Stop as stop:
        problems.append(stop.verdict)
    finally:
        write_json("anchors.json", {"plan": PLAN, "plan_sha256": plan_sha, "ölçülen": len(entries),
                                    "tamam": not problems and len(SABOTAGES) == len(SAB_DEFS), "sabotajlar": entries,
                                    "sınır": "Düzenlemenin kule tanımını gerçekleştirdiğini betik ölçmez; bağımsız "
                                             "inceleme kule_tanımı ile düzenlemeler'i yan yana okur."})
    emit(f"sabotaj planı ön denetimi: {len(SABOTAGES)} / {len(SAB_DEFS)} tamam")
    if problems:
        SABOTAGES.clear()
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
    entry = {"proje": PROJECTS[pkey], "düzenlemeler": notes, "yük_1dk": round(load, 2),
             "dosyalar": {p: {"önce_sha256": sha256(originals[p]), "sabotajlı_sha256": sha256(modified[p])} for p in modified}}
    try:
        for path, data in modified.items():
            PENDING[path] = originals[path]
            (ROOT / path).write_bytes(data)
        result = run_dotnet(f"sabotaj {sab.key} {pkey}", pkey, f"sabotage-{sab.key}-{pkey}.trx")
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
    base_total = STATE["tests"][pkey]["toplam"]
    expected = sorted(TESTS[c][1] for c in sab.expected if TESTS[c][0] == pkey)
    seen = result["kalan"]
    valid = result["trx_okundu"] and not result["derleme_hatası"] and result["toplam"] == base_total
    missing = sorted(set(expected) - set(seen))
    # B5: fazladan kırmızı yalnız adı verilen testlerin sınıflarında olabilir; sınıf dışına taşan kırmızı, düzenlemenin
    # tanımın en küçük gerçekleşmesi olmadığını gösterir → tutmadı.
    expected_classes = sorted({n.split(".")[0] for n in expected})
    extra = sorted(set(seen) - set(expected))
    escaped = [n for n in extra if n.split(".")[0] not in expected_classes]
    control = CONTROL[pkey]
    control_outcome = outcome_of(result["testler"], control)
    held = bool(valid and not missing and not escaped and control_outcome == "Passed")
    entry.update({
        "trx": result["trx"], "günlük": result["günlük"], "dotnet_çıkış": result["dotnet_çıkış"],
        "derleme_hatası": result["derleme_hatası"], "trx_okundu": result["trx_okundu"],
        "geçen": result["geçen"], "toplam": result["toplam"], "taban_toplamı": base_total,
        "beklenen_testler": expected, "görülen_testler": seen,
        "eksik": missing, "fazladan_kırmızı": extra,
        "izinli_sınıflar": expected_classes, "sınıf_dışı_kırmızı": escaped,
        "denetim_testi": {"test": control, "sonuç": control_outcome},
        "tuttu": held,
    })
    if valid and control_outcome != "Passed":
        entry["not"] = "denetim testi Passed değil — aynı mongod ile koşu ölçüm değil, sabotaj ölçülmedi"
    if not valid:
        entry["not"] = "derleme hatası, TRX'siz koşu ya da toplam taban toplamından farklı — kırmızı sayılmaz"
    elif escaped:
        entry["not"] = "kırmızı adı verilen testin sınıfı dışına taştı (B5) — sabotaj en küçük gerçekleşme değil"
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
            entry = {"sabotaj": sab.key, "kule_tanımı": sab.what, "işçi_notu": sab.note, "ac": list(sab.acs),
                     "beklenen": [TESTS[c][1] for c in sab.expected], "projeler": {}}
            entries.append(entry)
            for p in sab.projects:
                entry["projeler"][p] = sabotage_project(sab, p)
            entry["tuttu"] = all(v["tuttu"] for v in entry["projeler"].values()) and len(entry["projeler"]) == len(sab.projects)
    finally:
        write_json("sabotage-summary.json", {
            "kaynak": f"{PROMPT} Sabotajlar 8–21 (S1…S14) · paket §18 satır 370 · düzenlemeler {PLAN}",
            "süzgeç": FILTER, "ölçüt": "adı verilen testler Failed kümesinde; fazladan kırmızı yalnız onların sınıflarında "
                                     "(B5); toplam = taban toplamı; derleme hatası kırmızı sayılmaz",
            "kule_okuması": "her düzenleme kule_tanımı ile yan yana okunur; tanımı gerçekleştirmeyen düzenleme AC-10'u "
                            "kaldırır (talimat kabul adımı; betik ölçmez)",
            "ölçülen": sum(1 for e in entries if "tuttu" in e), "tanımlı": len(SAB_DEFS),
            "hepsi_tuttu": len(entries) == len(SAB_DEFS) and all(e.get("tuttu") for e in entries),
            "sabotajlar": entries,
        })


# ── scope ─────────────────────────────────────────────────────────────────────────────────────────────────────────
def allowed(path: str) -> bool:
    return path in ALLOWED_FILES or path.startswith(ALLOWED_PREFIXES)


def overlaps_0220(path: str) -> bool:
    return any(path == o or (o.endswith("/") and path.startswith(o)) for o in OVERLAP_0220)


def blob(rev: str, path: str) -> str | None:
    code, out, _ = run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--quiet", f"{rev}:{path}"])
    return out.strip() if code == 0 and out.strip() else None


def scope_step(base_arg: str) -> None:
    # B2: taban talimatın Expected HEAD'idir (--base); betik onu kendisi türetmez.
    head = git("rev-parse", "HEAD").strip()
    code, out, _ = run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--quiet", f"{base_arg}^{{commit}}"])
    base = out.strip() if code == 0 else ""
    base_is_ancestor = bool(base) and git_code("merge-base", "--is-ancestor", base, "HEAD") == 0
    base_ok = base_is_ancestor and base != head
    names, deleted, mod_tests, commits = [], [], [], []
    script_blob_base = script_blob_head = None
    pack_same = False
    if base_ok:
        # B7: --no-renames — yeniden adlandırma silme + ekleme olarak görünür, izinli dışı yol gizlenemez.
        names = [p for p in git("diff", "--no-renames", "--name-only", base, "HEAD").splitlines() if p]
        deleted = [p for p in git("diff", "--no-renames", "--diff-filter=D", "--name-only", base, "HEAD").splitlines() if p]
        mod_tests = [p for p in git("diff", "--no-renames", "--diff-filter=M", "--name-only", base, "HEAD", "--",
                                    TESTS_PREFIX).splitlines() if p]
        commits = [l for l in git("log", "--format=%H %s", f"{base}..HEAD").splitlines() if l]
        script_blob_base, script_blob_head = blob(base, SCRIPT), blob("HEAD", SCRIPT)
    script_at_base = script_blob_base is not None
    script_same = script_at_base and script_blob_base == script_blob_head
    pack_bytes = (ROOT / PACK).read_bytes() if (ROOT / PACK).is_file() else b""
    pack_same = sha256(pack_bytes) == PACK_SHA256
    outside = [p for p in names if not allowed(p)]
    bad_mod = [p for p in mod_tests if p not in MODIFIABLE_TESTS]
    overlap = [p for p in names if overlaps_0220(p)]
    plan_in_diff = PLAN in names
    # B10 (b): sözleşme YAML'ı tam bir commit'te ve o commit yalnız onu değiştirir; o commit MDM kodundan önce gelir
    # (ilk services/Diten.MdmService/ commit'inin atası). SOURCE.txt o commit'in sha'sını taşır (statik denetim).
    contract_commits, contract_files, contract_first = [], [], False
    if base_ok:
        contract_commits = git("log", "--no-renames", "--format=%H", f"{base}..HEAD", "--", CONTRACT_YAML).split()
        if len(contract_commits) == 1:
            contract_files = [p for p in git("diff-tree", "--no-commit-id", "--no-renames", "--name-only", "-r",
                                             contract_commits[0]).splitlines() if p]
            mdm = git("log", "--reverse", "--format=%H", f"{base}..HEAD", "--", f"{MDM}/").split()
            contract_first = bool(mdm) and git_code("merge-base", "--is-ancestor", contract_commits[0], mdm[0]) == 0
    contract_ok = len(contract_commits) == 1 and contract_files == [CONTRACT_YAML] and contract_first
    ok = (base_ok and not outside and not deleted and not bad_mod and not overlap and plan_in_diff
          and script_at_base and script_same and pack_same and contract_ok)
    scope = {
        "head": head, "base_argümanı": base_arg, "taban": base or None,
        "taban_kuralı": "--base = talimatın Expected HEAD'i (B2); HEAD'in atası ve HEAD'den farklı",
        "taban_head_atası": base_is_ancestor, "taban_head_farklı": bool(base) and base != head,
        "diff_seçeneği": "--no-renames (B7)",
        "commitler": commits, "değişen_yollar": names,
        "izinli": {"dosyalar": sorted(ALLOWED_FILES), "önekler": list(ALLOWED_PREFIXES)},
        "izinli_dışı": outside, "silinen": deleted,
        "tests_değişen": mod_tests, "tests_değişmesi_izinsiz": bad_mod,
        "mdm_0220_dl1_kesişimi": {"dosyalar": list(OVERLAP_0220), "ortak": overlap},
        "sabotaj_planı_farkta": plan_in_diff,
        "sözleşme_commitleri": contract_commits, "sözleşme_commiti": contract_commits[0] if len(contract_commits) == 1 else None,
        "sözleşme_commiti_dosyaları": contract_files, "sözleşme_commiti_kod_commitinden_önce": contract_first,
        "sözleşme_commit_düzeni_tuttu": contract_ok,
        "betik_tabanda_var": script_at_base, "betik_blob_taban": script_blob_base, "betik_blob_head": script_blob_head,
        "betik_taban_head_aynı": script_same,
        "paket_sha256": sha256(pack_bytes) if pack_bytes else None, "paket_onaylı_sürüm": pack_same,
        "geçti": ok,
    }
    STATE["scope"] = scope
    write_json("diff-scope.json", scope)
    emit(f"kapsam: taban {base[:12] or 'YOK'} · {len(names)} yol · izinli dışı {len(outside)} · silinen {len(deleted)} · "
         f"tests izinsiz M {len(bad_mod)} · 0220 kesişimi {len(overlap)} · {'TUTTU' if ok else 'TUTMADI'}")


# ── static ────────────────────────────────────────────────────────────────────────────────────────────────────────
def grep_count(needle: str, *paths: str) -> int:
    code, out, _ = run(["git", "-C", str(ROOT), "grep", "-nF", "-e", needle, "--", *paths])
    return len([l for l in out.splitlines() if l]) if code == 0 else 0


def read_rev(rev: str, path: str) -> str | None:
    code, out, _ = run(["git", "-C", str(ROOT), "show", f"{rev}:{path}"])
    return out if code == 0 else None


def fixture_checks() -> dict:
    """Talimat DOĞRULA 5b (paket rev 7 AC-8) — sözleşme–fikstür eşitlemesi; JSON'un YAML'dan üretildiği ruby ile ayrıca ölçülür."""
    out = {}
    yaml_b = (ROOT / CONTRACT_YAML).read_bytes() if (ROOT / CONTRACT_YAML).is_file() else b""
    fix_b = (ROOT / FIXTURE_YAML).read_bytes() if (ROOT / FIXTURE_YAML).is_file() else None
    out["fikstür YAML = sözleşme YAML (bayt)"] = {"geçti": bool(yaml_b) and fix_b == yaml_b}
    tests = (ROOT / FIXTURE_TESTS).read_text(encoding="utf-8") if (ROOT / FIXTURE_TESTS).is_file() else ""
    for const, path in (("V11YamlSha256", FIXTURE_YAML), ("V11JsonSha256", FIXTURE_JSON)):
        m = re.search(rf'{const}\s*=\s*"([0-9a-f]{{64}})"', tests)
        actual = sha256((ROOT / path).read_bytes()) if (ROOT / path).is_file() else None
        out[f"pin {const} = sha256({path.rsplit('/', 1)[-1]})"] = {"pin": m.group(1) if m else None, "gerçek": actual,
                                                                   "geçti": bool(m) and m.group(1) == actual}
    ruby = shutil.which("ruby")
    if ruby is None:
        raise Stop(2, "DURUR — ruby yok: JSON fikstürünün YAML'dan üretildiği ölçülemez (talimat DOĞRULA 5b; adım atlanmaz)")
    done = subprocess.run([ruby, *RUBY_RENDER, FIXTURE_YAML], cwd=ROOT, capture_output=True, text=False, timeout=120,
                          env=dict(os.environ, LC_ALL=RUBY_LOCALE, LANG=RUBY_LOCALE))
    rc, rendered = done.returncode, done.stdout or b""
    json_b = (ROOT / FIXTURE_JSON).read_bytes() if (ROOT / FIXTURE_JSON).is_file() else None
    out["JSON fikstürü = ruby ile YAML'dan üretilmiş hâli (bayt)"] = {
        "komut": [f"LC_ALL={RUBY_LOCALE}", "ruby", *RUBY_RENDER, FIXTURE_YAML], "çıkış": rc,
        "geçti": rc == 0 and json_b is not None and rendered == json_b}
    vm = re.search(r"^info:\n(?:[ \t].*\n)*?[ \t]+version:[ \t]*(\S+)", yaml_b.decode("utf-8", "replace"), re.M)
    version = vm.group(1).strip("\"'") if vm else None
    lines = tests.split("\n")
    line62 = lines[61] if len(lines) > 61 else ""
    out["ProductMasterContractFixtureTests.cs:62 sürüm satırı = sözleşme info.version"] = {
        "sürüm": version, "satır_62": line62.strip(), "geçti": bool(version) and f'"{version}"' in line62}
    src = (ROOT / FIXTURE_SOURCE).read_text(encoding="utf-8") if (ROOT / FIXTURE_SOURCE).is_file() else ""
    copied = [l for l in src.split("\n") if l.startswith("v1.1 copied at:")]
    form = re.compile(r"^v1\.1 copied at: (\S+), " + re.escape(CONTRACT_YAML) + r" [0-9a-f]{7,40}\b")
    contract_commit = STATE.get("scope", {}).get("sözleşme_commiti")
    cited = re.search(r" ([0-9a-f]{7,40})\b", copied[0][len("v1.1 copied at:"):]) if len(copied) == 1 else None
    ok_form = (len(copied) == 1 and bool(form.match(copied[0])) and "kanban-preview" not in copied[0]
               and form.match(copied[0]).group(1) == version
               and bool(contract_commit) and bool(cited) and contract_commit.startswith(cited.group(1)))
    out["SOURCE.txt 'v1.1 copied at:' kalıcı biçim (sürüm, depo yolu, sözleşme commit'i; dal / çalışma ağacı adı yok)"] = {
        "satır": copied, "sözleşme_commiti": contract_commit, "geçti": ok_form}
    base = STATE.get("scope", {}).get("taban")
    old_src = read_rev(base, FIXTURE_SOURCE) if base else None
    pick = lambda text: [l for l in (text or "").split("\n") if l.startswith(SOURCE_LOCATOR_PREFIXES)]
    out["SOURCE.txt worktree: / v1.1: / v1.0: satırları tabandakiyle aynı"] = {
        "taban": pick(old_src), "head": pick(src), "geçti": old_src is not None and pick(old_src) == pick(src) and len(pick(src)) == 3}
    frozen = {p: (git_code("diff", "--quiet", base, "HEAD", "--", p) == 0) if base else False for p in FROZEN_V10}
    out["v1.0 sözleşme ve fikstürleri değişmedi"] = {"dosyalar": frozen, "geçti": bool(frozen) and all(frozen.values())}
    return out


def static_step() -> None:
    # B8: tırnaklı arama — "GTIN_INVALID" FG_GTIN_INVALID içinde, "GTIN_CONFLICT" FG_GTIN_CONFLICT içinde eşleşmez.
    src = f"{MDM}/src"
    checks = {}
    for needle in EVENT_NAMES + (SYSTEM_ACTOR,) + PERMISSION_KEYS + REASON_CODES:
        n = grep_count(f'"{needle}"', src)
        checks[f"src: {needle}"] = {"aranan": f'"{needle}"', "satır": n, "geçti": n > 0}
    for needle in UNDECLARED_PREFIXES:
        n = grep_count(f'"{needle}.', MODULE_REGISTRATION)
        checks[f"ModuleRegistration'da yok: {needle}"] = {"aranan": f'"{needle}.', "satır": n, "geçti": n == 0}
    for needle, shown in ([(f'"{c}"', c) for c in NEW_FENCED_COMMANDS]
                          + [(f"{W1_NAME}(", W1_NAME), ("Assert.Equal(30,", "Assert.Equal(30,")]):
        n = grep_count(needle, SCOPE_CONTRACT_TESTS)
        checks[f"{SCOPE_CONTRACT_TESTS.rsplit('/', 1)[-1]}: {shown}"] = {"aranan": needle, "satır": n, "geçti": n > 0}
    checks.update(fixture_checks())
    runner_ok = (ROOT / RUNNER).is_file() and not RUNNER.endswith("RecoveryRunner.cs")
    checks["göç koşucusu dosyası var, *RecoveryRunner değil (K-17)"] = {"dosya": RUNNER, "geçti": runner_ok}
    ok = all(v["geçti"] for v in checks.values())
    STATE["static"] = {"denetimler": checks, "geçti": ok}
    write_json("static.json", STATE["static"])
    emit(f"statik: {sum(v['geçti'] for v in checks.values())} / {len(checks)} · {'TUTTU' if ok else 'TUTMADI'}")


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


# ── AC summary ────────────────────────────────────────────────────────────────────────────────────────────────────
def verdict_of(measured: bool, ok: bool) -> str:
    return "geçti" if measured and ok else ("kaldı" if measured else "ölçülmedi")


RUNS = (("tests", "tests"), ("final", "tests-final"))


def runs_measured(projects: tuple) -> bool:
    return all(STATE.get(k) and all(p in STATE[k] for p in projects) for k, _ in RUNS)


def tests_part(codes: tuple, classes: tuple = ()) -> tuple:
    projects = tuple({TESTS[c][0] for c in codes} | {p for p, _ in classes})
    measured = runs_measured(projects)
    ok = measured and all(
        STATE[k][TESTS[c][0]]["yeşil"] and STATE[k][TESTS[c][0]]["adlandırılmış"][c]["sonuç"] == "Passed"
        for k, _ in RUNS for c in codes) and all(
        STATE[k][p]["yeşil"] and STATE[k][p]["zorunlu_sınıflar"][cls]["hepsi_geçti"] for k, _ in RUNS for p, cls in classes)
    evidence = [{"artefakt": rel(f"{prefix}-{TESTS[c][0]}.trx"), "test": TESTS[c][1], "özet": rel(f"{prefix}-summary.json")}
                for _, prefix in RUNS for c in codes]
    evidence += [{"artefakt": rel(f"{prefix}-{p}.trx"), "sınıf": cls, "satır": f"zorunlu_sınıflar.{cls}.hepsi_geçti"}
                 for _, prefix in RUNS for p, cls in classes]
    return measured, ok, evidence


def sabotage_part(ac: str) -> tuple:
    keys = [s.key for s in SAB_DEFS if ac in s.acs]
    if not keys:
        return True, True, []
    entries = {e["sabotaj"]: e for e in (STATE.get("sabotage") or []) if "tuttu" in e}
    measured = all(k in entries for k in keys)
    ok = measured and all(entries[k]["tuttu"] for k in keys)
    evidence = [{"artefakt": rel("sabotage-summary.json"), "satır": f"sabotajlar[{', '.join(keys)}].tuttu"}]
    for s in SAB_DEFS:
        if s.key in keys:
            evidence += [{"artefakt": rel(f"sabotage-{s.key}-{p}.trx"), "test": "outcome=Failed: " + ", ".join(
                TESTS[c][1] for c in s.expected if TESTS[c][0] == p)} for p in s.projects]
    return measured, ok, evidence


def combine(*parts: tuple) -> tuple:
    return (all(p[0] for p in parts), all(p[1] for p in parts), [e for p in parts for e in p[2]])


def ac_entry(ac: str, criterion: str, codes: tuple, classes: tuple = (), *extra: tuple) -> dict:
    measured, ok, ev = combine(tests_part(codes, classes), sabotage_part(ac), *extra)
    return {"ölçüt": criterion, "sonuç": verdict_of(measured, ok), "kanıt": ev}


def static_part(prefixes: tuple) -> tuple:
    st = STATE.get("static")
    if not st:
        return False, False, []
    rows = {k: v for k, v in st["denetimler"].items() if k.startswith(prefixes)}
    return True, bool(rows) and all(v["geçti"] for v in rows.values()), [{"artefakt": rel("static.json"),
                                                                          "satır": ", ".join(sorted(rows))[:300]}]


def skip_part() -> tuple:
    """Paket rev 7 AC-8: the contract-line test is skipped by CONTRACT_LINE_ABSENT in both runs (never counted green)."""
    measured = runs_measured(("api",))
    ok = measured and all(STATE[k]["api"].get("izinli_atlama_durumu") == "atlandı" for k, _ in RUNS)
    return measured, ok, [{"artefakt": rel(f"{prefix}-summary.json"), "satır": "projeler.api.izinli_atlama"}
                          for _, prefix in RUNS]


def arch_part() -> tuple:
    measured = runs_measured(("arch",))
    kf = (STATE.get("known_failures") or {}).get("arch") or {}
    kf_measured = kf.get("çıkış") is not None
    ok = measured and all(STATE[k]["arch"]["yeşil"] for k, _ in RUNS) and kf_measured and kf["çıkış"] == 0
    ev = [{"artefakt": rel(f"{prefix}-arch.trx"), "sınıf": ARCH_CLASS, "özet": rel(f"{prefix}-summary.json")}
          for _, prefix in RUNS]
    if kf.get("çıktı"):
        ev.append({"artefakt": kf["çıktı"], "satır": "ÖZET"})
    return measured and kf_measured, ok, ev


def ac10_part() -> tuple:
    entries = STATE.get("sabotage")
    measured = entries is not None and "clean_at_end" in STATE
    ok = bool(measured and len(entries) == len(SAB_DEFS) and all(e.get("tuttu") for e in entries)
              and STATE["clean_at_end"] == [])
    return measured, ok, [{"artefakt": rel("sabotage-summary.json"), "satır": "hepsi_tuttu"},
                          {"artefakt": rel("summary.json"), "satır": "git_status_out_dir_dışı_sonda"}]


def ac10_entry() -> dict:
    measured, ok, ev = combine(ac10_part(), tests_part(tuple(TESTS)))
    return {"ölçüt": "S1…S14 her biri adlı testte kırmızı ve kırmızı yalnız o sınıfta (B5), geri alınca bayt eşit ve son "
                     "koşu yeşil; sonda git status yalnız --out-dir", "sonuç": verdict_of(measured, ok), "kanıt": ev,
            "kule_okuması": "betiğin 'geçti'si yeterli değil: kule anchors.json ve sabotage-summary.json'daki her "
                            "düzenlemeyi kule_tanımı ile yan yana okur; tanımı gerçekleştirmeyen düzenleme AC-10'u kaldırır"}


def ac_table() -> dict:
    events = ("src: product-identifier.", "src: gs1-company-prefix.", f"src: {SYSTEM_ACTOR}")
    scope_cmds = tuple(f"{SCOPE_CONTRACT_TESTS.rsplit('/', 1)[-1]}: " + c for c in NEW_FENCED_COMMANDS + (W1_NAME,))
    return {
        "AC-1": ac_entry("AC-1", "Item / Lsku / Case / Pallet atama 201, GTIN-14 saklanır, 8 / 12 / 13 hane tamamlanır, "
                                 "yanlış kontrol hanesi 422 GTIN_INVALID; S4 kırmızı", ("G1", "G2", "H1", "H2")),
        "AC-2": ac_entry("AC-2", "aynı GTIN ikinci kez (Retired dahil) 409 GTIN_CONFLICT; eşzamanlı iki atamada tam biri; "
                                 "S1 kırmızı", ("H3", "H4", "H5")),
        "AC-3": ac_entry("AC-3", "başka kiracı 404; başka kiracıdaki aynı GTIN engellemez; S2 kırmızı", ("H6",)),
        "AC-4": ac_entry("AC-4", "emekliye ayırma 400 / 200, çözümlemede status Retired, geri çekme yalnız taslakta, §12 "
                                 "matrisinin her hücresi", ("H7", "H8")),
        "AC-5": ac_entry("AC-5", "Own önek kuralı 422 (GTIN-8 dahil), önek ekleme 422 / 409", ("G3", "G4", "H9")),
        "AC-6": ac_entry("AC-6", "FG ucu: mevcut testler ve StockBehaviourHttpTests yeşil, emekli yarısı 409, koli 409, "
                                 "A → B, işlem içi hata, aynı anahtar; S5 / S6 / S7 kırmızı",
                         ("M1", "M2", "M3", "M4", "M5", "T1", "T2", "T3"), (("api", "StockBehaviourHttpTests"),)),
        "AC-7": ac_entry("AC-7", "göç K-11, ikinci koşu değişiklik yok, açılış durmaz, çiti kapalı kiracı atlanır; S8 "
                                 "kırmızı", ("N1", "N2", "N3", "N4", "N5")),
        "AC-8": ac_entry("AC-8", "çözümleme, identifiers[], önek okuması sözleşme şemasına uyar; FG gtin ve LSKU / Kalem "
                                 "gtin null değişmez (ProductMasterS4HttpTests yeşil); fikstür sözleşmeyle birebir, pin "
                                 "sabitleri ve :62 sürüm satırı, SOURCE.txt kalıcı biçim, v1.0 değişmedi "
                                 "(ProductMasterContractFixtureTests yeşil, S4_Fixture_v11_is_the_contract_lines_current_file "
                                 "yalnız CONTRACT_LINE_ABSENT ile atlandı); S9 kırmızı",
                         ("C1", "C2"), (("api", "ProductMasterS4HttpTests"), ("api", "ProductMasterContractFixtureTests")),
                         static_part(("fikstür YAML", "pin V11", "ProductMasterContractFixtureTests.cs:62", "SOURCE.txt",
                                      "v1.0 sözleşme")), skip_part()),
        "AC-9": ac_entry("AC-9", "her yazma tek yol b denetim kaydı, göç sistem aktörüyle, olay adları tablodaki gibi; "
                                 "AuditTrailStandardTests yalnız bilinen kırmızılar, known_failures arch çıkış 0; S13 kırmızı",
                         ("A1", "A2"), (), arch_part(), static_part(events)),
        "AC-10": ac10_entry(),
        "AC-15": ac_entry("AC-15", "kapsam dışı FG / LSKU 404 ve listede yok, Kalem kapsamdan bağımsız, dört komut "
                                   "ExactMutationCommands'ta (26 → 30), ProductLegalEntityScopeWriteAdmissionContractTests "
                                   "yeşil; S3 kırmızı", ("H10", "H11", "W1"), (("app", W),), static_part(scope_cmds)),
        "AC-16": ac_entry("AC-16", "SalesBox defter uçlarında 422 GTIN_LEVEL_USE_FINISHED_GOOD_ENDPOINT", ("H12",)),
        "AC-17": ac_entry("AC-17", "FG / LSKU taslak iptali satırları CancelDraftAsync işleminde geri çeker, işlem içi hata, "
                                   "iptal edilen hedeflere atama 409 / 404; S10 / S14 kırmızı",
                          ("T4", "T5", "T6", "T7", "H8")),
        "AC-18": ac_entry("AC-18", "emekli önekle Own 422 GTIN_PREFIX_MISMATCH; önek komutlarında aynı anahtar ikinci "
                                   "yazım yapmaz; S11 kırmızı", ("H13", "H14")),
        "AC-20": ac_entry("AC-20", "dizin hazır değilken atama, FG ucu, iptal 503 PRODUCT_IDENTIFIER_STORE_UNAVAILABLE, "
                                   "hiçbir koleksiyon değişmez, göç kiracıyı atlar, hazır olunca başarılı; S12 kırmızı",
                          ("I1", "I2")),
    }


# ── main ──────────────────────────────────────────────────────────────────────────────────────────────────────────
def usage_problem(out: str, base: str) -> str | None:
    if not re.fullmatch(r"[0-9a-f]{40}", base or ""):
        return "--base talimatın Expected HEAD'i olmalı (40 küçük onaltılık hane)"
    if (not out or out.startswith("/") or "\\" in out or posixpath.normpath(out) != out or ".." in out.split("/")
            or not out.startswith(EVIDENCE_PREFIX) or out.rstrip("/") == EVIDENCE_PREFIX.rstrip("/")
            or out == PLAN or PLAN.startswith(out + "/")):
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
    needed = ({n.split(".")[0] for _, n in TESTS.values()} | {c for cs in REQUIRED_CLASSES.values() for c in cs})
    uncovered = sorted(c for c in needed if f"FullyQualifiedName~.{c}." not in FILTER.split("|"))
    if uncovered:
        return "süzgeç şu sınıfları seçmiyor: " + ", ".join(uncovered)
    if os.environ.get("DITEN_TEST_MONGOD") not in (None, "", MONGOD):
        return f"DITEN_TEST_MONGOD {MONGOD} değil"
    if shutil.which("dotnet") is None:
        return "dotnet bulunamadı"
    if not os.access(MONGOD, os.X_OK):
        return f"{MONGOD} yok ya da çalıştırılamıyor"
    return None


def on_signal(signum, _frame):
    if STATE["signal"] is not None:
        return
    STATE["signal"] = signum
    raise Stop(2, f"DURUR — sinyal {signum}")


def main() -> int:
    global OUT, OUT_ABS
    ap = argparse.ArgumentParser(prog="mdm_fu07_dl1_accept.py",
                                 description="MDM-FU07-DL1 tek koşuluk kabul kanıtı (MOD-0290-FU07 §17 DL-1)")
    ap.add_argument("--base", required=True, help="talimatın Expected HEAD'i (kapsam tabanı, B2)")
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
        emit(f"{WP} kabul kanıtı · betik {SCRIPT} (sha256 {script_sha}) · repo HEAD "
             + git("rev-parse", "HEAD").strip() + " · --out-dir " + OUT)
        stray = outside_out()
        if stray:
            raise Stop(2, f"DURUR — başlangıçta --out-dir dışında değişiklik ({len(stray)} yol, ilk: {stray[0][:80]})")
        mongod_snapshot("mongod-before.txt")
        scope_step(args.base)
        static_step()
        plan_preflight()
        emit("== testler (taban)")
        if not test_step("tests", "taban", "tests"):
            raise Stop(1, "KIRMIZI — taban koşusu yeşil değil; sabotaj, son koşu ve known_failures koşulmadı")
        sabotage_step()
        emit("== testler (son)")
        test_step("final", "son", "tests-final")
        known_failures_step()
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
    with contextlib.suppress(Exception):
        STATE["clean_at_end"] = outside_out()
    acs = ac_table()
    scope, static = STATE.get("scope"), STATE.get("static")
    kf = STATE.get("known_failures") or {}
    kf_measured = all(kf.get(p, {}).get("çıkış") is not None for p in ("app", "api"))
    gates = {
        "KAPSAM": {"ölçüt": "--base (Expected HEAD) HEAD'in atası; --base..HEAD (--no-renames) yalnız İzinli yollar; silinen "
                            "yok; tests altında yalnız iki izinli dosya değişti; MDM-0220-DL1 dosyalarıyla kesişim yok; "
                            "sabotaj planı farkta; betik blob'u tabanda ve HEAD'de aynı; paket onaylı sürüm; sözleşme YAML'ı tek, "
                            "yalnız kendisini değiştiren ve koddan önce gelen commit'te",
                   "sonuç": verdict_of(scope is not None, bool(scope and scope["geçti"])),
                   "kanıt": [{"artefakt": rel("diff-scope.json"), "satır": "geçti"}]},
        "STATİK": {"ölçüt": "olay adları, sistem aktörü, dört anahtar ve neden kodları src'de; ModuleRegistration'da yeni "
                            "anahtar yok; kapsam sözleşme testinde dört komut ve 30",
                   "sonuç": verdict_of(static is not None, bool(static and static["geçti"])),
                   "kanıt": [{"artefakt": rel("static.json"), "satır": "geçti"}]},
        "KNOWN_FAILURES": {"ölçüt": "known_failures check mdm-app / mdm-api çıkış 0 (son TRX)",
                           "sonuç": verdict_of(kf_measured, kf_measured and all(kf[p]["çıkış"] == 0 for p in ("app", "api"))),
                           "kanıt": [{"artefakt": kf[p]["çıktı"], "satır": "ÖZET"} for p in ("app", "api")
                                     if kf.get(p, {}).get("çıktı")]},
    }
    failed = [k for k, v in list(acs.items()) + list(gates.items()) if v["sonuç"] != "geçti"]
    if code == 0 and failed:
        code, verdict = 1, "KIRMIZI — " + ", ".join(f"{k} {dict(acs, **gates)[k]['sonuç']}" for k in failed)
    verdict = verdict or "KABUL KANITI YEŞİL — MOD-0290-FU07 DL-1 (AC-1…AC-10, AC-15…AC-18, AC-20)"
    write_json("summary.json", {
        "wp": WP, "betik": SCRIPT, "betik_sha256": script_sha, "talimat": PROMPT, "base": args.base,
        "betik_sha256_ölçütü": "talimat kabul adımı: betik_sha256 = talimattaki ACCEPT_SHA256",
        "paket": PACK, "paket_sha256_beklenen": PACK_SHA256,
        "out_dir": OUT, "çıkış": code, "sonuç": verdict,
        "yük": STATE["loads"],
        "adımlar": {
            "kapsam": rel("diff-scope.json") if scope else None,
            "statik": rel("static.json") if static else None,
            "sabotaj_planı": rel("anchors.json") if (OUT_ABS / "anchors.json").exists() else None,
            "taban": ({"özet": rel("tests-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["tests"].items()}}
                      if STATE.get("tests") else None),
            "sabotaj": ({"özet": rel("sabotage-summary.json"),
                         "ölçülen": sum(1 for e in STATE["sabotage"] if "tuttu" in e),
                         "tuttu": sum(1 for e in STATE["sabotage"] if e.get("tuttu"))}
                        if STATE.get("sabotage") is not None else None),
            "son": ({"özet": rel("tests-final-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["final"].items()}}
                    if STATE.get("final") else None),
            "known_failures": STATE.get("known_failures"),
            "mongod": {"önce": rel("mongod-before.txt"), "sonra": rel("mongod-after.txt")},
        },
        "git_status_out_dir_dışı_sonda": STATE.get("clean_at_end"),
        "ac": acs,
        "dl2_dışı": ["AC-11", "AC-12", "AC-13", "AC-14", "AC-19"],
        "kapılar": gates,
        "sınır": "Kayıt yalnız bu koşuda bu sonuçların alındığını gösterir; sabotaj düzenlemelerinin kule tanımını "
                 "gerçekleştirdiğini ya da testin ölçütü ölçtüğünü kanıtlamaz (bağımsız inceleme anchors.json'u okur).",
    })
    emit("ÖZET: " + ", ".join(f"{k}={'GEÇTİ' if v['sonuç'] == 'geçti' else v['sonuç'].upper()}"
                              for k, v in list(acs.items()) + list(gates.items())))
    emit("SONUÇ: " + verdict)
    return code


if __name__ == "__main__":
    sys.exit(main())
