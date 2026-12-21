using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace live_quiz.Migrations
{
    /// <inheritdoc />
    public partial class OturumSorusuVeCevabiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KatilimciCevap");

            migrationBuilder.DropColumn(
                name: "AktifSoruId",
                table: "Oturumlar");

            migrationBuilder.DropColumn(
                name: "SoruBaslangic",
                table: "Oturumlar");

            migrationBuilder.CreateTable(
                name: "OturumSorulari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OturumId = table.Column<Guid>(type: "uuid", nullable: false),
                    SoruId = table.Column<Guid>(type: "uuid", nullable: false),
                    Sira = table.Column<int>(type: "integer", nullable: false),
                    Puan = table.Column<int>(type: "integer", nullable: false),
                    SureSaniye = table.Column<int>(type: "integer", nullable: false),
                    BaslamaZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BitisZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OturumSorulari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OturumSorulari_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OturumSorulari_Soru_SoruId",
                        column: x => x.SoruId,
                        principalTable: "Soru",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OturumCevaplari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OturumSorusuId = table.Column<Guid>(type: "uuid", nullable: false),
                    OturumKatilimcisiId = table.Column<Guid>(type: "uuid", nullable: false),
                    SecenekId = table.Column<Guid>(type: "uuid", nullable: true),
                    KlasikCevapMetni = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    CevapSuresiMs = table.Column<int>(type: "integer", nullable: false),
                    DogruMu = table.Column<bool>(type: "boolean", nullable: true),
                    DegerlendirmeDurumu = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    YapayZekaPuani = table.Column<int>(type: "integer", nullable: true),
                    YapayZekaGeriBildirimi = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    KazanilanPuan = table.Column<int>(type: "integer", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OturumCevaplari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OturumCevaplari_OturumKatilimcilari_OturumKatilimcisiId",
                        column: x => x.OturumKatilimcisiId,
                        principalTable: "OturumKatilimcilari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OturumCevaplari_OturumSorulari_OturumSorusuId",
                        column: x => x.OturumSorusuId,
                        principalTable: "OturumSorulari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OturumCevaplari_Secenek_SecenekId",
                        column: x => x.SecenekId,
                        principalTable: "Secenek",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OturumCevaplari_OturumKatilimcisiId",
                table: "OturumCevaplari",
                column: "OturumKatilimcisiId");

            migrationBuilder.CreateIndex(
                name: "IX_OturumCevaplari_OturumSorusuId_OturumKatilimcisiId",
                table: "OturumCevaplari",
                columns: new[] { "OturumSorusuId", "OturumKatilimcisiId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OturumCevaplari_SecenekId",
                table: "OturumCevaplari",
                column: "SecenekId");

            migrationBuilder.CreateIndex(
                name: "IX_OturumSorulari_OturumId_Sira",
                table: "OturumSorulari",
                columns: new[] { "OturumId", "Sira" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OturumSorulari_OturumId_SoruId",
                table: "OturumSorulari",
                columns: new[] { "OturumId", "SoruId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OturumSorulari_SoruId",
                table: "OturumSorulari",
                column: "SoruId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OturumCevaplari");

            migrationBuilder.DropTable(
                name: "OturumSorulari");

            migrationBuilder.AddColumn<Guid>(
                name: "AktifSoruId",
                table: "Oturumlar",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SoruBaslangic",
                table: "Oturumlar",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KatilimciCevap",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DogruMu = table.Column<bool>(type: "boolean", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    KatilimciId = table.Column<Guid>(type: "uuid", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Puan = table.Column<int>(type: "integer", nullable: false),
                    SecenekId = table.Column<Guid>(type: "uuid", nullable: false),
                    SoruId = table.Column<Guid>(type: "uuid", nullable: false),
                    SureMs = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KatilimciCevap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KatilimciCevap_OturumKatilimcilari_KatilimciId",
                        column: x => x.KatilimciId,
                        principalTable: "OturumKatilimcilari",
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
        }
    }
}
