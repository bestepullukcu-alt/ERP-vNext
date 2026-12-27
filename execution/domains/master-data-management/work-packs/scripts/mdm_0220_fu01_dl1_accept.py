#!/usr/bin/env python3
"""
MDM-0220-FU01-DL1 — tek koşuluk kabul kanıtı (MOD-0220-FU01 §17 DL-1 AC'leri: AC-1…AC-12, AC-15 DL-1 kısmı, AC-17…AC-20;
talimat MDM-0220-FU01-DL1-P v1.3, kart S-83, kule betiği; talimat incelemesi F-1, F-2, F-6, F-9 düzeltmeleri, kule
ölçümü F-10, F-11; v1.3 yeni taban: MDM-0220-DL1 hazırlık kapısı main'de — K3 kapı çağrısına bağlandı, DL-1 kapı
dosyaları ve LegalEntitiesController özniteliği tabanda ve değişmeden, FU01 HTTP testlerinin kapı ön koşulu
FU01_GATE_NOT_OPEN, DL-1 denetim testleri her sabotajda, TAM SÜİT (Platform API Release derlemesi + iki MdmService süiti
süzgeçsiz -c Release, asgari toplam, izinli tek atlama), summary.json talimat_sürümü, --self-check).

Kule yazar; işçi DEĞİŞTİRMEZ, KOPYALAMAZ, yerine başka betik koşmaz. Tek koşu, run_record altında, temiz ağaçta (aynı
dizin iki kez verilir; --base talimattaki Expected HEAD'in tam sha'sıdır):

    DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod python3 scripts/run_record.py run \
        --out docs/records/audits/2026-12/mdm-0220-fu01-dl1/accept-run-1 -- \
        python3 execution/domains/master-data-management/work-packs/scripts/mdm_0220_fu01_dl1_accept.py \
        --base <EXPECTED_HEAD> --out-dir docs/records/audits/2026-12/mdm-0220-fu01-dl1/accept-run-1

Neden: scripts/acceptance_record.py `check` her 'geçti' satırının kanıtını TEK run_record koşusunun artefaktı olarak ister
(CT-FIX-05 F3). Bu betik kapsamı, kaynak taramalarını, testleri, paketin §18 sabotajlarını (DL-1'e düşen 20 tanesi),
mimari denetim testini ve known_failures sınıflamasını aynı koşuda ölçer ve her birini --out-dir altına yazar (emsal:
mdm_0220_dl1_accept.py, mdm_fu06_dl1_accept.py).

--out-dir        run_record'un --out dizini (aynı yol; run_record onu önceden açar). Depo-göreli, normal yol,
                 docs/records/audits/2026-12/mdm-0220-fu01-dl1/accept-run-<n> biçiminde; içinde yalnız stdout.txt /
                 stderr.txt olabilir (aynı klasördeki keşif raporu DISCOVERY-mod0220-fu01.txt korunur, kapsam dışı).
--base           talimattaki Expected HEAD (40 küçük onaltılık hane; kule commit'i). Kapsam tabanıdır (inceleme F-1, emsal
                 mdm_fu07_dl1_accept.py B2): betik tabanı kendisi türetmez. Ölçülür: --base HEAD'in atası ve HEAD'den
                 farklı; --base..HEAD'te birleştirme commit'i yok (doğrusal işçi dalı: o aralıktaki her src commit'i
                 işçinindir); MDM-0220-DL1 dosyaları (hazırlık kapısı ve süzgeci dahil yedi dosya) --base'de var ve
                 --base..HEAD'te değişmedi, LegalEntitiesController.cs'te kapı özniteliği --base'de ve HEAD'de tam bir kez
                 (DL-1 kodu tabanın içinde); betiğin blob'u --base'de ve HEAD'de aynı. summary.json taban, betik_sha256 ve
                 talimat_sürümü'nü yazar; talimat kabul adımı betik_sha256 = ACCEPT_SHA256 ister.
--self-check [REV]  dotnet'siz iç tutarlılık denetimi (kule ve DOĞRULA 7): sabotaj / test / denetim / süzgeç / AC
                 tutarlılığı; REV verilirse işaretlerin o commit'teki src dosyalarında kaç kez geçtiği (bilgi). Kabul
                 kanıtı değildir, --out-dir'e yazmaz.

SABOTAJ İŞARETLERİ (neden çapa değil işaret): FU01 kodu betik yazılırken yoktur; 20 sabotajın çapası kodun biçimini
tahmin edemez. Talimat (NASIL "Sabotaj işaretleri") her korumanın satırını üretim kodunda bir satır sonu yorumuyla
işaretletir: `// FU01-S01` … `// FU01-S18`, `FU01-S12A/B/C`, `FU01-S16B`, `FU01-S16K`. Betik her işareti
services/Diten.MdmService/src altında TAM BİR KEZ ve talimatın adını verdiği dosyada arar; bilinmeyen bir `FU01-S` işareti
de durdurur. İşlemler: `sil` (işaretli satır bütünüyle silinir), `değiştir` (satırda tam bir kez geçen metin başka metinle),
`öne-ekle` (satırın girintisinden sonra bir deyim eklenir; satırın kendisi kalır, sonrası erişilmez olur — CS0162 uyarıdır,
MdmService'te TreatWarningsAsErrors yok, 2026-11-30 ölçüldü). `değiştir` / `öne-ekle` metinleri talimattaki satır
biçimini varsayar; işçi başka biçimde yazarsa betik "DURUR — çapa yok" ile çıkış 2 verir, kule betiği düzeltir ve
sha256 yenilenir (emsal betiğin kuralı). anchors.json her işaretli satırın dosya, satır no ve metnini yazar: bağımsız
inceleme işaretin gerçek korumada durduğunu buradan okur.

Sıra (her dotnet komutundan önce yük kapısı: 1 dakikalık yük > 12 → 60 sn bekle, yeniden ölç; 15 dakikada inmezse çıkış
4). Sabotajda kapı dosya değişmeden ÖNCE koşar; iki projeli sabotajda dosya her proje için ayrı değiştirilir ve geri
alınır.
  0  diff-scope.json · source-checks.json · filter.json · mongod-before.txt
        Taban = --base (Expected HEAD; F-1). Kapı: --base HEAD'in atası ve HEAD'den farklı; --base..HEAD'te birleştirme
        commit'i yok ve src'ye dokunan en az bir commit var; değişen her yol İzinli (paket §21 N-7'nin DL-1 yolları +
        kanıt dizini); src altında silinen yok; tests altında değişen yalnız InMemoryLegalEntityRepository.cs, eklenen
        yalnız altı adlı dosya; yedi yeni src dosyası ve altı test dosyası HEAD'de var; betiğin blob'u --base'de ve
        HEAD'de aynı; paket sha256 4688fe91… ve approvals.tsv'de; MDM-0220-DL1'in yedi dosyası (beş aktarım dosyası +
        LegalEntityApprovalBackfillGate.cs + LegalEntityApprovalBackfillGateFilter.cs) --base'de var ve --base..HEAD'te
        değişmedi, kapı özniteliği controller'da --base'de ve HEAD'de tam bir kez (DL-1 kodu tabanın içinde; değilse
        çıkış 2). Kaynak taramaları (KAYNAK kapısı): K1
        durum geçişi işleyicilerinde `UpdateAsync(` yok, askı / arşivde `TransitionOperationalStatusAsync(` var (AC-17);
        K2 anahtar tek özellikten okunur (`Enabled` sözcüğü FU01 .cs dosyalarında tabana göre artmaz; seçenek dosyası ve
        Program.cs hariç); K3 MDM-0220-DL1 ile çakışma: depo ve rezervasyon dosyasındaki `ApprovalStatus` sayısı
        tabandakiyle aynı / sıfır; LegalEntityModels.cs farkında `ApprovalStatus` ya da `LegalEntityLookupDto` /
        `ToLookupDto` içeren silinen satır yok; Program.cs ve Persistence/DependencyInjection.cs farkında
        `LegalEntityApprovalStatusBackfill` ya da `LegalEntityApprovalBackfillGate` içeren silinen satır yok (F-6);
        Program.cs'te DL-1'in kapı çağrısı `GetRequiredService<…LegalEntityApprovalBackfillGate>().StartAsync(` tam
        bir kez ve `GetRequiredService<…LegalEntityShortCodeLockBackfillRunner>` tam bir kez; sıra: kapı çağrısı <
        FU01 çağrısı < `app.UseSwagger();`, ve aradaki metinde `if (apiStartupExecutionMode.RunStartupMaintenance)`
        (F-6; v1.3 — DL-1'in koşucuyu doğrudan çağıran satırı yok, kapı onu çağırır, MOD-0220 §22.3.1 B.1 / G);
        K4 `mdm_legal_entities` adını taşıyan src dosyaları tabandakilerin alt kümesi (yeni yazıcı yok, paket
        N-10); K5 appsettings*.json'da `LegalEntityShortCodeLock` bölümü `"Enabled": true` taşımaz, temel dosyada
        `"Enabled": false` var.
        Süzgeç: sabit terimler + MDM-0220-DL1'in test sınıfları (MdmService test dosyalarında DL-1 tanımlayıcılarını —
        v1.3: kapı ve denetim sınıfları dahil `LegalEntityApprovalBackfill…`, `LegalEntityCreateApproved…` — geçiren ve
        adı `Tests` ile biten sınıflar; `.LegalEntity` önekiyle zaten seçilenler süzgece eklenmez, zorunlu listeye
        girer) — filter.json.
  1  tests-<app|api|arch>.trx/.log · tests-summary.json — taban koşusu. app / api yeşil: dotnet çıkış 0, TRX okundu,
        derleme hatası yok, Failed yok, NotExecuted 0, adı verilen her test Passed, zorunlu sınıflar koştu ve geçti.
        arch (yalnız AuditTrailStandardTests): TRX okundu, derleme hatası yok, en az bir test koştu; Failed kümesi
        known_failures ile sınıflanır (kayıtlı kırmızılar var), yeşil sayılması known_failures çıkış 0'a bağlıdır.
        Her dotnet test koşusunda (taban, her sabotaj, son, tam süit) günlükte ya da TRX'in çıktı öğelerinde (Message,
        StackTrace, StdOut, StdErr, DebugTrace, Text — testName öznitelikleri değil; inceleme B-1) Mongo açılış iletisi
        görülürse çıkış 2
        (F-2, F-10 a: OWNED_TEST_MONGO_ — yeni bağımsız fikstürün OWNED_TEST_MONGO_STANDALONE_UNAVAILABLE'ı dahil — ve
        MdmHttpHost.cs'in "set DITEN_TEST_MONGOD or install MongoDB", "throwaway mongod", "Refusing to run" dizgeleri;
        kendi mongod'u açılmadıysa hiçbir sonuç ölçüm sayılmaz). v1.3: FU01 HTTP testinin hostunda MDM-0220-DL1
        hazırlık kapısı açılmadıysa test FU01_GATE_NOT_OPEN ile düşer — o da çıkış 2 (kapı kapalıyken FU01 uçları 503
        LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING verir; FU01 davranışı ölçülmemiştir).
  1b anchors.json — 20 sabotajın bütün işaretleri ve metinleri dosyaya dokunmadan denetlenir; biri tutmazsa çıkış 2
        "DURUR — çapa yok". İşaretler tamamsa ve taban yeşil değilse sabotaj koşmaz: çıkış 1.
  2  sabotage-<S>-<app|api>.trx/.log · sabotage-summary.json — paket §18 listesi birebir (14 DL-2'dir, koşmaz).
        Tuttu: TRX okundu, derleme hatası yok, toplam = o projenin taban toplamı, adı verilen testler EN AZ Failed
        kümesinde, satır beklentisi olan theory'lerde her satır (belirteçlerin hepsi aynı satırın argümanında) Failed,
        ve fazladan kırmızılar YALNIZ izinli sınıflarda (F-2, emsal FU07 B5 sınıf kuralı): adı verilen testlerin
        sınıfları + sabotajın talimatta adıyla yazılmış ek sınıfları (`ek_sınıflar`; `LegalEntity*` önek demektir).
        İzinli sınıf dışına taşan kırmızı → o sabotaj TUTMADI. Ayrıca (F-10 b) aynı koşuda, sabotajdan etkilenmeyen ve
        aynı mongod'u kullanan denetim testi (`controls`: app M06 / M04 / M03, api H4, S17 için oturumsuz yoldaki M23)
        ve v1.3'te projenin MDM-0220-DL1 denetim testi (PROJECT_CONTROL: app C1, api C2) Passed olmalı; değilse ya da
        tanımsızsa TUTMADI. `@DL1` ek sınıfı filter.json'daki MDM-0220-DL1 sınıflarıdır (S10, F-11).
  3  tests-final-<app|api|arch>.trx/.log · tests-final-summary.json — 1 ile aynı; toplamlar tabanla aynı.
        known-failures-<app|api|arch>.txt — `python3 scripts/known_failures.py check <son TRX> --suite
        mdm-app|mdm-api|TenantArchitecture.ArchitectureTests` (çıkış 0 beklenir).
  3b build-platform-release.log · full-<app|api>.trx/.log · full-suite-summary.json · known-failures-full-<app|api>.txt
        — TAM SÜİT (v1.3; emsal mdm_0220_dl1_accept.py v1.8): `dotnet build services/Diten.Platform/src/
        Diten.Platform.API -c Release` çıkış 0, derleme hatası yok ve Release dll var (değilse TAM SÜİT kaldı, süit
        koşmaz); sonra yük kapısıyla `dotnet test <app> -c Release` ve `dotnet test <api> -c Release` süzgeçsiz: çıkış 0,
        Failed 0, toplam ≥ FULL_MIN_TOTAL, NotExecuted yalnız ALLOWED_SKIPS'te adıyla ve iletisinde neden koduyla,
        FULL_MUST testleri Passed, known_failures check (tam süit TRX'i) çıkış 0.
  4  build-api.log — `dotnet build` MdmService Api (-c Debug) çıkış 0, derleme hatası yok.
  5  mongod-after.txt · summary.json — taban, betik_sha256, talimat_sürümü, AC başına sonuç, artefakt ve test; KAPSAM,
        KAYNAK, ARCH, TAM_SÜİT, TEMİZ kapıları.

Çıkış kodları:
    0  KABUL KANITI YEŞİL — DL-1 AC'lerinin her ölçümü ve dört kapı tuttu
    1  KIRMIZI — ölçülen bir beklenti tutmadı (adıyla yazılır)
    2  DURUR — ölçülemedi: işaret / çapa yok, geri alma doğrulanamadı, --out-dir dışında değişiklik, DL-1 tabanda yok,
       OWNED_TEST_MONGO_* ya da MdmHttpHost mongod iletisi, FU01_GATE_NOT_OPEN, dotnet başlatılamadı / zaman aşımı,
       sinyal, beklenmeyen hata
    4  BEKLER — 1 dakikalık yük 15 dakika boyunca 12 üstünde
    5  kullanım ya da ortam eksik (--out-dir, --base, dotnet, mongod, DITEN_TEST_MONGOD farklı değerde)
Her yolda sabotaj geri alınır: try/finally + atexit + SIGTERM/SIGINT/SIGHUP. Çalışan alt süreç önce SIGTERM, süre dolunca
SIGKILL alır. SIGKILL ile öldürülen bu betik geri alamaz: `git status` elle ölçülür, `git checkout -- <dosya>` kuleye düşer.

KIRMIZI TABAN (beklenen): betik kod yazılmadan önce yazıldı. Expected HEAD'te (FU01 kodu yok) `--base <Expected HEAD>` ile
koşulursa: KAPSAM tutmaz (--base = HEAD, src commit'i yok); taban testlerinde yeni sınıflar "yok" (kırmızı); işaret ön
denetimi hiçbir `FU01-S` işaretini bulamaz ve betik "DURUR — çapa yok" ile ÇIKIŞ 2 verir. Kırmızı tabanın beklenen sonucu
budur.

Ölçüm sınırı: betik kule tarafından yalnız `python3 -m py_compile` ve `--self-check` (dotnet'siz) ile denetlendi; dotnet
ve kabul koşusu koşulmadı. FULL_MIN_TOTAL accept-run-2'nin (MDM-0220-DL1, kabul edilmiş) ölçtüğü tam süit toplamlarıdır
(mdm-app 3114, mdm-api 1274); o koşudan sonra main'e test eklendi (FU07 vb.), gerçek taban toplamı daha yüksektir — alt
sınır yalnız keşif kaybını yakalar (güvenli yön). TRX `testName` biçimi
(Ad.Alanı.Sınıf.Yöntem[(argümanlar)]) xUnit varsayılanıdır; karşılaştırma Sınıf.Yöntem düzeyindedir, satır denetimi
argüman metninde büyük/küçük harf duyarsız sözcük aramasıdır. Kayıt, sabotajın ölçütü ölçtüğünü ya da işaretin doğru
satırda durduğunu kanıtlamaz; yalnız bu koşuda bu sonuçların alındığını gösterir (bağımsız inceleme).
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
import tempfile
import time
import xml.etree.ElementTree as ET
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
SCRIPT = "execution/domains/master-data-management/work-packs/scripts/mdm_0220_fu01_dl1_accept.py"
PROMPT = "execution/domains/master-data-management/work-packs/prompts/MDM-0220-FU01-DL1-v1.4.md"
TALIMAT = "MDM-0220-FU01-DL1-P v1.4"  # dağıtılan doldurulmuş talimat v1.5 bu alanı aynen "P v1.4" taşır
EVIDENCE_PREFIX = "docs/records/audits/2026-12/mdm-0220-fu01-dl1/"
RUN_PREFIX = EVIDENCE_PREFIX + "accept-run-"     # v1.3: işçinin yazabildiği kanıt dizinleri (keşif raporu korunur)
DISCOVERY_REPORT = EVIDENCE_PREFIX + "DISCOVERY-mod0220-fu01.txt"
PACK = "execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md"
PACK_SHA = "4688fe91d56a9997909cac0f9fe7fe6cdd7f2269d003de462129f5b8d0f5bb05"
APPROVALS = "execution/approvals/approvals.tsv"
MONGOD = "/opt/homebrew/bin/mongod"
LOAD_LIMIT = 12.0
DOTNET_TIMEOUT = 2400
DOTNET_GRACE = 30
RUN_RECORD_FILES = {"stdout.txt", "stderr.txt"}
BUILD_ERROR = re.compile(r"\b(?:error|hata)\s+(?:CS|MSB|NU|NETSDK)\d+", re.I)
FULL_SHA = re.compile(r"^[0-9a-f]{40}$")
OWNED_MONGO = "OWNED_TEST_MONGO_"     # F-2: kendi mongod'u açılmadı → hiçbir sonuç ölçüm sayılmaz (çıkış 2)
# F-10 (a): aynı anlamdaki öbür açılış iletileri — dizgeler birebir
# services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/MdmHttpHost.cs:142, :319, :323, :436–437'den alındı
# (2026-12-17 yeniden ölçüldü; 2026-11-30'da :140, :315, :319, :432–433 — MOD-0289 DL-1 iki satır ekledi). Yeni bağımsız
# mongod fikstürü (talimat P-7) açılış hatasını OWNED_TEST_MONGO_STANDALONE_UNAVAILABLE ile fırlatır; o belirteç
# OWNED_MONGO önekiyle yakalanır.
# v1.3 (talimat P-12): FU01 HTTP testi kendi hostunun MDM-0220-DL1 hazırlık kapısı açılmadan istek göndermez; kapı süre
# içinde açılmazsa bu belirteçle düşer — FU01 davranışı ölçülmedi demektir (kapı kapalıyken her uç 503 PENDING).
GATE_NOT_OPEN = "FU01_GATE_NOT_OPEN"
MONGO_START_MARKERS = (
    OWNED_MONGO,
    "set DITEN_TEST_MONGOD or install MongoDB",
    "throwaway mongod",
    "Refusing to run",
    GATE_NOT_OPEN,
)

# ── yollar (paket §21 N-7, DL-1 kısmı) ───────────────────────────────────────────────────────────────────────────────
MDM = "services/Diten.MdmService"
SRC = f"{MDM}/src"
TESTS_ROOT = f"{MDM}/tests"
APP_T = f"{TESTS_ROOT}/Diten.MdmService.Application.Tests"
API_T = f"{TESTS_ROOT}/Diten.MdmService.Api.Tests"
LE = f"{SRC}/Diten.MdmService.Application/Features/LegalEntity"
F_RESERVATION = f"{SRC}/Diten.MdmService.Domain/Entities/LegalEntityShortCodeReservation.cs"
F_RULE = f"{SRC}/Diten.MdmService.Domain/ValueObjects/LegalEntityShortCodeRule.cs"
F_LOCK_CMD = f"{LE}/Commands/LockLegalEntityShortCodeCommand.cs"
F_LOCK_H = f"{LE}/Handlers/CommandHandlers/LockLegalEntityShortCodeHandler.cs"
F_OPTIONS = f"{LE}/LegalEntityShortCodeLockOptions.cs"
F_RESERVATIONS = f"{SRC}/Diten.MdmService.Persistence/Repositories/LegalEntityShortCodeReservations.cs"
F_RUNNER = f"{SRC}/Diten.MdmService.Api/Services/LegalEntities/LegalEntityShortCodeLockBackfillRunner.cs"
F_UPDATE_CMD = f"{LE}/Commands/UpdateLegalEntityCommand.cs"
F_ACTIVATE_CMD = f"{LE}/Commands/ActivateLegalEntityCommand.cs"
F_CREATE_CMD = f"{LE}/Commands/CreateLegalEntityCommand.cs"
F_UPDATE_H = f"{LE}/Handlers/CommandHandlers/UpdateLegalEntityHandler.cs"
F_ACTIVATE_H = f"{LE}/Handlers/CommandHandlers/ActivateLegalEntityHandler.cs"
F_CREATE_H = f"{LE}/Handlers/CommandHandlers/CreateLegalEntityHandler.cs"
F_SUSPEND_H = f"{LE}/Handlers/CommandHandlers/SuspendLegalEntityHandler.cs"
F_ARCHIVE_H = f"{LE}/Handlers/CommandHandlers/ArchiveLegalEntityHandler.cs"
F_GETBYID_H = f"{LE}/Handlers/QueryHandlers/GetLegalEntityByIdHandler.cs"
F_MODELS = f"{LE}/LegalEntityModels.cs"
F_IREPO = f"{SRC}/Diten.MdmService.Domain/Repositories/ILegalEntityRepository.cs"
F_REPO = f"{SRC}/Diten.MdmService.Persistence/Repositories/LegalEntityRepository.cs"
F_CLASSMAPS = f"{SRC}/Diten.MdmService.Persistence/Configurations/MdmDocumentClassMaps.cs"
F_PERSIST_DI = f"{SRC}/Diten.MdmService.Persistence/DependencyInjection.cs"
F_PROGRAM = f"{SRC}/Diten.MdmService.Api/Program.cs"
F_APPSETTINGS = f"{SRC}/Diten.MdmService.Api/appsettings.json"
F_APPSETTINGS_DEV = f"{SRC}/Diten.MdmService.Api/appsettings.Development.json"
NEW_SRC = (F_RESERVATION, F_RULE, F_LOCK_CMD, F_LOCK_H, F_OPTIONS, F_RESERVATIONS, F_RUNNER)
CHANGED_SRC = (F_UPDATE_CMD, F_ACTIVATE_CMD, F_CREATE_CMD, F_UPDATE_H, F_ACTIVATE_H, F_CREATE_H, F_SUSPEND_H, F_ARCHIVE_H,
               F_GETBYID_H, F_MODELS, F_IREPO, F_REPO, F_CLASSMAPS, F_PERSIST_DI, F_PROGRAM, F_APPSETTINGS,
               F_APPSETTINGS_DEV)
RULE = "LegalEntityShortCodeRuleTests"
MONGO = "LegalEntityShortCodeLockMongoTests"
BACKFILL = "LegalEntityShortCodeBackfillTests"
ELIG = "LegalEntityShortCodeEligibilityContractTests"
AUDIT = "LegalEntityShortCodeAuditTests"
HTTP = "LegalEntityShortCodeLockHttpTests"
NEW_TESTS = tuple(f"{APP_T}/{c}.cs" for c in (RULE, MONGO, BACKFILL, ELIG, AUDIT)) + (f"{API_T}/{HTTP}.cs",)
MODIFIED_TESTS = (f"{APP_T}/InMemoryLegalEntityRepository.cs",)
ALLOWED_FILES = set(NEW_SRC) | set(CHANGED_SRC) | set(NEW_TESTS) | set(MODIFIED_TESTS)

# MDM-0220-DL1 (MOD-0220 §22.3 izinli yolları) — FU01 bunların üstünden başlar, hiçbirine dokunmaz
DL1_FILES = (
    f"{LE}/Commands/BackfillLegacyLegalEntityApprovalStatusCommand.cs",
    f"{LE}/Handlers/CommandHandlers/BackfillLegacyLegalEntityApprovalStatusHandler.cs",
    f"{SRC}/Diten.MdmService.Domain/Repositories/ILegalEntityApprovalStatusBackfillStore.cs",
    f"{SRC}/Diten.MdmService.Persistence/Repositories/LegalEntityApprovalStatusBackfillStore.cs",
    f"{SRC}/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalStatusBackfillRunner.cs",
    # v1.3 — MDM-0220-DL1 code round 2 (MOD-0220 §22.3.1 G, d46afd73; main'de, #498): hazırlık kapısı ve süzgeci
    f"{SRC}/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalBackfillGate.cs",
    f"{SRC}/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalBackfillGateFilter.cs",
)
F_CONTROLLER = f"{SRC}/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs"
GATE_ATTRIBUTE = "[TypeFilter(typeof(LegalEntityApprovalBackfillGateFilter))]"   # G.2: sınıf düzeyinde tek öznitelik
DL1_TEST_TOKENS = re.compile(r"BackfillLegacyLegalEntityApprovalStatus|LegalEntityApprovalStatusBackfill|"
                             r"LegalEntityApprovalBackfill|LegalEntityCreateApproved|"
                             r"mdm_maintenance_markers|mdm_legal_entity_approval_backfill_receipts|\"approvalStatus\"")
CLASS_DECL = re.compile(r"\b(?:public|internal)\s+(?:sealed\s+|static\s+|partial\s+|abstract\s+)*class\s+(\w+Tests)\b")

# ── projeler ve süzgeç ────────────────────────────────────────────────────────────────────────────────────────────────
PROJECTS = {
    "app": f"{APP_T}/Diten.MdmService.Application.Tests.csproj",
    "api": f"{API_T}/Diten.MdmService.Api.Tests.csproj",
    "arch": "tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj",
}
SUITES = {"app": "mdm-app", "api": "mdm-api", "arch": "TenantArchitecture.ArchitectureTests"}
API_SRC = f"{SRC}/Diten.MdmService.Api/Diten.MdmService.Api.csproj"
STATIC_TERMS = ("FullyQualifiedName~.LegalEntity", "FullyQualifiedName~.LegalEntitiesControllerPermissionTests.",
                "FullyQualifiedName~.MdmDocumentClassMapsTests.", "FullyQualifiedName~.MdmDocumentClassMapsIsolationTests.",
                "FullyQualifiedName~.ProductLegalEntityScopeWriteAdmissionContractTests.")
ARCH_FILTER = "FullyQualifiedName~.AuditTrailStandardTests."
FILTER = "|".join(STATIC_TERMS)          # 0. adımda DL-1 sınıflarıyla genişler (filter.json)

# talimat NASIL "Test adları" — adlar sözleşmedir
TESTS = {
    "R1": ("app", f"{RULE}.Pattern_accepts_only_two_to_five_ascii_capitals"),
    "R2": ("app", f"{RULE}.Eligibility_follows_status_and_pattern"),
    "M01": ("app", f"{MONGO}.Code_change_in_a_locked_company_is_409_locked"),
    "M02": ("app", f"{MONGO}.Other_fields_of_a_locked_company_stay_editable"),
    "M03": ("app", f"{MONGO}.Draft_or_off_pattern_company_code_change_is_204"),
    "M04": ("app", f"{MONGO}.Draft_pattern_fix_writes_no_reservation"),
    "M05": ("app", f"{MONGO}.Pattern_fix_in_lockable_status_reserves_with_source_update"),
    "M06": ("app", f"{MONGO}.Activation_reserves_the_code_in_the_same_transaction"),
    "M07": ("app", f"{MONGO}.Activation_failure_inside_the_transaction_changes_neither_collection"),
    "M08": ("app", f"{MONGO}.Create_with_the_code_of_a_deleted_locked_company_is_409_reserved"),
    "M09": ("app", f"{MONGO}.Update_to_the_code_of_a_deleted_locked_company_is_409_reserved"),
    "M10": ("app", f"{MONGO}.Concurrent_activation_and_code_change_leave_one_winner_with_matching_codes"),
    "M11": ("app", f"{MONGO}.Activation_after_a_code_preserving_update_is_409_and_state_unchanged"),
    "M12": ("app", f"{MONGO}.Two_companies_reserving_one_code_concurrently_leave_one_winner"),
    "M13": ("app", f"{MONGO}.Without_backfill_an_eligible_company_is_locked"),
    "M14": ("app", f"{MONGO}.Reservation_write_is_503_until_indexes_are_ready"),
    "M15": ("app", f"{MONGO}.Switch_off_keeps_todays_behaviour_and_writes_no_reservation"),
    "M16": ("app", f"{MONGO}.Suspend_and_archive_write_status_only_and_keep_a_newer_code"),
    "M17": ("app", f"{MONGO}.Diverged_company_refuses_every_code_change"),
    "M18": ("app", f"{MONGO}.Diverged_company_accepts_other_fields_with_the_document_code"),
    "M19": ("app", f"{MONGO}.Activation_or_pattern_fix_with_a_different_code_reservation_is_409_diverged"),
    "M20": ("app", f"{MONGO}.Reservation_collision_inside_the_transaction_changes_nothing"),
    "M21": ("app", f"{MONGO}.Concurrent_lock_of_one_company_by_activation_and_backfill_gives_one_row_and_two_successes"),
    "M22": ("app", f"{MONGO}.Collision_with_the_same_company_and_code_resolves_to_success"),
    "M23": ("app", f"{MONGO}.Collision_with_another_company_code_is_409_reserved"),
    "M24": ("app", f"{MONGO}.Collision_with_a_different_code_of_the_same_company_is_409_diverged"),
    "B1": ("app", f"{BACKFILL}.Backfill_reserves_every_eligible_company_including_soft_deleted"),
    "B2": ("app", f"{BACKFILL}.Backfill_skips_and_reports_a_company_whose_code_another_company_holds_and_continues"),
    "B3": ("app", f"{BACKFILL}.Backfill_counts_reservation_and_document_code_mismatches"),
    "B4": ("app", f"{BACKFILL}.Second_backfill_run_changes_nothing"),
    "B5": ("app", f"{BACKFILL}.Backfill_failure_does_not_stop_the_start"),
    "B6": ("app", f"{BACKFILL}.Backfill_sends_one_command_per_company_through_mediator_with_the_system_actor"),
    "E1": ("app", f"{ELIG}.Lock_result_matches_the_real_lookup_validation_answer"),
    "A1": ("app", f"{AUDIT}.Activation_refusal_is_recorded_with_its_code"),
    "A2": ("app", f"{AUDIT}.Create_refusal_is_recorded_with_its_code"),
    "A3": ("app", f"{AUDIT}.Update_refusal_is_recorded_with_its_code"),
    "A4": ("app", f"{AUDIT}.Lock_writes_are_recorded_as_short_code_locked"),
    "A5": ("app", f"{AUDIT}.Backfill_lock_is_recorded_with_the_system_actor"),
    "H1": ("api", f"{HTTP}.Locked_code_change_is_409_locked_over_http"),
    "H2": ("api", f"{HTTP}.Reserved_code_is_409_reserved_over_http"),
    "H3": ("api", f"{HTTP}.Same_code_in_a_second_tenant_activates_and_reserves"),
    "H4": ("api", f"{HTTP}.Other_tenant_company_is_404_for_update_and_activation"),
    "H5": ("api", f"{HTTP}.Create_with_the_code_of_a_deleted_unlocked_company_is_409_not_500"),
    "H6": ("api", f"{HTTP}.Detail_answer_carries_the_short_code_lock_fields"),
    # v1.3 — MDM-0220-DL1'in proje denetim testleri (main'de; DL-1 v1.10 NASIL "Denetim testleri"): kendi mongod'u yanıt
    # verir / paylaşılan host kendi mongod'undan /health verir. FU01 sabotajlarından etkilenmezler; her sabotaj koşusunda
    # o projenin denetimi olarak Passed şart (sabotajın kendi `controls`'una ek).
    "C1": ("app", "LegalEntityApprovalBackfillMongoControlTests.Owned_mongod_answers_and_a_typed_legal_entity_round_trips"),
    "C2": ("api", "LegalEntityApprovalBackfillHostControlTests.Shared_host_serves_health_from_its_own_mongod"),
}
CODE_OF = {name: code for code, (_, name) in TESTS.items()}
PROJECT_CONTROL = {"app": "C1", "api": "C2"}

# ── TAM SÜİT (v1.3; emsal mdm_0220_dl1_accept.py v1.8 — Platform Release derlemesi, süzgeçsiz Release, asgari toplam) ──
PLATFORM_API = "services/Diten.Platform/src/Diten.Platform.API"            # Application.Tests Release çıktısını yükler
PLATFORM_API_DLL = f"{PLATFORM_API}/bin/Release/net8.0/Diten.Platform.API.dll"
FULL_PROJECTS = ("app", "api")
# Alt sınır: docs/records/audits/2026-11/mdm-0220-dl1/accept-run-2/full-suite-summary.json (MDM-0220-DL1 kabul koşusu)
FULL_MIN_TOTAL = {"app": 3114, "api": 1274}
# İzinli atlama: ad (Sınıf.Yöntem) → iletide geçmesi gereken neden kodu (accept-run-2'nin tek atlaması; CI
# scripts/ci-skip-allowlist.tsv mdm-api CONTRACT_LINE_ABSENT). Başka her NotExecuted satırı → kaldı.
ALLOWED_SKIPS = {
    "ProductMasterContractFixtureTests.S4_Fixture_v11_is_the_contract_lines_current_file": "CONTRACT_LINE_ABSENT",
}
# Tam süitte adıyla Passed olması gerekenler: FU01 Program.cs'e açılış adımı ekler; BL-598'in "Mongo yokken host açılır,
# kodlu 503 verir" testleri ve DL-1'in sağlıklı açılış testi bu adımın açılışı durdurmadığını ölçer (AC-7 "açılış durmaz").
FULL_MUST = {
    "app": (),
    "api": ("Bl598IndexReadinessTests.Bl598_Fix2_The_store_built_by_the_container_logs_a_failed_preparation",
            "Bl598IndexReadinessTests.Bl598_With_Mongo_away_the_S4_read_and_a_policy_write_answer_a_coded_503_not_a_500",
            "LegalEntityApprovalBackfillStartupTests.First_answer_after_start_is_approved"),
}
EXISTING_REQUIRED = {
    "app": ("LegalEntityCommandTests", "LegalEntityEditableCasMongoTests", "LegalEntityUpdateContractTests",
            "LegalEntityReferenceValidationTests", "LegalEntityMongoRoundTripTests", "MdmDocumentClassMapsTests",
            "LegalEntitiesControllerPermissionTests", "ProductLegalEntityScopeWriteAdmissionContractTests"),
    "api": (),
    "arch": ("AuditTrailStandardTests",),
}
NEW_REQUIRED = {"app": (RULE, MONGO, BACKFILL, ELIG, AUDIT), "api": (HTTP,), "arch": ()}
REQUIRED = {p: NEW_REQUIRED[p] + EXISTING_REQUIRED[p] for p in PROJECTS}   # 0. adımda DL-1 sınıfları eklenir


@dataclass(frozen=True)
class Mark:
    marker: str        # `// … FU01-S01 …` — src altında tam bir kez
    files: tuple       # işaretin bulunabileceği dosyalar (talimat)
    op: str            # "sil" | "değiştir" | "öne-ekle"
    old: str = ""      # değiştir: işaretli satırda tam bir kez
    new: str = ""      # değiştir: yerine · öne-ekle: girintiden sonra eklenen deyim


@dataclass(frozen=True)
class Sabotage:
    key: str
    what: str
    marks: tuple
    projects: tuple
    expected: tuple            # TESTS kodları — en az Failed kümesinde
    rows: tuple = ()           # ((kod, ((belirteç, …), …)), …) — her belirteç kümesi aynı Failed satırında
    acs: tuple = ()
    also: tuple = ()           # F-2 sınıf kuralı: fazladan kırmızının izinli olduğu EK sınıflar ("X*" = önek,
                               # "@DL1" = filter.json'daki MDM-0220-DL1 sınıfları)
    controls: tuple = ()       # F-10 (b): sabotajdan etkilenmeyen, aynı mongod'u kullanan denetim testleri — Passed şart


HANDLER_BYPASS = ("GetRequiredService<global::MediatR.IRequestHandler<global::Diten.MdmService.Application.Features."
                  "LegalEntity.Commands.LockLegalEntityShortCodeCommand, global::Diten.Shared.Core.Response<global::"
                  "Diten.Shared.Core.NoContent>>>().Handle(command, cancellationToken)")
STATUS_SET = ("LegalEntityOperationalStatus.Active or LegalEntityOperationalStatus.Suspended or "
              "LegalEntityOperationalStatus.Archived")

# Paket §18 "Sabotajlar" birebir, (14) hariç (DL-2). Talimat v1.3 DOĞRULA 11–30 ile aynı sıra (F-9; v1.1/v1.2'de 9–28).
# `also`: fazladan kırmızının izinli olduğu ek sınıflar (F-2 sınıf kuralı); her biri talimatta sabotaj satırında yazılıdır.
SABOTAGES = (
    Sabotage("S01", "(1) güncelleme işleyicisinden kilit denetimini kaldır — UpdateLegalEntityHandler, işaretli LOCKED "
                    "satırı silinir", (Mark("FU01-S01", (F_UPDATE_H,), "sil"),),
             ("app", "api"), ("M01", "H1"), acs=("AC-1",), also=(AUDIT,),
             controls=("M06", "H4")),
    Sabotage("S02", "(2) P'den Suspended / Archived'i çıkar — kural dosyasındaki durum kümesi yalnız Active",
             (Mark("FU01-S02", (F_RULE,), "değiştir", STATUS_SET, "LegalEntityOperationalStatus.Active"),),
             ("app",), ("M01",), rows=(("M01", (("Suspended", "False"), ("Archived", "False"))),), acs=("AC-1",),
             also=(RULE, ELIG, BACKFILL, AUDIT),
             controls=("M06",)),
    Sabotage("S03", "(3) etkinleştirmede rezervasyonu işlem dışına, ayrı yazıma taşı — etkinleştirme yolundaki "
                    "rezervasyon çağrısına oturum yerine null",
             (Mark("FU01-S03", (F_REPO, F_RESERVATIONS), "değiştir", "(session, ", "(null, "),),
             ("app",), ("M07",), acs=("AC-3",),
             controls=("M03",)),
    Sabotage("S04", "(4) CreateLegalEntityHandler'dan rezervasyon ön denetimini kaldır — işaretli RESERVED satırı silinir",
             (Mark("FU01-S04", (F_CREATE_H,), "sil"),),
             ("app", "api"), ("M08", "H2"), acs=("AC-4",), also=(AUDIT,),
             controls=("M06", "H4")),
    Sabotage("S05", "(5) rezervasyon kod dizininden TenantId'yi çıkar",
             (Mark("FU01-S05", (F_RESERVATIONS,), "değiştir", ".Ascending(x => x.TenantId).Ascending(x => x.Code)",
                   ".Ascending(x => x.Code)"),),
             ("api",), ("H3",), acs=("AC-5",),
             controls=("H4",)),
    Sabotage("S06", "(6) etkinleştirme filtresinden okunan sürümü çıkar — etkinleştirmenin kullandığı ortak durum geçişi "
                    "filtresinin sürüm terimi",
             (Mark("FU01-S06", (F_REPO,), "değiştir", "Builders<LegalEntity>.Filter.Eq(x => x.Version, read.Version)",
                   "Builders<LegalEntity>.Filter.Empty"),),
             ("app",), ("M11",), acs=("AC-6",),
             controls=("M04",)),
    Sabotage("S07", "(7) geri doldurma filtresinden yumuşak silinmişleri çıkar — aday okumasına IsDeleted == false",
             (Mark("FU01-S07", (F_REPO,), "değiştir", "Builders<LegalEntity>.Filter.Eq(x => x.TenantId, TenantId)",
                   "Builders<LegalEntity>.Filter.Eq(x => x.TenantId, TenantId) & "
                   "Builders<LegalEntity>.Filter.Eq(x => x.IsDeleted, false)"),),
             ("app",), ("B1",), acs=("AC-7",),
             controls=("M06",)),
    Sabotage("S08", "(8) Ö-3'ün ikinci yarısını (P doğruysa kilitli) kaldır — kural dosyasındaki işaretli satır silinir",
             (Mark("FU01-S08", (F_RULE,), "sil"),),
             ("app",), ("M13",), acs=("AC-8",), also=(AUDIT,),
             controls=("M06",)),
    Sabotage("S09", "(9) depoda dizin hazırlık denetimini kaldır — işaretli Ready satırı silinir",
             (Mark("FU01-S09", (F_REPO,), "sil"),),
             ("app",), ("M14",), acs=("AC-9",), also=(AUDIT,),
             controls=("M04",)),
    Sabotage("S10", "(10) anahtar denetimini kaldır — LockActive hep true",
             (Mark("FU01-S10", (F_OPTIONS,), "değiştir", "=> Enabled;", "=> true;"),),
             ("app",), ("M15",), acs=("AC-10",), also=("LegalEntity*", "@DL1"),
             controls=("M06",)),
    Sabotage("S11", "(11) kalıbı ^[A-Za-z]{2,5} yap",
             (Mark("FU01-S11", (F_RULE,), "değiştir", '@"^[A-Z]{2,5}\\z"', '@"^[A-Za-z]{2,5}"'),),
             ("app",), ("R1", "E1"), acs=("AC-11",), also=(MONGO, BACKFILL, AUDIT),
             controls=("M06",)),
    Sabotage("S12A", "(12) etkinleştirme komutunu IAuditDetailsProvider'dan çıkar",
             (Mark("FU01-S12A", (F_ACTIVATE_CMD,), "değiştir", ", IAuditDetailsProvider", ""),),
             ("app",), ("A1",), acs=("AC-12",),
             controls=("M06",)),
    Sabotage("S12B", "(12) oluşturma komutunu IAuditDetailsProvider'dan çıkar",
             (Mark("FU01-S12B", (F_CREATE_CMD,), "değiştir", ", IAuditDetailsProvider", ""),),
             ("app",), ("A2",), acs=("AC-12",),
             controls=("M06",)),
    Sabotage("S12C", "(12) güncelleme komutunu IAuditDetailsProvider'dan çıkar",
             (Mark("FU01-S12C", (F_UPDATE_CMD,), "değiştir", ", IAuditDetailsProvider", ""),),
             ("app",), ("A3",), acs=("AC-12",),
             controls=("M06",)),
    Sabotage("S13", "(13) geri doldurmada rezervasyonu MediatR'sız doğrudan yaz — koşucu işleyiciyi hattı atlayarak çağırır",
             (Mark("FU01-S13", (F_RUNNER,), "değiştir", "GetRequiredService<ISender>().Send(command, cancellationToken)",
                   HANDLER_BYPASS),),
             ("app",), ("A5",), acs=("AC-12",), also=(BACKFILL,),
             controls=("M06",)),
    Sabotage("S15", "(15) askıya alma / arşivi bütün belge değiştirmeye (RepositoryBase.UpdateAsync) geri döndür",
             (Mark("FU01-S15", (F_REPO,), "öne-ekle", "",
                   "read.OperationalStatus = target; return await UpdateAsync(read, cancellationToken);"),),
             ("app",), ("M16",), acs=("AC-17",),
             controls=("M06",)),
    Sabotage("S16", "(16) ayrışma denetimini kaldır, karşılaştırmayı yalnız rezervasyon koduna göre yap",
             (Mark("FU01-S16", (F_RULE,), "sil"),
              Mark("FU01-S16K", (F_RULE,), "değiştir", "current.Code", "(reservation?.Code ?? current.Code)")),
             ("app",), ("M17",), rows=(("M17", (("ReservationCode",),)),), acs=("AC-18",), also=(AUDIT,),
             controls=("M06",)),
    Sabotage("S16B", "(16b) etkinleştirme ön okumasında şirketin farklı kodlu rezervasyonunu yok say",
             (Mark("FU01-S16B", (F_REPO, F_RESERVATIONS), "sil"),),
             ("app",), ("M19",), rows=(("M19", (("Activation", "True"),)),), acs=("AC-20",), also=(AUDIT,),
             controls=("M06",)),
    Sabotage("S17", "(17) işlem içi çarpmada işlem dışı sahip okumasını kaldır (çarpmayı hep RESERVED say)",
             (Mark("FU01-S17", (F_REPO, F_RESERVATIONS), "öne-ekle", "",
                   "return LegalEntityShortCodeWriteOutcome.Reserved;"),),
             ("app",), ("M22",), acs=("AC-19",),
             controls=("M23",)),
    Sabotage("S18", "(18) geri doldurmada çakışan şirkette atlamak yerine hata fırlat",
             (Mark("FU01-S18", (F_RUNNER, F_LOCK_H), "öne-ekle", "",
                   'throw new System.InvalidOperationException("FU01-S18");'),),
             ("app",), ("B2",), acs=("AC-7",),
             controls=("M06",)),
)
ALL_MARKERS = {m.marker for s in SABOTAGES for m in s.marks}
MARKER_ANY = re.compile(r"//.*?\b(FU01-S\d{2}[A-Z]?)(?![\w-])")


class Stop(Exception):
    """A planned stop with an exit code and a verdict line."""

    def __init__(self, code: int, verdict: str):
        super().__init__(verdict)
        self.code = code
        self.verdict = verdict


# ── state ────────────────────────────────────────────────────────────────────────────────────────────────────────────
OUT = ""
OUT_ABS = ROOT
STATE: dict = {"signal": None, "loads": []}
PENDING: dict = {}
CHILD: list = [None]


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


# ── small tools ──────────────────────────────────────────────────────────────────────────────────────────────────────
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


def show(commit: str, path: str) -> str | None:
    code, out, _ = run(["git", "-C", str(ROOT), "show", f"{commit}:{path}"])
    return out if code == 0 else None


def load_1min() -> float:
    code, out, _ = run(["uptime"], timeout=10)
    m = re.search(r"load averages?:\s*([0-9]+[.,][0-9]+)", out)
    if code == 0 and m:
        return float(m.group(1).replace(",", "."))
    return os.getloadavg()[0]


def load_gate(where: str) -> float:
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


# ── TRX ──────────────────────────────────────────────────────────────────────────────────────────────────────────────
def short_name(test_name: str) -> str:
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
            entry = {"ad": el.get("testName", ""), "sonuç": el.get("outcome", "")}
            if entry["sonuç"] == "NotExecuted":
                # v1.3 TAM SÜİT: atlamanın nedeni (xUnit Skip iletisi) — izinli atlama yalnız adı ve neden koduyla
                texts = [(sub.text or "") for sub in el.iter() if sub.tag.rsplit("}", 1)[-1] in ("Message", "StdOut")]
                entry["ileti"] = " ".join(t.strip() for t in texts if t.strip())[:400]
            results.append(entry)
        elif tag == "Counters" and not counters:
            counters = {k: el.get(k) for k in ("total", "executed", "passed", "failed", "notExecuted")}
    results.sort(key=lambda r: r["ad"])
    return {"tests": results, "counters": counters}


# İnceleme B-1 (v1.3 kör inceleme): açılış belirteçleri TRX'in HAM metninde değil, yalnız çıktı öğelerinin metninde
# aranır. Süzgeçsiz app süitindeki Passed MdmOwnedMongoGuardTests theory'lerinin testName öznitelikleri
# OWNED_TEST_MONGO_UNAVAILABLE / _INVALID taşır (MdmOwnedMongoGuardTests.cs:151-158; accept-run-2/full-app.trx ham metinde
# 20 eşleşme) — ham tarama her TAM SÜİT koşusunu çıkış 2'ye düşürürdü. Okunamayan TRX ham metinle taranır (fail-closed).
TRX_OUTPUT_TAGS = ("Message", "StackTrace", "StdOut", "StdErr", "DebugTrace", "Text")


def trx_output_text(path: Path) -> str:
    if not path.is_file():
        return ""
    try:
        return "\n".join((e.text or "") for e in ET.parse(str(path)).iter()
                         if e.tag.rsplit("}", 1)[-1] in TRX_OUTPUT_TAGS)
    except (ET.ParseError, OSError):
        return path.read_text(encoding="utf-8", errors="replace")   # unreadable TRX: raw text (fail-closed)


def start_marker_hit(log_text: str, trx: Path) -> str | None:
    """run_dotnet'in tek tarama kuralı (--self-check B-1 kanıtı aynı işlevi ölçer)."""
    trx_text = trx_output_text(trx)
    return next((m for m in MONGO_START_MARKERS if m in log_text or m in trx_text), None)


