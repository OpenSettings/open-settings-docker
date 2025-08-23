using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSettings.Migrations.MySql.Data.Migrations.OpenSettings.OpenSettingsDb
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
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FamilyName",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FamilyNameLowercase",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FullNameLowercase",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "GivenName",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Users",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "SettingHistories",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddColumn<string>(
                name: "PackVersion",
                table: "Instances",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    KeyId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    MasterKey = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FriendlyName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Xml = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EncryptionAlgorithm = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ValidationAlgorithm = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ActivationDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Key = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    KeyLowercase = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Data = table.Column<byte[]>(type: "longblob", nullable: true),
                    ClientId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IdentifierId = table.Column<int>(type: "int", nullable: true),
                    SerializerType = table.Column<int>(type: "int", nullable: false),
                    CompressionType = table.Column<int>(type: "int", nullable: false),
                    CompressionLevel = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedById = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedById = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RowVersion = table.Column<byte[]>(type: "longblob", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: true)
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProviderRegistries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ClientIdLowercase = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InstanceDynamicId = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Scheme = table.Column<int>(type: "int", nullable: false),
                    Host = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Port = table.Column<int>(type: "int", nullable: false),
                    Region = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Version = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PackVersion = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastHeartbeatOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderRegistries", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalConfigurationHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Key = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    KeyLowercase = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Data = table.Column<byte[]>(type: "longblob", nullable: true),
                    ClientId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IdentifierId = table.Column<int>(type: "int", nullable: true),
                    SerializerType = table.Column<int>(type: "int", nullable: false),
                    CompressionType = table.Column<int>(type: "int", nullable: false),
                    CompressionLevel = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Slug = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    GlobalConfigurationId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RestoredOn = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RestoredById = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RowVersion = table.Column<byte[]>(type: "longblob", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalConfigurationHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GlobalConfigurationHistories_GlobalConfigurations_GlobalConf~",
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LoginEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    StateId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Issuer = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Audience = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ProviderRegistryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RemoteIpAddress = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserAgent = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AuthType = table.Column<int>(type: "int", nullable: false),
                    AuthMethod = table.Column<int>(type: "int", nullable: false),
                    AccessToken = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AccessTokenExpiryDate = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    RefreshToken = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefreshTokenExpiryDate = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    Scopes = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsSuccessful = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Metadata = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: true)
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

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
                unique: true);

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
                unique: true);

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
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");
        }
    }
}
