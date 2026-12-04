using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;

namespace MechanicShop.Api.OpenApi
{
    public class VersionInfoTransformer : IOpenApiDocumentTransformer
    {
        public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
        {
            String version = context.DocumentName;

            document.Info.Version = version;
            document.Info.Title = $"MechanicShop API {version}";

            return Task.CompletedTask;

        }
    }
}