def outcome_of(results: list, name: str) -> str:
    outs = [r["sonuç"] for r in results if short_name(r["ad"]) == name]
    if not outs:
        return "yok"
    return "Passed" if all(o == "Passed" for o in outs) else "Failed"


def run_dotnet(label: str, argv_tail: list, trx_name: str) -> dict:
    trx = OUT_ABS / trx_name
    log = OUT_ABS / (trx_name[:-len(".trx")] + ".log")
    if trx.exists() or log.exists():
        raise Stop(2, f"DURUR — {rel(trx_name)} zaten var; her koşu yeni dosyaya yazar")
    argv = ["dotnet", "test", *argv_tail, "--logger", f"trx;LogFileName={trx}"]
    shown = ["DITEN_TEST_MONGOD=" + MONGOD, "dotnet", "test", *argv_tail, "--logger", f"trx;LogFileName={rel(trx_name)}"]
    emit(f"dotnet test ({label}) → {rel(trx_name)}")
    started = time.time()
    code = run_child(f"dotnet test ({label})", argv, child_env(), log, DOTNET_TIMEOUT, DOTNET_GRACE)
    parsed = parse_trx(trx)
    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    hit = start_marker_hit(text, trx)  # B-1: günlük aynen; TRX'te yalnız çıktı öğeleri (testName taranmaz)
    if hit is not None:
        raise Stop(2, f"DURUR — {label}: Mongo testleri kendi mongod'unu açamadı ({hit!r} · {rel(log.name)})")
    results = parsed["tests"] if parsed else []
    failed = sorted({short_name(r["ad"]) for r in results if r["sonuç"] not in ("Passed", "NotExecuted")})
    summary = {
        "komut": shown, "dotnet_çıkış": code, "süre_sn": round(time.time() - started, 1),
        "trx": rel(trx_name) if trx.exists() else None, "günlük": rel(log.name), "trx_okundu": parsed is not None,
        "derleme_hatası": bool(BUILD_ERROR.search(text)), "toplam": len(results),
        "geçen": sum(1 for r in results if r["sonuç"] == "Passed"),
        "not_executed": sum(1 for r in results if r["sonuç"] == "NotExecuted"),
        "kalan": failed, "trx_sayaçları": parsed["counters"] if parsed else {}, "testler": results,
    }
    emit(f"  {label}: dotnet çıkış {code} · {summary['geçen']} / {summary['toplam']} geçti · NotExecuted "
         f"{summary['not_executed']} · kalan: {', '.join(CODE_OF.get(n, n) for n in failed) or 'yok'}"
         + (" · DERLEME HATASI" if summary["derleme_hatası"] else "") + ("" if parsed else " · TRX yok"))
    return summary


