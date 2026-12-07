-- ═══════════ HANDOFF ═══════════════════════════════════
-- Task:        T4.4 / DEPI Final Deliverables
-- What exists: Verification & Inspection T-SQL Queries for SILA (SilaDb)
-- Depends on:  01_SILA_Schema.sql, DbSeeder.cs
-- How to test: Execute against SilaDb in SSMS / Azure Data Studio / sqlcmd
-- ═══════════════════════════════════════════════════════

-- 1. Verify all domain and Identity tables exist
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- 2. Verify non-negative inventory check constraint (BR-01 / BR-03)
SELECT
    cc.name AS ConstraintName,
    t.name AS TableName,
    cc.definition AS CheckDefinition
FROM sys.check_constraints cc
INNER JOIN sys.tables t ON cc.parent_object_id = t.object_id
WHERE t.name = 'MaterialListings';

-- 3. Verify RowVersion concurrency token column on MaterialListings
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'MaterialListings' AND COLUMN_NAME = 'RowVersion';

-- 4. Verify seeded Roles and Organization distribution
SELECT r.Name AS RoleName, COUNT(ur.UserId) AS UserCount
FROM AspNetRoles r
LEFT JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
GROUP BY r.Name
ORDER BY r.Name;

SELECT
    CASE Type WHEN 1 THEN 'Brand' WHEN 2 THEN 'Factory' WHEN 3 THEN 'Supplier' END AS OrganizationType,
    CASE VerificationStatus WHEN 1 THEN 'Unverified' WHEN 2 THEN 'PendingReview' WHEN 3 THEN 'Verified' WHEN 4 THEN 'Rejected' END AS VerificationStatus,
    COUNT(*) AS TotalOrganizations
FROM Organizations
GROUP BY Type, VerificationStatus
ORDER BY Type, VerificationStatus;

-- 5. Verify catalog listings & ensure zero negative stock (BR-01)
SELECT
    COUNT(*) AS TotalListings,
    SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveListings,
    SUM(CASE WHEN AvailableQuantity = 0 THEN 1 ELSE 0 END) AS OutOfStockListings,
    MIN(AvailableQuantity) AS MinimumStock
FROM MaterialListings;

-- 6. Audit trail integrity check: StatusHistories & StockMovements (BR-08, BR-09)
SELECT RecordType, COUNT(*) AS AuditEntries
FROM StatusHistories
GROUP BY RecordType;

SELECT TOP 20
    sm.Id,
    sm.MaterialListingId,
    sm.MaterialOrderId,
    sm.QuantityChange,
    sm.CreatedAt
FROM StockMovements sm
ORDER BY sm.CreatedAt DESC;

