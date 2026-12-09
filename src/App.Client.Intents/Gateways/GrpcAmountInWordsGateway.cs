using App.Client.Intents.Amounts;
using App.Contracts;
using Grpc.Core;

namespace App.Client.Intents.Gateways;

public sealed class GrpcAmountInWordsGateway(AmountInWords.AmountInWordsClient client) : IAmountInWordsGateway
{
    public async Task<IReadOnlyList<LanguageOption>> ListLanguagesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var reply = await client.ListLanguagesAsync(
                new ListLanguagesRequest(),
                deadline: DateTime.UtcNow.AddSeconds(10),
                cancellationToken: cancellationToken);
            return reply.Languages.Select(language => new LanguageOption(language.Code, language.DisplayName)).ToArray();
        }
        catch (RpcException exception)
        {
            throw new GatewayException(exception.Status.Detail, exception);
        }
    }

    public async Task<string> ConvertAsync(string amount, string languageCode, CancellationToken cancellationToken = default)
    {
        try
        {
            var reply = await client.ConvertAmountAsync(
                new ConvertAmountRequest { Amount = amount, LanguageCode = languageCode },
                deadline: DateTime.UtcNow.AddSeconds(10),
                cancellationToken: cancellationToken);
            return reply.Text;
        }
        catch (RpcException exception)
        {
            throw new GatewayException(exception.Status.Detail, exception);
        }
    }
}
