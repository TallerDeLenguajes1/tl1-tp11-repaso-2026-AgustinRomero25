using System.Text.Json;
using ProductInfo;

Console.WriteLine("==================== Store Management V1.0 ====================\n");

await ProccessInventory();

static async Task ProccessInventory()
{
    string FileName = "products1.json";    
    if(!File.Exists(FileName))
    {
        Console.WriteLine($"Error. The file {FileName} does not exist. Aborting...");
    } else
    {
        try
        {
            string body = await File.ReadAllTextAsync(FileName);

            var Options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
            
            List<ProductData> Data = JsonSerializer.Deserialize<List<ProductData>>(body, Options);
            
            float TotalStockValue = 0;
            bool NeedsReplenishment = false;

            List<ProductReport> ItemsReportList = new List<ProductReport>();

            for(int i = 0; i < Data.Count; i++)
            {
                TotalStockValue += Data[i].Price * Data[i].Stock;
                Console.WriteLine($"Total {Data[i].Name} Stock Value is ${TotalStockValue}");

                if(Data[i].Stock < 3)
                {
                    NeedsReplenishment = true;
                }

                if(NeedsReplenishment)
                {
                    Console.WriteLine("\nTHIS PRODUCT NEEDS REPLENISHMENT!!!");
                }

                ProductReport SingleReport = new ProductReport();
                SingleReport.Name = Data[i].Name;
                SingleReport.TotalStockValueByProduct = TotalStockValue;
                SingleReport.NeedsReplenishment = NeedsReplenishment;
                ItemsReportList.Add(SingleReport);

                TotalStockValue = 0;
                NeedsReplenishment = false;

                Console.WriteLine("============================================================\n");
            }

            string FinalJson = JsonSerializer.Serialize(ItemsReportList, Options);
            await File.WriteAllTextAsync("Report.json", FinalJson);
            Console.WriteLine("[Register Created] 'Report.json' has been saved successfully.\n");
        }
        catch (Exception)
        {
            Console.WriteLine("Service Unavailable.");
        }
    }

    Console.WriteLine("==================================== End ====================================");
}
