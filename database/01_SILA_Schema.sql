IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FullName] nvarchar(max) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [RecipientUserId] nvarchar(450) NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [LinkUrl] nvarchar(300) NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_AspNetUsers_RecipientUserId] FOREIGN KEY ([RecipientUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [Organizations] (
        [Id] int NOT NULL IDENTITY,
        [OwnerUserId] nvarchar(450) NOT NULL,
        [Type] int NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [City] nvarchar(100) NOT NULL,
        [ContactPhone] nvarchar(30) NOT NULL,
        [LogoPath] nvarchar(300) NULL,
        [InstagramUrl] nvarchar(300) NULL,
        [PortfolioText] nvarchar(2000) NULL,
        [Address] nvarchar(300) NULL,
        [VerificationStatus] int NOT NULL,
        [VerificationNote] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Organizations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Organizations_AspNetUsers_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [StatusHistories] (
        [Id] int NOT NULL IDENTITY,
        [RecordType] int NOT NULL,
        [RecordId] int NOT NULL,
        [FromStatus] nvarchar(50) NOT NULL,
        [ToStatus] nvarchar(50) NOT NULL,
        [ChangedByUserId] nvarchar(450) NOT NULL,
        [Note] nvarchar(500) NULL,
        [ChangedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StatusHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StatusHistories_AspNetUsers_ChangedByUserId] FOREIGN KEY ([ChangedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [ManufacturingRequests] (
        [Id] int NOT NULL IDENTITY,
        [BrandOrganizationId] int NOT NULL,
        [FactoryOrganizationId] int NOT NULL,
        [ProductType] nvarchar(100) NOT NULL,
        [DesignSpecification] nvarchar(2000) NOT NULL,
        [MaterialDescription] nvarchar(2000) NOT NULL,
        [Quantity] int NOT NULL,
        [CurrentOfferPrice] decimal(18,2) NOT NULL,
        [AttachmentPath] nvarchar(500) NULL,
        [Notes] nvarchar(1000) NULL,
        [Status] int NOT NULL,
        [DecisionNote] nvarchar(1000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_ManufacturingRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ManufacturingRequests_Organizations_BrandOrganizationId] FOREIGN KEY ([BrandOrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ManufacturingRequests_Organizations_FactoryOrganizationId] FOREIGN KEY ([FactoryOrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [MaterialListings] (
        [Id] int NOT NULL IDENTITY,
        [SupplierOrganizationId] int NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [Description] nvarchar(2000) NULL,
        [Unit] nvarchar(30) NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [AvailableQuantity] int NOT NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_MaterialListings] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_MaterialListing_AvailableQuantity_NonNegative] CHECK ([AvailableQuantity] >= 0),
        CONSTRAINT [FK_MaterialListings_Organizations_SupplierOrganizationId] FOREIGN KEY ([SupplierOrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [MaterialOrders] (
        [Id] int NOT NULL IDENTITY,
        [BuyerOrganizationId] int NOT NULL,
        [SupplierOrganizationId] int NOT NULL,
        [Status] int NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [RejectionReason] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_MaterialOrders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MaterialOrders_Organizations_BuyerOrganizationId] FOREIGN KEY ([BuyerOrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MaterialOrders_Organizations_SupplierOrganizationId] FOREIGN KEY ([SupplierOrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [VerificationDocuments] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationId] int NOT NULL,
        [DocumentType] nvarchar(50) NOT NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [UploadedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_VerificationDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VerificationDocuments_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [RequestOffers] (
        [Id] int NOT NULL IDENTITY,
        [ManufacturingRequestId] int NOT NULL,
        [OfferedByOrganizationId] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [Note] nvarchar(500) NULL,
        [RoundNumber] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RequestOffers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RequestOffers_ManufacturingRequests_ManufacturingRequestId] FOREIGN KEY ([ManufacturingRequestId]) REFERENCES [ManufacturingRequests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RequestOffers_Organizations_OfferedByOrganizationId] FOREIGN KEY ([OfferedByOrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [MaterialOrderLines] (
        [Id] int NOT NULL IDENTITY,
        [MaterialOrderId] int NOT NULL,
        [MaterialListingId] int NOT NULL,
        [MaterialNameSnapshot] nvarchar(150) NOT NULL,
        [UnitSnapshot] nvarchar(30) NOT NULL,
        [UnitPriceSnapshot] decimal(18,2) NOT NULL,
        [Quantity] int NOT NULL,
        [LineTotal] decimal(18,2) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_MaterialOrderLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MaterialOrderLines_MaterialListings_MaterialListingId] FOREIGN KEY ([MaterialListingId]) REFERENCES [MaterialListings] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MaterialOrderLines_MaterialOrders_MaterialOrderId] FOREIGN KEY ([MaterialOrderId]) REFERENCES [MaterialOrders] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE TABLE [StockMovements] (
        [Id] int NOT NULL IDENTITY,
        [MaterialListingId] int NOT NULL,
        [MaterialOrderId] int NOT NULL,
        [QuantityChange] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StockMovements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StockMovements_MaterialListings_MaterialListingId] FOREIGN KEY ([MaterialListingId]) REFERENCES [MaterialListings] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_StockMovements_MaterialOrders_MaterialOrderId] FOREIGN KEY ([MaterialOrderId]) REFERENCES [MaterialOrders] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManufacturingRequests_BrandOrganizationId] ON [ManufacturingRequests] ([BrandOrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManufacturingRequests_FactoryOrganizationId] ON [ManufacturingRequests] ([FactoryOrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManufacturingRequests_Status] ON [ManufacturingRequests] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialListings_Category] ON [MaterialListings] ([Category]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialListings_IsActive] ON [MaterialListings] ([IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialListings_SupplierOrganizationId] ON [MaterialListings] ([SupplierOrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialOrderLines_MaterialListingId] ON [MaterialOrderLines] ([MaterialListingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialOrderLines_MaterialOrderId] ON [MaterialOrderLines] ([MaterialOrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialOrders_BuyerOrganizationId] ON [MaterialOrders] ([BuyerOrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialOrders_Status] ON [MaterialOrders] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialOrders_SupplierOrganizationId] ON [MaterialOrders] ([SupplierOrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_RecipientUserId_IsRead] ON [Notifications] ([RecipientUserId], [IsRead]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Organizations_OwnerUserId] ON [Organizations] ([OwnerUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Organizations_Type] ON [Organizations] ([Type]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Organizations_VerificationStatus] ON [Organizations] ([VerificationStatus]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RequestOffers_ManufacturingRequestId] ON [RequestOffers] ([ManufacturingRequestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RequestOffers_OfferedByOrganizationId] ON [RequestOffers] ([OfferedByOrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StatusHistories_ChangedByUserId] ON [StatusHistories] ([ChangedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StatusHistories_RecordType_RecordId] ON [StatusHistories] ([RecordType], [RecordId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StockMovements_MaterialListingId] ON [StockMovements] ([MaterialListingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StockMovements_MaterialOrderId] ON [StockMovements] ([MaterialOrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_VerificationDocuments_OrganizationId] ON [VerificationDocuments] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261029164505_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261029164505_InitialCreate', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    ALTER TABLE [Organizations] ADD [SubscriptionExpiresAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    ALTER TABLE [Organizations] ADD [SubscriptionPlan] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    CREATE TABLE [SubscriptionUpgradeRequests] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationId] int NOT NULL,
        [RequestedPlan] int NOT NULL,
        [Status] int NOT NULL,
        [PaymentReference] nvarchar(100) NOT NULL,
        [Note] nvarchar(500) NULL,
        [AdminNote] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ReviewedAt] datetime2 NULL,
        CONSTRAINT [PK_SubscriptionUpgradeRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SubscriptionUpgradeRequests_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    CREATE INDEX [IX_Organizations_SubscriptionPlan] ON [Organizations] ([SubscriptionPlan]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    CREATE INDEX [IX_SubscriptionUpgradeRequests_OrganizationId_Status] ON [SubscriptionUpgradeRequests] ([OrganizationId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    CREATE INDEX [IX_SubscriptionUpgradeRequests_Status] ON [SubscriptionUpgradeRequests] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211145948_AddSubscriptionsAndUpgradeRequests'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211145948_AddSubscriptionsAndUpgradeRequests', N'10.0.14');
END;

COMMIT;
GO

