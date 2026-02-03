using FastAct.Configuration;
using FastAct.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<TikTokBusinessApiOptions>(builder.Configuration.GetSection(TikTokBusinessApiOptions.SectionName));
builder.Services.AddHttpClient<ITikTokBusinessApiClient, TikTokBusinessApiClient>();
builder.Services.AddScoped<IBusinessCenterService, BusinessCenterService>();
builder.Services.AddScoped<IAdvertiserService, AdvertiserService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
