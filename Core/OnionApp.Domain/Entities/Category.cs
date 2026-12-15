using OnionApp.Domain.Entities.Common;

namespace OnionApp.Domain.Entities
{
    public class Category: BaseEntity
    {

        public string Name { get; set; }
        public IList<Product> Products { get; set; }

    }
}
