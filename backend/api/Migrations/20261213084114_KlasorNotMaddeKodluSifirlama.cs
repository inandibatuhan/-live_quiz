using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace live_quiz.Migrations
{
    /// <inheritdoc />
    public partial class KlasorNotMaddeKodluSifirlama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eski baglanti (token) tabanli sifirlama kayitlari yeni kod sistemiyle kullanilamaz
            migrationBuilder.Sql("DELETE FROM \"SifreSifirlama\";");

            migrationBuilder.DropIndex(
                name: "IX_SifreSifirlama_KullaniciId",
                table: "SifreSifirlama");

            migrationBuilder.DropIndex(
                name: "IX_SifreSifirlama_TokenHash",
                table: "SifreSifirlama");

            migrationBuilder.RenameColumn(
                name: "TokenHash",
                table: "SifreSifirlama",
                newName: "KodHash");

            migrationBuilder.AddColumn<Guid>(
                name: "KlasorId",
                table: "Soru",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HataliDeneme",
                table: "SifreSifirlama",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "KlasorId",
                table: "Not",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Klasor",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    Tur = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Ad = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Renk = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klasor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Klasor_KullaniciGirisi_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotMadde",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NotId = table.Column<Guid>(type: "uuid", nullable: false),
                    Metin = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Tamamlandi = table.Column<bool>(type: "boolean", nullable: false),
                    Sira = table.Column<int>(type: "integer", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotMadde", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotMadde_Not_NotId",
                        column: x => x.NotId,
                        principalTable: "Not",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Soru_KlasorId",
                table: "Soru",
                column: "KlasorId");

            migrationBuilder.CreateIndex(
                name: "IX_SifreSifirlama_KullaniciId_OlusturulmaTarihi",
                table: "SifreSifirlama",
                columns: new[] { "KullaniciId", "OlusturulmaTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_Not_KlasorId",
                table: "Not",
                column: "KlasorId");

            migrationBuilder.CreateIndex(
                name: "IX_Klasor_KullaniciId_Tur_Ad",
                table: "Klasor",
                columns: new[] { "KullaniciId", "Tur", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotMadde_NotId_Sira",
                table: "NotMadde",
                columns: new[] { "NotId", "Sira" });

            migrationBuilder.AddForeignKey(
                name: "FK_Not_Klasor_KlasorId",
                table: "Not",
                column: "KlasorId",
                principalTable: "Klasor",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Soru_Klasor_KlasorId",
                table: "Soru",
                column: "KlasorId",
                principalTable: "Klasor",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Not_Klasor_KlasorId",
                table: "Not");

            migrationBuilder.DropForeignKey(
                name: "FK_Soru_Klasor_KlasorId",
                table: "Soru");

            migrationBuilder.DropTable(
                name: "Klasor");

            migrationBuilder.DropTable(
                name: "NotMadde");

            migrationBuilder.DropIndex(
                name: "IX_Soru_KlasorId",
                table: "Soru");

            migrationBuilder.DropIndex(
                name: "IX_SifreSifirlama_KullaniciId_OlusturulmaTarihi",
                table: "SifreSifirlama");

            migrationBuilder.DropIndex(
                name: "IX_Not_KlasorId",
                table: "Not");

            migrationBuilder.DropColumn(
                name: "KlasorId",
                table: "Soru");

            migrationBuilder.DropColumn(
                name: "HataliDeneme",
                table: "SifreSifirlama");

            migrationBuilder.DropColumn(
                name: "KlasorId",
                table: "Not");

            migrationBuilder.RenameColumn(
                name: "KodHash",
                table: "SifreSifirlama",
                newName: "TokenHash");

            migrationBuilder.CreateIndex(
                name: "IX_SifreSifirlama_KullaniciId",
                table: "SifreSifirlama",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_SifreSifirlama_TokenHash",
                table: "SifreSifirlama",
                column: "TokenHash",
                unique: true);
        }
    }
}
