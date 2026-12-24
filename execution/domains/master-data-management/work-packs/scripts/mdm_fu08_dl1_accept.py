#!/usr/bin/env python3
"""
MDM-FU08-DL1 — tek koşuluk kabul kanıtı (MOD-0290-FU08 §17 DL-1: AC-1…AC-16, AC-20…AC-23; talimat MDM-FU08-DL1-P v1.1,
kart S-83, kule betiği; v1.1 = kör inceleme KOŞULLU düzeltmeleri B1, TRX, D3, D4, D5, D10). Paket sha256 910a0f92… (approvals.tsv:128, ilk onay); sahip kararı 2026-12-17 (01) madde 13.

Kule yazar; işçi DEĞİŞTİRMEZ, KOPYALAMAZ, yerine başka betik koşmaz. Tek koşu, run_record altında, temiz ağaçta (aynı
dizin iki kez verilir; --base talimatın Expected HEAD'idir = bu betiği taşıyan kule commit'i):

    LC_ALL=en_US.UTF-8 DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod python3 scripts/run_record.py run \
        --out docs/records/audits/2026-12/mdm-fu08-dl1/accept-run-1 -- \
        python3 execution/domains/master-data-management/work-packs/scripts/mdm_fu08_dl1_accept.py \
        --base <EXPECTED_HEAD> --out-dir docs/records/audits/2026-12/mdm-fu08-dl1/accept-run-1

Öz-denetim (dotnet'siz, kule; kabul kanıtı değildir, --out-dir'e yazmaz):

    python3 execution/domains/master-data-management/work-packs/scripts/mdm_fu08_dl1_accept.py --self-check [REV]

Neden: scripts/acceptance_record.py `check` her 'geçti' satırının kanıtını TEK run_record koşusunun artefaktı olarak ister
(CT-FIX-05 F3). Bu betik kapsamı, statik denetimi, testleri, yirmi beş sabotajı (24 paket + 1 kule), ENABLED kipi koşusunu, TAM SÜİT'i ve
known_failures denetimini aynı koşuda ölçer ve her birini --out-dir altına yazar. Yapı mdm_fu07_dl1_accept.py'dir (sabotaj
planı dosyası: üretim kodu yeni olduğu için çapaları işçi yazar); mdm_0220_dl1_accept.py v1.8'in yenilikleri alındı:
zorunlu --base, sınıf kuralı (yeni sınıflar), proje başına denetim testi, TAM SÜİT (Platform Release derlemesi + asgari
toplam), yük kapısı, onay ve sahip kararı denetimi, --self-check.

--base      talimatın Expected HEAD'i (40 hane commit, ZORUNLU) = bu betiği, talimatı, keşif raporunu ve sahip kararını
            taşıyan kule commit'i. Kapsam tabanıdır: HEAD'in atası, HEAD'den farklı; taban..HEAD'de birleştirme commit'i
            YOK (işçi birleştirme yapmaz); betiğin blob'u tabanda ve HEAD'de aynı.
--out-dir   run_record'un --out dizini (aynı yol; run_record onu önceden açar). Depo-göreli, normal yol,
            docs/records/audits/2026-12/mdm-fu08-dl1/ altında; içinde yalnız run_record'un stdout.txt / stderr.txt
            dosyaları olabilir.

Projeler: app = Diten.MdmService.Application.Tests, api = Diten.MdmService.Api.Tests (ikisinde AYNI süzgeç FILTER, talimat
DOĞRULA 1–2), arch = TenantArchitecture.ArchitectureTests (ARCH_FILTER: JwtClockSkewGuardTests, TenantContradictionSite-
GuardTests; DOĞRULA 3), gw = Diten.ApiGateway.Tests (GW_FILTER: Mod0290Fu04ProductMasterRouteCoverageTests; DOĞRULA 4).
Sabotajlar yalnız app / api'de koşar.

Sıra (her dotnet komutundan önce yük kapısı: 1 dakikalık yük > 12 → 60 sn bekle, yeniden ölç; 15 dakika boyunca inmezse
çıkış 4). Sabotajda kapı dosya değişmeden ÖNCE koşar; iki projeli sabotajda dosya her proje için ayrı değiştirilir ve geri
alınır, bekleme sırasında ağaç sabotajlı kalmaz.
  0  diff-scope.json · static.json · mongod-before.txt
        KAPSAM: --base HEAD'in atası, HEAD'den farklı, taban..HEAD'de birleştirme yok; `git diff --no-renames` ile değişen
        her yol İzinli (18 NEW_FILES 'A', 4 MODIFIED_FILES 'M' — Infrastructure.csproj kule eki dahil, EVIDENCE_PREFIX
        altı 'A'); izinli her dosya farkta (eksik yok);
        silinen yol yok; services/Diten.MdmService/tests altında yalnız beş yeni test dosyası; PROTECTED_UNCHANGED (AC-10
        listesi, CompositionRootGuardTests.cs, MdmHttpHost.cs, guard testleri, ocelot.json, keşif raporu dahil) değişmedi;
        sabotaj planı farkta; betiğin blob'u tabanda ve HEAD'de aynı; talimat tabanda var; paket tabanda ve HEAD'de sha256
        910a0f92…; tabandaki approvals.tsv'de (paket yolu, 910a0f92…, approve) aynı satırda; sahip kararı kaydı tabanda ve
        madde 13 satırını ('MOD-0290-FU08 DL-1') taşır.
        STATİK (tırnaklı arama; alt dizge sayılmaz): src'de ad sözleşmesi, ilke adları, şema adı, ret kodları, günlük olayı ve
        kategorisi, iç rota önekleri `"<değer>"` biçiminde; şema dosyası MapInboundClaims = false, IncludeErrorDetails =
        false, JwtValidationDefaults.ClockSkew, OnChallenge / OnForbidden / OnTokenValidated, HandleResponse(); iç yol adımı
        X-Tenant-Id / TenantContext / SetTenant / Authorization başlığı okumaz; iç denetleyicilerde HasPermission yok;
        Program.cs'te sıra UseAuthentication < iç yol adımı < UseTenantResolution < UseAuthorization ve özellik sağlayıcısı
        kayıtlı; appsettings.json'da TrustedReferenceConsumer = {"Enabled": false} (anahtar yok); src farkının eklenen
        satırlarında yeni MediatR tipi yok (AC-14); `"Permission:TrustedReferenceConsumer` yok.
  1  anchors.json — sabotaj planı (PLAN) ön denetimi, dosyaya dokunmadan: anahtarlar tam S1…S25; her sabotajda
        min_edits…4 düzenleme; yol yalnız SAB_DEFS'te o sabotaja izinli üretim dosyası; çapa dosyada (ve önceki
        düzenlemeden sonra) tam bir kez, en çok 40 satır; `old` çapada tam bir kez; `new` farklı. Tutmazsa çıkış 2
        "DURUR — sabotaj planı" ya da "DURUR — çapa yok".
  2  tests-<app|api|arch|gw>.trx/.log · tests-summary.json — taban. Yeşil: dotnet çıkış 0, TRX okundu, derleme hatası yok,
        Failed yok, NotExecuted 0, toplam > 0, o projenin adı verilen her testi Passed, zorunlu sınıflar koştu ve geçti.
        OWNED_TEST_MONGO_*, MdmHttpHost mongod iletisi ya da FU08_GATE_NOT_OPEN (STOP_MARKERS; günlükte aynen, TRX'te
        YALNIZ çıktı öğelerinde — testName taranmaz) → çıkış 2. Taban yeşil değilse sabotaj
        koşmaz: çıkış 1.
  3  sabotage-<S>-<app|api>.trx/.log · sabotage-summary.json — talimat Sabotajlar S1…S25 birebir (tanım, proje, beklenen
        kırmızı); düzenleme PLAN'dan. Her (sabotaj, proje): `git status` yalnız --out-dir; çapa tam bir kez; yük kapısı;
        değiştir; test; dosyanın önceki baytlarına geri al, baytları yeniden okuyarak karşılaştır; `git diff --exit-code --
        <dosya>` çıkış 0; `git status --porcelain` yalnız --out-dir altı. Tuttu: TRX okundu, derleme hatası yok, toplam = o
        projenin taban toplamı, adı verilen testler Failed kümesinde, proje denetim testi (CONTROL) Passed, ve SINIF KURALI:
        fazladan kırmızı yalnız adı verilen testlerin sınıflarında, bu WP'nin yeni test sınıflarında (NEW_CLASSES) ya da
        sabotajın kule tanımında adı verilen ek sınıfta (SabDef.extra_classes; yalnız S7 → ProductMasterS4HttpTests); var
        olan bir sınıfta ya da denetim sınıfında adı verilmeyen kırmızı → tutmadı.
  4  tests-final-<p>.trx/.log · tests-final-summary.json — 2 ile aynı; yeşil ve toplamlar tabanla aynı.
        known-failures-<app|api>.txt — `python3 scripts/known_failures.py check <son TRX> --suite mdm-app | mdm-api`.
  5  enabled-public-key.pem · enabled-<app|api>.trx/.log · enabled-summary.json — ENABLED kipi (AC-10 "hem Enabled=false
        hem Enabled=true barındırıcıda"): betik `openssl` ile bellek içinde RSA 2048 anahtar üretir (özel anahtar diske
        yazılmaz), açık anahtarı ortam değişkenleriyle verir (TrustedReferenceConsumer__Enabled=true, __Issuer,
        __CurrentKeyId, __CurrentPublicKeyPem) ve ENABLED_CLASSES'ı (paket AC-10'un üç var olan sınıfı) değişmeden koşar.
        Yeşil: 2'deki yeşil ölçütleri + koşan satır sayısı son koşudaki aynı sınıfların satır sayısına eşit.
  6  build-platform-release.log · full-<app|api>.trx/.log · full-suite-summary.json · known-failures-full-<p>.txt — TAM SÜİT
        (AC-13 "MDM test takımı yeşil"): `dotnet build services/Diten.Platform/src/Diten.Platform.API -c Release` çıkış 0;
        sonra iki MdmService test projesi süzgeçsiz -c Release. Yeşil: TRX okundu, derleme hatası yok, toplam ≥
        FULL_MIN_TOTAL, Failed 0, NotExecuted satırları yalnız ALLOWED_SKIPS (ad + neden kodu); known_failures check 0.
  7  mongod-after.txt · summary.json — AC başına sonuç, artefakt ve test / satır; KAPSAM, STATİK, KNOWN_FAILURES ve
        TAM_SÜİT kapıları. AC-17, AC-18, AC-19 DL-2'dir, bu betikte yoktur.

Kule eki (paketten sonra gelen kural): paket 910a0f92 (2026-11-30) MDM-0220-DL1'in hazırlık kapısından (sahip kararları
2026-12-02 04 ve 05; MOD-0220 §22.3.1 G.1; main'de LegalEntitiesController.cs:15) önce yazıldı ve iç tüzel kişi okuyucusu
için kapıyı söylemez. İç `lookup-validation` aynı ValidateLegalEntityReferenceQuery → ToLookupDto'yu (approvalStatus,
LegalEntityModels.cs:102-109) döner, yani G.1 satır 4 ile aynı okuyucudur; karar 04 "aktarılmamış veriyle hiçbir şirket
arama yanıtı verilmez". Bu yüzden InternalLegalEntitiesController aynı sınıf düzeyi özniteliği taşır (STATİK), H24 kapı
kapalıyken 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING'i ölçer ve kule sabotajı S25 özniteliği kaldırır. Ürün iç uçları
kapıya girmez (tüzel kişiyi yalnız kimlik + etkinlik için okur, onay değeri döndürmez — G.1 satır 12–15 sınıfı).

v1.1 düzeltmeleri (kör inceleme KOŞULLU, 1 engel): B1 — şema Infrastructure'da ama JwtBearer / JwtValidationDefaults
yalnız Api.csproj'da; Infrastructure.csproj kule ekiyle İzinli (MODIFIED_FILES), STATİK yalnız izinli eklemeleri kabul
eder (csproj_check). TRX — belirteç taraması FU01 B-1 emsaliyle yalnız TRX çıktı öğelerinde (trx_output_text,
start_marker_hits; --self-check iki TRX kanıtı ve accept-run-2 full-app.trx). D3 — S23 en az bir düzenlemede
HandleResponse() kaldırır (must_old). D4 — iki Api test sınıfı [Collection(MdmHttpCollection.Name)] (STATİK). D5 —
P-12: kapı 60 sn içinde açılmazsa test FU08_GATE_NOT_OPEN ile düşer → çıkış 2 (H24 hariç).

Çıkış kodları:
    0  KABUL KANITI YEŞİL — DL-1 AC'leri geçti, KAPSAM / STATİK / KNOWN_FAILURES / TAM_SÜİT kapıları tuttu
    1  KIRMIZI — ölçülen bir beklenti tutmadı (taban / son koşu yeşil değil, bir sabotaj tutmadı, ENABLED kipi, tam süit,
       known_failures, KAPSAM, STATİK) — adıyla yazılır
    2  DURUR — ölçülemedi: sabotaj planı yok / geçersiz, çapa yok (tam bir kez değil), geri alma doğrulanamadı, --out-dir
       dışında değişiklik, OWNED_TEST_MONGO_*, MdmHttpHost mongod iletisi ya da FU08_GATE_NOT_OPEN, dotnet / openssl
       başlatılamadı, zaman
       aşımı, sinyal, beklenmeyen hata
    4  BEKLER — 1 dakikalık yük 15 dakika boyunca 12 üstünde
    5  kullanım ya da ortam eksik (--base, --out-dir, dotnet, mongod, openssl, DITEN_TEST_MONGOD farklı değerde)
Her yolda (hata, sinyal, erken çıkış) sabotaj geri alınır: try/finally + atexit + SIGTERM/SIGINT/SIGHUP. Çalışan alt
süreç önce SIGTERM alır, süre dolunca SIGKILL. SIGKILL ile öldürülen bu betik geri alamaz: o zaman `git status` elle
ölçülür ve `git checkout -- <dosya>` kule tarafından yapılır.

KIRMIZI TABAN (beklenen): betik kod yazılmadan önce yazıldı. Bugünkü ağaçta (Expected HEAD; kod, yeni testler ve sabotaj
planı yok) `--base <Expected HEAD>` ile koşulursa: KAPSAM tutmaz (--base = HEAD), STATİK tutmaz (adlar ve kodlar yok),
sabotaj planı ön denetimi PLAN'ı bulamaz ve betik "DURUR — sabotaj planı" ile ÇIKIŞ 2 verir; testler, sabotaj, ENABLED
kipi, tam süit ve known_failures koşmaz.

Ölçüm sınırı: betik kule tarafından yalnız `python3 -m py_compile` ve `--self-check` ile denetlendi; dotnet, openssl ve
kabul koşusu koşulmadı. Üretim kodu bugün olmadığı için sabotaj düzenlemelerini (çapa, eski, yeni) işçi PLAN'da yazar;
kule her sabotajın tanımını, izinli dosyalarını, projesini ve kırmızı olması gereken adlı testi sabitler. Düzenlemenin
tanımı gerçekleştirdiğini betik ölçmez: anchors.json ve sabotage-summary.json her satırda kulenin tanımını ve işçinin
düzenlemesini yan yana yazar, bağımsız inceleme okur. TRX `testName` biçimi (Ad.Alanı.Sınıf.Yöntem[(argümanlar)]) xUnit
varsayılanıdır; karşılaştırma Sınıf.Yöntem düzeyindedir. ENABLED kipi, MdmHttpHost'un süreç ortamındaki
TrustedReferenceConsumer__* değişkenlerini okuduğu varsayımına dayanır (WebApplicationFactory + CreateBuilder ortam
değişkeni kaynağı; MdmHttpHost yalnız kendi anahtarlarını geri yazar, MdmHttpHost.cs:254-260); işçi bunu ilk koşuda ölçer
(talimat DOĞRULA 6). FULL_MIN_TOTAL tabanı mdm-0220-dl1 accept-run-2 (2026-12-03, 523743024) sayılarıdır; HEAD'de daha
fazla test vardır, taban yalnız alt sınırdır. Kayıt, sabotajın kodu ölçtüğünü değil yalnız bu koşuda bu sonuçların
alındığını gösterir.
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
from dataclasses import dataclass, field
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
SCRIPT = "execution/domains/master-data-management/work-packs/scripts/mdm_fu08_dl1_accept.py"
PROMPT = "execution/domains/master-data-management/work-packs/prompts/MDM-FU08-DL1-v1.1.md"
TALIMAT = "MDM-FU08-DL1-P v1.1"
PACK = "execution/domains/master-data-management/module-packs/MOD-0290-FU08-product-master-service-consumer-access.md"
PACK_SHA256 = "910a0f921328cdc22467f5e43c0051bc88221e16ca855720eb8774a09f05c491"   # ilk onay, approvals.tsv:128
APPROVALS = "execution/approvals/approvals.tsv"
OWNER_DECISION = "docs/records/decisions/2026-12/ct-owner-decisions-2026-12-17-01.md"
OWNER_DECISION_MARK = re.compile(r"(?m)^\| 13 \| MOD-0290-FU08 DL-1 ")       # madde 13 satırı
EVIDENCE_PREFIX = "docs/records/audits/2026-12/mdm-fu08-dl1/"
PLAN = EVIDENCE_PREFIX + "sabotage-plan.json"
DISCOVERY = EVIDENCE_PREFIX + "DISCOVERY-mod0290-fu08-r1.txt"
WP = "MDM-FU08-DL1"
MONGOD = "/opt/homebrew/bin/mongod"
LOAD_LIMIT = 12.0
DOTNET_TIMEOUT = 2400
CHILD_GRACE = 30
RUN_RECORD_FILES = {"stdout.txt", "stderr.txt"}
BUILD_ERROR = re.compile(r"\b(?:error|hata)\s+(?:CS|MSB|NU|NETSDK)\d+", re.I)
OWNED_MONGO = re.compile(r"OWNED_TEST_MONGO_[A-Z_]+")
# MdmHttpHost.cs belirteçsiz fırlatır; iletiler dosyadan birebir (satır 73, 142, 319, 323, 417, 437 @fea8c9dc6).
HOST_MONGO_MARKERS = (
    "The standalone throwaway mongod bound the SHARED port 27017.",
    "The throwaway mongod bound the SHARED port 27017. Refusing to run.",
    "The host did not take the throwaway Mongo (port ",
    "The host did not take the throwaway database (",
    "MdmHttpHost has not been started.",
    "set DITEN_TEST_MONGOD or install MongoDB.",
)
# v1.1 (talimat P-12, inceleme D5): FU08 HTTP testi kendi hostunun MDM-0220-DL1 hazırlık kapısı açılmadan istek göndermez;
# kapı 60 sn içinde açılmazsa bu belirteçle düşer — FU08 davranışı ölçülmedi demektir (H24 kapıyı bilerek kapalı tutar,
# bu kuralın dışındadır). Görülürse koşu ölçüm değildir → çıkış 2.
GATE_NOT_OPEN = "FU08_GATE_NOT_OPEN"
STOP_MARKERS = HOST_MONGO_MARKERS + (GATE_NOT_OPEN,)
# v1.1 (inceleme TRX bulgusu; MDM-0220-FU01-DL1 B-1 emsali, mdm_0220_fu01_dl1_accept.py trx_output_text /
# start_marker_hit): belirteçler TRX'in HAM metninde değil yalnız çıktı öğelerinin metninde aranır. Süzgeçsiz app
# süitindeki Passed MdmOwnedMongoGuardTests theory'lerinin testName öznitelikleri OWNED_TEST_MONGO_UNAVAILABLE / _INVALID
# taşır (TRX_PROOF_FILE ham metinde 20 eşleşme) — ham tarama her TAM SÜİT koşusunu çıkış 2'ye düşürürdü. Okunamayan TRX ham
# metinle taranır (fail-closed). Günlük (log) taraması değişmedi.
TRX_OUTPUT_TAGS = ("Message", "StackTrace", "StdOut", "StdErr", "DebugTrace", "Text")
TRX_PROOF_FILE = "docs/records/audits/2026-11/mdm-0220-dl1/accept-run-2/full-app.trx"
MAX_ANCHOR_LINES = 40
MAX_EDITS = 4

# ── yollar (paket §5 Repo Scope, birebir) ──────────────────────────────────────────────────────────────────────────
MDM = "services/Diten.MdmService"
SRC_PREFIX = f"{MDM}/src/"
TESTS_PREFIX = f"{MDM}/tests/"
INFRA = f"{MDM}/src/Diten.MdmService.Infrastructure"
API = f"{MDM}/src/Diten.MdmService.Api"
APP_T = f"{MDM}/tests/Diten.MdmService.Application.Tests"
API_T = f"{MDM}/tests/Diten.MdmService.Api.Tests"
AUTHZ = f"{INFRA}/Authorization"
INTERNAL = f"{API}/Controllers/Internal"

AUTHN = f"{AUTHZ}/TrustedReferenceConsumerAuthentication.cs"
OPTIONS = f"{AUTHZ}/TrustedReferenceConsumerOptions.cs"
ALLOWLIST = f"{AUTHZ}/TrustedReferenceConsumerAllowlist.cs"
REQUIREMENT = f"{AUTHZ}/TrustedReferenceConsumerRequirement.cs"
HANDLER = f"{AUTHZ}/TrustedReferenceConsumerAuthorizationHandler.cs"
SCOPE_SVC = f"{AUTHZ}/TrustedConsumerLegalEntityScopeProvider.cs"
SELECTOR = f"{AUTHZ}/ActorAwareLegalEntityScopeProvider.cs"
REFUSAL = f"{AUTHZ}/TrustedReferenceConsumerRefusal.cs"
MIDDLEWARE = f"{INFRA}/Middleware/TrustedReferenceConsumerAuthenticationMiddleware.cs"
INT_PM = f"{INTERNAL}/InternalProductMasterController.cs"
INT_LE = f"{INTERNAL}/InternalLegalEntitiesController.cs"
LE_FILTER = f"{INTERNAL}/TrustedConsumerLegalEntityContextFilter.cs"
FEATURE = f"{INTERNAL}/TrustedReferenceConsumerControllerFeatureProvider.cs"
PROGRAM = f"{API}/Program.cs"
INFRA_DI = f"{INFRA}/DependencyInjection.cs"
APPSETTINGS = f"{API}/appsettings.json"
# v1.1 kule eki (inceleme B1; paket §5'te yok — paket notu açık kayıt): şema Infrastructure'da, ama JwtBearer /
# IdentityModel ve JwtValidationDefaults (Diten.BuildingBlocks.Security.Secrets) yalnız Api.csproj'da (:12, :13, :17).
# İzinli tek değişiklik aşağıdaki satırların eklenmesidir (en çok bir <ItemGroup> sarmalı); silinen satır yok. İlk ikisi
# zorunlu; üçüncüsü yalnız sürüm birleştirmesi gerekirse (Api ile aynı sürüm).
INFRA_CSPROJ = f"{INFRA}/Diten.MdmService.Infrastructure.csproj"
CSPROJ_REQUIRED_ADDS = (
    '<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.11" />',
    '<ProjectReference Include="..\\..\\..\\Diten.Building.Blocks\\Diten.BuildingBlocks.Security.Secrets\\'
    'Diten.BuildingBlocks.Security.Secrets.csproj" />',
)
CSPROJ_OPTIONAL_ADDS = ('<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.16.0" />',)
HTTP_T = f"{API_T}/TrustedReferenceConsumerHttpTests.cs"
COMP_T = f"{API_T}/TrustedReferenceConsumerCompositionTests.cs"
TOKEN_T = f"{APP_T}/Authorization/TrustedReferenceConsumerTokenContractTests.cs"
ALLOW_T = f"{APP_T}/Authorization/TrustedReferenceConsumerAllowlistTests.cs"
HANDLER_T = f"{APP_T}/Authorization/TrustedReferenceConsumerAuthorizationHandlerTests.cs"
# sabotaj S7'nin geçici olarak düzenlediği kullanıcı denetleyicisi (kalıcı farkı boş olmalı — AC-10)
PM_CONTROLLER = f"{API}/Controllers/ProductMasterController.cs"

NEW_SRC = (AUTHN, OPTIONS, ALLOWLIST, REQUIREMENT, HANDLER, SCOPE_SVC, SELECTOR, MIDDLEWARE, INT_PM, INT_LE, LE_FILTER,
           FEATURE, REFUSAL)
NEW_TESTS = (HTTP_T, COMP_T, TOKEN_T, ALLOW_T, HANDLER_T)
NEW_FILES = NEW_SRC + NEW_TESTS
MODIFIED_FILES = (PROGRAM, INFRA_DI, APPSETTINGS, INFRA_CSPROJ)
ALLOWED_FILES = NEW_FILES + MODIFIED_FILES
ALLOWED_PREFIXES = (EVIDENCE_PREFIX,)
# paket AC-10 (git diff boş) + §5 "değişmez" ve korunan yollar; fark tabanı --base
AC10_FILES = (
    PM_CONTROLLER,
    f"{API}/Controllers/LegalEntitiesController.cs",
    f"{INFRA}/Middleware/TenantResolutionMiddleware.cs",
    f"{AUTHZ}/PermissionAuthorizationHandler.cs",
    f"{AUTHZ}/PermissionPolicyProvider.cs",
    f"{AUTHZ}/PlatformTrustedLegalEntityScopeProviderClient.cs",
)
PROTECTED_UNCHANGED = AC10_FILES + (
    f"{APP_T}/CompositionRootGuardTests.cs",
    f"{APP_T}/MdmTestMongo.cs",
    f"{API_T}/MdmHttpHost.cs",
    f"{API_T}/ProductMasterS4HttpTests.cs",
    f"{APP_T}/Authorization/LegalEntitiesControllerPermissionTests.cs",
    f"{APP_T}/Authorization/TrustedLegalEntityScopeDelegatedTokenForwardingTests.cs",
    "tests/architecture/TenantArchitecture.ArchitectureTests/JwtClockSkewGuardTests.cs",
    "tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs",
    "gateway/Diten.ApiGateway/ocelot.json",
    "gateway/Diten.ApiGateway.Tests/Mod0290Fu04ProductMasterRouteCoverageTests.cs",
    DISCOVERY,
    f"{API}/Services/LegalEntities/LegalEntityApprovalBackfillGate.cs",
    f"{API}/Services/LegalEntities/LegalEntityApprovalBackfillGateFilter.cs",
)
# MDM-0220-FU01-DL1 (paralel iş) da Program.cs ve appsettings.json'u değiştirir: bilinen kesişim, birleştirmede sonra
# giren çözer; bu betik yalnız bilgi olarak yazar.
KNOWN_OVERLAP = (PROGRAM, APPSETTINGS)

# ── testler ───────────────────────────────────────────────────────────────────────────────────────────────────────
H, C = "TrustedReferenceConsumerHttpTests", "TrustedReferenceConsumerCompositionTests"
K, L, Z = ("TrustedReferenceConsumerTokenContractTests", "TrustedReferenceConsumerAllowlistTests",
           "TrustedReferenceConsumerAuthorizationHandlerTests")
R = "CompositionRootGuardTests"
S4 = "ProductMasterS4HttpTests"
LEP, FWD = "LegalEntitiesControllerPermissionTests", "TrustedLegalEntityScopeDelegatedTokenForwardingTests"
X_APP, X_API = "LegalEntityApprovalBackfillMongoControlTests", "LegalEntityApprovalBackfillHostControlTests"
NEW_CLASSES = frozenset({H, C, K, L, Z})
EXISTING_CLASSES = frozenset({R, S4, LEP, FWD})
CONTROL_CLASSES = frozenset({X_APP, X_API})
FILTER_CLASSES = (H, C, K, L, Z, R, S4, LEP, FWD, X_APP, X_API)
FILTER = "|".join(f"FullyQualifiedName~.{c}." for c in FILTER_CLASSES)   # talimat DOĞRULA 1–2 ile birebir
ARCH_CLASSES = ("JwtClockSkewGuardTests", "TenantContradictionSiteGuardTests")
ARCH_FILTER = "|".join(f"FullyQualifiedName~.{c}." for c in ARCH_CLASSES)   # talimat DOĞRULA 3
GW_CLASS = "Mod0290Fu04ProductMasterRouteCoverageTests"
GW_FILTER = f"FullyQualifiedName~.{GW_CLASS}."                              # talimat DOĞRULA 4
ENABLED_CLASSES = (S4, LEP, FWD)                                             # paket AC-10'un üç var olan sınıfı
ENABLED_FILTER = "|".join(f"FullyQualifiedName~.{c}." for c in ENABLED_CLASSES)
PROJECTS = {
    "app": f"{APP_T}/Diten.MdmService.Application.Tests.csproj",
    "api": f"{API_T}/Diten.MdmService.Api.Tests.csproj",
    "arch": "tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj",
    "gw": "gateway/Diten.ApiGateway.Tests/Diten.ApiGateway.Tests.csproj",
}
FILTERS = {"app": FILTER, "api": FILTER, "arch": ARCH_FILTER, "gw": GW_FILTER}
SAB_PROJECTS = ("app", "api")
SUITES = {"app": "mdm-app", "api": "mdm-api"}
PLATFORM_API = "services/Diten.Platform/src/Diten.Platform.API"
PLATFORM_API_DLL = f"{PLATFORM_API}/bin/Release/net8.0/Diten.Platform.API.dll"
FULL_PROJECTS = ("app", "api")
FULL_MIN_TOTAL = {"app": 3114, "api": 1274}     # mdm-0220-dl1 accept-run-2 full-suite-summary.json (2026-12-03), alt sınır
ALLOWED_SKIPS = {
    "ProductMasterContractFixtureTests.S4_Fixture_v11_is_the_contract_lines_current_file": "CONTRACT_LINE_ABSENT",
}
ENABLED_ISSUER = "https://auth.mdm-fu08-dl1-accept.invalid"
ENABLED_KEY_ID = "mdm-fu08-dl1-accept"

# Sözleşme testleri (talimat NASIL "Sözleşme testleri"): (proje, Sınıf.Yöntem, kaynak) — "paket" = paket §17 / §18'de adı
# geçen; "kule" = paketin adlandırmadığı bir AC için kulenin verdiği ad (FU07 emsali).
TESTS = {
    "H1": ("api", f"{H}.Preparation_tenant_validate_and_bulk_read_answer_like_the_user_endpoint", "kule"),
    "H2": ("api", f"{H}.Only_client_three_reads_stockable_items", "kule"),
    "H3": ("api", f"{H}.A_closed_endpoint_group_is_forbidden_for_an_allowed_client", "paket"),
    "H4": ("api", f"{H}.Lookup_validation_answers_clients_one_and_two_and_forbids_client_three", "kule"),
    "H5": ("api", f"{H}.Every_token_defect_is_401_service_token_invalid_and_runs_no_query", "kule"),
    "H6": ("api", f"{H}.A_service_outside_the_allowlist_is_forbidden", "paket"),
    "H7": ("api", f"{H}.The_right_service_name_with_the_wrong_sub_is_forbidden", "paket"),
    "H8": ("api", f"{H}.A_token_for_tenant_A_with_header_B_is_a_tenant_mismatch", "paket"),
    "H9": ("api", f"{H}.A_token_without_a_tenant_header_reads_its_own_tenant", "kule"),
    "H10": ("api", f"{H}.Another_tenants_legal_entity_in_the_header_is_not_found", "paket"),
    "H11": ("api", f"{H}.A_missing_malformed_or_double_legal_entity_header_is_400", "kule"),
    "H12": ("api", f"{H}.An_enforced_tenant_refuses_product_reads_like_the_user_path", "paket"),
    "H13": ("api", f"{H}.An_enforced_tenant_answers_item_only_reads_like_the_user_path", "kule"),
    "H14": ("api", f"{H}.A_user_token_is_refused_on_every_internal_endpoint", "paket"),
    "H15": ("api", f"{H}.A_service_token_is_refused_on_the_user_endpoints", "paket"),
    "H16": ("api", f"{H}.User_path_ignores_the_legal_entity_header_when_enabled", "paket"),
    "H17": ("api", f"{H}.Disabled_internal_routes_are_not_found", "paket"),
    "H18": ("api", f"{H}.Internal_product_endpoints_answer_413_and_400_like_the_user_endpoint", "kule"),
    "H19": ("api", f"{H}.Every_status_class_writes_one_request_log_line", "kule"),
    "H20": ("api", f"{H}.The_request_log_line_holds_no_token_or_body", "paket"),
    "H21": ("api", f"{H}.A_platform_admin_user_token_is_refused_on_every_internal_endpoint", "paket"),
    "H22": ("api", f"{H}.Challenges_carry_no_error_description", "paket"),
    "H23": ("api", f"{H}.Refusal_reasons_reach_the_body_and_the_log_line", "paket"),
    # MDM-0220-DL1 hazırlık kapısı (main): iç lookup-validation G.1 satır 4 ile aynı ToLookupDto'yu (approvalStatus) döner
    "H24": ("api", f"{H}.Internal_lookup_validation_answers_503_pending_while_the_backfill_gate_is_closed", "kule"),
    "C1": ("api", f"{C}.Nothing_new_is_registered_when_disabled", "paket"),
    "C2": ("api", f"{C}.Internal_controllers_are_not_in_the_feature_when_disabled", "paket"),
    "C3": ("api", f"{C}.An_enabled_host_has_both_internal_controllers_and_four_routes", "kule"),
    "C4": ("api", f"{C}.Each_internal_policy_names_only_the_service_scheme_and_requirement", "paket"),
    "C5": ("api", f"{C}.An_enabled_start_with_a_missing_private_or_short_key_stops_by_name", "kule"),
    "K1": ("app", f"{K}.A_token_for_another_audience_is_refused", "paket"),
    "K2": ("app", f"{K}.A_token_with_an_extra_permission_claim_is_refused", "paket"),
    "K3": ("app", f"{K}.A_token_living_longer_than_300_seconds_is_refused", "paket"),
    "K4": ("app", f"{K}.A_token_whose_actor_is_not_service_is_refused", "paket"),
    "K5": ("app", f"{K}.A_previous_key_token_is_refused_after_its_window", "paket"),
    "K6": ("app", f"{K}.A_token_from_another_issuer_is_refused", "paket"),
    "K7": ("app", f"{K}.A_token_shaped_like_the_auth_issuer_output_is_accepted", "kule"),
    "L1": ("app", f"{L}.The_allowlist_is_exactly_the_k7_table", "kule"),
    "L2": ("app", f"{L}.The_sub_constants_are_recomputed_from_the_client_codes", "kule"),
    "Z1": ("app", f"{Z}.A_token_tenant_other_than_the_context_tenant_fails", "paket"),
    "Z2": ("app", f"{Z}.A_user_identity_is_refused_by_the_handler", "kule"),
    "R1": ("app", f"{R}.EveryControllerConstructorParameter_IsResolvableFromTheProductionContainer", "paket"),
    "R2": ("app", f"{R}.EveryOptionalDitenDependency_IsRegisteredInTheProductionContainer", "paket"),
    "X1": ("app", f"{X_APP}.Owned_mongod_answers_and_a_typed_legal_entity_round_trips", "denetim"),
    "X2": ("api", f"{X_API}.Shared_host_serves_health_from_its_own_mongod", "denetim"),
}
CODE_OF = {name: code for code, (_, name, _) in TESTS.items()}
CONTROL = {"app": "X1", "api": "X2"}     # proje başına sabotaj denetim testi (aynı mongod; hiçbir FU08 sabotajı dokunmaz)
REQUIRED_CLASSES = {
    "app": (K, L, Z, R, LEP, FWD, X_APP),
    "api": (H, C, S4, X_API),
    "arch": ARCH_CLASSES,
    "gw": (GW_CLASS,),
}


@dataclass(frozen=True)
class SabDef:
    key: str
    what: str            # paket §18 satır 477–500 birebir + kule notu
    files: tuple         # PLAN düzenlemelerinin girebileceği üretim dosyaları
    projects: tuple
    expected: tuple      # TESTS kodları — en az Failed kümesinde
    acs: tuple
    min_edits: int = 1
    extra_classes: tuple = ()    # sınıf kuralında ek izinli var olan sınıf (kule tanımı)
    source: str = "paket"        # "paket" = §18 satırı; "kule" = paketin yazılmasından sonra gelen kural için kule sabotajı
    must_old: str = ""           # boş değilse en az bir düzenlemenin `old` metni bunu içerir (kule tanımı, plan ön denetimi)


# talimat Sabotajlar S1…S25 (paket §18 sabotaj tablosu, satır 477–500)
SAB_DEFS = (
    SabDef("S1", "(1) `ValidAudience` denetimini kaldır", (AUTHN, OPTIONS), ("app",), ("K1",), ("AC-4",)),
    SabDef("S2", "(2) İzin listesini \"her servis adı geçer\" yap", (ALLOWLIST, HANDLER), ("api",), ("H6", "H3"),
           ("AC-5", "AC-2")),
    SabDef("S3", "(3) `sub` sabitlemesini kaldır", (ALLOWLIST, HANDLER), ("api",), ("H7",), ("AC-5",)),
    SabDef("S4", "(4) Hat adımını kaldır", (PROGRAM, MIDDLEWARE), ("api",), ("H8",), ("AC-6",)),
    SabDef("S5", "(5) İşleyicideki `tenant_id == TenantContext` denetimini kaldır", (HANDLER,), ("app",), ("Z1",),
           ("AC-6",)),
    SabDef("S6", "(6) İç ilkeye kullanıcı şemasını ekle", (PROGRAM, AUTHN, INT_PM, INT_LE), ("api",), ("H14",),
           ("AC-9",)),
    SabDef("S7", "(7) Servis şemasını `ProductMasterController`'a ekle (+ AC-10 diff) — kule: kullanıcı denetleyicisinin "
                 "kullanıcı yolu testleri (ProductMasterS4HttpTests) bu sabotajda kırmızı olabilir, sınıf kuralında izinli",
           (PM_CONTROLLER,), ("api",), ("H15",), ("AC-9",), extra_classes=(S4,)),
    SabDef("S8", "(8) Tüzel kişi depo doğrulamasını atla", (LE_FILTER,), ("api",), ("H10",), ("AC-7",)),
    SabDef("S9", "(9) Servis sağlayıcısı `Enforced`'ta başlıktaki tüzel kişiyi aday döndürsün", (SCOPE_SVC, SELECTOR),
           ("api",), ("H12",), ("AC-8",)),
    SabDef("S10", "(10) Seçici kullanıcı ilkesinde başlığı okusun", (SELECTOR,), ("api",), ("H16",), ("AC-10",)),
    SabDef("S11", "(11) Tam claim sayısı denetimini kaldır", (AUTHN,), ("app",), ("K2",), ("AC-4",)),
    SabDef("S12", "(12) `exp == nbf + 300` denetimini kaldır", (AUTHN,), ("app",), ("K3",), ("AC-4",)),
    SabDef("S13", "(13) `actor_type == service` denetimini kaldır", (AUTHN,), ("app",), ("K4",), ("AC-4",)),
    SabDef("S14", "(14) `Enabled=false`'ta denetleyicileri yine eşle", (FEATURE, PROGRAM), ("api",), ("H17",),
           ("AC-11",)),
    SabDef("S15", "(15) Günlük satırına `Authorization` başlığını ekle", (MIDDLEWARE,), ("api",), ("H20",), ("AC-15",)),
    SabDef("S16", "(16) İlke adını `Permission:` önekiyle kaydet ya da `AddAuthenticationSchemes`'i kaldır",
           (PROGRAM, AUTHN, INT_PM, INT_LE), ("api",), ("C4",), ("AC-21",)),
    SabDef("S17", "(17) Sabotaj 16 + hat adımını kaldır — kule: en az iki düzenleme (ilke ve hat adımı)",
           (PROGRAM, AUTHN, INT_PM, INT_LE, MIDDLEWARE), ("api",), ("H21",), ("AC-21",), min_edits=2),
    SabDef("S18", "(18) `PreviousValidUntilUtc` denetimini kaldır", (AUTHN, OPTIONS), ("app",), ("K5",), ("AC-4",)),
    SabDef("S19", "(19) `ValidateIssuer`'ı kapat", (AUTHN,), ("app",), ("K6",), ("AC-4",)),
    SabDef("S20", "(20) Kapsam seçicisini ya da şemayı `Enabled` denetiminin dışına taşı", (PROGRAM, INFRA_DI),
           ("api",), ("C1",), ("AC-20",)),
    SabDef("S21", "(21) `TrustedReferenceConsumerControllerFeatureProvider`'ı ekleme ya da kapalıyken bir denetleyiciyi "
                  "çıkarmasın", (PROGRAM, FEATURE), ("api",), ("C2",), ("AC-20",)),
    SabDef("S22", "(22) Bir iç denetleyici kurucusuna yalnız açıkken kayıtlı bir hizmet (ör. "
                  "`TrustedReferenceConsumerAllowlist`) ekle", (INT_PM, INT_LE), ("app",), ("R1",), ("AC-22",)),
    SabDef("S23", "(23) Şemada `IncludeErrorDetails = true` ya da `OnChallenge`'dan `HandleResponse()`'u kaldır — kule "
                  "(inceleme D3): `HandleResponse()`'u kaldır (gerekirse `IncludeErrorDetails = true` ile birlikte); yalnız "
                  "`IncludeErrorDetails = true` H22'yi kırmızı yapmaz, çünkü HandleResponse() varsayılan meydan okumayı bastırır",
           (AUTHN,), ("api",), ("H22",), ("AC-23",), must_old="HandleResponse()"),
    SabDef("S24", "(24) Yetki işleyicisi ret işaretini yazmasın", (HANDLER,), ("api",), ("H23",), ("AC-23",)),
    SabDef("S25", "(kule) InternalLegalEntitiesController'dan sınıf düzeyi "
                  "[TypeFilter(typeof(LegalEntityApprovalBackfillGateFilter))] özniteliğini kaldır — MDM-0220-DL1 hazırlık "
                  "kapısı (sahip kararları 04 / 05; MOD-0220 §22.3.1 G.1 satır 4 ile aynı okuyucu)",
           (INT_LE,), ("api",), ("H24",), ("AC-3",), source="kule"),
)
SAB_BY_KEY = {s.key: s for s in SAB_DEFS}

# ── statik denetim (paket §3, §7 D-1, §12, §14, §15; talimat DOĞRULA 5) ────────────────────────────────────────────
QUOTED_IN_SRC = (
    # §7 D-1 ad sözleşmesi
    "TRUSTED_MDM_REFERENCE_CONSUMER", "MdmTrustedReferenceConsumer",
    "svc-manufacturing", "svc-supplychain", "svc-goal", "Diten.Manufacturing", "Diten.SupplyChain", "Diten.GOAL",
    # §3 / §14 ilkeler ve seçenek bölümü
    "TrustedReferenceConsumer", "TrustedReferenceConsumer:ProductMasterValidate",
    "TrustedReferenceConsumer:ProductMasterSearch", "TrustedReferenceConsumer:LegalEntityReference",
    # §12 / N-5 kodlar
    "SERVICE_TOKEN_INVALID", "SERVICE_CONSUMER_NOT_ALLOWED", "LEGAL_ENTITY_CONTEXT_REQUIRED",
    "LEGAL_ENTITY_CONTEXT_NOT_REFERENCEABLE", "LEGAL_ENTITY_SCOPE_FORBIDDEN",
    # §15 günlük
    "mdm.trusted-consumer.request", "Diten.MdmService.TrustedReferenceConsumer",
    # §10 rotalar ve N-1 iç yol önekleri
    "api/internal/v1/product-master", "api/internal/v1/legal-entities",
    "/api/internal/v1/product-master", "/api/internal/v1/legal-entities",
)
AUTHN_MUST = ("MapInboundClaims = false", "IncludeErrorDetails = false", "JwtValidationDefaults.ClockSkew",
              "OnChallenge", "OnForbidden", "OnTokenValidated", "HandleResponse()")
MIDDLEWARE_MUST_NOT = ('"X-Tenant-Id"', "TenantContext", "SetTenant(", '"Authorization"', "Headers.Authorization")
INTERNAL_MUST_NOT = ("HasPermission",)
GATE_ATTRIBUTE = "[TypeFilter(typeof(LegalEntityApprovalBackfillGateFilter))]"
COLLECTION_ATTRIBUTE = "[Collection(MdmHttpCollection.Name)]"   # MdmHttpHost.cs:442-445 (inceleme D4)   # LegalEntitiesController.cs:15 ile aynı
NEW_MEDIATR = re.compile(r"\bIRequest(?:Handler)?\s*<|\bINotification(?:Handler)?\b|:\s*IRequest\b")
PIPELINE_ORDER = ("app.UseAuthentication();", "TrustedReferenceConsumerAuthenticationMiddleware",
                  "app.UseTenantResolution();", "app.UseAuthorization();")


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
    extra_classes: tuple = field(default=())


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
CHILD: list = [None]            # the running child process (dotnet / openssl)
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


def cat_blob(rev: str, path: str) -> bytes | None:
    done = subprocess.run(["git", "-C", str(ROOT), "cat-file", "blob", f"{rev}:{path}"], cwd=ROOT,
                          capture_output=True, timeout=120, env=dict(os.environ, GIT_OPTIONAL_LOCKS="0"))
    return done.stdout if done.returncode == 0 else None


def blob_id(rev: str, path: str) -> str | None:
    code, out, _ = run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--quiet", f"{rev}:{path}"])
    return out.strip() if code == 0 and out.strip() else None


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


def child_env(extra: dict | None = None) -> dict:
    env = dict(os.environ)
    env["DITEN_TEST_MONGOD"] = MONGOD
    # ENABLED kipi dışında TrustedReferenceConsumer__* ortamdan gelmez (varsayılan Enabled=false ölçülür)
    for key in [k for k in env if k.startswith("TrustedReferenceConsumer__")]:
        del env[key]
    env.update(extra or {})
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
            entry = {"ad": el.get("testName", ""), "sonuç": el.get("outcome", "")}
            if entry["sonuç"] == "NotExecuted":
                texts = [(sub.text or "") for sub in el.iter() if sub.tag.rsplit("}", 1)[-1] in ("Message", "StdOut")]
                entry["ileti"] = " ".join(t.strip() for t in texts if t.strip())[:400]
            results.append(entry)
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


def class_rows(results: list, cls: str) -> list:
    return [r for r in results if short_name(r["ad"]).split(".")[0] == cls]


def trx_output_text(path: Path) -> str:
    """TRX'te yalnız çıktı öğelerinin metni (TRX_OUTPUT_TAGS); okunamayan TRX → ham metin (fail-closed)."""
    if not path.is_file():
        return ""
    try:
        return "\n".join((e.text or "") for e in ET.parse(str(path)).iter()
                         if e.tag.rsplit("}", 1)[-1] in TRX_OUTPUT_TAGS)
    except (ET.ParseError, OSError):
        return path.read_text(encoding="utf-8", errors="replace")


