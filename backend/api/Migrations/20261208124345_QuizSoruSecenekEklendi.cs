using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace live_quiz.Migrations
{
    /// <inheritdoc />
    public partial class QuizSoruSecenekEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quiz",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    Baslik = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    KapakGorselId = table.Column<Guid>(type: "uuid", nullable: true),
                    VarsayilanPuanlamaTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    VarsayilanSureSaniye = table.Column<int>(type: "integer", nullable: false),
                    SilinmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quiz", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quiz_KullaniciGirisi_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Soru",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    SoruTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Metin = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Sira = table.Column<int>(type: "integer", nullable: false),
                    SureSaniye = table.Column<int>(type: "integer", nullable: false),
                    Puan = table.Column<int>(type: "integer", nullable: false),
                    KlasikCevap = table.Column<string>(type: "text", nullable: true),
                    YapayZekaIleMi = table.Column<bool>(type: "boolean", nullable: false),
                    KaynakBelgeId = table.Column<Guid>(type: "uuid", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Soru", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Soru_Quiz_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quiz",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Secenek",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SoruId = table.Column<Guid>(type: "uuid", nullable: false),
                    Metin = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GorselId = table.Column<Guid>(type: "uuid", nullable: true),
                    Sira = table.Column<int>(type: "integer", nullable: false),
                    DogruMu = table.Column<bool>(type: "boolean", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Secenek", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Secenek_Soru_SoruId",
                        column: x => x.SoruId,
                        principalTable: "Soru",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_KullaniciId",
                table: "Quiz",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Secenek_SoruId_Sira",
                table: "Secenek",
                columns: new[] { "SoruId", "Sira" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Soru_QuizId_Sira",
                table: "Soru",
                columns: new[] { "QuizId", "Sira" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Secenek");

            migrationBuilder.DropTable(
                name: "Soru");

            migrationBuilder.DropTable(
                name: "Quiz");
        }
    }
}
