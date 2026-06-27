using System.Text.Json.Serialization;

namespace ProductInfo
{
    public class ProductData
    {
        private int id;
        private string name;
        private float price;
        private int stock;
        private string category;

        [JsonPropertyName("Id")] 
        public int Id {get => id; set => id = value;}

        [JsonPropertyName("Name")] 
        public string Name {get => name; set => name = value;}

        [JsonPropertyName("Price")] 
        public float Price {get => price; set => price = value;}

        [JsonPropertyName("Stock")] 
        public int Stock {get => stock; set => stock = value;}

        
        [JsonPropertyName("Category")] 
        public string Category {get => category; set => category = value;}
    }

    public class ProductReport
    {
        private string name;
        private float totalStockValueByProduct;
        private bool needsReplenishment;

        public string Name {get => name; set => name = value;}
        public float TotalStockValueByProduct {get => totalStockValueByProduct; set => totalStockValueByProduct = value;}

        public bool NeedsReplenishment {get => needsReplenishment; set => needsReplenishment = value;}
    }
}