def start_marker_hits(log_text: str, trx: Path) -> list:
    """run_dotnet'in tek tarama kuralı (--self-check TRX kanıtı aynı işlevi ölçer): günlük aynen, TRX'te yalnız çıktı öğeleri
    (testName taranmaz)."""
    trx_text = trx_output_text(trx)
    return sorted(set(OWNED_MONGO.findall(log_text) + OWNED_MONGO.findall(trx_text))
                  | {m for m in STOP_MARKERS if m in log_text or m in trx_text})


def run_dotnet(label: str, argv_tail: list, trx_name: str, env_extra: dict | None = None,
               stop_on_mongo: bool = True) -> dict:
    """dotnet test <argv_tail> --logger trx → summary (no project-specific checks)."""
    trx = OUT_ABS / trx_name
    log = OUT_ABS / (trx_name[:-len(".trx")] + ".log")
    if trx.exists() or log.exists():
        raise Stop(2, f"DURUR — {rel(trx_name)} zaten var; her koşu yeni dosyaya yazar")
    argv = ["dotnet", "test", *argv_tail, "--logger", f"trx;LogFileName={trx}"]
    shown_env = ["DITEN_TEST_MONGOD=" + MONGOD] + [f"{k}=<{len(v)} karakter>" if k.endswith("Pem") else f"{k}={v}"
                                                   for k, v in sorted((env_extra or {}).items())]
    shown = [*shown_env, "dotnet", "test", *argv_tail, "--logger", f"trx;LogFileName={rel(trx_name)}"]
    emit(f"dotnet test ({label}) → {rel(trx_name)}")
    started = time.time()
    code = run_child(f"dotnet test ({label})", argv, child_env(env_extra), log, DOTNET_TIMEOUT, CHILD_GRACE)
    parsed = parse_trx(trx)
    text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
    mongo = start_marker_hits(text, trx)
    if mongo and stop_on_mongo:
        raise Stop(2, f"DURUR — {label}: koşu ölçüm değil ({', '.join(mongo)} · {rel(log.name)}); kendi mongod'u yok ya "
                      f"da hazırlık kapısı açılmadı ({GATE_NOT_OPEN})")
    results = parsed["tests"] if parsed else []
    failed = sorted({short_name(r["ad"]) for r in results if r["sonuç"] not in ("Passed", "NotExecuted")})
    summary = {
        "komut": shown,
        "dotnet_çıkış": code,
        "süre_sn": round(time.time() - started, 1),
        "trx": rel(trx_name) if trx.exists() else None,
        "günlük": rel(log.name),
        "trx_okundu": parsed is not None,
        "derleme_hatası": bool(BUILD_ERROR.search(text)),
        "owned_test_mongo": mongo,
        "toplam": len(results),
        "geçen": sum(1 for r in results if r["sonuç"] == "Passed"),
        "not_executed": sum(1 for r in results if r["sonuç"] == "NotExecuted"),
        "kalan": failed,
        "trx_sayaçları": parsed["counters"] if parsed else {},
        "testler": results,
    }
    emit(f"  {label}: dotnet çıkış {code} · {summary['geçen']} / {summary['toplam']} geçti · NotExecuted "
         f"{summary['not_executed']} · kalan: {', '.join(CODE_OF.get(n, n) for n in failed) or 'yok'}"
         + (" · DERLEME HATASI" if summary["derleme_hatası"] else "") + ("" if parsed else " · TRX yok"))
    return summary


