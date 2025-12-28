using API.GraphQl.AdminDashboard;
using API.GraphQl.AdminDashboard.Types.InputType;
using API.GraphQl.AdminDashboard.Types.OutputType;
using API.GraphQl.Ecommerce.Orders;
using API.GraphQl.Ecommerce.Orders.Types.InputType;
using API.GraphQl.Ecommerce.Types;
using API.GraphQl.Ecommerce.Types.Input;
using API.GraphQl.ECommerce;

namespace API.GraphQl
{
    public static class GraphQlRegistration
    {
        public static IServiceCollection AddGraphQlServices(this IServiceCollection services)
        {

            services.AddGraphQLServer()
        .AddAuthorization()
        .AddQueryType<Query>()
        .AddTypeExtension<QueryEcom>()
        .AddTypeExtension<QueryEcomAdmin>()
        .AddMutationType<Mutation>()
        .AddTypeExtension<MutationOrder>()
        .AddTypeExtension<MutationEcom>()
        .AddType<AddProductInputType>()
        .AddType<ProductType>()
        .AddType<AddProductImageInputType>()
        .AddType<OrderInput>()
        .AddType<AddressInput>()
        .AddType<EcomUserInput>()
        .AddType<AddUserInputType>()
        .AddType<ProductAttributeInputType>()
        .AddType<UpdateProductInputType>()
        .AddType<AvailableOffersInput>()
        .AddType<ProductReviewInput>()
        .AddType<EcomProductInput>()
        .AddUploadType()
        .ModifyRequestOptions(o =>
        {
            o.ExecutionTimeout = TimeSpan.FromMinutes(3);
            o.IncludeExceptionDetails = true;
        });

            return services;
        }
    }
}