def filter_of(pkey: str) -> str:
    return ARCH_FILTER if pkey == "arch" else FILTER


def project_test(pkey: str, label: str, trx_name: str) -> dict:
    summary = run_dotnet(label, [PROJECTS[pkey], "-c", "Debug", "--filter", filter_of(pkey)], trx_name)
    results = summary["testler"]
    summary["proje"] = PROJECTS[pkey]
    summary["süzgeç"] = filter_of(pkey)
    summary["adlandırılmış"] = {c: {"test": n, "sonuç": outcome_of(results, n)} for c, (p, n) in TESTS.items() if p == pkey}
    classes = {}
    for cls in REQUIRED[pkey]:
        rows = [r for r in results if short_name(r["ad"]).split(".")[0] == cls]
        classes[cls] = {"satır": len(rows), "yöntemler": sorted({short_name(r["ad"]).split(".", 1)[1] for r in rows}),
                        "hepsi_geçti": bool(rows) and all(r["sonuç"] == "Passed" for r in rows)}
    summary["zorunlu_sınıflar"] = classes
    return summary


def green(pkey: str, s: dict | None, base_total: int | None = None) -> bool:
    if not s or not s["trx_okundu"] or s["derleme_hatası"] or s["toplam"] == 0 or s["not_executed"] != 0:
        return False
    if base_total is not None and s["toplam"] != base_total:
        return False
    if pkey == "arch":
        # Kayıtlı kırmızılar (tests/known-failures.tsv) var: yeşilliği known_failures sınıflaması verir (ARCH kapısı).
        return all(v["satır"] > 0 for v in s["zorunlu_sınıflar"].values())
    return (s["dotnet_çıkış"] == 0 and not s["kalan"]
            and all(v["sonuç"] == "Passed" for v in s["adlandırılmış"].values())
            and all(v["hepsi_geçti"] for v in s["zorunlu_sınıflar"].values()))