def project_test(pkey: str, label: str, trx_name: str) -> dict:
    s = run_dotnet(label, [PROJECTS[pkey], "-c", "Debug", "--filter", FILTERS[pkey]], trx_name)
    s["proje"], s["süzgeç"] = PROJECTS[pkey], FILTERS[pkey]
    results = s["testler"]
    s["adlandırılmış"] = {c: {"test": n, "sonuç": outcome_of(results, n)} for c, (p, n, _) in TESTS.items() if p == pkey}
    classes = {}
    for cls in REQUIRED_CLASSES.get(pkey, ()):
        rows = class_rows(results, cls)
        classes[cls] = {"satır": len(rows), "yöntemler": sorted({short_name(r["ad"]).split(".", 1)[1] for r in rows}),
                        "hepsi_geçti": bool(rows) and all(r["sonuç"] == "Passed" for r in rows)}
    s["zorunlu_sınıflar"] = classes
    return s


def green(s: dict | None, base_total: int | None = None) -> bool:
    if not s or not s["trx_okundu"] or s["derleme_hatası"] or s["toplam"] == 0 or s["not_executed"] != 0:
        return False
    if s["owned_test_mongo"]:
        return False
    if base_total is not None and s["toplam"] != base_total:
        return False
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
            s["yeşil"] = green(s, base[p]["toplam"] if base else None)
            out[p] = s
            emit(f"  {label} {p}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'}")
    finally:
        write_json(f"{prefix}-summary.json", {"süzgeçler": FILTERS, "projeler": out,
                                              "yeşil": len(out) == len(PROJECTS) and all(s["yeşil"] for s in out.values())})
    return all(s["yeşil"] for s in out.values())


