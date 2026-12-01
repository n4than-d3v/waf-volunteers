
namespace Api.Database.Entities.Hospital.Reception;

public class MerchandiseCategory : Entity
{
    public int WooCommerceCategoryId { get; set; }

    public string Name { get; set; }
    public string ImageUrl { get; set; }

    public ICollection<MerchandiseItem> MerchandiseItems { get; set; } = [];
}