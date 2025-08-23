using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSettings.Migrations.Oracle.Data.Migrations.OpenSettings.OpenSettingsDb
{
    /// <inheritdoc />
    public partial class OpenSettingsDbMigration_v1_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProviderId",
                table: "Users",
                newName: "PictureUrl");

            migrationBuilder.RenameColumn(
                name: "OAuthProvider",
                table: "Users",
                newName: "MiddleName");

            migrationBuilder.RenameColumn(
                name: "NameLowercase",
                table: "Users",
                newName: "Locale");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Users",
                newName: "IdentityProvider");

            migrationBuilder.RenameColumn(
                name: "AuthScheme",
                table: "Users",
                newName: "GivenNameLowercase");

            migrationBuilder.RenameColumn(
                name: "UpdatedOn",
                table: "SettingHistories",
                newName: "RestoredOn");

            migrationBuilder.RenameColumn(
                name: "ExpiryTime",
                table: "Locks",
                newName: "ExpiryDate");

            migrationBuilder.RenameColumn(
                name: "IpAddress",
                table: "Instances",
                newName: "RemoteIpAddress");

            migrationBuilder.AddColumn<int>(
                name: "AuthType",
                table: "Users",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Users",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FamilyName",
                table: "Users",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FamilyNameLowercase",
                table: "Users",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Users",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullNameLowercase",
                table: "Users",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GivenName",
                table: "Users",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Users",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "SettingHistories",
                type: "RAW(16)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "NUMBER(10)")
                .OldAnnotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");

            migrationBuilder.AddColumn<string>(
                name: "PackVersion",
                table: "Instances",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    KeyId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    MasterKey = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    FriendlyName = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Xml = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    EncryptionAlgorithm = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    ValidationAlgorithm = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    ActivationDate = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GlobalConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Key = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    KeyLowercase = table.Column<string>(type: "NVARCHAR2(450)", nullable: true),
                    Data = table.Column<byte[]>(type: "RAW(2000)", nullable: true),
                    ClientId = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    IdentifierId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SerializerType = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CompressionType = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CompressionLevel = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Version = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    CreatedById = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "RAW(2000)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GlobalConfigurations_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GlobalConfigurations_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProviderRegistries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Type = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ClientId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    ClientIdLowercase = table.Column<string>(type: "NVARCHAR2(450)", nullable: true),
                    InstanceDynamicId = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Scheme = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Host = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Port = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Region = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Version = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    PackVersion = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    LastHeartbeatOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderRegistries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GlobalConfigurationHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Key = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    KeyLowercase = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Data = table.Column<byte[]>(type: "RAW(2000)", nullable: true),
                    ClientId = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    IdentifierId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    SerializerType = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CompressionType = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CompressionLevel = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Version = table.Column<string>(type: "NVARCHAR2(450)", nullable: true),
                    Slug = table.Column<string>(type: "NVARCHAR2(450)", nullable: true),
                    GlobalConfigurationId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedById = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    RestoredOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    RestoredById = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "RAW(2000)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalConfigurationHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GlobalConfigurationHistories_GlobalConfigurations_GlobalConfigurationId",
                        column: x => x.GlobalConfigurationId,
                        principalTable: "GlobalConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GlobalConfigurationHistories_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GlobalConfigurationHistories_Users_RestoredById",
                        column: x => x.RestoredById,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LoginEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    StateId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Issuer = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Audience = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    ProviderRegistryId = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    UserId = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    RemoteIpAddress = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    UserAgent = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    AuthType = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    AuthMethod = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    AccessToken = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    AccessTokenExpiryDate = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: true),
                    RefreshToken = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    RefreshTokenExpiryDate = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: true),
                    Scopes = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    IsSuccessful = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    Metadata = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginEntries_ProviderRegistries_ProviderRegistryId",
                        column: x => x.ProviderRegistryId,
                        principalTable: "ProviderRegistries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_LoginEntries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurationHistories_CreatedById",
                table: "GlobalConfigurationHistories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurationHistories_GlobalConfigurationId",
                table: "GlobalConfigurationHistories",
                column: "GlobalConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurationHistories_RestoredById",
                table: "GlobalConfigurationHistories",
                column: "RestoredById");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurationHistories_Slug_GlobalConfigurationId",
                table: "GlobalConfigurationHistories",
                columns: new[] { "Slug", "GlobalConfigurationId" },
                unique: true,
                filter: "\"Slug\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurationHistories_Version",
                table: "GlobalConfigurationHistories",
                column: "Version");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurations_CreatedById",
                table: "GlobalConfigurations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurations_KeyLowercase_ClientId_IdentifierId",
                table: "GlobalConfigurations",
                columns: new[] { "KeyLowercase", "ClientId", "IdentifierId" },
                unique: true,
                filter: "\"KeyLowercase\" IS NOT NULL AND \"ClientId\" IS NOT NULL AND \"IdentifierId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalConfigurations_UpdatedById",
                table: "GlobalConfigurations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LoginEntries_CreatedOn",
                table: "LoginEntries",
                column: "CreatedOn");

            migrationBuilder.CreateIndex(
                name: "IX_LoginEntries_ProviderRegistryId",
                table: "LoginEntries",
                column: "ProviderRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginEntries_StateId",
                table: "LoginEntries",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginEntries_StateId_AuthMethod_CreatedOn_IsSuccessful",
                table: "LoginEntries",
                columns: new[] { "StateId", "AuthMethod", "CreatedOn", "IsSuccessful" });

            migrationBuilder.CreateIndex(
                name: "IX_LoginEntries_UserId",
                table: "LoginEntries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderRegistries_ClientIdLowercase",
                table: "ProviderRegistries",
                column: "ClientIdLowercase");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderRegistries_LastHeartbeatOn",
                table: "ProviderRegistries",
                column: "LastHeartbeatOn");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderRegistries_Type",
                table: "ProviderRegistries",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropTable(
                name: "GlobalConfigurationHistories");

            migrationBuilder.DropTable(
                name: "LoginEntries");

            migrationBuilder.DropTable(
                name: "GlobalConfigurations");

            migrationBuilder.DropTable(
                name: "ProviderRegistries");

            migrationBuilder.DropColumn(
                name: "AuthType",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FamilyName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FamilyNameLowercase",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FullNameLowercase",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "GivenName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PackVersion",
                table: "Instances");

            migrationBuilder.RenameColumn(
                name: "PictureUrl",
                table: "Users",
                newName: "ProviderId");

            migrationBuilder.RenameColumn(
                name: "MiddleName",
                table: "Users",
                newName: "OAuthProvider");

            migrationBuilder.RenameColumn(
                name: "Locale",
                table: "Users",
                newName: "NameLowercase");

            migrationBuilder.RenameColumn(
                name: "IdentityProvider",
                table: "Users",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "GivenNameLowercase",
                table: "Users",
                newName: "AuthScheme");

            migrationBuilder.RenameColumn(
                name: "RestoredOn",
                table: "SettingHistories",
                newName: "UpdatedOn");

            migrationBuilder.RenameColumn(
                name: "ExpiryDate",
                table: "Locks",
                newName: "ExpiryTime");

            migrationBuilder.RenameColumn(
                name: "RemoteIpAddress",
                table: "Instances",
                newName: "IpAddress");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SettingHistories",
                type: "NUMBER(10)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "RAW(16)")
                .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1");
        }
    }
}
