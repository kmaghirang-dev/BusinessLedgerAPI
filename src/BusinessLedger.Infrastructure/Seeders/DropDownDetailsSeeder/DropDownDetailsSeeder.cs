using Microsoft.EntityFrameworkCore;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLedger.Infrastructure.Seeders.DropDownDetailsSeeder
{
    internal class DropDownDetailsSeeder(MyApplicationDbContext dbContext) : IDropDownDetailsSeeder
    {
        public async Task Seed()
        {
            try
            {
                if (await dbContext.Database.CanConnectAsync())
                {
                    var list = await dbContext.DropDownCategories
                        .Include(x => x.DropDownDetails)
                        .ToListAsync();

                    var mediaType = GetDataMediaType();
                    var status = GetDataMediaStatus();

                    AddDetails(list, mediaType);
                    AddDetails(list, status);
                    AddLedgerDropDowns(list);

                    if (dbContext.ChangeTracker.HasChanges())
                        await dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void AddDetails(List<DropDownCategory> list, IEnumerable<DropDownDetail> details)
        {
            foreach (var detail in details)
            {
                var category = GetOrAddCategory(list, detail.DropDownCategory!);

                // The same description may exist in other categories, but only once within this one.
                if (category.DropDownDetails!.Any(x => string.Equals(x.DisplayValue, detail.DisplayValue, StringComparison.OrdinalIgnoreCase))) continue;

                detail.DropDownCategoryId = category.DropDownCategoryId;
                detail.DropDownCategory = category;
                category.DropDownDetails!.Add(detail);
                dbContext.DropDownDetails.Add(detail);
            }
        }

        // Ledger master data. Dependent lists name their parent: a transaction category belongs to a transaction type,
        // and a status belongs to a financial effect, which decides how reports count it. Matched by Code, so re-runs only add what is missing.
        private void AddLedgerDropDowns(List<DropDownCategory> list)
        {
            var businessCategory = GetOrAddLedgerCategory(list, DropDownCategoryValues.BusinessCategory, null);
            var transactionType = GetOrAddLedgerCategory(list, DropDownCategoryValues.TransactionType, null);
            var transactionCategory = GetOrAddLedgerCategory(list, DropDownCategoryValues.TransactionCategory, transactionType);
            var financialEffect = GetOrAddLedgerCategory(list, DropDownCategoryValues.FinancialEffect, null);
            var transactionStatus = GetOrAddLedgerCategory(list, DropDownCategoryValues.TransactionStatus, financialEffect);

            GetOrAddLedgerDetail(businessCategory, "TRUCK", "Truck", null);
            GetOrAddLedgerDetail(businessCategory, "PERSON", "Person", null);
            GetOrAddLedgerDetail(businessCategory, "SITE", "Site", null);
            GetOrAddLedgerDetail(businessCategory, "COMPANY", "Company", null);
            GetOrAddLedgerDetail(businessCategory, "PROJECT", "Project", null);
            GetOrAddLedgerDetail(businessCategory, "OTHER", "Other", null);

            var moneyIn = GetOrAddLedgerDetail(transactionType, TransactionTypeCodes.MoneyIn, "Money In", null);
            var moneyOut = GetOrAddLedgerDetail(transactionType, TransactionTypeCodes.MoneyOut, "Money Out", null);

            GetOrAddLedgerDetail(transactionCategory, "SERVICES", "Services", moneyIn);
            GetOrAddLedgerDetail(transactionCategory, "OTHER_INCOME", "Other Income", moneyIn);
            GetOrAddLedgerDetail(transactionCategory, "GAS", "Gas", moneyOut);
            GetOrAddLedgerDetail(transactionCategory, "MAINTENANCE", "Maintenance", moneyOut);
            GetOrAddLedgerDetail(transactionCategory, "REPAIRS", "Repairs", moneyOut);
            GetOrAddLedgerDetail(transactionCategory, "TOLL_FEES", "Toll Fees", moneyOut);
            GetOrAddLedgerDetail(transactionCategory, "INSURANCE", "Insurance", moneyOut);
            GetOrAddLedgerDetail(transactionCategory, "TRUCK_LOAN", "Truck Loan", moneyOut);
            GetOrAddLedgerDetail(transactionCategory, "OTHER_EXPENSES", "Other Expenses", moneyOut);

            var settled = GetOrAddLedgerDetail(financialEffect, FinancialEffectCodes.Settled, "Settled (cash received or paid)", null);
            var outstanding = GetOrAddLedgerDetail(financialEffect, FinancialEffectCodes.Outstanding, "Outstanding (receivable or payable)", null);
            GetOrAddLedgerDetail(financialEffect, FinancialEffectCodes.Excluded, "Excluded from totals", null);

            GetOrAddLedgerDetail(transactionStatus, "PAID", "Paid", settled);
            GetOrAddLedgerDetail(transactionStatus, "PENDING", "Pending", outstanding);
            GetOrAddLedgerDetail(transactionStatus, "CREDIT", "Credit", outstanding);
        }

        private DropDownCategory GetOrAddLedgerCategory(List<DropDownCategory> list, string value, DropDownCategory? parent)
        {
            var existing = list.FirstOrDefault(x => string.Equals(x.Value, value, StringComparison.OrdinalIgnoreCase));
            var dateTime = DateTime.Now;

            if (existing == null)
            {
                existing = new DropDownCategory
                {
                    Value = value,
                    CreatedBy = "Seeder",
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownDetails = new List<DropDownDetail>()
                };
                dbContext.DropDownCategories.Add(existing);
                list.Add(existing);
            }

            if (parent != null && existing.ParentDropDownCategoryId != parent.DropDownCategoryId)
                existing.ParentDropDownCategory = parent;

            existing.DropDownDetails ??= new List<DropDownDetail>();
            return existing;
        }

        private DropDownDetail GetOrAddLedgerDetail(DropDownCategory category, string code, string displayValue, DropDownDetail? parent)
        {
            var existing = category.DropDownDetails!.FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
            var dateTime = DateTime.Now;

            if (existing == null)
            {
                existing = new DropDownDetail
                {
                    Code = code,
                    DisplayValue = displayValue,
                    CreatedBy = "Seeder",
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = category
                };
                category.DropDownDetails!.Add(existing);
                dbContext.DropDownDetails.Add(existing);
            }

            if (parent != null && existing.ParentDropDownDetailId == null)
                existing.ParentDropDownDetail = parent;

            return existing;
        }

        private DropDownCategory GetOrAddCategory(List<DropDownCategory> list, DropDownCategory category)
        {
            var existing = list.FirstOrDefault(x => string.Equals(x.Value, category.Value, StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                existing = category;
                dbContext.DropDownCategories.Add(existing);
                list.Add(existing);
            }

            existing.DropDownDetails ??= new List<DropDownDetail>();
            return existing;
        }

        private IEnumerable<DropDownDetail> GetDataMediaType()
        {
            var dateTime = DateTime.Now;
            var creator = "Seeder";

            var mediaType = new DropDownCategory
            {
                Value = DropDownCategoryValues.MediaType,
                CreatedBy = creator,
                DateCreated = dateTime,
                UpdatedBy = "",
                DateUpdated = dateTime,
                IsActive = true
            };

            return new List<DropDownDetail>
            {
                new DropDownDetail
                {
                    Code = "ANIME_SERIES",
                    DisplayValue = "Anime Series",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaType
                },
                new DropDownDetail
                {
                    Code = "ANIME_MOVIE",
                    DisplayValue = "Anime Movie",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaType
                },
                new DropDownDetail
                {
                    Code = "MOVIE",
                    DisplayValue = "Movie",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaType
                },
                new DropDownDetail
                {
                    Code = "SERIES",
                    DisplayValue = "Series",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaType
                },
                new DropDownDetail
                {
                    Code = "KDRAMA",
                    DisplayValue = "Kdrama",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaType
                },
            };
        }

        private IEnumerable<DropDownDetail> GetDataMediaStatus()
        {

            var dateTime = DateTime.Now;
            var creator = "Seeder";

            var mediaStatus = new DropDownCategory
            {
                Value = "MediaStatus",
                CreatedBy = creator,
                DateCreated = dateTime,
                UpdatedBy = "",
                DateUpdated = dateTime,
                IsActive = true
            };

            return new List<DropDownDetail>
            {
                new DropDownDetail
                {
                    Code = "DONE",
                    DisplayValue = "Done",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaStatus

                },
                new DropDownDetail
                {
                    Code = "PENDING",
                    DisplayValue = "Pending",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaStatus

                },
                new DropDownDetail
                {
                    Code = "WAITING",
                    DisplayValue = "Waiting for next season.",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaStatus
                },
                new DropDownDetail
                {
                    Code = "ONGOING",
                    DisplayValue = "On-going",
                    CreatedBy = creator,
                    DateCreated = dateTime,
                    UpdatedBy = "",
                    DateUpdated = dateTime,
                    IsActive = true,
                    DropDownCategory = mediaStatus
                },
            };
        }
    }
}
