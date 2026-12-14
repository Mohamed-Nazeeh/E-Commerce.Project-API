using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce._ِApplication.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetAsync(string casheKey, CancellationToken ct = default);
        Task SetAsync(string casheKey, object casheValue, TimeSpan TimeToLive, CancellationToken ct = default);
    }
}