# ── sabotage plan ─────────────────────────────────────────────────────────────────────────────────────────────────
def plan_edits(sab: Sabotage, read=None) -> tuple:
    """Every anchor is checked before any byte is written: a missing anchor stops with nothing changed (exit 2)."""
    read = read or (lambda p: (ROOT / p).read_bytes())
    originals, texts, notes = {}, {}, []
    for e in sab.edits:
        if e.path not in texts:
            try:
                raw = read(e.path)
            except OSError:
                raw = None
            if raw is None:
                raise Stop(2, f"DURUR — çapa yok: sabotaj {sab.key}, {e.path} okunamadı")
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


def plan_problem(raw, tracked=None) -> str | None:
    """Shape of the plan; None when every sabotage is S1…S25 with min_edits…4 well-formed edits on its own files."""
    tracked = tracked or (lambda p: (ROOT / p).is_file() and git_code("ls-files", "--error-unmatch", "--", p) == 0)
    if not isinstance(raw, dict) or raw.get("wp") != WP or not isinstance(raw.get("sabotages"), list):
        return f"kök nesne {{\"wp\": \"{WP}\", \"sabotages\": [...]}} değil"
    keys = [s.get("key") if isinstance(s, dict) else None for s in raw["sabotages"]]
    if sorted(map(str, keys)) != sorted(SAB_BY_KEY) or len(keys) != len(SAB_BY_KEY):
        return f"anahtarlar tam S1…S{len(SAB_DEFS)} değil: {keys}"
    for s in raw["sabotages"]:
        d = SAB_BY_KEY[s["key"]]
        edits = s.get("edits")
        if not isinstance(edits, list) or not d.min_edits <= len(edits) <= MAX_EDITS:
            return f"{d.key}: düzenleme sayısı {d.min_edits}–{MAX_EDITS} değil"
        for e in edits:
            if not isinstance(e, dict) or not all(isinstance(e.get(k), str) for k in ("path", "anchor", "old", "new")):
                return f"{d.key}: düzenleme path / anchor / old / new metinleri değil"
            if e["path"] not in d.files:
                return f"{d.key}: {e['path']} bu sabotaja izinli dosya değil ({', '.join(f.rsplit('/', 1)[-1] for f in d.files)})"
            if not e["old"] or e["old"] == e["new"] or not e["anchor"].strip():
                return f"{d.key}: boş çapa / eski metin ya da eski = yeni"
            if e["anchor"].count("\n") + 1 > MAX_ANCHOR_LINES:
                return f"{d.key}: çapa {MAX_ANCHOR_LINES} satırdan uzun"
            if not tracked(e["path"]):
                return f"{d.key}: {e['path']} HEAD'de izlenen dosya değil"
        if d.must_old and not any(d.must_old in e["old"] for e in edits):
            return f"{d.key}: en az bir düzenlemenin eski metni {d.must_old!r} içermeli (kule tanımı)"
    return None