def test_step(key: str, label: str, prefix: str) -> bool:
    out = {}
    STATE[key] = out
    base = STATE.get("tests") if key != "tests" else None
    for p in PROJECTS:
        load = load_gate(f"{label} {p}")
        s = project_test(p, f"{label} {p}", f"{prefix}-{p}.trx")
        s["yük_1dk"] = round(load, 2)
        s["yeşil"] = green(p, s, base[p]["toplam"] if base else None)
        out[p] = s
        emit(f"  {label} {p}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'}")
    write_json(f"{prefix}-summary.json", {"süzgeç": {p: filter_of(p) for p in PROJECTS}, "projeler": out,
                                          "yeşil": all(s["yeşil"] for s in out.values())})
    return all(s["yeşil"] for s in out.values())


# ── sabotage ─────────────────────────────────────────────────────────────────────────────────────────────────────────
def src_files() -> list:
    return [p for p in git("ls-files", "--", SRC).splitlines() if p.endswith(".cs")]


def marker_lines(marker: str, text: str) -> list:
    """(line index, line) of every line that carries exactly this marker in a // comment."""
    hits = []
    for i, line in enumerate(text.splitlines(keepends=True)):
        for m in MARKER_ANY.finditer(line):
            if m.group(1) == marker:
                hits.append((i, line))
                break
    return hits


def locate(marker: str) -> list:
    found = []
    for path in src_files():
        try:
            text = (ROOT / path).read_text(encoding="utf-8")
        except (OSError, UnicodeDecodeError):
            continue
        for i, line in marker_lines(marker, text):
            found.append((path, i + 1, line.rstrip("\n")))
    return found


def apply_mark(text: str, mark: Mark, where: str) -> tuple:
    hits = marker_lines(mark.marker, text)
    if len(hits) != 1:
        raise Stop(2, f"DURUR — çapa yok: işaret {mark.marker} {where} {len(hits)} kez (tam 1 olmalı)")
    index, line = hits[0]
    lines = text.splitlines(keepends=True)
    if mark.op == "sil":
        new_line = ""
    elif mark.op == "değiştir":
        n = line.count(mark.old)
        if n != 1:
            raise Stop(2, f"DURUR — çapa yok: işaret {mark.marker} satırında {mark.old!r} {n} kez (tam 1 olmalı)")
        new_line = line.replace(mark.old, mark.new, 1)
    elif mark.op == "öne-ekle":
        indent = line[:len(line) - len(line.lstrip(" \t"))]
        new_line = indent + mark.new + " " + line[len(indent):]
    else:
        raise Stop(2, f"DURUR — bilinmeyen işlem {mark.op}")
    lines[index] = new_line
    note = {"işaret": mark.marker, "satır": index + 1, "satır_metni": line.rstrip("\n"), "işlem": mark.op}
    if mark.op != "sil":
        note["yeni_metin"] = new_line.rstrip("\n")
    return "".join(lines), note


def plan_edits(sab: Sabotage) -> tuple:
    """Every marker is located and every edit computed before any byte is written."""
    originals, texts, notes = {}, {}, []
    for mark in sab.marks:
        found = locate(mark.marker)
        if len(found) != 1:
            raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, işaret {mark.marker} src altında {len(found)} kez "
                          f"(tam 1 olmalı){': ' + ', '.join(f'{p}:{n}' for p, n, _ in found[:3]) if found else ''}")
        path = found[0][0]
        if path not in mark.files:
            raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, işaret {mark.marker} {path} içinde; talimatın dosyası: "
                          f"{', '.join(mark.files)}")
        if path not in texts:
            raw = (ROOT / path).read_bytes()
            try:
                texts[path] = raw.decode("utf-8")
            except UnicodeDecodeError:
                raise Stop(2, f"DURUR — sabotaj {sab.key}: {path} UTF-8 değil")
            originals[path] = raw
        texts[path], note = apply_mark(texts[path], mark, f"({path})")
        note["dosya"] = path
        notes.append(note)
    modified = {p: t.encode("utf-8") for p, t in texts.items()}
    for p in modified:
        if modified[p] == originals[p]:
            raise Stop(2, f"DURUR — sabotaj {sab.key}: {p} değişmedi")
    return originals, modified, notes


