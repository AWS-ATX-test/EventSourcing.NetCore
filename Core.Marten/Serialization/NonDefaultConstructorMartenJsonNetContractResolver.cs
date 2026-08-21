using Core.Serialization.Newtonsoft;
using Newtonsoft.Json.Serialization;

namespace Core.Marten.Serialization;

// [PORT-TODO: Marten.Services.Json.JsonNetContractResolver was removed in Marten 9.x (Json.NET support moved to Marten.Newtonsoft package). This class previously extended JsonNetContractResolver which provided Marten-specific serialization settings (Casing, CollectionStorage, NonPublicMembersStorage). Now extends DefaultContractResolver directly — configure these settings via JsonNetSerializer.Configure(settings => settings.ContractResolver = new NonDefaultConstructorMartenJsonNetContractResolver()) when registering with Marten.]
public class NonDefaultConstructorMartenJsonNetContractResolver
    : DefaultContractResolver
{
    protected override JsonObjectContract CreateObjectContract(Type objectType) =>
        JsonObjectContractProvider.UsingNonDefaultConstructor(
            base.CreateObjectContract(objectType),
            objectType,
            base.CreateConstructorParameters
        );
}
