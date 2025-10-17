using NM.MyBudget.Backend.Domain.Kernel.Models;

namespace NM.MyBudget.Backend.Domain.BankAccounts.Models
{
    public class Category : BusinessModel
    {
        private readonly List<Category> _subCategories;
        public string Name { get; }
        public string Description { get; }
        public IReadOnlyCollection<Category> Subcategories => _subCategories.AsReadOnly();

        public Category(string name, string description)
        {
            Name = name;
            Description = description;
            this._subCategories = [];
        }
        public void AddSubcategory(Category subcategory)
        {
            this._subCategories.Add(subcategory);
        }
    }
}