using MassTransit;
using ReportingService.Models;

namespace ReportingService.Tests.Builders;

public class ProductChangeLogBuilder
{
    private Guid _id = NewId.NextGuid();
    private Guid _messageId = Guid.NewGuid();
    private Guid _productId = Guid.NewGuid();
    private string _eventType = "Created";
    private string _name = "Wireless Headphones";
    private decimal _price = 149.99m;
    private string _category = "Electronics";
    private DateTime _occurredAt = DateTime.UtcNow;

    public ProductChangeLogBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public ProductChangeLogBuilder WithMessageId(Guid messageId)
    {
        _messageId = messageId;
        return this;
    }

    public ProductChangeLogBuilder WithProductId(Guid productId)
    {
        _productId = productId;
        return this;
    }

    public ProductChangeLogBuilder WithEventType(string eventType)
    {
        _eventType = eventType;
        return this;
    }

    public ProductChangeLogBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProductChangeLogBuilder WithPrice(decimal price)
    {
        _price = price;
        return this;
    }

    public ProductChangeLogBuilder WithCategory(string category)
    {
        _category = category;
        return this;
    }

    public ProductChangeLogBuilder WithOccurredAt(DateTime occurredAt)
    {
        _occurredAt = occurredAt;
        return this;
    }

    public ProductChangeLog Build() =>
        new()
        {
            Id = _id,
            MessageId = _messageId,
            ProductId = _productId,
            EventType = _eventType,
            Name = _name,
            Price = _price,
            Category = _category,
            OccurredAt = _occurredAt
        };
}
