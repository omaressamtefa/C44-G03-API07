using DomainLibrary.Models.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLibrary.Contracts
{
    public interface IBasketRepository
    {
        Task<Basket?> GetBasketAsync(string key);
        Task<Basket?> CreateOrUpdateBasketAsync(Basket basket, TimeSpan? timeToLive = null);
        Task<bool> DeleteBasketAsync(string key);
    }
}
