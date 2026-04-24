using SearchService.Models;

namespace SearchService.Tests.Builders;


public class ProductIndexBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Wireless Headphones";
    private string _description = "Noise cancelling over-ear headphones";
    private decimal _price = 149.99m;
    private string _category = "Electronics";
    private DateTime _lastIndexedAt = DateTime.UtcNow;

    public ProductIndexBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public ProductIndexBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProductIndexBuilder WithPrice(decimal price)
    {
        _price = price;
        return this;
    }

    public ProductIndexBuilder WithCategory(string category)
    {
        _category = category;
        return this;
    }

    public ProductIndex Build() =>
        new()
        {
            Id = _id,
            Name = _name,
            Description = _description,
            Price = _price,
            Category = _category,
            LastIndexedAt = _lastIndexedAt
        };
}