def anchor_preflight() -> None:
    entries, problems = [], []
    present = {}
    for path in src_files():
        try:
            text = (ROOT / path).read_text(encoding="utf-8")
        except (OSError, UnicodeDecodeError):
            continue
        for i, line in enumerate(text.splitlines()):
            for m in MARKER_ANY.finditer(line):
                present.setdefault(m.group(1), []).append(f"{path}:{i + 1}")
    unknown = sorted(set(present) - ALL_MARKERS)
    if unknown:
        problems.append(f"DURUR — çapa yok: bilinmeyen FU01 işareti {', '.join(unknown)} ({present[unknown[0]][0]})")
    for sab in SABOTAGES:
        try:
            _, _, notes = plan_edits(sab)
            entries.append({"sabotaj": sab.key, "tanım": sab.what, "çapa": "tam bir kez", "değişiklikler": notes})
        except Stop as stop:
            entries.append({"sabotaj": sab.key, "tanım": sab.what, "çapa": "YOK", "neden": stop.verdict})
            problems.append(stop.verdict)
    write_json("anchors.json", {"ölçülen": len(entries), "tamam": not problems, "bulunan_işaretler": present,
                                "bilinmeyen_işaretler": unknown, "sabotajlar": entries})
    emit(f"çapa ön denetimi: {len([e for e in entries if e['çapa'] != 'YOK'])} / {len(SABOTAGES)} tamam"
         + (f" · bilinmeyen işaret {len(unknown)}" if unknown else ""))
    if problems:
        raise Stop(2, problems[0] + (f" (+{len(problems) - 1} daha; anchors.json)" if len(problems) > 1 else ""))


def restore_all() -> list:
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


def row_misses(sab: Sabotage, pkey: str, result: dict) -> list:
    missing = []
    for code, token_sets in sab.rows:
        if TESTS[code][0] != pkey:
            continue
        name = TESTS[code][1]
        failed_args = [args_of(r["ad"]) for r in result["testler"]
                       if short_name(r["ad"]) == name and r["sonuç"] not in ("Passed", "NotExecuted")]
        for tokens in token_sets:
            if not any(all(re.search(rf"\b{re.escape(t)}\b", a, re.I) for t in tokens) for a in failed_args):
                missing.append(f"{name}[{', '.join(tokens)}]")
    return missing


def class_allowed(cls: str, allowed_classes: list) -> bool:
    return any(cls.startswith(a[:-1]) if a.endswith("*") else cls == a for a in allowed_classes)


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
        result = run_dotnet(f"sabotaj {sab.key} {pkey}", [PROJECTS[pkey], "-c", "Debug", "--filter", FILTER],
                            f"sabotage-{sab.key}-{pkey}.trx")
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
    missing_rows = row_misses(sab, pkey, result)
    # F-2 (emsal FU07 B5): fazladan kırmızı yalnız izinli sınıflarda olabilir — adı verilen testlerin sınıfları ve
    # sabotajın talimatta yazılı ek sınıfları; dışına taşan kırmızı, düzenlemenin en küçük gerçekleşme olmadığını gösterir.
    also = set(a for a in sab.also if a != "@DL1")
    if "@DL1" in sab.also:
        also |= set((STATE.get("filter") or {}).get("dl1_sınıfları", []))
    allowed_classes = sorted({n.split(".")[0] for n in expected} | also)
    extra = sorted(set(seen) - set(expected))
    escaped = [n for n in extra if not class_allowed(n.split(".")[0], allowed_classes)]
    own_controls = [TESTS[c][1] for c in sab.controls if TESTS[c][0] == pkey]
    # v1.3: projenin MDM-0220-DL1 denetim testi de (C1 / C2) — sabotajın kendi denetimine EK; kendi denetimi yoksa tutmaz
    controls = own_controls + [TESTS[PROJECT_CONTROL[pkey]][1]]
    control_results = {n: outcome_of(result["testler"], n) for n in controls}
    controls_ok = bool(own_controls) and all(v == "Passed" for v in control_results.values())
    held = bool(valid and not missing and not missing_rows and not escaped and controls_ok)
    entry.update({
        "trx": result["trx"], "günlük": result["günlük"], "dotnet_çıkış": result["dotnet_çıkış"],
        "derleme_hatası": result["derleme_hatası"], "trx_okundu": result["trx_okundu"],
        "geçen": result["geçen"], "toplam": result["toplam"], "taban_toplamı": base_total,
        "beklenen_testler": expected, "görülen_testler": seen, "eksik": missing, "eksik_satırlar": missing_rows,
        "fazladan_kırmızı": extra, "izinli_sınıflar": allowed_classes, "sınıf_dışı_kırmızı": escaped,
        "denetim_testleri": control_results, "denetim_geçti": controls_ok, "tuttu": held,
    })
    if not valid:
        entry["not"] = "derleme hatası, TRX'siz koşu ya da toplam taban toplamından farklı — kırmızı sayılmaz"
    elif escaped:
        entry["not"] = "kırmızı izinli sınıfların dışına taştı (F-2 sınıf kuralı) — sabotaj en küçük gerçekleşme değil"
    elif not controls_ok:
        entry["not"] = ("denetim testi Passed değil ya da tanımsız (F-10 b) — kırmızının mongod / host bozulmasından "
                        "gelmediği gösterilemedi")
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
            entry = {"sabotaj": sab.key, "tanım": sab.what, "ac": list(sab.acs), "ek_sınıflar": list(sab.also),
                     "beklenen": [TESTS[c][1] for c in sab.expected],
                     "beklenen_satırlar": {TESTS[c][1]: [list(t) for t in ts] for c, ts in sab.rows}, "projeler": {}}
            entries.append(entry)
            for p in sab.projects:
                entry["projeler"][p] = sabotage_project(sab, p)
            entry["tuttu"] = all(v["tuttu"] for v in entry["projeler"].values()) and len(entry["projeler"]) == len(sab.projects)
    finally:
        write_json("sabotage-summary.json", {
            "kaynak": f"{PACK} §18 'Sabotajlar' (14 DL-2, koşmaz); {PROMPT} DOĞRULA sabotaj satırları",
            "süzgeç": FILTER,
            "ölçüt": "adı verilen testler en az Failed kümesinde; satır beklentisi aynı Failed satırında; fazladan "
                     "kırmızı yalnız izinli sınıflarda (F-2); aynı koşudaki denetim testi ve projenin MDM-0220-DL1 denetim "
                     "testi (C1 / C2) Passed (F-10 b); toplam = taban "
                     "toplamı; derleme hatası kırmızı sayılmaz; Mongo açılış iletisi (MONGO_START_MARKERS) → çıkış 2",
            "ölçülen": sum(1 for e in entries if "tuttu" in e), "tanımlı": len(SABOTAGES),
            "hepsi_tuttu": len(entries) == len(SABOTAGES) and all(e.get("tuttu") for e in entries),
            "koşmayan": {"(14)": "DL-2 — düzenlemede readonly ataması (AC-13 ekran testi); bu dilimde yok"},
            "sabotajlar": entries,
        })


# ── scope · source checks · filter ───────────────────────────────────────────────────────────────────────────────────
def allowed(path: str) -> bool:
    # v1.3: kanıt yalnız accept-run-<n> dizinlerinde; aynı klasördeki keşif raporu (kule) işçinin değil
    return path in ALLOWED_FILES or (path.startswith(RUN_PREFIX) and "/" in path[len(RUN_PREFIX):])


def scope_step(base_arg: str) -> None:
    # F-1 (emsal FU07 B2): taban talimatın Expected HEAD'idir (--base); betik onu kendisi türetmez.
    head = git("rev-parse", "HEAD").strip()
    base = (git("rev-parse", "--verify", f"{base_arg}^{{commit}}").strip()
            if git_code("cat-file", "-e", f"{base_arg}^{{commit}}") == 0 else "")
    base_is_ancestor = bool(base) and git_code("merge-base", "--is-ancestor", base, "HEAD") == 0
    base_ok = base_is_ancestor and base != head
    names, src_deleted, tests_dm, tests_added, commits, merges, src_commits = [], [], [], [], [], [], []
    dl1_at_base, dl1_changed = {}, []
    script_blob_base = None
    if base_ok:
        names = [p for p in git("diff", "--no-renames", "--name-only", base, "HEAD").splitlines() if p]
        src_deleted = [p for p in git("diff", "--no-renames", "--diff-filter=D", "--name-only", base, "HEAD", "--",
                                      SRC).splitlines() if p]
        tests_dm = [p for p in git("diff", "--no-renames", "--diff-filter=DM", "--name-only", base, "HEAD", "--",
                                   TESTS_ROOT).splitlines() if p]
        tests_added = [p for p in git("diff", "--no-renames", "--diff-filter=A", "--name-only", base, "HEAD", "--",
                                      TESTS_ROOT).splitlines() if p]
        commits = [l for l in git("log", "--format=%H %P | %s", f"{base}..HEAD").splitlines() if l]
        merges = [l for l in commits if len(l.split(" | ", 1)[0].split()) > 2]
        src_commits = [l for l in git("log", "--format=%H %s", f"{base}..HEAD", "--", SRC).splitlines() if l]
        dl1_at_base = {p: git_code("cat-file", "-e", f"{base}:{p}") == 0 for p in DL1_FILES}
        dl1_changed = [p for p in git("diff", "--no-renames", "--name-only", base, "HEAD", "--", *DL1_FILES).splitlines()
                       if p]
        script_blob_base = run(["git", "-C", str(ROOT), "rev-parse", f"{base}:{SCRIPT}"])[1].strip() or None
    # v1.3: DL-1 kapısının sınıf düzeyi özniteliği tabanda ve HEAD'de tam bir kez (FU01 controller'a dokunmaz)
    gate_attr = {"taban": count_in(base, F_CONTROLLER, GATE_ATTRIBUTE) if base_ok else None,
                 "head": count_in("HEAD", F_CONTROLLER, GATE_ATTRIBUTE)}
    script_blob_head = run(["git", "-C", str(ROOT), "rev-parse", f"HEAD:{SCRIPT}"])[1].strip() or None
    pack_text = show("HEAD", PACK)
    pack_sha = sha256(pack_text.encode("utf-8")) if pack_text is not None else None
    approvals = show("HEAD", APPROVALS) or ""
    approved = PACK_SHA in approvals
    missing_new = [p for p in NEW_SRC + NEW_TESTS if git_code("cat-file", "-e", f"HEAD:{p}") != 0]
    outside = [p for p in names if not allowed(p)]
    bad_tests_dm = [p for p in tests_dm if p not in MODIFIED_TESTS]
    bad_tests_added = [p for p in tests_added if p not in NEW_TESTS]
    checks = {
        "taban_head_atası": base_is_ancestor,
        "taban_head_farklı": bool(base) and base != head,
        "birleştirme_commit_yok": base_ok and not merges,
        "src_commit_yalnız_işçi_dalında": base_ok and not merges and bool(src_commits),
        "dl1_tabanda": base_ok and bool(dl1_at_base) and all(dl1_at_base.values()),
        "dl1_dosyaları_değişmedi": base_ok and not dl1_changed,
        "dl1_kapı_özniteliği_tabanda_ve_headde": gate_attr["taban"] == 1 and gate_attr["head"] == 1,
        "izinli_dışı_yok": base_ok and not outside,
        "src_silinen_yok": base_ok and not src_deleted,
        "tests_değişen_yalnız_inmemory": base_ok and not bad_tests_dm,
        "tests_eklenen_yalnız_altı_dosya": base_ok and not bad_tests_added,
        "yeni_dosyalar_var": not missing_new,
        "betik_blob_taban_head_aynı": bool(script_blob_base) and script_blob_base == script_blob_head,
        "paket_sha256": pack_sha == PACK_SHA,
        "paket_onay_satırı": approved,
    }
    scope = {
        "head": head, "taban": base or None, "base_argümanı": base_arg,
        "taban_kuralı": "--base = talimatın Expected HEAD'i (F-1); HEAD'in atası ve HEAD'den farklı; aralık doğrusal "
                        "(birleştirme yok, her src commit'i işçinin); MDM-0220-DL1 kodu (hazırlık kapısı dahil) tabanın "
                        "içinde",
        "commitler": commits, "birleştirme_commitleri": merges, "src_commitleri": src_commits,
        "değişen_yollar": names, "izinli_dosyalar": sorted(ALLOWED_FILES), "izinli_önek": RUN_PREFIX + "<n>/",
        "dl1_kapı_özniteliği": {"dosya": F_CONTROLLER, "metin": GATE_ATTRIBUTE, **gate_attr},
        "izinli_dışı": outside, "src_silinen": src_deleted, "tests_değişen": tests_dm, "tests_eklenen": tests_added,
        "eksik_yeni_dosyalar": missing_new, "betik_blob": {"taban": script_blob_base, "head": script_blob_head},
        "paket_sha256_head": pack_sha, "dl1_dosyaları_tabanda": dl1_at_base, "dl1_değişen": dl1_changed,
        "denetimler": checks, "geçti": all(checks.values()),
    }
    STATE["scope"] = scope
    STATE["base"] = base if base_ok else ""
    write_json("diff-scope.json", scope)
    emit(f"kapsam: taban {base[:12] or 'YOK'} · {len(names)} yol · izinli dışı {len(outside)} · "
         f"{'TUTTU' if scope['geçti'] else 'TUTMADI: ' + ', '.join(k for k, v in checks.items() if not v)}")
    if base_ok and not (checks["dl1_tabanda"] and gate_attr["taban"] == 1):
        raise Stop(2, "DURUR — MDM-0220-DL1 dosyaları (hazırlık kapısı dahil) ya da controller'daki kapı özniteliği "
                      "tabanda yok: FU01 DL-1, 0220-DL1 kabulünden sonra başlar")


ENABLED_WORD = re.compile(r"\bEnabled\b")
SWITCH_TRUE = re.compile(r'"LegalEntityShortCodeLock"\s*:\s*\{[^{}]*"Enabled"\s*:\s*true', re.I | re.S)
# v1.3: DL-1'in Program.cs açılış çağrısı artık koşucuyu değil kapıyı başlatır (MOD-0220 §22.3.1 B.1 / G; main
# Program.cs:639 `await app.Services.GetRequiredService<LegalEntityApprovalBackfillGate>().StartAsync(…)`). v1.2'nin
# `GetRequiredService<…LegalEntityApprovalStatusBackfillRunner>` deseni main'de 0 kez geçer — K3 her koşuda kalırdı.
DL1_CALL = re.compile(r"GetRequiredService<[\w.]*LegalEntityApprovalBackfillGate>\(\)\s*\.StartAsync\(")
FU01_CALL = re.compile(r"GetRequiredService<[\w.]*LegalEntityShortCodeLockBackfillRunner>")
DL1_LINE_TOKENS = re.compile(r"LegalEntityApprovalStatusBackfill|LegalEntityApprovalBackfillGate")
MAINTENANCE_IF = "if (apiStartupExecutionMode.RunStartupMaintenance)"
SWAGGER_CALL = "app.UseSwagger();"
SWITCH_FALSE = re.compile(r'"LegalEntityShortCodeLock"\s*:\s*\{[^{}]*"Enabled"\s*:\s*false', re.I | re.S)


