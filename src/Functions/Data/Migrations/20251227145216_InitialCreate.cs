using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeReviewAnalyzer.Functions.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalysisJobs",
                columns: table => new
                {
                    JobId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RepositoryUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileCount = table.Column<int>(type: "int", nullable: false),
                    TotalViolations = table.Column<int>(type: "int", nullable: false),
                    TotalTokensUsed = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalysisJobs", x => x.JobId);
                });

            migrationBuilder.CreateTable(
                name: "FileAnalyses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ViolationCount = table.Column<int>(type: "int", nullable: false),
                    TotalLines = table.Column<int>(type: "int", nullable: false),
                    CodeLines = table.Column<int>(type: "int", nullable: false),
                    CommentLines = table.Column<int>(type: "int", nullable: false),
                    BlankLines = table.Column<int>(type: "int", nullable: false),
                    AverageCyclomaticComplexity = table.Column<double>(type: "float", nullable: false),
                    MaxCyclomaticComplexity = table.Column<int>(type: "int", nullable: false),
                    MaintainabilityIndex = table.Column<double>(type: "float", nullable: false),
                    AnalyzedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileAnalyses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileAnalyses_AnalysisJobs_JobId",
                        column: x => x.JobId,
                        principalTable: "AnalysisJobs",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Violations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileAnalysisId = table.Column<int>(type: "int", nullable: false),
                    RuleId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RuleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LineNumber = table.Column<int>(type: "int", nullable: false),
                    CharPosition = table.Column<int>(type: "int", nullable: false),
                    CodeSnippet = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Violations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Violations_FileAnalyses_FileAnalysisId",
                        column: x => x.FileAnalysisId,
                        principalTable: "FileAnalyses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AiExplanations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ViolationId = table.Column<int>(type: "int", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TokensUsed = table.Column<int>(type: "int", nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiExplanations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AiExplanations_Violations_ViolationId",
                        column: x => x.ViolationId,
                        principalTable: "Violations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiExplanations_ViolationId",
                table: "AiExplanations",
                column: "ViolationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalysisJobs_CompletedAt",
                table: "AnalysisJobs",
                column: "CompletedAt");

            migrationBuilder.CreateIndex(
                name: "IX_FileAnalyses_JobId",
                table: "FileAnalyses",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Violations_FileAnalysisId",
                table: "Violations",
                column: "FileAnalysisId");

            migrationBuilder.CreateIndex(
                name: "IX_Violations_Severity",
                table: "Violations",
                column: "Severity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiExplanations");

            migrationBuilder.DropTable(
                name: "Violations");

            migrationBuilder.DropTable(
                name: "FileAnalyses");

            migrationBuilder.DropTable(
                name: "AnalysisJobs");
        }
    }
}
