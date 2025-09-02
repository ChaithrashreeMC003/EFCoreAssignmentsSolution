using Assesment11_RepositryPattern.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assesment11_RepositryPattern.Repositoires
{
    public interface IProductRepository
    {
        void Add(Product product);
        List<Product> GetAbovePrice(decimal price);
        void Delete(int id);
    }
}
