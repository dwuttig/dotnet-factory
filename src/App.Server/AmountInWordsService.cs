using App.Contracts;
using App.Server.Application;
using Grpc.Core;

namespace App.Server;

public sealed class AmountInWordsService(AmountInWordsConverter converter) : AmountInWords.AmountInWordsBase
{
    public override Task<ListLanguagesReply> ListLanguages(ListLanguagesRequest request, ServerCallContext context)
    {
        var reply = new ListLanguagesReply();
        reply.Languages.AddRange(converter.Languages.Select(language =>
            new Language { Code = language.Code, DisplayName = language.DisplayName }));
        return Task.FromResult(reply);
    }

    public override Task<ConvertAmountReply> ConvertAmount(ConvertAmountRequest request, ServerCallContext context)
    {
        try
        {
            return Task.FromResult(new ConvertAmountReply { Text = converter.Convert(request.Amount, request.LanguageCode) });
        }
        catch (ArgumentException exception)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, exception.Message));
        }
    }
}
