using Mon_E_commerce.Models;
using System.Diagnostics.CodeAnalysis;

namespace Mon_E_commerce.Comparers
{
    public class CategoryComparer : IEqualityComparer<Category>
    {
        public bool Equals(Category? x, Category? y)
        {
            if(x == null || y == null) return false;
            return x.Name.Equals(y.Name, StringComparison.OrdinalIgnoreCase);
        }

        public int GetHashCode([DisallowNull] Category obj)
        {
            if (obj is null) return 0;

            //Get hash code for the Name field if it is not null.
            int hashProductName = obj.Name == null ? 0 : obj.Name.GetHashCode();

            //Calculate the hash code for the product.
            return hashProductName;
        }
    }
}