def to_sabotage(d: SabDef, s: dict) -> Sabotage:
    return Sabotage(d.key, d.what, str(s.get("note", "")),
                    tuple(Edit(e["path"], e["anchor"], e["old"], e["new"]) for e in s["edits"]),
                    d.projects, d.expected, d.acs, d.extra_classes)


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
            sab = to_sabotage(d, by_key[d.key])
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
    # Sınıf kuralı (mdm_0220_dl1_accept.py v1.8 emsali): fazladan kırmızı yalnız adı verilen testlerin sınıflarında, bu
    # WP'nin yeni (denetim dışı) sınıflarında ya da kule tanımının adlandırdığı ek sınıfta; var olan ya da denetim sınıfında
    # adı verilmeyen kırmızı → tutmadı.
    expected_classes = sorted({n.split(".")[0] for n in expected})
    allowed_classes = set(expected_classes) | (NEW_CLASSES - CONTROL_CLASSES) | set(sab.extra_classes)
    extra = sorted(set(seen) - set(expected))
    escaped = [n for n in extra if n.split(".")[0] not in allowed_classes]
    control = TESTS[CONTROL[pkey]][1]
    control_outcome = outcome_of(result["testler"], control)
    held = bool(valid and expected and not missing and not escaped and control_outcome == "Passed")
    entry.update({
        "trx": result["trx"], "günlük": result["günlük"], "dotnet_çıkış": result["dotnet_çıkış"],
        "derleme_hatası": result["derleme_hatası"], "trx_okundu": result["trx_okundu"],
        "geçen": result["geçen"], "toplam": result["toplam"], "taban_toplamı": base_total,
        "beklenen_testler": expected, "görülen_testler": seen,
        "eksik": missing, "fazladan_kırmızı": extra,
        "sınıf_kuralı": {"adı_verilen_sınıflar": expected_classes,
                         "izinli_ek_sınıflar": sorted((NEW_CLASSES - CONTROL_CLASSES) | set(sab.extra_classes)),
                         "sınıf_dışı_kırmızı": escaped},
        "denetim_testi": {"test": control, "sonuç": control_outcome,
                          "ölçüt": "sabotajdan etkilenmeyen, aynı mongod'u kullanan test Passed; değilse sabotaj tutmadı"},
        "tuttu": held,
    })
    if not valid:
        entry["not"] = "derleme hatası, TRX'siz koşu ya da toplam taban toplamından farklı — kırmızı sayılmaz"
    elif control_outcome != "Passed":
        entry["not"] = "denetim testi Passed değil — koşu ölçüm değil, sabotaj ölçülmedi"
    elif escaped:
        entry["not"] = "kırmızı, adı verilen testlerin sınıfları ve izinli ek sınıflar dışına taştı — sabotaj tutmadı"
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
            "kaynak": f"{PROMPT} Sabotajlar S1…S25 · paket §18 satır 477–500 (S1…S24) + kule S25 (MDM-0220-DL1 kapısı) · "
                      f"düzenlemeler {PLAN}",
            "süzgeç": FILTER,
            "ölçüt": "adı verilen testler Failed kümesinde; toplam = taban toplamı; proje denetim testi Passed; sınıf "
                     "kuralı: fazladan kırmızı yalnız adı verilen testlerin sınıflarında, bu WP'nin yeni sınıflarında ya da "
                     "kule tanımının ek sınıfında (S7 → ProductMasterS4HttpTests); derleme hatası kırmızı sayılmaz",
            "kule_okuması": "her düzenleme kule_tanımı ile yan yana okunur; tanımı gerçekleştirmeyen düzenleme AC-16'yı "
                            "kaldırır (talimat kabul adımı; betik ölçmez)",
            "ölçülen": sum(1 for e in entries if "tuttu" in e), "tanımlı": len(SAB_DEFS),
            "hepsi_tuttu": len(entries) == len(SAB_DEFS) and all(e.get("tuttu") for e in entries),
            "sabotajlar": entries,
        })


# ── ENABLED kipi (AC-10) ──────────────────────────────────────────────────────────────────────────────────────────
def enabled_public_key() -> str:
    """RSA 2048 anahtar bellekte üretilir; özel anahtar diske yazılmaz, yalnız açık anahtar PEM'i döner."""
    openssl = shutil.which("openssl")
    if openssl is None:
        raise Stop(5, "kullanım — openssl yok (ENABLED kipi anahtarı üretilemez)")
    try:
        private = subprocess.run([openssl, "genpkey", "-algorithm", "RSA", "-pkeyopt", "rsa_keygen_bits:2048"],
                                 capture_output=True, timeout=120)
        if private.returncode != 0 or b"PRIVATE KEY" not in private.stdout:
            raise Stop(2, f"DURUR — openssl genpkey çıkış {private.returncode}")
        public = subprocess.run([openssl, "pkey", "-pubout"], input=private.stdout, capture_output=True, timeout=120)
    except (OSError, subprocess.TimeoutExpired) as exc:
        raise Stop(2, f"DURUR — openssl başlatılamadı ({type(exc).__name__})")
    pem = public.stdout.decode("ascii", "replace")
    if public.returncode != 0 or "BEGIN PUBLIC KEY" not in pem or "PRIVATE" in pem:
        raise Stop(2, f"DURUR — openssl pkey -pubout çıkış {public.returncode}")
    return pem


def enabled_step() -> None:
    out = {"sınıflar": list(ENABLED_CLASSES), "süzgeç": ENABLED_FILTER, "projeler": {}}
    STATE["enabled"] = out
    try:
        pem = enabled_public_key()
        write_text("enabled-public-key.pem", pem)
        env = {"TrustedReferenceConsumer__Enabled": "true", "TrustedReferenceConsumer__Issuer": ENABLED_ISSUER,
               "TrustedReferenceConsumer__CurrentKeyId": ENABLED_KEY_ID, "TrustedReferenceConsumer__CurrentPublicKeyPem": pem}
        out["ortam"] = {k: (rel("enabled-public-key.pem") if k.endswith("Pem") else v) for k, v in env.items()}
        for p in ("app", "api"):
            load = load_gate(f"ENABLED kipi {p}")
            s = run_dotnet(f"ENABLED kipi {p}", [PROJECTS[p], "-c", "Debug", "--filter", ENABLED_FILTER],
                           f"enabled-{p}.trx", env_extra=env)
            s["yük_1dk"] = round(load, 2)
            final = (STATE.get("final") or {}).get(p) or {"testler": []}
            want = sum(len(class_rows(final["testler"], c)) for c in ENABLED_CLASSES)
            rows = {c: len(class_rows(s["testler"], c)) for c in ENABLED_CLASSES}
            s["sınıf_satırları"] = rows
            s["son_koşudaki_satır"] = want
            s["yeşil"] = bool(s["trx_okundu"] and not s["derleme_hatası"] and s["dotnet_çıkış"] == 0 and not s["kalan"]
                              and s["not_executed"] == 0 and s["toplam"] > 0 and s["toplam"] == want
                              and not s["owned_test_mongo"])
            out["projeler"][p] = s
            emit(f"  ENABLED kipi {p}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'} · {s['toplam']} satır (son koşuda {want})")
    finally:
        out["geçti"] = len(out["projeler"]) == 2 and all(s["yeşil"] for s in out["projeler"].values())
        write_json("enabled-summary.json", {
            "başlık": "ENABLED kipi — paket AC-10'un üç var olan sınıfı Enabled=true barındırıcıda, değişmeden",
            "anahtar": "openssl ile bellekte üretilen RSA 2048; özel anahtar diske yazılmadı; açık anahtar artefaktta",
            **out})


# ── TAM SÜİT (AC-13 "MDM test takımı yeşil") ───────────────────────────────────────────────────────────────────────
def platform_release_build() -> dict:
    load = load_gate("TAM SÜİT Platform Release derlemesi")
    log = OUT_ABS / "build-platform-release.log"
    if log.exists():
        raise Stop(2, f"DURUR — {rel('build-platform-release.log')} zaten var")
    argv = ["dotnet", "build", PLATFORM_API, "-c", "Release"]
    emit(f"dotnet build (Platform API, Release) → {rel('build-platform-release.log')}")
    started = time.time()
    code = run_child("dotnet build (Platform Release)", argv, child_env(), log, DOTNET_TIMEOUT, CHILD_GRACE)
    text = log.read_text(encoding="utf-8", errors="replace")
    build = {"komut": argv, "çıkış": code, "süre_sn": round(time.time() - started, 1), "yük_1dk": round(load, 2),
             "günlük": rel("build-platform-release.log"), "derleme_hatası": bool(BUILD_ERROR.search(text)),
             "dll": PLATFORM_API_DLL, "dll_var": (ROOT / PLATFORM_API_DLL).is_file()}
    build["geçti"] = code == 0 and not build["derleme_hatası"] and build["dll_var"]
    emit(f"  Platform Release derlemesi: çıkış {code} · {'GEÇTİ' if build['geçti'] else 'KALDI'}")
    return build


def full_project(pkey: str) -> dict:
    load = load_gate(f"TAM SÜİT {pkey}")
    s = run_dotnet(f"tam süit {pkey}", [PROJECTS[pkey], "-c", "Release"], f"full-{pkey}.trx", stop_on_mongo=False)
    s["yük_1dk"] = round(load, 2)
    s["proje"], s["süzgeç"], s["yapılandırma"] = PROJECTS[pkey], None, "Release"
    judged = []
    for r in (r for r in s["testler"] if r["sonuç"] == "NotExecuted"):
        reason = ALLOWED_SKIPS.get(short_name(r["ad"]))
        judged.append({"test": r["ad"], "ileti": r.get("ileti", ""), "izinli_neden_kodu": reason,
                       "izinli": bool(reason and reason in r.get("ileti", ""))})
    s["atlamalar"] = judged
    s["adlandırılmış"] = {c: {"test": n, "sonuç": outcome_of(s["testler"], n)} for c, (p, n, _) in TESTS.items() if p == pkey}
    s["asgari_toplam"] = FULL_MIN_TOTAL[pkey]
    s["yeşil"] = bool(s["trx_okundu"] and not s["derleme_hatası"] and s["dotnet_çıkış"] == 0
                      and s["toplam"] >= FULL_MIN_TOTAL[pkey] and not s["kalan"] and not s["owned_test_mongo"]
                      and all(j["izinli"] for j in judged)
                      and all(v["sonuç"] == "Passed" for v in s["adlandırılmış"].values()))
    emit(f"  tam süit {pkey}: {'YEŞİL' if s['yeşil'] else 'KIRMIZI'} · {s['toplam']} (asgari {FULL_MIN_TOTAL[pkey]}) · "
         f"atlama {len(judged)} (izinsiz {sum(1 for j in judged if not j['izinli'])})")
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
            if not s["yeşil"] and s["owned_test_mongo"]:
                raise Stop(2, f"DURUR — koşu ölçüm değil (tam süit {p}: {', '.join(s['owned_test_mongo'])})")
            if s.get("trx"):
                name = f"known-failures-full-{p}.txt"
                argv = [sys.executable, "scripts/known_failures.py", "check", s["trx"], "--suite", SUITES[p]]
                code, so, se = run(argv, timeout=600)
                write_text(name, so + (("\n--- stderr ---\n" + se) if se else ""))
                out["known_failures"][p] = {"komut": ["python3", *argv[1:]], "çıkış": code, "çıktı": rel(name)}
                emit(f"known_failures (tam süit) {SUITES[p]}: çıkış {code}")
    finally:
        out["geçti"] = bool(out["derleme"] and out["derleme"]["geçti"]
                            and len(out["projeler"]) == len(FULL_PROJECTS)
                            and all(s["yeşil"] for s in out["projeler"].values())
                            and len(out["known_failures"]) == len(FULL_PROJECTS)
                            and all(v["çıkış"] == 0 for v in out["known_failures"].values()))
        write_json("full-suite-summary.json", {
            "başlık": "TAM SÜİT — Diten.MdmService.Application.Tests ve Diten.MdmService.Api.Tests, süzgeçsiz, -c Release",
            "asgari_toplam_kaynağı": "docs/records/audits/2026-11/mdm-0220-dl1/accept-run-2/full-suite-summary.json "
                                     "(app 3114, api 1274; alt sınır)",
            "izinli_atlamalar": ALLOWED_SKIPS, **out})


# ── scope (KAPSAM) ────────────────────────────────────────────────────────────────────────────────────────────────
def allowed(path: str) -> bool:
    return path in ALLOWED_FILES or path.startswith(ALLOWED_PREFIXES)


