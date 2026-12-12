using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using System;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Cloudflare.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class CloudflareOpenApiClientTests : HostedUnitTest
{

    public CloudflareOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public void Finding_identifier_is_encoded_as_one_base64_path_segment()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider()) { BaseUrl = "https://example.invalid" };
        var client = new CloudflareOpenApiClient(adapter);
        var finding = client.Accounts["account"].DataSecurity.Posture.Findings[new byte[] { 251, 255 }];
        string path = finding.ToGetRequestInformation().URI.AbsolutePath;
        if (!path.EndsWith("/findings/%2B%2F8%3D", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(path);

        string child = finding.Instances.ToGetRequestInformation().URI.AbsolutePath;
        if (child != path + "/instances")
            throw new InvalidOperationException(child);
    }
}
