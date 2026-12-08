E="services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs"
P="services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs"
T="services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs"
RAR="services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleAuditRecorder.cs"
RAE="services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs"
CON="services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs"
UNIT="FullyQualifiedName~PutawayPicking|FullyQualifiedName~DefaultRolePermissionTemplateTests|FullyQualifiedName~RoleAuditRecorderTests|FullyQualifiedName~RoleAuditEventNamingTests|FullyQualifiedName~EntitlementSyncConsumerTests"
SYNC="FullyQualifiedName~PutawayPickingPackingEntitlementSyncTests|FullyQualifiedName~PutawayPickingPackingEntitlementGrantProfileTests"
MONGO="FullyQualifiedName~PutawayPickingPackingPermissionOnboardingMongoTests"
ALLF=SYNC+"|"+MONGO
NARROW_ANCHOR="""            await WarehouseHookAsync(WarehouseSyncPoint.CatalogRead, tenantId);
            await NarrowViewerPersonalDataReadAsync(tenantId, code, depotCatalog, ct);
        }

        var isProductAbbreviationProfile"""
THROWING_PRECHECK="""            foreach (var sabotageTemplate in PutawayPickingPackingEntitlementGrantProfile.DedicatedRoles)
            {
                var sabotageRole = await _roles.GetByNameAndTenantAsync(sabotageTemplate.RoleName, tenantId, ct);
                if (sabotageRole is not null && !sabotageRole.IsSystem) throw new InvalidOperationException("collision");
            }
"""
SPECS=[
 {"id":"AC1-de","ac":"AC-1 (de)","edits":[(T,'''            "warehouse.outbound-shipments.read"
        };

    /// <summary>
    /// MOD-0018-FU31 — keys NO''','''        };

    /// <summary>
    /// MOD-0018-FU31 — keys NO''')],"filter":"FullyQualifiedName~DefaultRolePermissionTemplateTests","expect":["FU31_AC1_default_Viewer_template"]},
 {"id":"AC2-df","ac":"AC-2 (df)","edits":[(E,'''        if (PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code))
        {
            await ReconcileWarehouseProfileAsync(''','''        if (code.Length < 0)
        {
            await ReconcileWarehouseProfileAsync(''')],"filter":ALLF,"expect":["AC2_each_entry_path_reconciles_exactly_the_convention_table","AC12_real_mongo"]},
 {"id":"AC3-dx","ac":"AC-3 (dx)","edits":[(P,'''                PutawayTasksRead, PutawayTasksConfirm, PickTasksRead, PickTasksConfirm, PackagesRead, PackagesCreate, PackagesUpdate
            })''','''                PutawayTasksRead, PutawayTasksConfirm, PickTasksRead, PickTasksConfirm, PackagesRead, PackagesCreate, PackagesUpdate, OutboundShipmentsRead
            })''')],"filter":ALLF,"expect":["AC3_Operator_has_exactly_seven_keys","AC3_the_Operator_gets_exactly_seven_keys"]},
 {"id":"AC4","ac":"AC-4","edits":[(E,"existing.Where(grant => IsSourceGrant(grant, code) && !desiredIds.Contains(grant.PermissionId))","existing.Where(grant => !desiredIds.Contains(grant.PermissionId))")],"filter":SYNC,"expect":["AC4_manual_rows"]},
 {"id":"AC4-measure","ac":"AC-4 ölçüm (yalnız GrantSource==Module koşulu kaldırılır)","measure":True,"edits":[(E,"existing.Where(grant => IsSourceGrant(grant, code) && !desiredIds.Contains(grant.PermissionId))","existing.Where(grant => string.Equals(grant.SourceModuleCode, code, StringComparison.OrdinalIgnoreCase) && !desiredIds.Contains(grant.PermissionId))")],"filter":"FullyQualifiedName~AC4_manual_rows","expect":[]},
 {"id":"AC5-AC12","ac":"AC-5, AC-12","edits":[(P,'''                          && !DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.Contains(key))''','''                          )''')],"filter":ALLF,"expect":["AC5_the_sync_removes_the_Viewers_old_module_outbound_row","AC12_real_mongo"]},
 {"id":"AC6","ac":"AC-6","edits":[(E,'''        // MOD-0018-FU31: without them a lost depot entitlement would leave these roles' Module rows behind.
        PutawayPickingPackingEntitlementGrantProfile.SupervisorRole,
        PutawayPickingPackingEntitlementGrantProfile.ShippingPlannerRole,
        PutawayPickingPackingEntitlementGrantProfile.OperatorRole
    ];''','''    ];'''),(E,'''        if (PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code))
        {
            await RevokeWarehouseModuleAsync(tenantId, code, ct);
            return;
        }''','')],"filter":SYNC,"expect":["AC6_entitlement_loss_removes_every_depot_module_row_and_restore_rebuilds_the_table(path: \"RevokeModuleAsync\")","AC6_entitlement_loss_removes_every_depot_module_row_and_restore_rebuilds_the_table(path: \"SyncTenantModulesWithKeysAsync\")"]},
 {"id":"AC7-i","ac":"AC-7 (i)","edits":[(E,'''        if ((isProductAbbreviationProfile || isProductLegalEntityScopeProfile || isProductIdentityLifecycleProfile
             || isWarehouseProfile)''','''        if ((isProductAbbreviationProfile || isProductLegalEntityScopeProfile || isProductIdentityLifecycleProfile)''')],"filter":SYNC,"expect":["AC7_i_blank_or_duplicate_descriptors_are_refused_after_the_narrowing(kind: \"duplicate\")","AC7_i_blank_or_duplicate_descriptors_are_refused_after_the_narrowing(kind: \"blank\")"]},
 {"id":"AC7-ii","ac":"AC-7 (ii)","edits":[(E,'''            || (isWarehouseProfile
                && activeModuleCatalog.Any(permission => PutawayPickingPackingEntitlementGrantProfile.IsWarehouseKey(permission.Key)));''',''';''')],"filter":SYNC,"expect":["AC7_ii_an_empty_descriptor_set"]},
 {"id":"AC7-iii","ac":"AC-7 (iii)","edits":[(E,'''            || isProductIdentityLifecycleProfile || catalogContainsProductProfile
            || isWarehouseProfile)''','''            || isProductIdentityLifecycleProfile || catalogContainsProductProfile)''')],"filter":SYNC,"expect":["AC7_iii_a_declaration_unequal"]},
 {"id":"AC7-iv","ac":"AC-7 (iv)","edits":[(P,"        if (unknown.Count > 0)","        if (unknown.Count < 0)")],"filter":ALLF,"expect":["AC7_iv_unknown_upper_case_or_wildcard_keys_are_refused_by_the_K3_set_rule(unknown: \"warehouse.outbound-shipments.export\")","AC7_iv_unknown_upper_case_or_wildcard_keys_are_refused_by_the_K3_set_rule(unknown: \"WAREHOUSE.PUTAWAY-TASKS.READ\")","AC7_iv_unknown_upper_case_or_wildcard_keys_are_refused_by_the_K3_set_rule(unknown: \"warehouse.*\")","AC7_iv_unknown_upper_case_and_wildcard_keys_are_refused_by_the_set_rule"]},
 {"id":"AC8","ac":"AC-8","edits":[(P,"        foreach (var permission in permissions.Where(permission => IsWarehouseKey(permission.Key)))","        foreach (var permission in permissions.Where(permission => IsWarehouseKey(permission.Key) && permission.Key.Length < 0))")],"filter":SYNC,"expect":["AC8_a_platform_admin_scoped_definition_is_refused","AC8_a_wrong_catalog_definition_is_refused"]},
 {"id":"AC9-i","ac":"AC-9 (i)","edits":[(E,'''                    includeProductIdentityLifecycle)))
            .ToList();''','''                    includeProductIdentityLifecycle)))
            .Concat(PutawayPickingPackingEntitlementGrantProfile.DedicatedRoles.Select(template =>
                new DedicatedRoleTemplate(template.RoleName, template.DisplayName, template.Description, false)))
            .ToList();''')],"filter":SYNC,"expect":["AC9_a_custom_WarehouseOperator_does_not_affect_the_product_sync"]},
 {"id":"AC9-ii","ac":"AC-9 (ii), AC-30 (IsSystem)","edits":[(E,'''            if (!role.IsSystem)
            {
                if (createMissing)''','''            if (role.Id == Guid.Empty)
            {
                if (createMissing)''')],"filter":ALLF,"expect":["AC9_a_same_named_custom_role_is_skipped_untouched","AC30_custom_ShippingPlanner","AC21_AC30_real_mongo"]},
 {"id":"AC9-iii","ac":"AC-9 (iii), AC-30 (ön denetim)","edits":[(E,'''            if (!role.IsSystem)
            {
                if (createMissing)''','''            if (!role.IsSystem)
            {
                if (role.Id != Guid.Empty) throw new InvalidOperationException($"Entitlement profile system role name collision: '{template.RoleName}'.");
                if (createMissing)''')],"filter":ALLF,"expect":["AC9_a_same_named_custom_role_is_skipped_untouched","AC21_with_a_custom_WarehouseOperator","AC30_custom_ShippingPlanner","AC21_AC30_real_mongo"]},
 {"id":"AC10","ac":"AC-10","edits":[(E,'''                    RolePermission.ModuleGrant(role.Id, permission.Id, tenantId, actor, code),
                    ct);
                inserted.Add''','''                    RolePermission.ModuleGrant(role.Id, permission.Id, PlatformSystemTenant.Id, actor, code),
                    ct);
                inserted.Add''')],"filter":MONGO,"expect":["AC12_real_mongo"]},
 {"id":"AC11","ac":"AC-11","edits":[(T,'''new[] { "access-governance", "legal-entity", "crm-account", "crm-contact", "esign" }''','''new[] { "access-governance", "legal-entity", "crm-account", "crm-contact", "esign", "putaway-picking-packing" }''')],"filter":"FullyQualifiedName~DefaultRolePermissionTemplateTests","expect":["FU31_AC11"]},
 {"id":"AC13","ac":"AC-13","edits":[(E,'''            .Where(permission => !ProductAbbreviationEntitlementGrantProfile.IsProductAbbreviationKey(permission.Key)
                                 && !ProductLegalEntityScopeEntitlementGrantProfile''','''            .Where(permission => !ProductLegalEntityScopeEntitlementGrantProfile''')],"filter":"FullyQualifiedName~ProductAbbreviation|FullyQualifiedName~EntitlementPermissionSyncServiceTests","expect":["ProductAbbreviationPermissionOnboardingMongoTests.Real_mongo_reconciles_replays_revokes_and_restores_exact_tenant_scoped_profile"]},
 {"id":"AC15","ac":"AC-15 (+R2-3: AC-7, AC-8, AC-21)","edits":[(E,"        if (personalDataIds.Count == 0)","        if (personalDataIds.Count >= 0)")],"filter":ALLF,"expect":["AC15_manual_assign_is_409","AC7_i_blank_or_duplicate","AC7_ii_an_empty","AC7_iii_a_declaration","AC7_iv_unknown","AC8_a_platform_admin"]},
 {"id":"AC21","ac":"AC-21","edits":[(E,NARROW_ANCHOR,"            await WarehouseHookAsync(WarehouseSyncPoint.CatalogRead, tenantId);\n"+THROWING_PRECHECK+'''            await NarrowViewerPersonalDataReadAsync(tenantId, code, depotCatalog, ct);
        }

        var isProductAbbreviationProfile''')],"filter":SYNC,"expect":["AC21_with_a_custom_WarehouseOperator"]},
 {"id":"AC22","ac":"AC-22","edits":[(E,'''        var keyOf = KeyIndex((await _permissions.GetAllAsync(ct)).ToList());
        var roles = new List<Role>();''','''        var keyOf = KeyIndex((await _permissions.GetAllAsync(ct)).ToList());
'''+THROWING_PRECHECK+'''        var roles = new List<Role>();''')],"filter":SYNC,"expect":["AC22_with_a_custom_WarehouseOperator"]},
 {"id":"AC23","ac":"AC-23","edits":[(E,'''                if (IsCompositeSpecialModule(code))
                {
                    failures.Add(''','''                if (IsCompositeSpecialModule(code))
                {
                    if (code.Length > 0) throw;
                    failures.Add(''')],"filter":SYNC,"expect":["AC23_a_failing_depot_profile_lets_goldenslim_converge_and_the_stale_module_go_then_throws(path: \"SyncTenantModulesAsync\")","AC9_AC23_the_product_collision"]},
 {"id":"AC24","ac":"AC-24","edits":[(E,'''                            // MOD-0018-FU31 (F-5 (i)): never auto-granted to the Viewer, whatever module declares it.
                            && !DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.Contains(p.Key))''','''                            )''')],"filter":SYNC,"expect":["AC24_another_module"]},
 {"id":"AC25","ac":"AC-25","edits":[(P,"        if (!supplied.Any(KnownKeys.Contains))","        if (!CoreKeys.All(supplied.Contains))")],"filter":SYNC,"expect":["AC25_partial_S1_declaration","AC25_an_S1_only_declaration"]},
 {"id":"AC26-a","ac":"AC-26 (a)","edits":[(CON,'''                    if (grantedModule is null)
                    {
                        await _sync.RevokeModuleAsync(tenantId, payload.ModuleCode, Actor, ct);''','''                    if (grantedModule is null)
                    {
                        await _sync.GrantModuleAsync(tenantId, payload.ModuleCode, Actor, ct);''')],"filter":"FullyQualifiedName~EntitlementSyncConsumerTests","expect":["FU31_AC26_ii"]},
 {"id":"AC26-b","ac":"AC-26 (b)","edits":[(E,'''        foreach (var (role, _) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: false, ct))
        {
            await RevokeSourceGrantsAsync''','''        foreach (var (role, _) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: true, ct))
        {
            await RevokeSourceGrantsAsync''')],"filter":ALLF,"expect":["AC26_no_depot_role_appears","AC26_real_mongo"]},
 {"id":"AC27","ac":"AC-27","edits":[(E,'''    private readonly IAuthAuditService _authAudit;
''','''    private readonly IAuthAuditService _authAudit;
    private readonly IUserRoleRepository? _userRoles = null;
'''),(E,'''        await CompleteWarehouseAuditAsync(tenantId, code, ct);
    }

    /// <summary>The entitlement went''','''        if (_userRoles is not null) await _userRoles.AssignAsync(new UserRole(Guid.Empty, Guid.Empty, tenantId, actor), ct);
        await CompleteWarehouseAuditAsync(tenantId, code, ct);
    }

    /// <summary>The entitlement went''')],"filter":"FullyQualifiedName~AC27|FullyQualifiedName~ClosedWriterInventory","expect":["AC27_ii_the_sync_service_constructor","FU31_AC27_the_entitlement_sync","ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection"]},
 {"id":"AC28-1","ac":"AC-28 (1)","edits":[(E,'''            await RecordGrantedAsync(tenantId, code, role, grant, keyOf.GetValueOrDefault(grant.PermissionId), recordedLate: false, ct);''',''),(E,'''                await RecordGrantedAsync(tenantId, code, role, grant, permissionKey, recordedLate: true, ct);

                var latest''','''                var latest''')],"filter":SYNC,"expect":["AC28_a_first_run_writes_3_role_created_and_57_granted"]},
 {"id":"AC28-2","ac":"AC-28 (2)","edits":[(P,'''        => Deterministic($"fu31-role_created|{roleId:N}");''','''        => Guid.NewGuid();''')],"filter":MONGO,"expect":["AC29_concurrent_first_runs"]},
 {"id":"AC28-3","ac":"AC-28 (3), AC-30 (atlandı çağrısı)","edits":[(E,'''    private Task<bool> RecordSkippedAsync(Guid tenantId, string code, Role customRole, CancellationToken ct)
        => _roleAudit.RecordOnceAsync(''','''    private Task<bool> RecordSkippedAsync(Guid tenantId, string code, Role customRole, CancellationToken ct)
        => Task.FromResult(true) ?? _roleAudit.RecordOnceAsync(''')],"filter":ALLF,"expect":["AC28_iii_iv","AC30_custom_ShippingPlanner","AC21_AC30_real_mongo"]},
 {"id":"AC28-4","ac":"AC-28 (4)","edits":[(RAR,'''        if (!await _localAudit.RecordOnceAsync(auditId, eventName, tenantId, local, ct))
        {
            return false;''','''        if (!await _localAudit.RecordOnceAsync(auditId, eventName, tenantId, local, ct) && auditId == Guid.Empty)
        {
            return false;''')],"filter":SYNC+"|FullyQualifiedName~RoleAuditRecorderTests","expect":["AC28_a_first_run_writes_3_role_created","RecordOnce_the_first_call_writes_and_forwards_the_second_call_neither"]},
 {"id":"AC29-granted","ac":"AC-29 (granted kimliği rastgele)","edits":[(P,'''        => Deterministic($"fu31-granted|{grantId:N}|{Lifetime(assignedAt).Ticks}");''','''        => Guid.NewGuid();''')],"filter":MONGO,"expect":["AC29_concurrent_first_runs"]},
 {"id":"AC29-revoked","ac":"AC-29 (revoked kimliği rastgele)","edits":[(P,'''        => Deterministic($"fu31-revoked|{grantId:N}|{Lifetime(assignedAt).Ticks}|{generation}");''','''        => Guid.NewGuid();''')],"filter":MONGO,"expect":["AC29_concurrent_first_runs"]},
 {"id":"AC29-skip-RecordAsync","ac":"AC-29 (atlandı RecordAsync ile)","edits":[(E,'''    private Task<bool> RecordSkippedAsync(Guid tenantId, string code, Role customRole, CancellationToken ct)
        => _roleAudit.RecordOnceAsync(
            PutawayPickingPackingAuditIds.Skipped(tenantId, customRole.Name, customRole.Id),
            RoleAuditEvents.ProvisioningSkipped,''','''    private async Task<bool> RecordSkippedAsync(Guid tenantId, string code, Role customRole, CancellationToken ct)
    { await _roleAudit.RecordAsync(
            RoleAuditEvents.ProvisioningSkipped,'''),(E,'''                ["reason"] = PutawayPickingPackingAuditIds.SkipReason,
                ["sourceModuleCode"] = code,
                ["trigger"] = SyncTrigger
            },
            ct);''','''                ["reason"] = PutawayPickingPackingAuditIds.SkipReason,
                ["sourceModuleCode"] = code,
                ["trigger"] = SyncTrigger
            },
            ct); return true; }''')],"filter":MONGO,"expect":["AC29_concurrent_first_runs","AC21_AC30_real_mongo"]},
 {"id":"AC29-dup","ac":"AC-29 (yinelenen anahtar yakalaması)","edits":[(E,"            catch (DuplicateRolePermissionException)\n","            catch (DuplicateRolePermissionException) when (tenantId == Guid.Empty)\n")],"filter":MONGO,"expect":["AC29_concurrent_first_runs"]},
 {"id":"AC30-ep","ac":"AC-30 (ep)","edits":[(E,'''                if (createMissing)
                {
                    await RecordSkippedAsync(tenantId, code, role, ct);
                }

                continue;''','''                if (createMissing)
                {
                    await RecordSkippedAsync(tenantId, code, role, ct);
                    resolved.Add((role, template));
                }

                continue;''')],"filter":ALLF,"expect":["AC30_custom_ShippingPlanner","AC21_AC30_real_mongo"]},
 {"id":"AC31-1","ac":"AC-31 (1) / F-2","edits":[(RAR,'''            _logger.LogWarning(ex, "Role audit forwarding failed for {EventName}. The local audit row stands.", eventName);
        }

        return true;''','''            _logger.LogWarning(ex, "Role audit forwarding failed for {EventName}. The local audit row stands.", eventName);
            throw;
        }

        return true;''')],"filter":SYNC+"|FullyQualifiedName~RoleAuditRecorderTests","expect":["AC31_F2_a_throwing_forwarder","RecordOnce_a_throwing_forwarder_is_swallowed"]},
 {"id":"AC31-2","ac":"AC-31 (2) / F-2","edits":[(RAR,'''            _logger.LogWarning(ex, "Role audit forwarding failed for {EventName}. The local audit row stands.", eventName);
        }

        return true;''','''        }

        return true;''')],"filter":SYNC+"|FullyQualifiedName~RoleAuditRecorderTests","expect":["AC31_F2_a_throwing_forwarder","RecordOnce_a_throwing_forwarder_is_swallowed"]},
 {"id":"AC31-3","ac":"AC-31 (3)","edits":[(RAR,'''        if (!await _localAudit.RecordOnceAsync(auditId, eventName, tenantId, local, ct))
        {
            return false;''','''        bool sabotageWritten;
        try { sabotageWritten = await _localAudit.RecordOnceAsync(auditId, eventName, tenantId, local, ct); }
        catch (Exception) { sabotageWritten = true; }
        if (!sabotageWritten)
        {
            return false;''')],"filter":SYNC+"|FullyQualifiedName~RoleAuditRecorderTests","expect":["AC31_case3_a_failed_local_revoked_record","RecordOnce_a_local_failure_reaches_the_caller"]},
 {"id":"AC31-4","ac":"AC-31 (4)","edits":[(E,'''        var generation = await SelectRevocationGenerationAsync(tenantId, grant, ct);
        var revokedId''','''        var sabotageRemoved = await _rolePermissions.TryRemoveByIdAsync(grant.Id, tenantId, ct);
        if (sabotageRemoved) await WarehouseHookAsync(WarehouseSyncPoint.GrantRemoved, grant.Id);
        var generation = await SelectRevocationGenerationAsync(tenantId, grant, ct);
        var revokedId''')],"filter":MONGO,"expect":["AC31_crashes_between_change_and_record"]},
 {"id":"AC31-5","ac":"AC-31 (5)","edits":[(E,'''                await RecordGrantedAsync(tenantId, code, role, grant, permissionKey, recordedLate: true, ct);

                var latest''','''                var latest''')],"filter":ALLF,"expect":["AC31_case3_a_failed_local_granted_record","AC31_crashes_between_change_and_record"]},
 {"id":"E1","ac":"E-1 (kayıt 05 F-1)","edits":[(E,'''        await RecordGrantedAsync(tenantId, code, role, grant, permissionKey, recordedLate: true, ct);

        var generation''','''        var generation''')],"filter":MONGO,"expect":["E1_an_insert_crashed"]},
 {"id":"E2","ac":"E-2 (K-C)","edits":[(E,'''                    await WriteNotAppliedAsync(tenantId, role, grant, permissionKey, revokedId, latest, recordedLate: true, ct);''','')],"filter":ALLF,"expect":["E2_E3_a_dangling","T4_a_withdrawal_row"]},
 {"id":"E3","ac":"E-3 (nesil kuralı)","edits":[(E,"        for (var generation = 0; generation < MaxRevocationGenerations; generation++)\n        {","        for (var generation = 0; generation < MaxRevocationGenerations; generation++)\n        {\n            if (generation >= 0) return 0;")],"filter":MONGO,"expect":["E2_E3_a_dangling"]},
 {"id":"E4","ac":"E-4 (K-D)","edits":[(E,'''        var withdrawals = await _authAudit.ListByEventAsync(PutawayPickingPackingAuditIds.NotAppliedEventName, tenantId, ct);''','''        var withdrawals = new List<AuthAuditLog>();''')],"filter":MONGO,"expect":["E4_a_lost_quick_check"]},
 {"id":"T1","ac":"T-1","edits":[(E,"        if (ownRow && await IsPermissionRemovedFromCatalogAsync(grant.PermissionId, ct))","        if (ownRow)")],"filter":MONGO,"expect":["T1_the_run_that_loses"]},
 {"id":"T2","ac":"T-2 (katalog denetimi)","edits":[(E,"        if (ownRow && await IsPermissionRemovedFromCatalogAsync(grant.PermissionId, ct))","        if (ownRow)"),(E,"            if (!lifetimeEnded || await IsPermissionRemovedFromCatalogAsync(body.PermissionId, ct))","            if (!lifetimeEnded)")],"filter":MONGO,"expect":["T2_a_catalog_removal"]},
 {"id":"T4-pin","ac":"T-4 + iki sabitleme testi","edits":[(E,'''        => _authAudit.WriteOnceAsync(
            PutawayPickingPackingAuditIds.NotApplied(revokedId),
            PutawayPickingPackingAuditIds.NotAppliedEventName,
            null,
            tenantId,
            JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)''','''        => _roleAudit.RecordOnceAsync(
            PutawayPickingPackingAuditIds.NotApplied(revokedId),
            PutawayPickingPackingAuditIds.NotAppliedEventName,
            tenantId,
            role.Id,
            (new Dictionary<string, object?>(StringComparer.Ordinal)'''),(E,'''                ["actor"] = SystemActor,
                ["actorId"] = null
            }),
            ct);''','''                ["actor"] = SystemActor,
                ["actorId"] = null
            }),
            ct);'''),(RAE,'''        [ProvisioningSkipped] = OperationExecute
    };''','''        [ProvisioningSkipped] = OperationExecute,
        ["role_permission_retraction_not_applied"] = OperationRevoke
    };''')],"filter":SYNC+"|FullyQualifiedName~RoleAuditEventNamingTests","expect":["T4_a_withdrawal_row","Pin_the_withdrawal_event","The_forwarded_vocabulary_is_exactly"]},
 {"id":"NASIL1-S3","ac":"NASIL (1) S3 bilinen kümeden çıkar","edits":[(P,'''        new HashSet<string>(CoreKeys.Concat(S3Keys), StringComparer.Ordinal);''','''        new HashSet<string>(CoreKeys, StringComparer.Ordinal);''')],"filter":ALLF,"expect":["PutawayPickingPackingEntitlementGrantProfileTests.Production_declaration_of_23_keys","PutawayPickingPackingPermissionOnboardingMongoTests.Production_declaration_of_23_keys"]},
 {"id":"NASIL2-prefix","ac":"NASIL (2) tanıma önek-bağlı","edits":[(E,"        var isWarehouseProfile = PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code);","        var isWarehouseProfile = keySet.Any(PutawayPickingPackingEntitlementGrantProfile.IsWarehouseKey);"),(E,'''        if (PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code))
        {
            await ReconcileWarehouseProfileAsync(''','''        if (modulePermissions.Any(permission => PutawayPickingPackingEntitlementGrantProfile.IsWarehouseKey(permission.Key)))
        {
            await ReconcileWarehouseProfileAsync(''')],"filter":SYNC,"expect":["Wave_planning_warehouse_waves_keys_take_the_general_loop_and_never_the_depot_profile(path: \"GrantModuleWithKeysAsync\")","Wave_planning_warehouse_waves_keys_take_the_general_loop_and_never_the_depot_profile(path: \"SyncTenantModulesWithKeysAsync\")"]},
 # AC-32 (3), (4)(i) in Auth
 {"id":"AC32-3","ac":"AC-32 (3)","edits":[(RAE,'''    public const string ProvisioningSkipped = "role_provisioning_skipped";''','''    public const string ProvisioningSkipped = "RoleProvisioningSkipped";''')],"filter":"FullyQualifiedName~RoleAuditEventNamingTests|FullyQualifiedName~Users.UserAuditEventLabelGuardTests","expect":["Every_role_audit_event_follows","UserAuditEventLabelGuardTests"]},
 {"id":"AC32-4i","ac":"AC-32 (4)(i) (tr etiketi çıkar)","edits":[("frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.tr.resx",'''  <data name="AuditLog.Event.role_provisioning_skipped" xml:space="preserve"><value>Rol kurulumu atlandı (ad kullanımda)</value></data>
''','')],"filter":"FullyQualifiedName~Users.UserAuditEventLabelGuardTests","expect":["UserAuditEventLabelGuardTests"]},
 # Web guard (AC-14, AC-32 (1)(2))
 {"id":"AC14-ar","ac":"AC-14 (ar satırı silinir)","web":True,"edits":[("frontend/Diten.Web/Resources/SharedResource.ar.resx",'<data name="RoleName_WarehouseOperator"','<data name="RoleName_WarehouseOperatorX"')],"filter":"FullyQualifiedName~WarehouseRoleNameL10nGuardTests","expect":["Every_depot_role_has_a_name"]},
 {"id":"AC14-en-copy","ac":"AC-14 (tr = en)","web":True,"edits":[("frontend/Diten.Web/Resources/SharedResource.tr.resx","<value>Depo Operatörü</value>","<value>Warehouse Operator</value>")],"filter":"FullyQualifiedName~WarehouseRoleNameL10nGuardTests","expect":["Every_depot_role_has_a_name"]},
 {"id":"AC14-bridge","ac":"AC-14 (Roller köprüsünden giriş)","web":True,"edits":[("frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml",'''            ["ShippingPlanner"] = SharedLocalizer["RoleName_ShippingPlanner"].Value,
''','')],"filter":"FullyQualifiedName~WarehouseRoleNameL10nGuardTests","expect":["The_three_role_screens_bridge"]},
 {"id":"AC14-newrole","ac":"AC-14 (profile kaynaksız rol)","web":True,"edits":[(P,'''    public const string OperatorRole = "WarehouseOperator";''','''    public const string OperatorRole = "WarehouseOperator";
    public const string DockClerkRole = "DockClerk";''')],"filter":"FullyQualifiedName~WarehouseRoleNameL10nGuardTests","expect":["Every_depot_role_has_a_name","The_three_role_screens_bridge"]},
 {"id":"AC32-1","ac":"AC-32 (1)","web":True,"edits":[("frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx",'<data name="AuditLog.Event.role_created" xml:space="preserve"><value>','<data name="AuditLog.Event.role_created" xml:space="preserve"><value>X ')],"filter":"FullyQualifiedName~WarehouseRoleNameL10nGuardTests","expect":["Platform_audit_log_resx_only_adds_the_skip_label(lang: \"en\""]},
 {"id":"AC32-2","ac":"AC-32 (2)","web":True,"edits":[("frontend/Diten.Web/wwwroot/assets/js/Platform/AuditLog/index.js","'use strict';","'use strict';\nconst sabotageLabel = 'Role setup skipped (name in use)';")],"filter":"FullyQualifiedName~WarehouseRoleNameL10nGuardTests","expect":["Platform_audit_log_screen_carries_the_skip_label_only_through_the_localizer"]},
]