def count_in(commit: str, path: str, needle: str) -> int | None:
    text = show(commit, path)
    return None if text is None else text.count(needle)


def source_checks_step() -> None:
    base = STATE.get("base") or ""
    res = {}
    # K1 — AC-17: durum geçişlerinde bütün belge değiştirme yok
    k1 = {}
    for path in (F_ACTIVATE_H, F_SUSPEND_H, F_ARCHIVE_H):
        text = show("HEAD", path) or ""
        k1[path] = {"UpdateAsync(": text.count("UpdateAsync("),
                    "TransitionOperationalStatusAsync(": text.count("TransitionOperationalStatusAsync(")}
    res["K1_AC17_bütün_belge_değiştirme_yok"] = {
        "ölçüm": k1,
        "geçti": all(v["UpdateAsync("] == 0 for v in k1.values())
                 and all(k1[p]["TransitionOperationalStatusAsync("] >= 1 for p in (F_SUSPEND_H, F_ARCHIVE_H))}
    # K2 — anahtar tek özellikten: FU01 dosyalarında `Enabled` sözcüğü artmaz (seçenek dosyası ve Program.cs hariç)
    k2 = {}
    for path in sorted((set(NEW_SRC) | set(CHANGED_SRC)) - {F_OPTIONS, F_PROGRAM, F_APPSETTINGS, F_APPSETTINGS_DEV}):
        text = show("HEAD", path)
        if text is not None and path.endswith(".cs"):
            before = (show(base, path) or "") if base else ""
            n = len(ENABLED_WORD.findall(text)) - len(ENABLED_WORD.findall(before))
            if n > 0:
                k2[path] = n
    options = show("HEAD", F_OPTIONS) or ""
    res["K2_anahtar_tek_özellik"] = {"Enabled_geçen_dosyalar": k2, "LockActive_seçenekte": "LockActive" in options,
                                     "geçti": not k2 and "LockActive" in options}
    # K3 — MDM-0220-DL1 ile çakışma: Ö-6 ApprovalStatus yazmaz; lookup ve oluşturma eşlemesi değişmez
    k3 = {"depo_ApprovalStatus_taban": count_in(base, F_REPO, "ApprovalStatus") if base else None,
          "depo_ApprovalStatus_head": count_in("HEAD", F_REPO, "ApprovalStatus"),
          "rezervasyon_ApprovalStatus_head": count_in("HEAD", F_RESERVATIONS, "ApprovalStatus")}
    removed = []
    if base:
        diff = git("diff", "-U0", base, "HEAD", "--", F_MODELS)
        removed = [l for l in diff.splitlines() if l.startswith("-") and not l.startswith("---")
                   and re.search(r"ApprovalStatus|LegalEntityLookupDto|ToLookupDto", l)]
    k3["modeller_silinen_ApprovalStatus_lookup_satırları"] = removed
    dl1_removed = {}
    for path in (F_PROGRAM, F_PERSIST_DI):
        lines = []
        if base:
            diff = git("diff", "-U0", base, "HEAD", "--", path)
            lines = [l for l in diff.splitlines() if l.startswith("-") and not l.startswith("---")
                     and DL1_LINE_TOKENS.search(l)]
        dl1_removed[path] = lines
    k3["dl1_silinen_satırlar"] = dl1_removed
    program = show("HEAD", F_PROGRAM) or ""
    dl1_calls = [m.start() for m in DL1_CALL.finditer(program)]
    fu01_calls = [m.start() for m in FU01_CALL.finditer(program)]
    swagger = program.find(SWAGGER_CALL)
    order_ok = (len(dl1_calls) == 1 and len(fu01_calls) == 1 and swagger >= 0
                and dl1_calls[0] < fu01_calls[0] < swagger)
    between = program[dl1_calls[0]:fu01_calls[0]] if order_ok else ""
    k3["program_sırası"] = {"dl1_kapı_çağrısı": len(dl1_calls), "fu01_çağrısı": len(fu01_calls),
                            "swagger_var": swagger >= 0, "kapı < fu01 < UseSwagger": order_ok,
                            "arada_bakım_koşulu": MAINTENANCE_IF in between,
                            "fu01_sonra": order_ok and MAINTENANCE_IF in between}
    k3["geçti"] = (base != "" and k3["depo_ApprovalStatus_head"] == k3["depo_ApprovalStatus_taban"]
                   and k3["rezervasyon_ApprovalStatus_head"] in (0, None) and not removed
                   and not any(dl1_removed.values()) and k3["program_sırası"]["fu01_sonra"])
    res["K3_dl1_çakışma"] = k3
    # K4 — yeni yazıcı yok (paket N-10): mdm_legal_entities adını taşıyan dosyalar tabandakilerin alt kümesi
    def holders(commit: str) -> list:
        code, out, _ = run(["git", "-C", str(ROOT), "grep", "-l", "mdm_legal_entities", commit, "--", "services/"])
        paths = [l.split(":", 1)[1] for l in out.splitlines() if ":" in l] if code in (0, 1) else []
        return sorted(p for p in paths if "/src/" in p)     # testler ham satır kurabilir; yazıcı kuralı üretim kodundadır
    h_base, h_head = (holders(base) if base else []), holders("HEAD")
    res["K4_yazıcı_listesi"] = {"taban": h_base, "head": h_head, "yeni": sorted(set(h_head) - set(h_base)),
                                "geçti": bool(base) and set(h_head) <= set(h_base)}
    # K5 — anahtar varsayılan kapalı
    main_cfg, dev_cfg = show("HEAD", F_APPSETTINGS) or "", show("HEAD", F_APPSETTINGS_DEV) or ""
    res["K5_anahtar_varsayılan_kapalı"] = {
        "appsettings_false": bool(SWITCH_FALSE.search(main_cfg)),
        "true_yazan": [p for p, t in ((F_APPSETTINGS, main_cfg), (F_APPSETTINGS_DEV, dev_cfg)) if SWITCH_TRUE.search(t)],
        "geçti": bool(SWITCH_FALSE.search(main_cfg)) and not SWITCH_TRUE.search(main_cfg) and not SWITCH_TRUE.search(dev_cfg)}
    ok = all(v["geçti"] for v in res.values())
    STATE["source"] = {"denetimler": res, "geçti": ok}
    write_json("source-checks.json", STATE["source"])
    emit(f"kaynak taramaları: {'TUTTU' if ok else 'TUTMADI: ' + ', '.join(k for k, v in res.items() if not v['geçti'])}")


def filter_step() -> None:
    """DL-1's own test classes join the filter (regression of the work this slice builds on)."""
    global FILTER
    extra, seen_files = [], []
    code, out, _ = run(["git", "-C", str(ROOT), "grep", "-l", "-E", DL1_TEST_TOKENS.pattern, "--", TESTS_ROOT])
    for path in sorted(l for l in out.splitlines() if l.endswith(".cs")) if code in (0, 1) else []:
        if path in NEW_TESTS:
            continue
        seen_files.append(path)
        text = (ROOT / path).read_text(encoding="utf-8", errors="replace")
        for name in CLASS_DECL.findall(text):
            if not name.startswith("LegalEntity") and name not in extra:
                extra.append(name)
    dl1_classes = sorted({n for p in seen_files for n in CLASS_DECL.findall(
        (ROOT / p).read_text(encoding="utf-8", errors="replace"))})
    terms = list(STATIC_TERMS) + [f"FullyQualifiedName~.{n}." for n in sorted(extra)]
    FILTER = "|".join(terms)
    for pkey, proj_dir in (("app", APP_T), ("api", API_T)):
        add = tuple(n for n in dl1_classes
                    if any(p.startswith(proj_dir + "/") and n in CLASS_DECL.findall(
                        (ROOT / p).read_text(encoding="utf-8", errors="replace")) for p in seen_files))
        REQUIRED[pkey] = NEW_REQUIRED[pkey] + EXISTING_REQUIRED[pkey] + tuple(a for a in add if a not in REQUIRED[pkey])
    STATE["filter"] = {"sabit_terimler": list(STATIC_TERMS), "dl1_dosyaları": seen_files, "dl1_sınıfları": dl1_classes,
                       "eklenen_terimler": terms[len(STATIC_TERMS):], "süzgeç": FILTER, "arch_süzgeci": ARCH_FILTER,
                       "zorunlu_sınıflar": {p: list(v) for p, v in REQUIRED.items()}}
    write_json("filter.json", STATE["filter"])
    emit(f"süzgeç: {len(terms)} terim · DL-1 test sınıfı {len(dl1_classes)} (zorunlu listede)")


# ── known failures · build ───────────────────────────────────────────────────────────────────────────────────────────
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


# ── TAM SÜİT (v1.3; emsal mdm_0220_dl1_accept.py v1.8) ────────────────────────────────────────────────────────────────
def platform_release_build() -> dict:
    """`dotnet build services/Diten.Platform/src/Diten.Platform.API -c Release` — Application.Tests'teki Platform testleri
    API'nin Release çıktısını yükler (MDM-0220-DL1 full-suite-1: 37 FileNotFoundException). Çıkış 0, derleme hatası yok
    ve dll var şart."""
    load = load_gate("TAM SÜİT Platform Release derlemesi")
    log = OUT_ABS / "build-platform-release.log"
    if log.exists():
        raise Stop(2, f"DURUR — {rel('build-platform-release.log')} zaten var")
    argv = ["dotnet", "build", PLATFORM_API, "-c", "Release"]
    emit(f"dotnet build (Platform API, Release) → {rel('build-platform-release.log')}")
    started = time.time()
    code = run_child("dotnet build (Platform Release)", argv, child_env(), log, DOTNET_TIMEOUT, DOTNET_GRACE)
    text = log.read_text(encoding="utf-8", errors="replace")
    build = {"komut": argv, "çıkış": code, "süre_sn": round(time.time() - started, 1), "yük_1dk": round(load, 2),
             "günlük": rel("build-platform-release.log"), "derleme_hatası": bool(BUILD_ERROR.search(text)),
             "dll": PLATFORM_API_DLL, "dll_var": (ROOT / PLATFORM_API_DLL).is_file()}
    build["geçti"] = code == 0 and not build["derleme_hatası"] and build["dll_var"]
    emit(f"  Platform Release derlemesi: çıkış {code}{' · DERLEME HATASI' if build['derleme_hatası'] else ''} · dll "
         f"{'var' if build['dll_var'] else 'YOK'} · {'GEÇTİ' if build['geçti'] else 'KALDI'}")
    return build


def full_project(pkey: str) -> dict:
    load = load_gate(f"TAM SÜİT {pkey}")
    s = run_dotnet(f"tam süit {pkey}", [PROJECTS[pkey], "-c", "Release"], f"full-{pkey}.trx")
    s["yük_1dk"] = round(load, 2)
    s["proje"], s["süzgeç"], s["yapılandırma"] = PROJECTS[pkey], None, "Release"
    results = s["testler"]
    judged = []
    for r in results:
        if r["sonuç"] != "NotExecuted":
            continue
        reason = ALLOWED_SKIPS.get(short_name(r["ad"]))
        judged.append({"test": r["ad"], "ileti": r.get("ileti", ""), "izinli_neden_kodu": reason,
                       "izinli": bool(reason and reason in r.get("ileti", ""))})
    s["atlamalar"] = judged
    s["adlandırılmış"] = {c: {"test": n, "sonuç": outcome_of(results, n)} for c, (p, n) in TESTS.items() if p == pkey}
    s["zorunlu_geçenler"] = {n: outcome_of(results, n) for n in FULL_MUST[pkey]}
    s["asgari_toplam"] = FULL_MIN_TOTAL[pkey]
    s["yeşil"] = bool(s["trx_okundu"] and not s["derleme_hatası"] and s["dotnet_çıkış"] == 0
                      and s["toplam"] >= FULL_MIN_TOTAL[pkey] and not s["kalan"]
                      and all(j["izinli"] for j in judged)
                      and all(v["sonuç"] == "Passed" for v in s["adlandırılmış"].values())
                      and all(v == "Passed" for v in s["zorunlu_geçenler"].values()))
    emit(f"  tam süit {pkey}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'} · toplam {s['toplam']} (asgari "
         f"{FULL_MIN_TOTAL[pkey]}) · atlama {len(judged)} (izinsiz {sum(1 for j in judged if not j['izinli'])})")
    return s


def full_suite_step() -> None:
    out = {"derleme": None, "projeler": {}, "known_failures": {}}
    STATE["full"] = out
    try:
        out["derleme"] = platform_release_build()
        if not out["derleme"]["geçti"]:
            emit("  TAM SÜİT: Platform Release derlemesi geçmedi — süitler koşulmadı")
            return
        for p in FULL_PROJECTS:
            s = full_project(p)
            out["projeler"][p] = s
            if s.get("trx"):
                name = f"known-failures-full-{p}.txt"
                argv = [sys.executable, "scripts/known_failures.py", "check", s["trx"], "--suite", SUITES[p]]
                code, so, se = run(argv, timeout=600)
                write_text(name, so + (("\n--- stderr ---\n" + se) if se else ""))
                out["known_failures"][p] = {"komut": ["python3", "scripts/known_failures.py", "check", s["trx"], "--suite",
                                                      SUITES[p]], "çıkış": code, "çıktı": rel(name)}
                emit(f"known_failures (tam süit) {SUITES[p]}: çıkış {code}")
    finally:
        out["geçti"] = bool(out["derleme"] and out["derleme"]["geçti"]
                            and len(out["projeler"]) == len(FULL_PROJECTS)
                            and all(s["yeşil"] for s in out["projeler"].values())
                            and len(out["known_failures"]) == len(FULL_PROJECTS)
                            and all(v["çıkış"] == 0 for v in out["known_failures"].values()))
        write_json("full-suite-summary.json", {
            "başlık": "TAM SÜİT — Diten.MdmService.Application.Tests ve Diten.MdmService.Api.Tests, süzgeçsiz, -c Release",
            "asgari_toplam": FULL_MIN_TOTAL, "izinli_atlamalar": ALLOWED_SKIPS,
            "zorunlu_geçenler": {p: list(v) for p, v in FULL_MUST.items()},
            **out,
        })


