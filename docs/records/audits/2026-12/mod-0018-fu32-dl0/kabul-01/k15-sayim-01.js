// K-15 read-only count (MOD-0018-FU32 DL-0). Reads only: find / countDocuments / aggregate. No writes.
const KEY = "crm.account-ship-to.read";
const out = {db: db.getName(), key: KEY};
const perms = db.permissions.find({Key: KEY}, {_id: 1, IsDeleted: 1, Module: 1}).toArray();
out.permission_docs = perms.map(p => ({IsDeleted: p.IsDeleted, Module: p.Module}));
const permIds = perms.map(p => p._id);
const viewers = db.roles.find({Name: "Viewer", IsSystem: true, IsDeleted: false}, {_id: 1, TenantId: 1}).toArray();
out.viewer_system_roles = viewers.length;
out.viewer_tenants = new Set(viewers.map(v => String(v.TenantId))).size;
const vIds = viewers.map(v => v._id);
const rows = db.rolePermissions.aggregate([
  {$match: {RoleId: {$in: vIds}, PermissionId: {$in: permIds}, IsDeleted: false}},
  {$group: {_id: {GrantSource: {$ifNull: ["$GrantSource", "(alan yok)"]}, SourceModuleCode: {$ifNull: ["$SourceModuleCode", null]}}, n: {$sum: 1}, tenants: {$addToSet: "$TenantId"}}},
  {$project: {_id: 0, GrantSource: "$_id.GrantSource", SourceModuleCode: "$_id.SourceModuleCode", n: 1, tenants: {$size: "$tenants"}}}
]).toArray();
out.viewer_rows_not_deleted_by_source = rows;
out.viewer_rows_not_deleted_total = rows.reduce((a, r) => a + r.n, 0);
out.viewer_rows_soft_deleted = db.rolePermissions.countDocuments({RoleId: {$in: vIds}, PermissionId: {$in: permIds}, IsDeleted: true});
const all = db.rolePermissions.countDocuments({PermissionId: {$in: permIds}, IsDeleted: false});
out.all_roles_rows_not_deleted = all;
printjson(out);