def approval_rows(base: str) -> list:
    data = cat_blob(base, APPROVALS)
    if data is None:
        return []
    rows = []
    for n, line in enumerate(data.decode("utf-8", "replace").split("\n"), start=1):
        cells = line.split("\t")
        if len(cells) >= 3 and cells[0] == PACK and cells[1] == PACK_SHA256 and cells[2] == "approve":
            rows.append(n)
    return rows


def scope_step(base_arg: str) -> None:
    # Taban talimatın Expected HEAD'idir (--base, zorunlu) = bu betiği taşıyan kule commit'i; betik tabanı türetmez.
    head = git("rev-parse", "HEAD").strip()
    code, out, _ = run(["git", "-C", str(ROOT), "rev-parse", "--verify", "--quiet", f"{base_arg}^{{commit}}"])
    base = out.strip() if code == 0 else ""
    base_is_ancestor = bool(base) and git_code("merge-base", "--is-ancestor", base, "HEAD") == 0
    merges = [l for l in git("rev-list", "--merges", f"{base}..HEAD").splitlines() if l] if base_is_ancestor else []
    base_ok = base_is_ancestor and base != head and not merges
    names, status, commits = [], {}, []
    script_blob_base = script_blob_head = None
    pack_ok, prompt_at_base, approvals, decision_ok = False, False, [], False
    if base_is_ancestor and base != head:
        for l in git("diff", "--no-renames", "--name-status", base, "HEAD").splitlines():
            parts = l.split("\t")
            if len(parts) >= 2:
                status[parts[-1]] = parts[0][:1]
                names.append(parts[-1])
        commits = [l for l in git("log", "--format=%H %s", f"{base}..HEAD").splitlines() if l]
    if base:
        script_blob_base, script_blob_head = blob_id(base, SCRIPT), blob_id("HEAD", SCRIPT)
        pack_base = cat_blob(base, PACK)
        pack_ok = (pack_base is not None and sha256(pack_base) == PACK_SHA256
                   and (ROOT / PACK).is_file() and sha256((ROOT / PACK).read_bytes()) == PACK_SHA256)
        prompt_at_base = cat_blob(base, PROMPT) is not None
        approvals = approval_rows(base)
        decision = cat_blob(base, OWNER_DECISION)
        decision_ok = decision is not None and bool(OWNER_DECISION_MARK.search(decision.decode("utf-8", "replace")))
    script_same = script_blob_base is not None and script_blob_base == script_blob_head
    outside = [p for p in names if not allowed(p)]
    deleted = [p for p in names if status.get(p) == "D"]
    wrong_kind = sorted([p for p in NEW_FILES if p in status and status[p] != "A"]
                        + [p for p in MODIFIED_FILES if p in status and status[p] != "M"]
                        + [p for p in names if p.startswith(EVIDENCE_PREFIX) and status.get(p) != "A"]
                        + [p for p in names if p.startswith(TESTS_PREFIX) and p not in NEW_TESTS])
    missing = [p for p in ALLOWED_FILES if p not in status]
    protected = [p for p in PROTECTED_UNCHANGED if p in status]
    plan_in_diff = status.get(PLAN) == "A"
    ok = (base_ok and not outside and not deleted and not wrong_kind and not missing and not protected and plan_in_diff
          and script_same and prompt_at_base and pack_ok and bool(approvals) and decision_ok)
    scope = {
        "head": head, "base_argümanı": base_arg, "taban": base or None,
        "taban_kuralı": "--base = talimatın Expected HEAD'i (kule commit'i); HEAD'in atası, HEAD'den farklı; taban..HEAD'de "
                        "birleştirme yok",
        "taban_head_atası": base_is_ancestor, "taban_head_farklı": bool(base) and base != head, "birleştirmeler": merges,
        "diff_seçeneği": "--no-renames", "commitler": commits, "değişen_yollar": {p: status[p] for p in names},
        "izinli": {"yeni_dosyalar_A": list(NEW_FILES), "değişen_dosyalar_M": list(MODIFIED_FILES),
                   "önekler_A": list(ALLOWED_PREFIXES)},
        "izinli_dışı": outside, "silinen": deleted, "yanlış_tür": wrong_kind, "eksik_izinli_dosya": missing,
        "korunan": list(PROTECTED_UNCHANGED), "korunan_değişen": protected,
        "ac10_dosyaları_farksız": {p: p not in status for p in AC10_FILES},
        "bilinen_kesişim_MDM_0220_FU01_DL1": {"dosyalar": list(KNOWN_OVERLAP), "not": "bilgi; birleştirmede sonra giren çözer"},
        "sabotaj_planı_farkta": plan_in_diff,
        "betik_blob": {"taban": script_blob_base, "head": script_blob_head, "aynı": script_same},
        "talimat_tabanda": prompt_at_base,
        "paket_sha256": {"beklenen": PACK_SHA256, "tabanda_ve_headde": pack_ok},
        "onay_satırları_tabanda": {"dosya": APPROVALS, "satırlar": approvals,
                                   "kural": "aynı satırda paket yolu, 910a0f92… ve approve"},
        "sahip_kararı_tabanda": {"dosya": OWNER_DECISION, "madde_13": decision_ok},
        "geçti": ok,
    }
    STATE["scope"] = scope
    write_json("diff-scope.json", scope)
    emit(f"kapsam: taban {base[:12] or 'YOK'} · {len(names)} yol · izinli dışı {len(outside)} · silinen {len(deleted)} · "
         f"yanlış tür {len(wrong_kind)} · eksik {len(missing)} · korunan değişen {len(protected)} · onay satırı "
         f"{len(approvals)} · sahip kararı {decision_ok} · {'TUTTU' if ok else 'TUTMADI'}")


# ── static ────────────────────────────────────────────────────────────────────────────────────────────────────────
def grep_count(needle: str, *paths: str) -> int:
    code, out, _ = run(["git", "-C", str(ROOT), "grep", "-nF", "-e", needle, "--", *paths])
    return len([l for l in out.splitlines() if l]) if code == 0 else 0


def read_head(path: str) -> str:
    p = ROOT / path
    return p.read_text(encoding="utf-8", errors="replace") if p.is_file() else ""


def csproj_check(base: str | None) -> dict:
    """B1: Infrastructure.csproj farkı — silinen satır yok; eklenenler yalnız izinli başvurular ve en çok bir <ItemGroup>
    sarmalı; iki zorunlu başvuru eklenmiş."""
    if not base:
        return {"geçti": False, "not": "taban yok"}
    diff = git("diff", "--no-renames", "-U0", base, "HEAD", "--", INFRA_CSPROJ)
    removed = [l[1:].strip() for l in diff.splitlines() if l.startswith("-") and not l.startswith("---")]
    added = [l[1:].strip() for l in diff.splitlines() if l.startswith("+") and not l.startswith("+++")]
    added = [l for l in added if l]
    allowed = set(CSPROJ_REQUIRED_ADDS) | set(CSPROJ_OPTIONAL_ADDS)
    wrappers = {"<ItemGroup>": added.count("<ItemGroup>"), "</ItemGroup>": added.count("</ItemGroup>")}
    other = [l for l in added if l not in allowed and l not in wrappers]
    missing = [l for l in CSPROJ_REQUIRED_ADDS if l not in added]
    dup = [l for l in allowed if added.count(l) > 1]
    ok = (not removed and not other and not missing and not dup and wrappers["<ItemGroup>"] <= 1
          and wrappers["<ItemGroup>"] == wrappers["</ItemGroup>"])
    return {"silinen": removed, "eklenen": added, "izinsiz_eklenen": other, "eksik_zorunlu": missing, "yinelenen": dup,
            "itemgroup_sarmalı": wrappers, "geçti": ok}


def static_step() -> None:
    src = f"{MDM}/src"
    checks = {}
    checks["Infrastructure.csproj yalnız izinli başvurular eklendi (inceleme B1, kule eki)"] = csproj_check(
        (STATE.get("scope") or {}).get("taban"))
    for path in (HTTP_T, COMP_T):
        checks[f"{path.rsplit('/', 1)[-1]}: [Collection(MdmHttpCollection.Name)] (inceleme D4)"] = {
            "geçti": COLLECTION_ATTRIBUTE in read_head(path)}
    checks[f"{HTTP_T.rsplit('/', 1)[-1]}: {GATE_NOT_OPEN} belirteci (talimat P-12)"] = {
        "geçti": f'"{GATE_NOT_OPEN}' in read_head(HTTP_T)}
    for needle in QUOTED_IN_SRC:
        n = grep_count(f'"{needle}"', src)
        checks[f"src: {needle}"] = {"aranan": f'"{needle}"', "satır": n, "geçti": n > 0}
    authn = read_head(AUTHN)
    for needle in AUTHN_MUST:
        checks[f"şema: {needle}"] = {"dosya": AUTHN, "geçti": needle in authn}
    mw = read_head(MIDDLEWARE)
    for needle in MIDDLEWARE_MUST_NOT:
        checks[f"iç yol adımı okumaz: {needle}"] = {"dosya": MIDDLEWARE, "geçti": bool(mw) and needle not in mw}
    for path in (INT_PM, INT_LE):
        text = read_head(path)
        for needle in INTERNAL_MUST_NOT:
            checks[f"{path.rsplit('/', 1)[-1]}: {needle} yok"] = {"geçti": bool(text) and needle not in text}
    checks["InternalLegalEntitiesController.cs: hazırlık kapısı özniteliği (MDM-0220-DL1)"] = {
        "aranan": GATE_ATTRIBUTE, "geçti": GATE_ATTRIBUTE in read_head(INT_LE)}
    checks["InternalProductMasterController.cs: hazırlık kapısı yok (ürün okuması, karar 05 'diğer uçlar etkilenmez')"] = {
        "geçti": bool(read_head(INT_PM)) and "LegalEntityApprovalBackfillGateFilter" not in read_head(INT_PM)}
    n = grep_count('"Permission:TrustedReferenceConsumer', src)
    checks["src: Permission: önekli iç ilke yok"] = {"satır": n, "geçti": n == 0}
    prog = read_head(PROGRAM)
    at = [prog.find(x) for x in PIPELINE_ORDER]
    checks["Program.cs hat sırası (K-5, N-1)"] = {"sıra": list(PIPELINE_ORDER), "konumlar": at,
                                                  "geçti": all(i >= 0 for i in at) and at == sorted(at)}
    checks["Program.cs özellik sağlayıcısı kayıtlı (K-10)"] = {
        "geçti": "TrustedReferenceConsumerControllerFeatureProvider" in prog and "ConfigureApplicationPartManager" in prog}
    try:
        section = json.loads(read_head(APPSETTINGS) or "null").get("TrustedReferenceConsumer")
    except (json.JSONDecodeError, AttributeError):
        section = "okunamadı"
    checks["appsettings.json TrustedReferenceConsumer = {\"Enabled\": false}"] = {"değer": section,
                                                                                  "geçti": section == {"Enabled": False}}
    base = (STATE.get("scope") or {}).get("taban")
    added = []
    if base:
        diff = git("diff", "--no-renames", "-U0", base, "HEAD", "--", src)
        added = [l[1:] for l in diff.splitlines() if l.startswith("+") and not l.startswith("+++")]
    hits = [l.strip()[:120] for l in added if NEW_MEDIATR.search(l)]
    checks["src eklenen satırlarda yeni MediatR tipi yok (AC-14, K-11)"] = {"bulunan": hits,
                                                                            "geçti": bool(base) and not hits}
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
        out[p] = {"komut": ["python3", *argv[1:]], "suite": suite, "çıkış": code, "çıktı": rel(name)}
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


def scope_part(key: str) -> tuple:
    sc = STATE.get("scope")
    if not sc:
        return False, False, []
    if key == "ac10":
        ok = all(sc["ac10_dosyaları_farksız"].values())
        return True, ok, [{"artefakt": rel("diff-scope.json"), "satır": "ac10_dosyaları_farksız"}]
    return True, bool(sc["geçti"]), [{"artefakt": rel("diff-scope.json"), "satır": "geçti"}]


def enabled_part() -> tuple:
    en = STATE.get("enabled")
    measured = bool(en and len(en["projeler"]) == 2)
    return measured, bool(measured and en["geçti"]), [{"artefakt": rel("enabled-summary.json"), "satır": "geçti"}]


def project_part(pkey: str) -> tuple:
    measured = runs_measured((pkey,))
    ok = measured and all(STATE[k][pkey]["yeşil"] for k, _ in RUNS)
    return measured, ok, [{"artefakt": rel(f"{prefix}-{pkey}.trx"), "özet": rel(f"{prefix}-summary.json")}
                          for _, prefix in RUNS]


def full_part() -> tuple:
    full = STATE.get("full")
    measured = bool(full and full.get("derleme") is not None)
    return measured, bool(full and full["geçti"]), [{"artefakt": rel("full-suite-summary.json"), "satır": "geçti"}]


def ac16_entry() -> dict:
    entries = STATE.get("sabotage")
    measured = entries is not None and "clean_at_end" in STATE
    ok = bool(measured and len(entries) == len(SAB_DEFS) and all(e.get("tuttu") for e in entries)
              and STATE["clean_at_end"] == [])
    m2, ok2, ev2 = tests_part(tuple(c for c in TESTS))
    return {"ölçüt": "S1…S25 her biri adlı testte kırmızı, sınıf kuralı tuttu, geri alınca bayt eşit ve son koşu yeşil; "
                     "sonda git status yalnız --out-dir",
            "sonuç": verdict_of(measured and m2, ok and ok2),
            "kanıt": [{"artefakt": rel("sabotage-summary.json"), "satır": "hepsi_tuttu"},
                      {"artefakt": rel("summary.json"), "satır": "git_status_out_dir_dışı_sonda"}] + ev2,
            "kule_okuması": "betiğin 'geçti'si yeterli değil: kule anchors.json ve sabotage-summary.json'daki her "
                            "düzenlemeyi kule_tanımı ile yan yana okur; tanımı gerçekleştirmeyen düzenleme AC-16'yı kaldırır"}


