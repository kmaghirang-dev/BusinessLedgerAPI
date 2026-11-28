using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessLedger.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BusinessLedgerModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentDropDownDetailId",
                table: "DropDownDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentDropDownCategoryId",
                table: "DropDownCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BusinessRecords",
                columns: table => new
                {
                    BusinessRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    BusinessCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessRecords", x => x.BusinessRecordId);
                    table.ForeignKey(
                        name: "FK_BusinessRecords_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BusinessRecords_DropDownDetails_BusinessCategoryId",
                        column: x => x.BusinessCategoryId,
                        principalTable: "DropDownDetails",
                        principalColumn: "DropDownDetailId");
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    BusinessRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TransactionTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.TransactionId);
                    table.CheckConstraint("CK_Transactions_Amount", "[Amount] > 0");
                    table.ForeignKey(
                        name: "FK_Transactions_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transactions_BusinessRecords_BusinessRecordId",
                        column: x => x.BusinessRecordId,
                        principalTable: "BusinessRecords",
                        principalColumn: "BusinessRecordId");
                    table.ForeignKey(
                        name: "FK_Transactions_DropDownDetails_TransactionCategoryId",
                        column: x => x.TransactionCategoryId,
                        principalTable: "DropDownDetails",
                        principalColumn: "DropDownDetailId");
                    table.ForeignKey(
                        name: "FK_Transactions_DropDownDetails_TransactionStatusId",
                        column: x => x.TransactionStatusId,
                        principalTable: "DropDownDetails",
                        principalColumn: "DropDownDetailId");
                    table.ForeignKey(
                        name: "FK_Transactions_DropDownDetails_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "DropDownDetails",
                        principalColumn: "DropDownDetailId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DropDownDetails_ParentDropDownDetailId",
                table: "DropDownDetails",
                column: "ParentDropDownDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_DropDownCategories_ParentDropDownCategoryId",
                table: "DropDownCategories",
                column: "ParentDropDownCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRecords_BusinessCategoryId",
                table: "BusinessRecords",
                column: "BusinessCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessRecords_OwnerId_Name",
                table: "BusinessRecords",
                columns: new[] { "OwnerId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BusinessRecordId",
                table: "Transactions",
                column: "BusinessRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_OwnerId_TransactionDate",
                table: "Transactions",
                columns: new[] { "OwnerId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransactionCategoryId",
                table: "Transactions",
                column: "TransactionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransactionStatusId",
                table: "Transactions",
                column: "TransactionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransactionTypeId",
                table: "Transactions",
                column: "TransactionTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DropDownCategories_DropDownCategories_ParentDropDownCategoryId",
                table: "DropDownCategories",
                column: "ParentDropDownCategoryId",
                principalTable: "DropDownCategories",
                principalColumn: "DropDownCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_DropDownDetails_DropDownDetails_ParentDropDownDetailId",
                table: "DropDownDetails",
                column: "ParentDropDownDetailId",
                principalTable: "DropDownDetails",
                principalColumn: "DropDownDetailId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DropDownCategories_DropDownCategories_ParentDropDownCategoryId",
                table: "DropDownCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_DropDownDetails_DropDownDetails_ParentDropDownDetailId",
                table: "DropDownDetails");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "BusinessRecords");

            migrationBuilder.DropIndex(
                name: "IX_DropDownDetails_ParentDropDownDetailId",
                table: "DropDownDetails");

            migrationBuilder.DropIndex(
                name: "IX_DropDownCategories_ParentDropDownCategoryId",
                table: "DropDownCategories");

            migrationBuilder.DropColumn(
                name: "ParentDropDownDetailId",
                table: "DropDownDetails");

            migrationBuilder.DropColumn(
                name: "ParentDropDownCategoryId",
                table: "DropDownCategories");
        }
    }
}
