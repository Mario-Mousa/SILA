-- ============================================================================
-- SILA (SilaDb) — Database Schema & Data Integrity Verification Queries
-- Execute against SilaDb in SSMS, Azure Data Studio, or sqlcmd
-- ============================================================================

-- 1. Verify all 11 SILA domain tables + ASP.NET Core Identity tables exist
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- 2. Verify non-negative inventory check constraint (Layer 3 Anti-Overselling)
SELECT
    cc.name AS ConstraintName,
    t.name AS TableName,
    cc.definition AS CheckDefinition
FROM sys.check_constraints cc
INNER JOIN sys.tables t ON cc.parent_object_id = t.object_id
WHERE t.name = 'MaterialListings';

-- 3. Verify RowVersion optimistic concurrency token on MaterialListings
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'MaterialListings' AND COLUMN_NAME = 'RowVersion';

-- 4. Verify seeded Identity Roles and User distribution
SELECT r.Name AS RoleName, COUNT(ur.UserId) AS UserCount
FROM AspNetRoles r
LEFT JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
GROUP BY r.Name
ORDER BY r.Name;

-- 5. Verify Organizations by Type, VerificationStatus, and SubscriptionPlan
SELECT
    CASE Type WHEN 1 THEN 'Brand' WHEN 2 THEN 'Factory' WHEN 3 THEN 'Supplier' END AS OrganizationType,
    CASE VerificationStatus WHEN 1 THEN 'Unverified' WHEN 2 THEN 'PendingReview' WHEN 3 THEN 'Verified' WHEN 4 THEN 'Rejected' END AS VerificationStatus,
    CASE SubscriptionPlan WHEN 0 THEN 'Free' WHEN 1 THEN 'Pro' WHEN 2 THEN 'Enterprise' END AS SubscriptionPlan,
    COUNT(*) AS TotalOrganizations
FROM Organizations
GROUP BY Type, VerificationStatus, SubscriptionPlan
ORDER BY Type, SubscriptionPlan DESC;

-- 6. Verify SubscriptionUpgradeRequests table & workflow records
SELECT
    ur.Id,
    o.Name AS OrganizationName,
    CASE ur.RequestedPlan WHEN 0 THEN 'Free' WHEN 1 THEN 'Pro' WHEN 2 THEN 'Enterprise' END AS RequestedPlan,
    CASE ur.Status WHEN 1 THEN 'Pending' WHEN 2 THEN 'Approved' WHEN 3 THEN 'Rejected' END AS RequestStatus,
    ur.PaymentReference,
    ur.CreatedAt,
    ur.ReviewedAt
FROM SubscriptionUpgradeRequests ur
INNER JOIN Organizations o ON ur.OrganizationId = o.Id
ORDER BY ur.CreatedAt DESC;

-- 7. Verify catalog listings & confirm zero negative stock
SELECT
    COUNT(*) AS TotalListings,
    SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveListings,
    SUM(CASE WHEN AvailableQuantity = 0 THEN 1 ELSE 0 END) AS OutOfStockListings,
    MIN(AvailableQuantity) AS MinimumStock
FROM MaterialListings;

-- 8. Audit trail integrity check: StatusHistories & StockMovements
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