def build_step() -> None:
    load = load_gate("Api derlemesi")
    log = OUT_ABS / "build-api.log"
    if log.exists():
        raise Stop(2, f"DURUR — {rel('build-api.log')} zaten var")
    argv = ["dotnet", "build", API_SRC, "-c", "Debug"]
    emit(f"dotnet build → {rel('build-api.log')}")
    started = time.time()
    code = run_child("dotnet build", argv, child_env(), log, DOTNET_TIMEOUT, DOTNET_GRACE)
    text = log.read_text(encoding="utf-8", errors="replace")
    build = {"komut": argv, "çıkış": code, "süre_sn": round(time.time() - started, 1), "yük_1dk": round(load, 2),
             "günlük": rel("build-api.log"), "derleme_hatası": bool(BUILD_ERROR.search(text))}
    build["geçti"] = code == 0 and not build["derleme_hatası"]
    STATE["build"] = build
    emit(f"Api derlemesi: çıkış {code} · {'GEÇTİ' if build['geçti'] else 'KALDI'}")


# ── AC summary ───────────────────────────────────────────────────────────────────────────────────────────────────────
def verdict_of(measured: bool, ok: bool) -> str:
    return "geçti" if measured and ok else ("kaldı" if measured else "ölçülmedi")


def tests_part(codes: tuple) -> tuple:
    runs = (("tests", "tests"), ("final", "tests-final"))
    measured = all(STATE.get(k) and len(STATE[k]) == len(PROJECTS) for k, _ in runs)
    ok = measured and all(STATE[k][TESTS[c][0]]["yeşil"] and STATE[k][TESTS[c][0]]["adlandırılmış"][c]["sonuç"] == "Passed"
                          for k, _ in runs for c in codes)
    evidence = [{"artefakt": rel(f"{prefix}-{TESTS[c][0]}.trx"), "test": TESTS[c][1], "özet": rel(f"{prefix}-summary.json")}
                for _, prefix in runs for c in codes]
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
            evidence += [{"artefakt": rel(f"sabotage-{s.key}-{p}.trx"), "test": "outcome=Failed: " + ", ".join(
                TESTS[c][1] for c in s.expected if TESTS[c][0] == p)} for p in s.projects]
    return measured, ok, evidence


def ac_entry(ac: str, criterion: str, codes: tuple, *extras) -> dict:
    tm, tok, tev = tests_part(codes)
    sm, sok, sev = sabotage_part(ac)
    measured, ok, ev = tm and sm, tok and sok, tev + sev
    for em, eok, eev in extras:
        measured, ok, ev = measured and em, ok and eok, ev + eev
    return {"ölçüt": criterion, "sonuç": verdict_of(measured, ok), "kanıt": ev}


def part_scope(key: str) -> tuple:
    scope = STATE.get("scope")
    return (scope is not None, bool(scope and scope["denetimler"].get(key)),
            [{"artefakt": rel("diff-scope.json"), "satır": f"denetimler.{key}"}])


def part_source(key: str) -> tuple:
    src = STATE.get("source")
    return (src is not None, bool(src and src["denetimler"][key]["geçti"]),
            [{"artefakt": rel("source-checks.json"), "satır": f"denetimler.{key}.geçti"}])


def full_part() -> tuple:
    """TAM SÜİT yeşil: Platform Release derlemesi, iki MdmService süiti süzgeçsiz Release (Failed 0, toplam ≥ asgari,
    izinli tek atlama, FU01'in adlı testleri ve FULL_MUST Passed), known_failures 0."""
    full = STATE.get("full")
    measured = bool(full and full.get("derleme") is not None and len(full.get("projeler", {})) == len(FULL_PROJECTS))
    return measured, bool(measured and full.get("geçti")), [{"artefakt": rel("full-suite-summary.json"), "satır": "geçti"}]


def part_regression() -> tuple:
    runs = [STATE.get(k) for k in ("tests", "final")]
    measured = all(r and all(p in r for p in ("app", "api")) for r in runs)
    ok = measured and all(r[p]["yeşil"] for r in runs for p in ("app", "api"))
    return measured, ok, [{"artefakt": rel("tests-summary.json"), "satır": "projeler.app/api.zorunlu_sınıflar"},
                          {"artefakt": rel("tests-final-summary.json"), "satır": "projeler.app/api.zorunlu_sınıflar"}]


def ac_table() -> dict:
    acs = {
        "AC-1": ac_entry("AC-1", "etkin / askı / arşiv, rezervasyonlu ve rezervasyonsuz kilitli şirkette kod değişikliği 409 "
                                 "LOCKED; aynı kodla öbür alanlar 204; S01 / S02 kırmızı", ("M01", "M02", "H1")),
        "AC-2": ac_entry("AC-2", "taslak / kalıp dışı kodda kod değişikliği 204; taslakta kalıba uydurma rezervasyon yazmaz; "
                                 "Active / Suspended / Archived'de kalıba uydurma 204 + Source = Update", ("M03", "M04", "M05")),
        "AC-3": ac_entry("AC-3", "etkinleştirme aynı işlemde Source = Activation; işlem içi hata kancasıyla iki koleksiyon "
                                 "değişmez; S03 kırmızı", ("M06", "M07")),
        "AC-4": ac_entry("AC-4", "silinmiş kilitli şirketin koduyla oluşturma / güncelleme 409 RESERVED; rezervasyon kalır; "
                                 "S04 kırmızı", ("M08", "M09", "H2")),
        "AC-5": ac_entry("AC-5", "ikinci kiracıda aynı kod etkinleşir ve kendi rezervasyonunu yazar; başka kiracının şirketi "
                                 "404; S05 kırmızı", ("H3", "H4")),
        "AC-6": ac_entry("AC-6", "eşzamanlı etkinleştirme + kod değişikliği tek kazanan, kodlar aynı; kodu değiştirmeyen "
                                 "güncellemeden sonra etkinleştirme 409; aynı koda iki rezervasyonda tek kazanan; S06 kırmızı",
                         ("M10", "M11", "M12")),
        "AC-7": ac_entry("AC-7", "geri doldurma: yumuşak silinmiş dahil tek Backfill satırı; çakışanı atlar, raporlar, devam "
                                 "eder; uyuşmazlık sayısı; ikinci koşu değişiklik yok; açılış durmaz; MediatR + sistem "
                                 "aktörü; S07 / S18 kırmızı", ("B1", "B2", "B3", "B4", "B5", "B6")),
        "AC-8": ac_entry("AC-8", "geri doldurma koşmadan P'yi sağlayan şirkette kod değişikliği 409 LOCKED; S08 kırmızı",
                         ("M13",)),
        "AC-9": ac_entry("AC-9", "dizin hazır değilken rezervasyon gerektiren yazım 503 STORE_UNAVAILABLE, iki koleksiyon "
                                 "değişmez, hazır olunca başarı; S09 kırmızı", ("M14",)),
        "AC-10": ac_entry("AC-10", "anahtar kapalıyken mevcut tüzel kişi testleri değişmeden yeşil (taban ve son koşu, zorunlu "
                                   "sınıflar — MDM-0220-DL1 kapı sınıfları dahil; TAM SÜİT'te iki MdmService süiti; tests "
                                   "altında değişen yalnız InMemoryLegalEntityRepository.cs) ve rezervasyon yok; S10 kırmızı",
                          ("M15",), part_regression(), part_scope("tests_değişen_yalnız_inmemory"), full_part()),
        "AC-11": ac_entry("AC-11", "6 işletme durumu × kalıp × 4 onay durumu: kilit sonucu gerçek ValidateLegalEntityReference"
                                   "Handler yanıtıyla aynı, onaydan bağımsız; S11 kırmızı", ("R1", "R2", "E1")),
        "AC-12": ac_entry("AC-12", "her yazma ve ret yol b kaydı; retler kod biçiminde (LOCKED / RESERVED / DIVERGED / "
                                   "STORE_UNAVAILABLE — DIVERGED inceleme notu, paket §15 ve AC-20 ile uyumlu); geri doldurma "
                                   "sistem aktörlü; silinmiş kilitsiz şirketin koduyla oluşturma 409; S12A/B/C, S13 kırmızı",
                          ("A1", "A2", "A3", "A4", "A5", "H5")),
        "AC-17": ac_entry("AC-17", "askı / arşiv yalnız durumu sürüm + kod koşullu yazar; yeni kod korunur; ApprovalStatus "
                                   "elementi değişmez (MDM-0220-DL1 §22.3.1 B.6); durum geçişinde UpdateAsync yok; S15 kırmızı",
                          ("M16",), part_source("K1_AC17_bütün_belge_değiştirme_yok"), part_source("K3_dl1_çakışma")),
        "AC-18": ac_entry("AC-18", "ayrışmış şirkette rezervasyon koduna dönüş ve üçüncü kod 409 DIVERGED; belge koduyla öbür "
                                   "alanlar 204; ayrışmamışta LOCKED; S16 kırmızı", ("M17", "M18", "M01")),
        "AC-19": ac_entry("AC-19", "işlem içi çarpma iptal eder; aynı şirkete eşzamanlı iki kilit tek satır iki başarı; başka "
                                   "şirketin koduna çarpma 409 RESERVED; aynı şirketin farklı koduna çarpma 409 DIVERGED "
                                   "(inceleme notu); S17 kırmızı", ("M20", "M21", "M22", "M23", "M24")),
        "AC-20": ac_entry("AC-20", "farklı kodlu rezervasyon varken etkinleştirme ve kodu P'ye sokan güncelleme 409 DIVERGED, "
                                   "iki koleksiyon değişmez, ret kaydı kod biçiminde; S16B kırmızı", ("M19", "A1", "A3")),
    }
    sab = STATE.get("sabotage")
    sab_measured = sab is not None and len([e for e in sab if "tuttu" in e]) == len(SABOTAGES)
    acs["AC-15"] = {"ölçüt": "DL-1 kısmı: §18 sabotajlarının DL-1'e düşen 20'si adlı testte kırmızı, geri alınca yeşil "
                             "(son koşu); koşu sonunda --out-dir dışında değişiklik yok",
                    "sonuç": verdict_of(sab_measured and STATE.get("final") is not None and "clean" in STATE,
                                        bool(sab_measured and all(e.get("tuttu") for e in sab)
                                             and STATE.get("final") and all(s["yeşil"] for s in STATE["final"].values())
                                             and STATE.get("clean"))),
                    "kanıt": [{"artefakt": rel("sabotage-summary.json"), "satır": "hepsi_tuttu"},
                              {"artefakt": rel("tests-final-summary.json"), "satır": "yeşil"},
                              {"artefakt": rel("summary.json"), "satır": "kapılar.TEMİZ"}]}
    acs["§16-ayrıntı"] = ac_entry("§16-ayrıntı", "AC değil (paket §3 / §16): ayrıntı yanıtında shortCodeLocked / "
                                                  "shortCodeLockedAt; anahtar kapalıyken false", ("H6",))
    return acs


def gates_table() -> dict:
    scope, src = STATE.get("scope"), STATE.get("source")
    kf = STATE.get("known_failures") or {}
    kf_measured = len(kf) == len(SUITES) and all(v.get("çıkış") is not None for v in kf.values())
    build = STATE.get("build")
    return {
        "KAPSAM": {"ölçüt": "--base (Expected HEAD) HEAD'in atası ve farklı; aralıkta birleştirme yok, src commit'leri "
                            "işçinin; DL-1 (kapı dahil yedi dosya) tabanda ve değişmedi, kapı özniteliği tabanda ve HEAD'de "
                            "tam bir kez; yalnız İzinli yollar (kanıt yalnız accept-run-<n>); tests'te değişen yalnız "
                            "InMemory, eklenen yalnız altı dosya; betik blob'u aynı; paket 4688fe91 onaylı",
                   "sonuç": verdict_of(scope is not None, bool(scope and scope["geçti"])),
                   "kanıt": [{"artefakt": rel("diff-scope.json"), "satır": "geçti"}]},
        "KAYNAK": {"ölçüt": "K1…K5 (AC-17 yazım yolu, anahtar tek özellik, DL-1 çakışması — silinen DL-1 satırı yok ve "
                            "Program.cs'te kapı çağrısı < bakım koşullu FU01 çağrısı < UseSwagger, yazıcı listesi, anahtar "
                            "kapalı)",
                   "sonuç": verdict_of(src is not None, bool(src and src["geçti"])),
                   "kanıt": [{"artefakt": rel("source-checks.json"), "satır": "geçti"}]},
        "ARCH_KNOWN_FAILURES": {"ölçüt": "known_failures check mdm-app / mdm-api / TenantArchitecture.ArchitectureTests "
                                         "(AuditTrailStandardTests) çıkış 0; Api derlemesi çıkış 0",
                                "sonuç": verdict_of(kf_measured and build is not None,
                                                    kf_measured and all(v["çıkış"] == 0 for v in kf.values())
                                                    and bool(build and build["geçti"])),
                                "kanıt": [{"artefakt": v["çıktı"], "satır": "ÖZET"} for v in kf.values() if v.get("çıktı")]
                                + [{"artefakt": rel("build-api.log"), "satır": "çıkış"}]},
        "TAM_SÜİT": {"ölçüt": "Platform API Release derlemesi çıkış 0; Diten.MdmService.Application.Tests ve "
                              "Diten.MdmService.Api.Tests süzgeçsiz -c Release: çıkış 0, Failed 0, toplam ≥ accept-run-2 "
                              "(3114 / 1274), atlama yalnız ALLOWED_SKIPS (ad + neden kodu), FU01 adlı testleri ve FULL_MUST "
                              "(Bl598 iki test, DL-1 First_answer_after_start_is_approved) Passed; known_failures check 0",
                     "sonuç": verdict_of(full_part()[0], full_part()[1]),
                     "kanıt": [{"artefakt": rel("full-suite-summary.json"), "satır": "geçti"}]},
        "TEMİZ": {"ölçüt": "koşu sonunda git status yalnız --out-dir altını gösterir",
                  "sonuç": verdict_of("clean" in STATE, bool(STATE.get("clean"))),
                  "kanıt": [{"artefakt": rel("summary.json"), "satır": "temiz_ağaç"}]},
    }


# ── main ─────────────────────────────────────────────────────────────────────────────────────────────────────────────
def usage_problem(out: str, base: str) -> str | None:
    if (not out or out.startswith("/") or "\\" in out or posixpath.normpath(out) != out or ".." in out.split("/")
            or not out.startswith(RUN_PREFIX) or not re.fullmatch(r"\d+", out[len(RUN_PREFIX):])):
        return f"--out-dir {RUN_PREFIX}<n> biçiminde normal, depo-göreli bir koşu dizini olmalı (run_record --out)"
    parts = out.split("/")
    for n in range(1, len(parts) + 1):
        if ROOT.joinpath(*parts[:n]).is_symlink():
            return f"--out-dir yolunda sembolik bağ: {'/'.join(parts[:n])}"
    if not (ROOT / out).is_dir():
        return "--out-dir var olan bir dizin olmalı (run_record onu açar)"
    extra = sorted(p.name for p in (ROOT / out).iterdir() if p.name not in RUN_RECORD_FILES)
    if extra:
        return f"--out-dir yeni değil (içinde {extra[0]}) — her koşu yeni bir dizine yazar"
    if not FULL_SHA.match(base or ""):
        return "--base talimatın Expected HEAD'i olmalı (40 küçük onaltılık hane)"
    names = {n.split(".")[0] for _, n in TESTS.values()} | {c for cs in NEW_REQUIRED.values() for c in cs}
    uncovered = sorted(c for c in names if not c.startswith("LegalEntity"))
    if uncovered:
        return "süzgeç şu sınıfları seçmiyor: " + ", ".join(uncovered)
    if os.environ.get("DITEN_TEST_MONGOD") not in (None, "", MONGOD):
        return f"DITEN_TEST_MONGOD {MONGOD} değil"
    if shutil.which("dotnet") is None:
        return "dotnet bulunamadı"
    if not os.access(MONGOD, os.X_OK):
        return f"{MONGOD} yok ya da çalıştırılamıyor"
    return None


