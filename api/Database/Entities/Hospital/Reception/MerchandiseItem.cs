using System.Text.Json.Serialization;

namespace Api.Database.Entities.Hospital.Reception;


public class MerchandiseItem : Entity
{
    public int WooCommerceProductId { get; set; }

    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public decimal Price { get; set; }

    [JsonIgnore]
    public ICollection<MerchandiseCategory> MerchandiseCategories { get; set; } = [];
}