def ac_table() -> dict:
    names = ("src: TRUSTED_MDM", "src: MdmTrusted", "src: svc-", "src: Diten.")
    return {
        "AC-1": ac_entry("AC-1", "Preparation kiracıda validate ve bulk-read 200, cevap kullanıcı ucuyla bayt düzeyinde aynı "
                                 "(correlationId hariç)", ("H1",)),
        "AC-2": ac_entry("AC-2", "stockable-items İstemci 3 ile 200, İstemci 1 / 2 ile 403 SERVICE_CONSUMER_NOT_ALLOWED; "
                                 "S2 kırmızı", ("H2", "H3")),
        "AC-3": ac_entry("AC-3", "lookup-validation İstemci 1 / 2 ile etkin için 200, bilinmeyen / pasif / başka kiracı 404, "
                                 "İstemci 3 ile 403; kule eki (MDM-0220-DL1 kapısı): kapı kapalıyken 503 "
                                 "LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING; S25 kırmızı", ("H4", "H24"), (),
                         static_part(("InternalLegalEntitiesController.cs: hazırlık", "InternalProductMasterController.cs: hazırlık"))),
        "AC-4": ac_entry("AC-4", "§13'teki her jeton kusuru 401 SERVICE_TOKEN_INVALID, sorgu çalışmaz; S1, S11, S12, S13, "
                                 "S18, S19 kırmızı", ("H5", "K1", "K2", "K3", "K4", "K5", "K6", "K7")),
        "AC-5": ac_entry("AC-5", "izin listesi dışı servis ve doğru ad + yanlış sub 403 SERVICE_CONSUMER_NOT_ALLOWED; izin "
                                 "listesi K-7 ile birebir, sub sabitleri yeniden hesaplanır; S2, S3 kırmızı",
                         ("H6", "H7", "L1", "L2"), (), static_part(names)),
        "AC-6": ac_entry("AC-6", "A jetonu + X-Tenant-Id B → 400 Tenant mismatch, B verisi yok; başlıksız istek jetonun "
                                 "kiracısı; işleyici kiracı eşitliği; S4, S5 kırmızı", ("H8", "H9", "Z1")),
        "AC-7": ac_entry("AC-7", "başka kiracının ve var olmayan tüzel kişi aynı 404; başlık yok / bozuk / çift 400; S8 "
                                 "kırmızı", ("H10", "H11")),
        "AC-8": ac_entry("AC-8", "Enforced kiracıda kalem dışı ürün okumaları 403 LEGAL_ENTITY_SCOPE_FORBIDDEN, yalnız kalem "
                                 "okumaları kullanıcı yoluyla aynı, Platform çağrı sayısı 0; S9 kırmızı", ("H12", "H13")),
        "AC-9": ac_entry("AC-9", "kullanıcı jetonu dört iç uçta 401; servis jetonu kullanıcı uçlarında 401; işleyici "
                                 "kullanıcı kimliğini reddeder; S6, S7 kırmızı", ("H14", "H15", "Z2")),
        "AC-10": ac_entry("AC-10", "kullanıcı yolu değişmez: altı dosyanın farkı boş; ProductMasterS4HttpTests, "
                                   "LegalEntitiesControllerPermissionTests, TrustedLegalEntityScopeDelegatedTokenForwardingTests "
                                   "değişmeden yeşil — varsayılan (Enabled=false) koşuda ve ENABLED kipinde; başlık iki kipte "
                                   "yok sayılır; S10 kırmızı",
                          ("H16",), (("api", S4), ("app", LEP), ("app", FWD)), scope_part("ac10"), enabled_part()),
        "AC-11": ac_entry("AC-11", "Enabled=false iken dört iç rota 404, başlıksız 400 Missing Tenant; Enabled=true + eksik / "
                                   "özel / < 2048 bit anahtar açılışı adlı hatayla durdurur; S14 kırmızı", ("H17", "C5")),
        "AC-12": ac_entry("AC-12", "iç ürün uçlarında 64 KB üstü 413 RequestTooLarge, bozuk gövde sözleşmenin 400'ü — "
                                   "kullanıcı ucuyla aynı", ("H18",)),
        "AC-13": ac_entry("AC-13", "JwtClockSkewGuardTests, TenantContradictionSiteGuardTests (değişmeden), "
                                   "Mod0290Fu04ProductMasterRouteCoverageTests yeşil; MDM test takımı yeşil (TAM SÜİT)", (),
                          (), project_part("arch"), project_part("gw"), full_part(), scope_part("geçti")),
        "AC-14": ac_entry("AC-14", "cshtml, JS, resx, manifest, izin anahtarı değişikliği yok (KAPSAM); yeni MediatR tipi yok "
                                   "(STATİK)", (), (), static_part(("src eklenen satırlarda",)), scope_part("geçti")),
        "AC-15": ac_entry("AC-15", "her durum sınıfı (2xx, 400, 401, 403, 404, 413, 500) tam bir mdm.trusted-consumer.request "
                                   "satırı; jeton ve gövde 0 kez; S15 kırmızı", ("H19", "H20"), (),
                          static_part(("src: mdm.trusted-consumer.request", "src: Diten.MdmService.TrustedReferenceConsumer",
                                       "iç yol adımı okumaz"))),
        "AC-16": ac16_entry(),
        "AC-20": ac_entry("AC-20", "Enabled=false DI'da yeni tip yok, seçici Platform istemcisine çözülür, şema bilinmez, "
                                   "iki denetleyici özellikte yok, sağlayıcı listede, iç rota yok; Enabled=true'da iki denetleyici "
                                   "ve dört rota; S20, S21 kırmızı", ("C1", "C2", "C3")),
        "AC-21": ac_entry("AC-21", "üç ilke çözülür, şemalar tam [MdmTrustedReferenceConsumer], gereksinimler Deny + "
                                   "TrustedReferenceConsumerRequirement, PermissionRequirement yok; platform_admin jetonu 401; "
                                   "S16, S17 kırmızı", ("C4", "H21"), (), static_part(("src: Permission:",))),
        "AC-22": ac_entry("AC-22", "CompositionRootGuardTests değişmeden ve Enabled=false varsayılanıyla yeşil; S22 kırmızı",
                          ("R1", "R2"), (("app", R),), scope_part("geçti")),
        "AC-23": ac_entry("AC-23", "WWW-Authenticate tam 'Bearer' / 'Bearer error=\"invalid_token\"', error_description / "
                                   "error_uri yok, gövde yalnız code + correlationId; ret nedenleri gövdede ve günlükte; S23, "
                                   "S24 kırmızı", ("H22", "H23"), (), static_part(("şema:",))),
    }


# ── main ──────────────────────────────────────────────────────────────────────────────────────────────────────────
def usage_problem(out: str, base: str) -> str | None:
    if not re.fullmatch(r"[0-9a-f]{40}", base or ""):
        return "--base talimatın Expected HEAD'i olmalı (40 küçük onaltılık hane)"
    if (not out or out.startswith("/") or "\\" in out or posixpath.normpath(out) != out or ".." in out.split("/")
            or not out.startswith(EVIDENCE_PREFIX) or out.rstrip("/") == EVIDENCE_PREFIX.rstrip("/")
            or out in (PLAN, DISCOVERY)):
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
    uncovered = filter_gaps()
    if uncovered:
        return "süzgeç şu sınıfları seçmiyor: " + ", ".join(uncovered)
    if os.environ.get("DITEN_TEST_MONGOD") not in (None, "", MONGOD):
        return f"DITEN_TEST_MONGOD {MONGOD} değil"
    if shutil.which("dotnet") is None:
        return "dotnet bulunamadı"
    if shutil.which("openssl") is None:
        return "openssl bulunamadı (ENABLED kipi anahtarı)"
    if not os.access(MONGOD, os.X_OK):
        return f"{MONGOD} yok ya da çalıştırılamıyor"
    return None


def filter_gaps() -> list:
    needed = {(p, n.split(".")[0]) for p, n, _ in TESTS.values()} | {(p, c) for p, cs in REQUIRED_CLASSES.items() for c in cs}
    return sorted(f"{p}:{c}" for p, c in needed if f"FullyQualifiedName~.{c}." not in FILTERS[p].split("|"))


# Paket §18 sabotaj tablosundaki adlı testler (self-check paket metnini okur ve SAB_DEFS ile karşılaştırır)
PACK_SAB_ROW = re.compile(r"^\| (\d+) \| .+ \| (.+) \|$")
PACK_TEST_REF = re.compile(r"`(?:([A-Za-z0-9]+Tests)\.|\.\.\.)([A-Za-z0-9_]+)`")


def pack_sabotage_names(text: str) -> dict:
    """{n: {Sınıf.Yöntem, …}} — paket §18 'Sabotajlar' tablosu (satır başı '| n |'); '...Yöntem' önceki sınıfa aittir."""
    out, in_table = {}, False
    for line in text.split("\n"):
        if line.startswith("**Sabotajlar**"):
            in_table = True
            continue
        if in_table and line.startswith("## "):
            break
        m = PACK_SAB_ROW.match(line) if in_table else None
        if not m:
            continue
        names, cls = set(), None
        for c, meth in PACK_TEST_REF.findall(m.group(2)):
            cls = c or cls
            if cls:
                names.add(f"{cls}.{meth}")
        out[int(m.group(1))] = names
    return out


def trx_scan_proof() -> list:
    """TRX bulgusu sabotaj kanıtı: start_marker_hits iki TRX'i ayırmalı — (1) testName'i belirteç taşıyan Passed sonuç →
    eşleşme YOK; (2) Message'ı belirteç taşıyan Failed sonuç → eşleşme VAR; (3) Message'da FU08_GATE_NOT_OPEN → VAR;
    (4) okunamayan TRX ham metinle taranır → VAR. Ayrıca TRX_PROOF_FILE (accept-run-2 full-app.trx) eşleşme vermez."""
    problems = []
    ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"
    head = f'<?xml version="1.0" encoding="utf-8"?><TestRun xmlns="{ns}"><Results>'
    cases = (
        ("passed-testName", [],
         head + '<UnitTestResult testName="MdmOwnedMongoGuardTests.Guard(expected: &quot;OWNED_TEST_MONGO_UNAVAILABLE'
                '&quot;)" outcome="Passed"></UnitTestResult></Results></TestRun>'),
        ("failed-Message", ["OWNED_TEST_MONGO_UNAVAILABLE"],
         head + '<UnitTestResult testName="TrustedReferenceConsumerHttpTests.X" outcome="Failed"><Output><ErrorInfo>'
                '<Message>OWNED_TEST_MONGO_UNAVAILABLE: the test mongod did not start</Message></ErrorInfo></Output>'
                '</UnitTestResult></Results></TestRun>'),
        ("failed-gate", [GATE_NOT_OPEN],
         head + '<UnitTestResult testName="TrustedReferenceConsumerHttpTests.Y" outcome="Failed"><Output><ErrorInfo>'
                f'<Message>{GATE_NOT_OPEN}: the backfill gate did not open in 60 s</Message></ErrorInfo></Output>'
                '</UnitTestResult></Results></TestRun>'),
        ("unparsable-raw", ["OWNED_TEST_MONGO_INVALID"], head + '<UnitTestResult testName="OWNED_TEST_MONGO_INVALID"'),
    )
    with tempfile.TemporaryDirectory() as tmp:
        for name, want, body in cases:
            path = Path(tmp) / f"{name}.trx"
            path.write_text(body, encoding="utf-8")
            got = start_marker_hits("", path)
            ok = got == want
            print(f"TRX vakası {name}: eşleşme {got} · beklenen {want} · {'TAMAM' if ok else 'SORUN'}")
            if not ok:
                problems.append(f"TRX taraması '{name}' vakasını ayırmıyor (eşleşme {got}, beklenen {want})")
    proof = ROOT / TRX_PROOF_FILE
    if proof.is_file():
        raw = len(OWNED_MONGO.findall(proof.read_text(encoding="utf-8", errors="replace")))
        got = start_marker_hits("", proof)
        print(f"TRX kanıtı {TRX_PROOF_FILE}: ham metinde {raw} OWNED_TEST_MONGO_ eşleşmesi · çıktı öğelerinde {got or 'yok'}"
              f" · {'TAMAM' if not got else 'SORUN'}")
        if got:
            problems.append(f"{TRX_PROOF_FILE} çıktı öğelerinde belirteç: {got}")
    else:
        print(f"TRX kanıtı {TRX_PROOF_FILE}: dosya yok (bilgi)")
    return problems


