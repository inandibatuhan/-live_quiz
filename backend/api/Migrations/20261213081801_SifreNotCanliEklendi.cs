using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace live_quiz.Migrations
{
    /// <inheritdoc />
    public partial class SifreNotCanliEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CanliOturum",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    SunucuKullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kod = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PuanlamaTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AktifSoruNo = table.Column<int>(type: "integer", nullable: false),
                    AktifSoruId = table.Column<Guid>(type: "uuid", nullable: true),
                    SoruBaslangic = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BitisTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanliOturum", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CanliOturum_KullaniciGirisi_SunucuKullaniciId",
                        column: x => x.SunucuKullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CanliOturum_Quiz_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quiz",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Not",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    Baslik = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Icerik = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                    Renk = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Sabitlendi = table.Column<bool>(type: "boolean", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Not", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Not_KullaniciGirisi_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SifreSifirlama",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    KullanilmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SifreSifirlama", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SifreSifirlama_KullaniciGirisi_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Katilimci",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OturumId = table.Column<Guid>(type: "uuid", nullable: false),
                    TakmaAd = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Anahtar = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ToplamPuan = table.Column<int>(type: "integer", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Katilimci", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Katilimci_CanliOturum_OturumId",
                        column: x => x.OturumId,
                        principalTable: "CanliOturum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KatilimciCevap",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KatilimciId = table.Column<Guid>(type: "uuid", nullable: false),
                    SoruId = table.Column<Guid>(type: "uuid", nullable: false),
                    SecenekId = table.Column<Guid>(type: "uuid", nullable: false),
                    DogruMu = table.Column<bool>(type: "boolean", nullable: false),
                    Puan = table.Column<int>(type: "integer", nullable: false),
                    SureMs = table.Column<int>(type: "integer", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KatilimciCevap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KatilimciCevap_Katilimci_KatilimciId",
                        column: x => x.KatilimciId,
                        principalTable: "Katilimci",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KatilimciCevap_Secenek_SecenekId",
                        column: x => x.SecenekId,
                        principalTable: "Secenek",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KatilimciCevap_Soru_SoruId",
                        column: x => x.SoruId,
                        principalTable: "Soru",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CanliOturum_Kod",
                table: "CanliOturum",
                column: "Kod");

            migrationBuilder.CreateIndex(
                name: "IX_CanliOturum_QuizId",
                table: "CanliOturum",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_CanliOturum_SunucuKullaniciId",
                table: "CanliOturum",
                column: "SunucuKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Katilimci_OturumId_TakmaAd",
                table: "Katilimci",
                columns: new[] { "OturumId", "TakmaAd" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KatilimciCevap_KatilimciId_SoruId",
                table: "KatilimciCevap",
                columns: new[] { "KatilimciId", "SoruId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KatilimciCevap_SecenekId",
                table: "KatilimciCevap",
                column: "SecenekId");

            migrationBuilder.CreateIndex(
                name: "IX_KatilimciCevap_SoruId",
                table: "KatilimciCevap",
                column: "SoruId");

            migrationBuilder.CreateIndex(
                name: "IX_Not_KullaniciId",
                table: "Not",
                column: "KullaniciId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KatilimciCevap");

            migrationBuilder.DropTable(
                name: "Not");

            migrationBuilder.DropTable(
                name: "SifreSifirlama");

            migrationBuilder.DropTable(
                name: "Katilimci");

            migrationBuilder.DropTable(
                name: "CanliOturum");
        }
    }
}
