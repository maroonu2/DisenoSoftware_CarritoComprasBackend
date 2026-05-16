using System.Globalization;

namespace ShoppingCartBackend.Infrastructure;

public class FileService
{
    public List<Domain.Product> LoadCatalogFromFile(string filePath)
    {
        var products = new List<Domain.Product>();
        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines.Skip(1)) // Saltamos el encabezado
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(',');
            if (parts.Length < 4) continue;

            products.Add(new Domain.Product(
                Guid.NewGuid(),
                parts[0].Trim(),
                decimal.Parse(parts[1].Trim(), CultureInfo.InvariantCulture),
                parts[2].Trim(),
                int.Parse(parts[3].Trim())
            ));
        }
        return products;
    }
}
