using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobTrack.Api.Migrations;

/// <inheritdoc />
public partial class _20261221180538_AddResumeMatch : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ResumeText",
            table: "Users",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "JobDescription",
            table: "JobApplications",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "MatchEngine",
            table: "JobApplications",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "MatchScore",
            table: "JobApplications",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "MatchSummary",
            table: "JobApplications",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "MatchedAt",
            table: "JobApplications",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "MatchedKeywords",
            table: "JobApplications",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "MissingKeywords",
            table: "JobApplications",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ResumeText",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "JobDescription",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "MatchEngine",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "MatchScore",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "MatchSummary",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "MatchedAt",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "MatchedKeywords",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "MissingKeywords",
            table: "JobApplications");
    }
}