# ── CT acceptance round 1 (2026-11-17) ───────────────────────────────────────────────────────────────────────────
RR="services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RoleRepository.cs"
K3_NEW="            .Where(key => !KnownKeys.Contains(key))"
K3_OLD="            .Where(key => IsWarehouseKey(key) && !KnownKeys.Contains(key))"
DEF_NEW="""            if (string.IsNullOrEmpty(key) || !key.StartsWith(PermissionPrefix, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(DefinitionMessage);
            }
"""
DEF_OLD="""            if (!IsWarehouseKey(key))
            {
                continue;
            }
"""
SPECS += [
 {"id":"R1-1a","ac":"AC-8 (CT r1 m1, K-3 only warehouse.)","edits":[(P,K3_NEW,K3_OLD)],"filter":SYNC,
  "expect":["AC8_a_declared_key_outside_the_warehouse_namespace_is_refused_by_the_set_rule","AC8_a_declared_key_outside_the_warehouse_namespace_is_refused_after_the_narrowing"]},
 {"id":"R1-1b","ac":"AC-8 (CT r1 m1, definitions only warehouse.)","edits":[(P,DEF_NEW,DEF_OLD)],"filter":SYNC,
  "expect":["AC8_a_wrong_catalog_definition_is_refused"]},
 {"id":"R1-1c","ac":"AC-8 (CT r1 m1, both filters back = HEAD 295548e8f)","edits":[(P,K3_NEW,K3_OLD),(P,DEF_NEW,DEF_OLD)],"filter":SYNC,
  "expect":["AC8_a_declared_key_outside_the_warehouse_namespace_is_refused_by_the_set_rule","AC8_a_declared_key_outside_the_warehouse_namespace_is_refused_after_the_narrowing","AC8_a_wrong_catalog_definition_is_refused"]},
 {"id":"R1-1d","ac":"AC-8 (CT r1 m1, other Module / deleted: depot out of the equality block)","edits":[(E,"""            || isProductIdentityLifecycleProfile || catalogContainsProductProfile
            || isWarehouseProfile)""","""            || isProductIdentityLifecycleProfile || catalogContainsProductProfile)""")],"filter":SYNC,
  "expect":["AC8_a_declared_key_of_another_module_or_deleted_is_refused_after_the_narrowing"]},
 {"id":"R1-2","ac":"AC-31 (CT r1 m2, retained-failure LogError removed)","edits":[(E,"""                _logger.LogError(ex,
                    "entitlement.sync.grant_failed TenantId={TenantId} ModuleCode={ModuleCode}", tenantId, module.ModuleCode);
""","")],"filter":SYNC,
  "expect":["AC31_case3_a_failed_local_revoked_record","AC31_case3_a_failed_local_granted_record"]},
 {"id":"R1-3","ac":"AC-28 (iii) (CT r1 m3, plan-diff removal without its record)","edits":[(E,
  "            await RevokeWithAuditAsync(tenantId, role, stale, keyOf.GetValueOrDefault(stale.PermissionId), code, ct);",
  "            await _rolePermissions.TryRemoveByIdAsync(stale.Id, tenantId, ct);")],"filter":ALLF,
  "expect":["AC28_iii_a_plan_diff_removal_writes_one_role_permission_revoked_under_its_derived_id"]},
 {"id":"R1-4","ac":"AC-10 (CT r1 m4, role lookup reaches the other tenant)","edits":[(RR,
  "            Builders<Role>.Filter.Eq(r => r.TenantId, tenantId),\n            Builders<Role>.Filter.Eq(r => r.IsDeleted, false)\n        );\n\n        return await Collection.Find(filter).FirstOrDefaultAsync(ct);",
  "            Builders<Role>.Filter.Ne(r => r.TenantId, tenantId),\n            Builders<Role>.Filter.Eq(r => r.IsDeleted, false)\n        );\n\n        return await Collection.Find(filter).FirstOrDefaultAsync(ct);")],"filter":MONGO,
  "expect":["AC12_real_mongo"]},
 {"id":"R1-6","ac":"CT r1 m6 (convention path swallows the depot revoke failure)","edits":[(E,
  "        await RevokeStaleModulesAsync(tenantId, entitled, actor, ct, failures, PutawayPickingPackingEntitlementGrantProfile.AppliesTo);",
  "        await RevokeStaleModulesAsync(tenantId, entitled, actor, ct);")],"filter":SYNC,
  "expect":["Sync_by_codes_returns_the_depot_revoke_failure_and_the_rows_stay"]},
]

