using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JunctionLms.Api.Persistence.Migrations;

[DbContext(typeof(JunctionLmsIdentityDbContext))]
[Migration("202612180002_IdentityInitialCreate")]
public sealed class IdentityInitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE AspNetRoles (
                Id varchar(255) NOT NULL,
                Name varchar(256) NULL,
                NormalizedName varchar(256) NULL,
                ConcurrencyStamp longtext NULL,
                CONSTRAINT PK_AspNetRoles PRIMARY KEY (Id),
                UNIQUE INDEX RoleNameIndex (NormalizedName)
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE AspNetUsers (
                Id varchar(255) NOT NULL,
                UserName varchar(256) NULL,
                NormalizedUserName varchar(256) NULL,
                Email varchar(256) NULL,
                NormalizedEmail varchar(256) NULL,
                EmailConfirmed tinyint(1) NOT NULL,
                PasswordHash longtext NULL,
                SecurityStamp longtext NULL,
                ConcurrencyStamp longtext NULL,
                PhoneNumber longtext NULL,
                PhoneNumberConfirmed tinyint(1) NOT NULL,
                TwoFactorEnabled tinyint(1) NOT NULL,
                LockoutEnd datetime(6) NULL,
                LockoutEnabled tinyint(1) NOT NULL,
                AccessFailedCount int NOT NULL,
                CONSTRAINT PK_AspNetUsers PRIMARY KEY (Id),
                UNIQUE INDEX EmailIndex (NormalizedEmail),
                UNIQUE INDEX UserNameIndex (NormalizedUserName)
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE AspNetRoleClaims (
                Id int NOT NULL AUTO_INCREMENT,
                RoleId varchar(255) NOT NULL,
                ClaimType longtext NULL,
                ClaimValue longtext NULL,
                CONSTRAINT PK_AspNetRoleClaims PRIMARY KEY (Id),
                CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId
                    FOREIGN KEY (RoleId) REFERENCES AspNetRoles (Id) ON DELETE CASCADE,
                INDEX IX_AspNetRoleClaims_RoleId (RoleId)
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE AspNetUserClaims (
                Id int NOT NULL AUTO_INCREMENT,
                UserId varchar(255) NOT NULL,
                ClaimType longtext NULL,
                ClaimValue longtext NULL,
                CONSTRAINT PK_AspNetUserClaims PRIMARY KEY (Id),
                CONSTRAINT FK_AspNetUserClaims_AspNetUsers_UserId
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE,
                INDEX IX_AspNetUserClaims_UserId (UserId)
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE AspNetUserLogins (
                LoginProvider varchar(255) NOT NULL,
                ProviderKey varchar(255) NOT NULL,
                ProviderDisplayName longtext NULL,
                UserId varchar(255) NOT NULL,
                CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey),
                CONSTRAINT FK_AspNetUserLogins_AspNetUsers_UserId
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE,
                INDEX IX_AspNetUserLogins_UserId (UserId)
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE AspNetUserRoles (
                UserId varchar(255) NOT NULL,
                RoleId varchar(255) NOT NULL,
                CONSTRAINT PK_AspNetUserRoles PRIMARY KEY (UserId, RoleId),
                CONSTRAINT FK_AspNetUserRoles_AspNetUsers_UserId
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE,
                CONSTRAINT FK_AspNetUserRoles_AspNetRoles_RoleId
                    FOREIGN KEY (RoleId) REFERENCES AspNetRoles (Id) ON DELETE CASCADE,
                INDEX IX_AspNetUserRoles_RoleId (RoleId)
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE AspNetUserTokens (
                UserId varchar(255) NOT NULL,
                LoginProvider varchar(255) NOT NULL,
                Name varchar(255) NOT NULL,
                Value longtext NULL,
                CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name),
                CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE
            ) CHARACTER SET utf8mb4;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE AspNetUserTokens;");
        migrationBuilder.Sql("DROP TABLE AspNetUserRoles;");
        migrationBuilder.Sql("DROP TABLE AspNetUserLogins;");
        migrationBuilder.Sql("DROP TABLE AspNetUserClaims;");
        migrationBuilder.Sql("DROP TABLE AspNetRoleClaims;");
        migrationBuilder.Sql("DROP TABLE AspNetUsers;");
        migrationBuilder.Sql("DROP TABLE AspNetRoles;");
    }
}
