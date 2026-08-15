using Core.Serialization.Newtonsoft;
using Newtonsoft.Json.Serialization;
using Weasel.Core;

namespace Core.Marten.Serialization;

public class NonDefaultConstructorMartenJsonNetContractResolver: DefaultContractResolver
{
    public NonDefaultConstructorMartenJsonNetContractResolver(
        Casing casing,
        Weasel.Core.CollectionStorage collectionStorage,
        NonPublicMembersStorage nonPublicMembersStorage = NonPublicMembersStorage.Default)
    {
        NamingStrategy = casing switch
        {
            Casing.CamelCase => new CamelCaseNamingStrategy(),
            Casing.SnakeCase => new SnakeCaseNamingStrategy(),
            _ => new DefaultNamingStrategy()
        };
    }

    protected override JsonObjectContract CreateObjectContract(Type objectType) =>
        JsonObjectContractProvider.UsingNonDefaultConstructor(
            base.CreateObjectContract(objectType),
            objectType,
            base.CreateConstructorParameters
        );
}