def self_check(rev: str | None) -> int:
    """dotnet'siz iç tutarlılık (kule ölçümü ve DOĞRULA 7; kabul kanıtı değildir, --out-dir'e yazmaz). REV verilirse her
    işaretin o commit'teki src .cs dosyalarında kaç kez ve hangi dosyada geçtiği yazılır (FU01 kodu yazılmadan 0)."""
    problems = []
    keys = [s.key for s in SABOTAGES]
    if len(keys) != len(set(keys)):
        problems.append("sabotaj anahtarı yinelenmiş")
    if len(SABOTAGES) != 20:
        problems.append(f"sabotaj sayısı {len(SABOTAGES)} (paket §18'in DL-1'e düşen 20'si olmalı)")
    markers = [m.marker for s in SABOTAGES for m in s.marks]
    if len(markers) != len(set(markers)) or len(markers) != 21:
        problems.append(f"işaret sayısı {len(markers)} / farklı {len(set(markers))} (21 olmalı)")
    for sab in SABOTAGES:
        if not sab.acs:
            problems.append(f"{sab.key}: AC yok")
        if not sab.controls:
            problems.append(f"{sab.key}: denetim testi yok (F-10 b)")
        for m in sab.marks:
            if not MARKER_ANY.search(f"// {m.marker}"):
                problems.append(f"{sab.key}: işaret {m.marker} MARKER_ANY ile okunmuyor")
            if m.op not in ("sil", "değiştir", "öne-ekle"):
                problems.append(f"{sab.key}: bilinmeyen işlem {m.op}")
            if m.op == "değiştir" and (not m.old or m.old == m.new):
                problems.append(f"{sab.key}: {m.marker} değiştir metni boş ya da değişmiyor")
            if m.op == "öne-ekle" and not m.new:
                problems.append(f"{sab.key}: {m.marker} öne-ekle deyimi boş")
            if not set(m.files) <= set(NEW_SRC) | set(CHANGED_SRC):
                problems.append(f"{sab.key}: {m.marker} dosyası İzinli src dosyalarında değil")
        for c in sab.expected + sab.controls:
            if c not in TESTS:
                problems.append(f"{sab.key}: {c} TESTS'te yok")
        for c in sab.controls:
            if c in sab.expected:
                problems.append(f"{sab.key}: {c} hem beklenen hem denetim")
        for p in sab.projects:
            if p not in PROJECTS or p == "arch":
                problems.append(f"{sab.key}: proje {p} geçersiz")
            elif not any(TESTS[c][0] == p for c in sab.expected if c in TESTS):
                problems.append(f"{sab.key}: {p} projesinde adı verilen test yok")
            elif not any(TESTS[c][0] == p for c in sab.controls if c in TESTS):
                problems.append(f"{sab.key}: {p} projesinde sabotajın kendi denetim testi yok")
        for c, _ in sab.rows:
            if c not in sab.expected:
                problems.append(f"{sab.key}: satırlı {c} adı verilen testlerde yok")
    for p, c in PROJECT_CONTROL.items():
        if c not in TESTS or TESTS[c][0] != p:
            problems.append(f"PROJECT_CONTROL {p}: {c} TESTS'te ya da o projede yok")
    named = {n.split(".")[0] for p, n in TESTS.values() if p in ("app", "api")}
    uncovered = sorted(c for c in named if not any(c.startswith(t.split("~.", 1)[1].rstrip("."))
                                                   for t in STATIC_TERMS))
    if uncovered:
        problems.append("süzgeç şu sınıfları seçmiyor: " + ", ".join(uncovered))
    with_sabotage = {a for s in SABOTAGES for a in s.acs}
    for ac in ("AC-1", "AC-3", "AC-4", "AC-5", "AC-6", "AC-7", "AC-8", "AC-9", "AC-10", "AC-11", "AC-12", "AC-17",
               "AC-18", "AC-19", "AC-20"):
        if ac not in with_sabotage:
            problems.append(f"{ac}: sabotaj yok")
    if set(FULL_MIN_TOTAL) != set(FULL_PROJECTS) or set(FULL_MUST) != set(FULL_PROJECTS):
        problems.append("TAM SÜİT sabitleri iki projeyi kapsamıyor")
    # İnceleme B-1 sabotaj kanıtı: run_dotnet'in tarama işlevi (start_marker_hit) iki TRX'i ayırmalı — (1) testName'i
    # belirteç taşıyan Passed sonuç → eşleşme YOK; (2) Message'ı belirteç taşıyan Failed sonuç → eşleşme VAR.
    ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"
    trx_cases = (
        ("passed-testName", None,
         f'<?xml version="1.0" encoding="utf-8"?><TestRun xmlns="{ns}"><Results><UnitTestResult testName='
         '"MdmOwnedMongoGuardTests.Guard(expected: &quot;OWNED_TEST_MONGO_UNAVAILABLE&quot;)" outcome="Passed">'
         '</UnitTestResult></Results></TestRun>'),
        ("failed-Message", OWNED_MONGO,
         f'<?xml version="1.0" encoding="utf-8"?><TestRun xmlns="{ns}"><Results><UnitTestResult testName='
         '"LegalEntityShortCodeLockMongoTests.X" outcome="Failed"><Output><ErrorInfo><Message>'
         'OWNED_TEST_MONGO_UNAVAILABLE: the test mongod did not start</Message></ErrorInfo></Output>'
         '</UnitTestResult></Results></TestRun>'),
    )
    with tempfile.TemporaryDirectory() as tmp:
        for name, want, body in trx_cases:
            path = Path(tmp) / f"{name}.trx"
            path.write_text(body, encoding="utf-8")
            got = start_marker_hit("", path)
            ok = got == want
            print(f"B-1 TRX vakası {name}: eşleşme {got!r} · beklenen {want!r} · {'TAMAM' if ok else 'SORUN'}")
            if not ok:
                problems.append(f"B-1: TRX taraması '{name}' vakasını ayırmıyor (eşleşme {got!r}, beklenen {want!r})")
    print(f"öz-denetim: {len(SABOTAGES)} sabotaj, {len(markers)} işaret, {len(TESTS)} adlı test, süzgeç "
          f"{len(STATIC_TERMS)} sabit terim · sabotajlı AC'ler {', '.join(sorted(with_sabotage, key=lambda a: int(a[3:])))}")
    if rev:
        code, out, _ = run(["git", "-C", str(ROOT), "ls-tree", "-r", "--name-only", rev, "--", SRC])
        if code != 0:
            problems.append(f"REV {rev} okunamadı")
        else:
            seen: dict = {}
            for path in (l for l in out.splitlines() if l.endswith(".cs")):
                text = show(rev, path) or ""
                for i, line in enumerate(text.splitlines()):
                    for m in MARKER_ANY.finditer(line):
                        seen.setdefault(m.group(1), []).append(f"{path}:{i + 1}")
            print(f"işaretler @{rev} (bilgi):")
            for sab in SABOTAGES:
                for m in sab.marks:
                    where = seen.get(m.marker, [])
                    state = "tam bir kez" if len(where) == 1 else ("yok" if not where else f"{len(where)} kez")
                    wrong = [w for w in where if w.split(":")[0] not in m.files]
                    print(f"  {sab.key:5} {m.marker:10} {state}" + (f" · {where[0]}" if where else "")
                          + (" · TALİMATIN DOSYASINDA DEĞİL" if wrong else ""))
            unknown = sorted(set(seen) - ALL_MARKERS)
            if unknown:
                print("  bilinmeyen işaret: " + ", ".join(unknown))
    for p in problems:
        print("SORUN: " + p)
    print("öz-denetim: " + ("TAMAM" if not problems else f"{len(problems)} SORUN"))
    return 0 if not problems else 1


def on_signal(signum, _frame):
    if STATE["signal"] is not None:
        return
    STATE["signal"] = signum
    raise Stop(2, f"DURUR — sinyal {signum}")


def main() -> int:
    global OUT, OUT_ABS
    if sys.argv[1:2] == ["--self-check"]:
        # dotnet'siz öz-denetim (kule, DOĞRULA 7): `--self-check [REV]`; kabul koşusu değildir, --out-dir'e yazmaz
        return self_check(sys.argv[2] if len(sys.argv) > 2 else None)
    ap = argparse.ArgumentParser(prog="mdm_0220_fu01_dl1_accept.py",
                                 description="MDM-0220-FU01-DL1 tek koşuluk kabul kanıtı (MOD-0220-FU01 DL-1 AC'leri; "
                                             f"{TALIMAT}); öz-denetim: --self-check [REV]")
    ap.add_argument("--out-dir", required=True)
    ap.add_argument("--base", required=True, help="talimatın Expected HEAD'i (kapsam tabanı, F-1)")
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
        emit(f"MDM-0220-FU01-DL1 kabul kanıtı · betik {SCRIPT} (sha256 {script_sha}) · repo HEAD "
             + git("rev-parse", "HEAD").strip() + " · --out-dir " + OUT + " · --base " + args.base)
        stray = outside_out()
        if stray:
            raise Stop(2, f"DURUR — başlangıçta --out-dir dışında değişiklik ({len(stray)} yol, ilk: {stray[0][:80]})")
        mongod_snapshot("mongod-before.txt")
        scope_step(args.base)
        source_checks_step()
        filter_step()
        emit("== testler (taban)")
        base_green = test_step("tests", "taban", "tests")
        anchor_preflight()
        if not base_green:
            raise Stop(1, "KIRMIZI — taban koşusu yeşil değil; sabotaj, son koşu ve derleme koşulmadı")
        sabotage_step()
        emit("== testler (son)")
        test_step("final", "son", "tests-final")
        known_failures_step()
        emit("== TAM SÜİT (Platform Release derlemesi; Application.Tests ve Api.Tests süzgeçsiz, -c Release)")
        full_suite_step()
        emit("== Api derlemesi")
        build_step()
    except Stop as stop:
        code, verdict = stop.code, stop.verdict
    except Exception as exc:  # noqa: BLE001 — any unexpected failure is a stop, never a pass
        code, verdict = 2, f"DURUR — beklenmeyen hata: {type(exc).__name__}"
    finally:
        for sig in (signal.SIGTERM, signal.SIGINT, signal.SIGHUP):
            signal.signal(sig, signal.SIG_IGN)
        left = restore_all()
    if left:
        code, verdict = 2, (verdict + " · " if verdict else "") + "DURUR — geri alınamadı: " + ", ".join(left)
    with contextlib.suppress(Exception):
        mongod_snapshot("mongod-after.txt")
    with contextlib.suppress(Exception):
        STATE["clean"] = not outside_out()
    acs = ac_table()
    gates = gates_table()
    failed = [k for k, v in list(acs.items()) + list(gates.items()) if v["sonuç"] != "geçti"]
    if code == 0 and failed:
        code, verdict = 1, "KIRMIZI — " + ", ".join(f"{k} {dict(acs, **gates)[k]['sonuç']}" for k in failed)
    verdict = verdict or "KABUL KANITI YEŞİL — MOD-0220-FU01 DL-1 (AC-1…AC-12, AC-15, AC-17…AC-20)"
    write_json("summary.json", {
        "betik": SCRIPT, "betik_sha256": script_sha, "talimat": PROMPT, "talimat_sürümü": TALIMAT,
        "paket": PACK, "paket_sha256": PACK_SHA,
        "out_dir": OUT, "base": args.base, "taban": (STATE.get("scope") or {}).get("taban"),
        "çıkış": code, "sonuç": verdict,
        "yük": STATE["loads"], "temiz_ağaç": STATE.get("clean"),
        "adımlar": {
            "kapsam": rel("diff-scope.json") if STATE.get("scope") else None,
            "kaynak": rel("source-checks.json") if STATE.get("source") else None,
            "süzgeç": rel("filter.json") if STATE.get("filter") else None,
            "taban": ({"özet": rel("tests-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["tests"].items()}}
                      if STATE.get("tests") else None),
            "çapa_ön_denetimi": rel("anchors.json") if (OUT_ABS / "anchors.json").exists() else None,
            "sabotaj": ({"özet": rel("sabotage-summary.json"),
                         "ölçülen": sum(1 for e in STATE["sabotage"] if "tuttu" in e),
                         "tuttu": sum(1 for e in STATE["sabotage"] if e.get("tuttu")), "tanımlı": len(SABOTAGES)}
                        if STATE.get("sabotage") is not None else None),
            "son": ({"özet": rel("tests-final-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["final"].items()}}
                    if STATE.get("final") else None),
            "known_failures": STATE.get("known_failures"),
            "tam_süit": ({"özet": rel("full-suite-summary.json"), "geçti": STATE["full"].get("geçti")}
                         if STATE.get("full") is not None else None),
            "derleme": STATE.get("build"),
            "mongod": {"önce": rel("mongod-before.txt"), "sonra": rel("mongod-after.txt")},
        },
        "ac": acs,
        "kapılar": gates,
        "koşmayan": {"AC-13, AC-14, AC-16, sabotaj (14)": "DL-2 — bu dilimde yok",
                     "MDM-0220-DL1 hazırlık kapısı kapalıyken FU01 uçları": "DL-1'in AC-T7'si ölçer (503 PENDING, FU01 "
                                                                       "kodlarından önce); FU01 testleri açık kapıyla koşar"},
        "sınır": "Kayıt yalnız bu koşuda bu sonuçların alındığını gösterir; sabotajın ölçütü ölçtüğünü ya da işaretlerin "
                 "talimatın tarif ettiği korumada durduğunu kanıtlamaz (bağımsız inceleme anchors.json'u okur).",
    })
    emit("ÖZET: " + ", ".join(f"{k}={'GEÇTİ' if v['sonuç'] == 'geçti' else v['sonuç'].upper()}"
                              for k, v in list(acs.items()) + list(gates.items())))
    emit("SONUÇ: " + verdict)
    return code


if __name__ == "__main__":
    sys.exit(main())
