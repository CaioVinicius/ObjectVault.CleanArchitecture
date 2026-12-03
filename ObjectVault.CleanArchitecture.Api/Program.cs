using ObjectVault.CleanArchitecture.Application.MapperProfiles;
using ObjectVault.CleanArchitecture.Application.Ports.Objects;
using ObjectVault.CleanArchitecture.Application.UseCases.CreateObject;
using ObjectVault.CleanArchitecture.Application.UseCases.SearchObject;
using ObjectVault.CleanArchitecture.Infra.Adapters.Objects;
using ObjectVault.CleanArchitecture.Infra.Configs;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddFluentValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<SearchObjectUseCase>());
builder.Services.AddHttpClient();

builder.Services.AddAutoMapper(
    typeof(ObjectMappingProfile),
    typeof(UpdateObjectMappingProfile),
    typeof(ListObjectsMappingProfile),
    typeof(CreateObjectMappingProfile)
);

var objectsApiConfigs = new ObjectsApiConfigs
{
    ObjectApiUrl = builder.Configuration["ObjectsApiConfigs:Url"]!
};

builder.Services.AddSingleton(objectsApiConfigs);
builder.Services.AddScoped<IObjectsPort, ObjectsAdapter>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateObjectRequestValidator>()
                .AddFluentValidationAutoValidation()
                .AddFluentValidationClientsideAdapters();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
