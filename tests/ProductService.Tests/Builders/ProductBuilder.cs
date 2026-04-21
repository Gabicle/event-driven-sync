using ProductService.Models;

namespace ProductService.Tests.Builders;


public class ProductBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Wireless Headphones";
    private string _description = "Noise cancelling over-ear headphones";
    private decimal _price = 149.99m;
    private string _category = "Electronics";
    private DateTime _createdAt = DateTime.UtcNow;

    public ProductBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public ProductBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProductBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public ProductBuilder WithPrice(decimal price)
    {
        _price = price;
        return this;
    }

    public ProductBuilder WithCategory(string category)
    {
        _category = category;
        return this;
    }

    public Product Build() =>
        new()
        {
            Id = _id,
            Name = _name,
            Description = _description,
            Price = _price,
            Category = _category,
            CreatedAt = _createdAt
        };
}
