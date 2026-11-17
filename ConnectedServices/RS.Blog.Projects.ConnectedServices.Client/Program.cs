using System;
using System.Net.Http;
using System.Threading;

using var fullClient = new HttpClient
{
    BaseAddress = new UriBuilder(Uri.UriSchemeHttp, "localhost", 5200).Uri,
};
var operationFullFirstClient = new FullAPI.FirstClient(fullClient);
_ = await operationFullFirstClient.NumberMethodAsync(CancellationToken.None).ConfigureAwait(false);
_ = await operationFullFirstClient.StringMethodAsync(CancellationToken.None).ConfigureAwait(false);
var operationFullSecondClient = new FullAPI.SecondClient(fullClient);
_ = await operationFullSecondClient.NumberMethodAsync(CancellationToken.None).ConfigureAwait(false);
_ = await operationFullSecondClient.StringMethodAsync(CancellationToken.None).ConfigureAwait(false);

using var coreClient = new HttpClient
{
    BaseAddress = new UriBuilder(Uri.UriSchemeHttp, "localhost", 5100).Uri,
};
var operationCoreFirstClient = new CoreAPI.FirstClient(coreClient);
_ = await operationCoreFirstClient.NumberMethodAsync(CancellationToken.None).ConfigureAwait(false);
_ = await operationCoreFirstClient.StringMethodAsync(CancellationToken.None).ConfigureAwait(false);
var operationCoreSecondClient = new CoreAPI.SecondClient(coreClient);
_ = await operationCoreSecondClient.NumberMethodAsync(CancellationToken.None).ConfigureAwait(false);
_ = await operationCoreSecondClient.StringMethodAsync(CancellationToken.None).ConfigureAwait(false);