# anchors refreshed after bf9f67944
_GET = """    public async Task<Role?> GetByNameAndTenantAsync(string name, Guid tenantId, CancellationToken ct)
    {
        var filter = Builders<Role>.Filter.And(
            Builders<Role>.Filter.Eq(r => r.Name, name),
            Builders<Role>.Filter.Eq(r => r.TenantId, tenantId),"""
_DEF = """        foreach (var permission in permissions)
        {
            var key = permission.Key;"""
for _sp in SPECS:
    if _sp["id"] == "R1-4":
        _sp["edits"] = [(RR, _GET, _GET.replace("Filter.Eq(r => r.TenantId, tenantId)", "Filter.Ne(r => r.TenantId, tenantId)"))]
    if _sp["id"] == "AC8":
        _sp["edits"] = [(P, _DEF, _DEF.replace("in permissions)", "in permissions.Where(_ => false))"))]

# CT round 1, item 4 — measured on AC12 alone (other tests' wrong-tenant leftovers broke the fixture's index build, and a
# role-lookup-only sabotage never writes to B because every write is tenant-filtered).
_AC12 = "FullyQualifiedName~PutawayPickingPackingPermissionOnboardingMongoTests.AC12_real_mongo"
_NARROW = """        if (personalDataIds.Count == 0)
        {
            return;
        }
"""
for _sp in SPECS:
    if _sp["id"] == "AC10":
        _sp["filter"] = _AC12
    if _sp["id"] == "R1-4":
        _sp["ac"] = "AC-10 (CT r1 m4, the narrowing uses the all-tenant delete)"
        _sp["edits"] = [(E, _NARROW, _NARROW + "        foreach (var sabotageId in personalDataIds) await _rolePermissions.RemoveByPermissionIdAsync(sabotageId, ct);\n")]
        _sp["filter"] = _AC12