def self_check(rev: str | None) -> int:
    """dotnet'siz iç tutarlılık (kule ölçümü; kabul kanıtı değildir). REV verilirse sabotaj planı ve çapalar o commit'teki
    dosyalarda aranır (bilgi: kod yazılmadan plan ve çapalar bulunmaz)."""
    problems = []
    keys = [s.key for s in SAB_DEFS]
    if keys != [f"S{n}" for n in range(1, len(SAB_DEFS) + 1)]:
        problems.append(f"sabotaj anahtarları S1…S{len(SAB_DEFS)} sırasında değil")
    if any(d.source not in ("paket", "kule") for d in SAB_DEFS):
        problems.append("sabotaj kaynağı paket ya da kule değil")
    for d in SAB_DEFS:
        if d.source == "kule" and not all(TESTS[c][2] == "kule" for c in d.expected if c in TESTS):
            problems.append(f"{d.key}: kule sabotajının adlı testi kule adı değil")
        if not d.acs or not d.files or not d.expected:
            problems.append(f"{d.key}: AC, dosya ya da adı verilen test yok")
        if not 1 <= d.min_edits <= MAX_EDITS:
            problems.append(f"{d.key}: min_edits {d.min_edits}")
        for f in d.files:
            if f not in NEW_SRC + MODIFIED_FILES + (PM_CONTROLLER,):
                problems.append(f"{d.key}: {f} üretim dosyası listesinde yok")
            if f.startswith(TESTS_PREFIX):
                problems.append(f"{d.key}: {f} test dosyası (sabotaj üretim kodunda)")
        for c in d.expected:
            if c not in TESTS:
                problems.append(f"{d.key}: {c} TESTS'te yok")
            elif TESTS[c][0] not in d.projects:
                problems.append(f"{d.key}: {c} projesi ({TESTS[c][0]}) sabotajın projelerinde yok")
            elif TESTS[c][1].split(".")[0] in CONTROL_CLASSES:
                problems.append(f"{d.key}: adı verilen {c} bir denetim sınıfında")
        for p in d.projects:
            if p not in SAB_PROJECTS:
                problems.append(f"{d.key}: proje {p} sabotaj projesi değil")
            if not any(TESTS[c][0] == p for c in d.expected if c in TESTS):
                problems.append(f"{d.key}: {p} projesinde adı verilen test yok")
        for cls in d.extra_classes:
            if cls not in EXISTING_CLASSES:
                problems.append(f"{d.key}: ek sınıf {cls} var olan sınıflardan değil")
    for p, code in CONTROL.items():
        if code not in TESTS or TESTS[code][0] != p or TESTS[code][1].split(".")[0] not in CONTROL_CLASSES:
            problems.append(f"denetim testi {p}: {code} tutarsız")
    named_classes = {n.split(".")[0] for p, n, _ in TESTS.values() if p in ("app", "api")}
    unknown = sorted(named_classes - NEW_CLASSES - EXISTING_CLASSES - CONTROL_CLASSES)
    if unknown:
        problems.append("sınıf kümelerinde olmayan sınıflar: " + ", ".join(unknown))
    gaps = filter_gaps()
    if gaps:
        problems.append("süzgeç şu sınıfları seçmiyor: " + ", ".join(gaps))
    if len(NEW_FILES) != 18 or len(MODIFIED_FILES) != 4 or len(set(ALLOWED_FILES)) != len(ALLOWED_FILES):
        problems.append(f"izinli dosya kümesi beklenen 18 + 4 değil ({len(NEW_FILES)} + {len(MODIFIED_FILES)})")
    if not all(s in CSPROJ_REQUIRED_ADDS[1] for s in ("Diten.BuildingBlocks.Security.Secrets.csproj", "..\\..\\..\\")):
        problems.append("csproj ProjectReference yolu Api.csproj:17 ile aynı göreli biçimde değil")
    problems += trx_scan_proof()
    if set(PROTECTED_UNCHANGED) & set(ALLOWED_FILES):
        problems.append("korunan ve izinli kümeler kesişiyor")
    dl1 = [f"AC-{n}" for n in list(range(1, 17)) + [20, 21, 22, 23]]
    table = ac_table()
    if sorted(table) != sorted(dl1):
        problems.append(f"AC tablosu DL-1 AC'leriyle aynı değil: {sorted(set(dl1) ^ set(table))}")
    with_sab = sorted({a for s in SAB_DEFS for a in s.acs}, key=lambda a: int(a.split("-")[1]))
    # paket §18 tablosundaki adlar SAB_DEFS ile birebir (pakette sabotaj n ↔ Sn)
    pack = (ROOT / PACK).read_bytes() if (ROOT / PACK).is_file() else b""
    if sha256(pack) != PACK_SHA256:
        problems.append(f"çalışma ağacındaki paket sha256 {sha256(pack)[:12]} — 910a0f92 değil")
    else:
        names = pack_sabotage_names(pack.decode("utf-8"))
        pack_defs = [d for d in SAB_DEFS if d.source == "paket"]
        if sorted(names) != [int(d.key[1:]) for d in pack_defs]:
            problems.append(f"paket §18 sabotaj satırları {sorted(names)} — betiğin paket sabotajları değil")
        for n, want in names.items():
            d = SAB_BY_KEY.get(f"S{n}")
            got = {TESTS[c][1] for c in d.expected} if d else set()
            if want != got:
                problems.append(f"S{n}: paket {sorted(want)} ≠ betik {sorted(got)}")
        for code, (_, name, src) in TESTS.items():
            if src == "paket" and name.split(".", 1)[1] not in pack.decode("utf-8"):
                problems.append(f"{code}: 'paket' kaynaklı ad pakette geçmiyor: {name}")
    print(f"öz-denetim: {len(SAB_DEFS)} sabotaj, {len(TESTS)} adlı test "
          f"({sum(1 for v in TESTS.values() if v[2] == 'paket')} paket, {sum(1 for v in TESTS.values() if v[2] == 'kule')} "
          f"kule, {sum(1 for v in TESTS.values() if v[2] == 'denetim')} denetim), süzgeç {len(FILTER_CLASSES)} sınıf · "
          f"sabotajlı AC'ler {', '.join(with_sab)}")
    if rev:
        print(f"sabotaj planı @{rev} (bilgi):")
        data = cat_blob(rev, PLAN)
        if data is None:
            print(f"  {PLAN}: yok (kod yazılmadan beklenen)")
        else:
            try:
                raw = json.loads(data.decode("utf-8"))
                problem = plan_problem(raw, tracked=lambda p: cat_blob(rev, p) is not None)
            except (UnicodeDecodeError, json.JSONDecodeError) as exc:
                raw, problem = None, f"JSON okunamadı ({type(exc).__name__})"
            print("  biçim: " + (problem or "tamam"))
            if raw is not None and not problem:
                by_key = {s["key"]: s for s in raw["sabotages"]}
                for d in SAB_DEFS:
                    try:
                        plan_edits(to_sabotage(d, by_key[d.key]), read=lambda p: cat_blob(rev, p))
                        print(f"  {d.key:4} çapalar tam bir kez")
                    except Stop as stop:
                        print(f"  {d.key:4} {stop.verdict}")
        for path in NEW_SRC:
            print(f"  {path.rsplit('/', 1)[-1]}: " + ("var" if cat_blob(rev, path) is not None else "yok"))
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
        return self_check(sys.argv[2] if len(sys.argv) > 2 else None)
    ap = argparse.ArgumentParser(prog="mdm_fu08_dl1_accept.py",
                                 description=f"{WP} tek koşuluk kabul kanıtı (MOD-0290-FU08 §17 DL-1; talimat {TALIMAT}); "
                                             "öz-denetim: --self-check [REV]")
    ap.add_argument("--base", required=True, help="talimatın Expected HEAD'i = bu betiği taşıyan kule commit'i (kapsam tabanı)")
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
        emit(f"{WP} kabul kanıtı (talimat {TALIMAT}) · betik {SCRIPT} (sha256 {script_sha}) · repo HEAD "
             + git("rev-parse", "HEAD").strip() + " · --base " + args.base + " · --out-dir " + OUT)
        stray = outside_out()
        if stray:
            raise Stop(2, f"DURUR — başlangıçta --out-dir dışında değişiklik ({len(stray)} yol, ilk: {stray[0][:80]})")
        mongod_snapshot("mongod-before.txt")
        scope_step(args.base)
        static_step()
        plan_preflight()
        emit("== testler (taban)")
        if not test_step("tests", "taban", "tests"):
            raise Stop(1, "KIRMIZI — taban koşusu yeşil değil; sabotaj, son koşu, ENABLED kipi ve tam süit koşulmadı")
        sabotage_step()
        emit("== testler (son)")
        test_step("final", "son", "tests-final")
        known_failures_step()
        emit("== ENABLED kipi (AC-10: var olan üç sınıf Enabled=true barındırıcıda)")
        enabled_step()
        emit("== TAM SÜİT (Platform Release derlemesi; Application.Tests ve Api.Tests süzgeçsiz, -c Release)")
        full_suite_step()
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
    scope, static, full = STATE.get("scope"), STATE.get("static"), STATE.get("full")
    kf = STATE.get("known_failures") or {}
    kf_measured = all(kf.get(p, {}).get("çıkış") is not None for p in SUITES)
    gates = {
        "KAPSAM": {"ölçüt": "--base (Expected HEAD) HEAD'in atası, HEAD'den farklı, arada birleştirme yok; --base..HEAD "
                            "(--no-renames) yalnız paket §5 yolları + kule eki Infrastructure.csproj (18 yeni A, 4 değişen M, kanıt dizini A), eksik yok, "
                            "silinen yok, tests altında yalnız beş yeni dosya; korunan dosyalar (AC-10 altısı, "
                            "CompositionRootGuardTests, MdmHttpHost, guard testleri, ocelot.json, keşif raporu) değişmedi; "
                            "sabotaj planı farkta; betik blob'u taban ve HEAD'de aynı; talimat tabanda; paket 910a0f92… "
                            "taban ve HEAD'de; approvals.tsv satırı ve sahip kararı madde 13 tabanda",
                   "sonuç": verdict_of(scope is not None, bool(scope and scope["geçti"])),
                   "kanıt": [{"artefakt": rel("diff-scope.json"), "satır": "geçti"}]},
        "STATİK": {"ölçüt": "Infrastructure.csproj yalnız izinli başvurular; HTTP test sınıfları MdmHttpCollection'da; "
                            "FU08_GATE_NOT_OPEN belirteci; ad sözleşmesi, ilkeler, kodlar, günlük adları ve iç rota önekleri src'de; şema ayarları; iç yol "
                            "adımı kiracı / Authorization okumaz; iç denetleyicide HasPermission yok; hat sırası; özellik "
                            "sağlayıcısı; appsettings Enabled=false; yeni MediatR tipi yok",
                   "sonuç": verdict_of(static is not None, bool(static and static["geçti"])),
                   "kanıt": [{"artefakt": rel("static.json"), "satır": "geçti"}]},
        "KNOWN_FAILURES": {"ölçüt": "known_failures check mdm-app / mdm-api çıkış 0 (son TRX)",
                           "sonuç": verdict_of(kf_measured, kf_measured and all(kf[p]["çıkış"] == 0 for p in SUITES)),
                           "kanıt": [{"artefakt": kf[p]["çıktı"], "satır": "ÖZET"} for p in SUITES if kf.get(p, {}).get("çıktı")]},
        "TAM_SÜİT": {"ölçüt": "Platform API Release derlemesi çıkış 0; iki MdmService test projesi süzgeçsiz -c Release: çıkış "
                              "0, toplam ≥ 3114 / 1274, Failed 0, atlamalar yalnız ALLOWED_SKIPS; known_failures check 0",
                     "sonuç": verdict_of(bool(full and full.get("derleme") is not None), bool(full and full["geçti"])),
                     "kanıt": [{"artefakt": rel("full-suite-summary.json"), "satır": "geçti"}]},
    }
    failed = [k for k, v in list(acs.items()) + list(gates.items()) if v["sonuç"] != "geçti"]
    if code == 0 and failed:
        code, verdict = 1, "KIRMIZI — " + ", ".join(f"{k} {dict(acs, **gates)[k]['sonuç']}" for k in failed)
    verdict = verdict or "KABUL KANITI YEŞİL — MOD-0290-FU08 DL-1 (AC-1…AC-16, AC-20…AC-23), KAPSAM, STATİK, TAM SÜİT"
    write_json("summary.json", {
        "wp": WP, "betik": SCRIPT, "betik_sha256": script_sha, "talimat": PROMPT, "talimat_sürümü": TALIMAT,
        "base": args.base, "head": (scope or {}).get("head"),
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
                         "tuttu": sum(1 for e in STATE["sabotage"] if e.get("tuttu")), "tanımlı": len(SAB_DEFS)}
                        if STATE.get("sabotage") is not None else None),
            "son": ({"özet": rel("tests-final-summary.json"), "yeşil": {p: s["yeşil"] for p, s in STATE["final"].items()}}
                    if STATE.get("final") else None),
            "known_failures": STATE.get("known_failures"),
            "enabled": rel("enabled-summary.json") if STATE.get("enabled") is not None else None,
            "tam_süit": rel("full-suite-summary.json") if full is not None else None,
            "mongod": {"önce": rel("mongod-before.txt"), "sonra": rel("mongod-after.txt")},
        },
        "git_status_out_dir_dışı_sonda": STATE.get("clean_at_end"),
        "ac": acs,
        "dl2_dışı": ["AC-17", "AC-18", "AC-19"],
        "kapılar": gates,
        "kapsam_dışı": "DL-2 (Auth FU03 DL-2 istemci beyanları, pilot ortam, gerçek jeton, geri dönüş provası) ve canlı sıra "
                       "§23 adım 2–7 bu koşunun ve işçinin işi değildir",
        "sınır": "Kayıt yalnız bu koşuda bu sonuçların alındığını gösterir; sabotaj düzenlemelerinin kule tanımını "
                 "gerçekleştirdiğini ya da testin ölçütü ölçtüğünü kanıtlamaz (bağımsız inceleme anchors.json'u okur).",
    })
    emit("ÖZET: " + ", ".join(f"{k}={'GEÇTİ' if v['sonuç'] == 'geçti' else v['sonuç'].upper()}"
                              for k, v in list(acs.items()) + list(gates.items())))
    emit("SONUÇ: " + verdict)
    return code


if __name__ == "__main__":
    sys.exit(main())
