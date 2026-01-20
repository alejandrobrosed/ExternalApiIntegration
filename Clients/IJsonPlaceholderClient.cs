namespace ExternalApiIntegration.Clients;

using ExternalApiIntegration.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IJsonPlaceholderClient
{
    Task<IEnumerable<ExternalPostDto>> GetPostsAsync();
}
