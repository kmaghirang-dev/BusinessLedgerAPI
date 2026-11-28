using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.DropDownDetails
{
    // Shared by Create and Update: a detail of a dependent list must name a parent from the parent list, and only then.
    internal static class DropDownDetailParentRule
    {
        public static async Task EnsureValidAsync(Domain.Entities.DropDownCategory category, Guid? parentDetailId, IDropDownDetailsRepository detailsRepository)
        {
            if (category.ParentDropDownCategoryId == null)
            {
                if (parentDetailId != null) throw new BadRequestException($"{category.Value} has no parent list, so its values cannot have a parent value.");
                return;
            }

            if (parentDetailId == null) throw new BadRequestException($"Values of {category.Value} need a parent value.");

            var parent = await detailsRepository.GetByIdAsync(parentDetailId.Value);
            if (parent == null || parent.DropDownCategoryId != category.ParentDropDownCategoryId)
                throw new BadRequestException("The parent value does not belong to the parent list.");
        }
    }
}
