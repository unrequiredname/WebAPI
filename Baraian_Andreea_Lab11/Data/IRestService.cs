using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Baraian_Andreea_Lab11.Models;

namespace Baraian_Andreea_Lab11.Data
{
    public interface IRestService
    {
        Task<List<ShopList>> RefreshDataAsync();
        Task SaveShopListAsync(ShopList shopList, bool isNewItem);
        Task DeleteShopListAsync(int id);
    }
}
