using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace live_quiz.Migrations
{
    /// <inheritdoc />
    public partial class OturumVeKatilimciEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eski canli oyun tablolari yeni semaya tasinmiyor; onlara bagli cevaplar da silinir
            // (silinmezse asagidaki yeni yabanci anahtar eklenemez).
            migrationBuilder.Sql("DELETE FROM \"KatilimciCevap\";");

            migrationBuilder.DropForeignKey(
                name: "FK_KatilimciCevap_Katilimci_KatilimciId",
                table: "KatilimciCevap");

            migrationBuilder.DropTable(
                name: "Katilimci");

            migrationBuilder.DropTable(
                name: "CanliOturum");

            migrationBuilder.CreateTable(
                name: "Oturumlar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    HostKullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    KatilimKodu = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PuanlamaTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IlerlemeTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AktifSoruSirasi = table.Column<int>(type: "integer", nullable: true),
                    BaslamaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BitisTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AktifSoruId = table.Column<Guid>(type: "uuid", nullable: true),
                    SoruBaslangic = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oturumlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Oturumlar_KullaniciGirisi_HostKullaniciId",
                        column: x => x.HostKullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Quiz_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quiz",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OturumKatilimcilari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OturumId = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<Guid>(type: "uuid", nullable: true),
                    GeciciMi = table.Column<bool>(type: "boolean", nullable: false),
                    TakmaAd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ToplamPuan = table.Column<int>(type: "integer", nullable: false),
                    BaglantiId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AyrilmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Anahtar = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OturumKatilimcilari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OturumKatilimcilari_KullaniciGirisi_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_OturumKatilimcilari_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OturumKatilimcilari_KullaniciId",
                table: "OturumKatilimcilari",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_OturumKatilimcilari_OturumId_TakmaAd",
                table: "OturumKatilimcilari",
                columns: new[] { "OturumId", "TakmaAd" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_HostKullaniciId",
                table: "Oturumlar",
                column: "HostKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_KatilimKodu",
                table: "Oturumlar",
                column: "KatilimKodu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_QuizId",
                table: "Oturumlar",
                column: "QuizId");

            migrationBuilder.AddForeignKey(
                name: "FK_KatilimciCevap_OturumKatilimcilari_KatilimciId",
                table: "KatilimciCevap",
                column: "KatilimciId",
                principalTable: "OturumKatilimcilari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KatilimciCevap_OturumKatilimcilari_KatilimciId",
                table: "KatilimciCevap");

            migrationBuilder.DropTable(
                name: "OturumKatilimcilari");

            migrationBuilder.DropTable(
                name: "Oturumlar");

            migrationBuilder.CreateTable(
                name: "CanliOturum",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AktifSoruId = table.Column<Guid>(type: "uuid", nullable: true),
                    AktifSoruNo = table.Column<int>(type: "integer", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Kod = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PuanlamaTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    SoruBaslangic = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SunucuKullaniciId = table.Column<Guid>(type: "uuid", nullable: false)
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
                name: "Katilimci",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Anahtar = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OturumId = table.Column<Guid>(type: "uuid", nullable: false),
                    TakmaAd = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ToplamPuan = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.AddForeignKey(
                name: "FK_KatilimciCevap_Katilimci_KatilimciId",
                table: "KatilimciCevap",
                column: "KatilimciId",
                principalTable: "Katilimci",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
